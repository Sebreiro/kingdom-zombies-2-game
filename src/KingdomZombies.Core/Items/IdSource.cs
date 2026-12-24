namespace KingdomZombies.Core.Items;

/// <summary>Hands out the numbers that name the things of one world. Each number is given once.</summary>
public sealed class IdSource
{
    private int _last;

    public int Next()
    {
        _last++;
        return _last;
    }
}
