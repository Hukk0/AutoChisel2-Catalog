// Scaled voxel grids whose edges all coincide with block boundaries.
// Keep one run per solid Z interval, without expanding 256 identical rows.
using System;
namespace AutomaticChiselling;

public sealed class BlockGrid : GeneratedShape
{
    internal int[] Runs;
    internal long Total;
    internal int X0=int.MaxValue, Y0=int.MaxValue, Z0=int.MaxValue;
    internal int X1=int.MinValue, Y1=int.MinValue, Z1=int.MinValue;

    private BlockGrid() { }

    // Only browsers without external storage need the mod's object representation.
    internal void Materialize()
    {
        if (Runs == null) return;
        var cells = new SourceVoxels.Cell[Runs.Length / 5];
        for (int i=0; i<Runs.Length; i+=5)
            cells[i/5] = SourceVoxels.NewUniform(Runs[i], Runs[i+1], Runs[i+2], (byte)Runs[i+4], Runs[i+3]);
        SetSource(new SourceVoxels { Cells=cells, Count=Total });
        Runs = null;
    }

    public static GeneratedShape Build(GeneratedShape shape, byte[][] rows, int width, int[] edges, long budget)
    {
        var grid = new BlockGrid { Palette = shape.Palette, Materials = shape.Materials, BlockAligned = shape.BlockAligned };
        int height = rows.Length / width;
        for (int i = 0; i <= Math.Max(width, height); i++)
            if ((edges[i] & 15) != 0 || i > 0 && edges[i] <= edges[i - 1])
                throw new ArgumentException("Expected increasing block-aligned edges");

        long count = 0;
        int runs = 0;
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            byte[] row = rows[y * width + x];
            if (row == null) continue;
            int dx = edges[x + 1] - edges[x], dy = edges[y + 1] - edges[y];
            for (int z = 0; z < width;)
            {
                int first = z;
                byte c = row[z++];
                while (z < width && row[z] == c) z++;
                if (c == 0) continue;
                grid.X0 = Math.Min(grid.X0, edges[x]); grid.X1 = Math.Max(grid.X1, edges[x+1]-1);
                grid.Y0 = Math.Min(grid.Y0, edges[y]); grid.Y1 = Math.Max(grid.Y1, edges[y+1]-1);
                grid.Z0 = Math.Min(grid.Z0, edges[first]); grid.Z1 = Math.Max(grid.Z1, edges[z]-1);
                count += (long)dx * dy * (edges[z] - edges[first]);
                runs = checked(runs + (dx >> 4) * (dy >> 4));
            }
        }
        GeneratorTools.CheckVoxelBudget(count, budget);
        grid.Total = count;
        int[] cells = grid.Runs = new int[checked(5*runs)];
        int at = 0;
        // The preview consumes cells in X,Y,Z order.
        for (int x = 0; x < width; x++)
        for (int cx = edges[x] >> 4; cx < edges[x + 1] >> 4; cx++)
        for (int y = 0; y < height; y++)
        {
            int i = y * width + x;
            byte[] row = rows[i];
            if (row == null) continue;
            for (int cy = edges[y] >> 4; cy < edges[y + 1] >> 4; cy++)
            for (int z = 0; z < width;)
            {
                int first = z;
                byte c = row[z++];
                while (z < width && row[z] == c) z++;
                if (c == 0) continue;
                cells[at++] = cx; cells[at++] = cy; cells[at++] = edges[first] >> 4;
                cells[at++] = (edges[z]-edges[first]) >> 4; cells[at++] = c;
            }
            if (cx + 1 == edges[x + 1] >> 4) rows[i] = null;
        }
        return grid;
    }
}
