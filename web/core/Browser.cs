// What the core needs from the game and from the rest of the mod, as little as it takes.
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Vintagestory.API.Client { public interface ICoreClientAPI { } }

namespace Vintagestory.API.MathTools
{
	public class Vec3i { public int X, Y, Z; public Vec3i() { } public Vec3i(int x, int y, int z) { X = x; Y = y; Z = z; } public override bool Equals(object o) => o is Vec3i v && v.X == X && v.Y == Y && v.Z == Z; public override int GetHashCode() => HashCode.Combine(X, Y, Z); }
	public class BlockPos { public int X, Y, Z, dimension; public BlockPos() { } public BlockPos(int x, int y, int z) { X = x; Y = y; Z = z; } public BlockPos(int x, int y, int z, int d) : this(x, y, z) { dimension = d; } public override bool Equals(object o) => o is BlockPos v && v.X == X && v.Y == Y && v.Z == Z; public override int GetHashCode() => HashCode.Combine(X, Y, Z); }
}

namespace AutomaticChiselling
{
	internal sealed class ModSettings { public static readonly ModSettings Instance = new ModSettings(); public long MaxImportVoxels = 3000000; public Lang.Language Language; }

	/// <summary>A page has one thread: the loops run one after another.</summary>
	internal static class ModWorkers { public const int Count = 1; }

	/// <summary>The list of the player's models: a page has none.</summary>
	internal static class ModelMaterials { public static MaterialRuleSet GetRules(string model) => null; public static MaterialRuleSet RulesFor(string model) => new MaterialRuleSet(); public static void Rename(string a, string b) { } public static void FlushAll() { } }

	internal static class Parallel
	{
		private static readonly ParallelLoopResult Done = default;
		public static ParallelLoopResult For(int from, int to, Action<int> body) { for (int i = from; i < to; i++) body(i); return Done; }
		public static ParallelLoopResult For(int from, int to, ParallelOptions o, Action<int> body) => For(from, to, body);
		public static ParallelLoopResult For(int from, int to, Action<int, ParallelLoopState> body) { for (int i = from; i < to; i++) body(i, null); return Done; }
		public static ParallelLoopResult For<T>(int from, int to, Func<T> init, Func<int, ParallelLoopState, T, T> body, Action<T> end) { if (from < to) { T local = init(); for (int i = from; i < to; i++) local = body(i, null, local); end(local); } return Done; }
		public static ParallelLoopResult For<T>(int from, int to, ParallelOptions o, Func<T> init, Func<int, ParallelLoopState, T, T> body, Action<T> end) => For(from, to, init, body, end);
		public static ParallelLoopResult ForEach<T>(System.Collections.Concurrent.Partitioner<T> source, Action<T> body) { using IEnumerator<T> e = source.GetPartitions(1)[0]; while (e.MoveNext()) body(e.Current); return Done; }
		public static ParallelLoopResult ForEach<T>(IEnumerable<T> source, Action<T> body) { foreach (T t in source) body(t); return Done; }
	}
}

namespace Vintagestory.API.Common { public class AssetLocation { private readonly string code; public AssetLocation(string code) { this.code = code; } public override string ToString() => code; } }
namespace Newtonsoft.Json { public sealed class JsonIgnoreAttribute : Attribute { } public enum Formatting { None, Indented } public static class JsonConvert { public static string SerializeObject(object o, Formatting f = Formatting.None) => throw new NotSupportedException(); public static T DeserializeObject<T>(string s) => throw new NotSupportedException(); } }
