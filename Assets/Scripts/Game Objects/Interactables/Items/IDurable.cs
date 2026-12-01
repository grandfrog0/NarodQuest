
public interface IDurable
{
    float Percent { get; }
    void Reduce(int value);
    void Increase(int value);
}