using Arch.Core;

namespace P002_Slider15.Components;

internal record struct GridPosition(int RowIndex, int ColumnIndex);

internal record struct TileNumber(int Value);

internal static class TileFactory
{
    public static QueryDescription Query => new QueryDescription().WithAll<GridPosition, TileNumber>();

    public static Entity Create(World world, int number, int row, int col)
    {
        return world.Create(new GridPosition(row, col), new TileNumber(number));
    }
}