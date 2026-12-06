// Shared data for every mouse of the same type.
// It has no position and no life, so many mice can use the same object.
public class MeleeMouseStats
{
    public readonly int MaxLife;
    public readonly float Speed;
    public MeleeMouseStats(int maxLife, float speed)
    {
        MaxLife = maxLife;
        Speed = speed;
    }
}
