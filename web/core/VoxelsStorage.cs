using System.Threading;
using System;
using System.Collections.Generic;
namespace AutomaticChiselling;
internal static class VoxelsStorage {
	private const int KeyBias = 1 << 20;
	internal static long Pack(int x, int y, int z)
	{
		return ((long)(x + KeyBias) << 42) | ((long)(y + KeyBias) << 21) | (uint)(z + KeyBias);
	}
	internal static int UnpackX(long p)
	{
		return (int)((p >> 42) & 0x1FFFFF) - KeyBias;
	}
	internal static int UnpackY(long p)
	{
		return (int)((p >> 21) & 0x1FFFFF) - KeyBias;
	}
	internal static int UnpackZ(long p)
	{
		return (int)(p & 0x1FFFFF) - KeyBias;
	}
	internal static VoxelBlockData SharedFull(VoxelBlockData[] full, byte colour)
	{
		VoxelBlockData d = Volatile.Read(ref full[colour]);
		if (d != null)
		{
			return d;
		}
		d = new VoxelBlockData();
		d.Fill(colour);
		return Interlocked.CompareExchange(ref full[colour], d, null) ?? d;
	}
}
