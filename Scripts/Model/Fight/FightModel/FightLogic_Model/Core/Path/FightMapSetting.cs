using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public static class FightMapSetting
{
    public const int XZ_RATIO = 2;
    public const float TILE_SIZE = 0.2f;

    public static int ViewSizeToTileSize(Fix64 rangeRadias)
    {
        if (rangeRadias <= Fix64.Zero)
        {
            return 0;
        }
        else if (rangeRadias < TILE_SIZE)
        {
            return 1;
        }
        else
        {
            return (int)Fix64.Floor(rangeRadias / TILE_SIZE + 1);
        }
    }
}
