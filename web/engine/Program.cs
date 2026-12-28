using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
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
	private static byte[] cells;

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

	[JSExport]
	internal static string Load(byte[] dll)
	{
		Type t = Assembly.Load(dll).GetTypes().First(x => typeof(IShapeGenerator).IsAssignableFrom(x) && !x.IsAbstract);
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
		cells = null;
		GeneratedShape made = gen.Generate(new Dictionary<string, object>(values));
		if (made == null || made.IsEmpty) return "{\"empty\":true}";
		SourceVoxels src = made.ToSource(keep: true);
		src.GetBounds(out int x0, out int y0, out int z0, out int x1, out int y1, out int z1);
		shape = made;
		// Whole cells of one colour take 4 numbers, the others 4096 bytes more.
		SourceVoxels.Cell[] single = src.SingleCells();
		int detailed = single.Count(c => c.Count > 0 && !SourceVoxels.IsUniformFull(c)), n = 0, d = 0;
		where = new int[single.Length * 4];
		cells = new byte[detailed * 4096];
		byte[] one = new byte[4096];
		foreach (SourceVoxels.Cell c in single)
		{
			if (c.Count == 0) continue;
			where[n] = c.X; where[n + 1] = c.Y; where[n + 2] = c.Z;
			if (SourceVoxels.IsUniformFull(c)) where[n + 3] = SourceVoxels.ColourAt(c, 0);
			else
			{
				where[n + 3] = -1 - d;
				Array.Clear(one);
				SourceVoxels.CopyTo(c, one);
				Buffer.BlockCopy(one, 0, cells, d++ * 4096, 4096);
			}
			n += 4;
		}
		if (n < where.Length) Array.Resize(ref where, n);
		StringBuilder b = new StringBuilder("{\"box\":[" + x0 + "," + y0 + "," + z0 + "," + x1 + "," + y1 + "," + z1 + "],\"voxels\":" + src.Count + ",\"cells\":" + n / 4 + ",\"palette\":[");
		byte[][] pal = CompactModelFile.ShapePalette(made.Palette);
		for (int i = 0; i < 256; i++) b.Append((i > 0 ? "," : "") + (pal[i][0] << 16 | pal[i][1] << 8 | pal[i][2]));
		b.Append("],\"blocks\":{");
		bool first = true;
		if (made.Materials != null) foreach (KeyValuePair<byte, string> kv in made.Materials) { b.Append((first ? "" : ",") + "\"" + kv.Key + "\":" + S(kv.Value)); first = false; }
		return b.Append("}}").ToString();
	}

	[JSExport] internal static int[] Where() => where;
	[JSExport] internal static byte[] Cells() => cells;

	/// <summary>The model as the mod saves it: the mod's own writer.</summary>
	[JSExport]
	internal static byte[] Chisel()
	{
		string path = "/tmp/model.chisel";
		Directory.CreateDirectory("/tmp");
		ModelExtras extras = shape.Materials is { Count: > 0 } m ? new ModelExtras { Current = new MaterialMapping { Assignments = new Dictionary<byte, string>(m) } } : null;
		CompactModelFile.Write(path, shape, shape.BlockAligned, extras);
		byte[] data = File.ReadAllBytes(path);
		File.Delete(path);
		return data;
	}
}
