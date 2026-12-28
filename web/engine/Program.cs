using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using AutomaticChiselling;

/// <summary>The generators of Auto Chisel 2 in a page: loads one, tells its settings, makes the model, gives its cells to be drawn and the .chisel file.</summary>
public static partial class Engine
{
	private static IShapeGenerator gen;
	private static GeneratedShape shape;
	private static readonly Dictionary<string, object> values = new Dictionary<string, object>();
	private static int[] where;
	private static SourceVoxels.Cell[] detailed;
	private static byte[] part = Array.Empty<byte>();
	/// <summary>Bits of a byte as eight bytes, 0 or 255.</summary>
	private static readonly ulong[] eight = Enumerable.Range(0, 256).Select(b => Enumerable.Range(0, 8).Aggregate(0UL, (m, i) => (b >> i & 1) != 0 ? m | 0xFFUL << i * 8 : m)).ToArray();

	public static void Main()
	{
		CompactModelFile.DefaultCompression = 1;
	}

	private static string S(string s)
	{
		if (s == null) return "null";
		StringBuilder b = new StringBuilder("\"");
		foreach (char c in s) b.Append(c switch { '"' => "\\\"", '\\' => "\\\\", '\n' => "\\n", '\r' => "", '\t' => " ", _ => c < 32 ? "" : c.ToString() });
		return b.Append('"').ToString();
	}

	private static string N(double d) => double.IsFinite(d) && Math.Abs(d) < 1e300 ? d.ToString("R", CultureInfo.InvariantCulture) : "null";

	[JSExport]
	internal static void Setup(bool russian, double maxVoxels)
	{
		ModSettings.Instance.Language = russian ? Lang.Language.Russian : Lang.Language.English;
		ModSettings.Instance.MaxImportVoxels = (long)maxVoxels;
	}

	[JSExport] internal static string Load(byte[] dll) => Load(Assembly.Load(dll));

	/// <summary>A generator that is part of this engine (web/fast).</summary>
	[JSExport] internal static string LoadBuilt(string id) => Load(Assembly.Load(id));

	private static string Load(Assembly from)
	{
		Type t = from.GetTypes().First(x => typeof(IShapeGenerator).IsAssignableFrom(x) && !x.IsAbstract);
		gen = (IShapeGenerator)Activator.CreateInstance(t);
		values.Clear();
		return Describe();
	}

	/// <summary>The settings as the generator tells them now (a language change makes new texts, the values stay).</summary>
	[JSExport]
	internal static string Describe()
	{
		StringBuilder b = new StringBuilder("{\"name\":" + S(gen.DisplayName ?? gen.Name) + ",\"description\":" + S(gen.Description) + ",\"params\":[");
		bool first = true;
		foreach (ShapeParameter p in gen.Parameters)
		{
			if (!values.ContainsKey(p.Id)) values[p.Id] = p.Default;
			if (!first) b.Append(',');
			first = false;
			object v = values[p.Id];
			b.Append("{\"id\":" + S(p.Id) + ",\"label\":" + S(p.Label ?? p.Id) + ",\"type\":" + S(p.Type.ToString()) + ",\"value\":" + (v is bool q ? (q ? "true" : "false") : v is int i ? i.ToString(CultureInfo.InvariantCulture) : S(v?.ToString() ?? "")));
			if (p.Type == ParameterType.Slider) b.Append(",\"min\":" + p.Min + ",\"max\":" + p.Max);
			if (p.Type == ParameterType.TextInput) b.Append(",\"maxLength\":" + p.MaxLength + ",\"placeholder\":" + S(p.Placeholder) + ",\"step\":" + N(p.Step) + ",\"grows\":" + (p.StepGrows ? "true" : "false") + ",\"numMin\":" + N(p.NumMin) + ",\"numMax\":" + N(p.NumMax));
			if (p.DropdownValues != null) b.Append(",\"values\":[" + string.Join(",", p.DropdownValues.Select(S)) + "],\"labels\":[" + string.Join(",", (p.DropdownLabels ?? p.DropdownValues).Select(S)) + "]");
			b.Append('}');
		}
		return b.Append("]}").ToString();
	}

	[JSExport] internal static void SetInt(string id, int v) => values[id] = v;
	[JSExport] internal static void SetBool(string id, bool v) => values[id] = v;
	[JSExport] internal static void SetText(string id, string v) => values[id] = v;

	private static IBranchBuild branches;

	[JSExport]
	internal static byte[] BeginGrowth()
	{
		branches = null;
		if (gen is not IBranchGenerator tree) return Array.Empty<byte>();
		shape = null;
		where = null;
		detailed = null;
		var build = tree.Prepare(new Dictionary<string, object>(values));
		var plan = build.Plan();
		if (plan.Length == 0) return Array.Empty<byte>();
		branches = build;
		return MemoryMarshal.AsBytes(plan.AsSpan()).ToArray();
	}

	[JSExport] internal static void GrowthBand(byte[] data) => branches.Apply(data);
	[JSExport] internal static void CancelGrowth() => branches = null;

	/// <summary>Makes the model. The answer: size, voxels, palette, blocks.</summary>
	[JSExport]
	internal static string Run()
	{
		try { return Make(); }
		catch (Exception e) when (e is not OutOfMemoryException) { return "{\"error\":" + S(e.Message) + ",\"limit\":" + (GeneratorTools.MentionsVoxelLimit(e.Message) ? "true" : "false") + "}"; }
	}

	private static string Make()
	{
		shape = null;
		where = null;
		detailed = null;
		var build = branches;
		branches = null;
		GeneratedShape made = build != null ? build.Finish() : gen.Generate(new Dictionary<string, object>(values));
		if (made is BlockGrid grid && grid.Total > 0)
		{
			shape = grid;
			where = grid.Runs;
			detailed = Array.Empty<SourceVoxels.Cell>();
			return DescribeModel(grid, grid.X0, grid.Y0, grid.Z0, grid.X1, grid.Y1, grid.Z1, grid.Total, grid.Total / 4096, 0);
		}
		if (made == null || made.IsEmpty) return "{\"empty\":true}";
		SourceVoxels src = made.ToSource(keep: true);
		src.GetBounds(out int x0, out int y0, out int z0, out int x1, out int y1, out int z1);
		shape = made;
		// Rows of whole cells of one colour take 5 numbers, the other cells 4096 bytes more: those the page takes in
		// parts (Cells), so that a big model is not in the engine's memory twice. In the order of X: Coarse in engine.js needs it.
		SourceVoxels.Cell[] all = src.Cells;
		for (int i = 1; i < all.Length; i++)
			if (all[i].X < all[i - 1].X) { all = all.OrderBy(c => c.X).ToArray(); break; }
		int n = 0, d = 0;
		long whole = 0;
		foreach (SourceVoxels.Cell c in all)
		{
			if (c.Count == 0) continue;
			n += 5;
			whole += c.Run;
			if (!SourceVoxels.IsUniformFull(c)) d++;
		}
		where = new int[n];
		detailed = new SourceVoxels.Cell[d];
		n = d = 0;
		foreach (SourceVoxels.Cell c in all)
		{
			if (c.Count == 0) continue;
			bool full = SourceVoxels.IsUniformFull(c);
			where[n++] = c.X; where[n++] = c.Y; where[n++] = c.Z; where[n++] = c.Run;
			where[n++] = full ? SourceVoxels.ColourAt(c, 0) : -1 - d;
			if (!full) detailed[d++] = c;
		}
		return DescribeModel(made, x0, y0, z0, x1, y1, z1, src.Count, whole, d);
	}

	private static string DescribeModel(GeneratedShape made, int x0, int y0, int z0, int x1, int y1, int z1, long count, long whole, int d)
	{
		StringBuilder b = new StringBuilder("{\"box\":[" + x0 + "," + y0 + "," + z0 + "," + x1 + "," + y1 + "," + z1 + "],\"voxels\":" + count + ",\"cells\":" + whole + ",\"detailed\":" + d + ",\"palette\":[");
		byte[][] pal = CompactModelFile.ShapePalette(made.Palette);
		for (int i = 0; i < 256; i++) b.Append((i > 0 ? "," : "") + (pal[i][0] << 16 | pal[i][1] << 8 | pal[i][2]));
		b.Append("],\"blocks\":{");
		bool first = true;
		if (made.Materials != null) foreach (KeyValuePair<byte, string> kv in made.Materials) { b.Append((first ? "" : ",") + "\"" + kv.Key + "\":" + S(kv.Value)); first = false; }
		return b.Append("}}").ToString();
	}

	/// <summary>Once: the page keeps it.</summary>
	[JSExport] internal static int[] Where() { int[] w = where; where = null; return w; }

	/// <summary>The voxels of <paramref name="count"/> cells that are not of one colour, 4096 bytes each; after the last cell zeros.</summary>
	[JSExport]
	internal static byte[] Cells(int from, int count)
	{
		if (part.Length != count * 4096) part = new byte[count * 4096];
		int here = Math.Min(count, detailed.Length - from);
		Array.Clear(part, here * 4096, part.Length - here * 4096);
		for (int i = 0; i < here; i++)
		{
			Unpack(detailed[from + i], part.AsSpan(i * 4096, 4096));
			detailed[from + i] = null;
		}
		return part;
	}

	/// <summary>What SourceVoxels.CopyTo does, eight voxels at a time: here, where nothing is compiled, one by one took longer than making the model.</summary>
	private static void Unpack(SourceVoxels.Cell c, Span<byte> to)
	{
		if (c.Bits.Empty)
		{
			Span<ushort> idx = stackalloc ushort[c.Idx.Length];
			Span<byte> col = stackalloc byte[c.Col.Length];
			c.Idx.CopyTo(idx);
			c.Col.CopyTo(col);
			to.Clear();
			for (int i = 0; i < c.Count; i++) to[idx[i]] = col[i];
			return;
		}
		Span<ulong> bits = stackalloc ulong[64];
		c.Bits.CopyTo(bits);
		c.Col.CopyTo(to);
		Span<ulong> row = MemoryMarshal.Cast<byte, ulong>(to);
		for (int w = 0; w < 64; w++)
		{
			ulong word = bits[w];
			if (word == ulong.MaxValue) continue;
			if (word == 0) { row.Slice(w * 8, 8).Clear(); continue; }
			for (int b = 0; b < 8; b++) row[w * 8 + b] &= eight[(int)(word >> b * 8 & 255)];
		}
	}

	// A free shape with a fractional block origin needs the mod's Recut before writing.
	// For the others the worker can keep the original cells and write groups outside Mono.
	[JSExport]
	internal static byte[] FileMetadata()
	{
		if (shape is not BlockGrid && !shape.BlockAligned)
		{
			shape.ToSource(keep: true).GetBounds(out int x, out int y, out int z, out _, out _, out _);
			if (((x | y | z) & 15) != 0) return Array.Empty<byte>();
		}
		ModelExtras extras = shape.Materials is { Count: > 0 } m ? new ModelExtras { Current = new MaterialMapping { Assignments = new Dictionary<byte, string>(m) } } : null;
		byte[] body = CompactModelFile.EncodeExtras(extras);
		byte[] result = new byte[1025 + body.Length];
		result[0] = shape.BlockAligned ? (byte)1 : (byte)0;
		byte[][] palette = CompactModelFile.ShapePalette(shape.Palette);
		for (int i = 0; i < 256; i++) palette[i].CopyTo(result, 1 + i * 4);
		body.CopyTo(result, 1025);
		return result;
	}

	[JSExport]
	internal static void ReleaseShape() { shape = null; detailed = null; part = Array.Empty<byte>(); }

	/// <summary>The model as the mod saves it: the mod's own writer.</summary>
	[JSExport]
	internal static byte[] Chisel()
	{
		if (shape is BlockGrid grid) grid.Materialize();
		string path = "/tmp/model.chisel";
		Directory.CreateDirectory("/tmp");
		ModelExtras extras = shape.Materials is { Count: > 0 } m ? new ModelExtras { Current = new MaterialMapping { Assignments = new Dictionary<byte, string>(m) } } : null;
		CompactModelFile.Write(path, shape, shape.BlockAligned, extras);
		byte[] data = File.ReadAllBytes(path);
		File.Delete(path);
		return data;
	}
}
