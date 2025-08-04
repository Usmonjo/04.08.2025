public class Counter
{
    int value;
    public Counter(int Value)
    {
        value = Value;
    }
    public void Decrement()
    {
        if (value > 0)
            value = value - 1;
    }
    public int Reset()
    {
        return value = 0;
    }
      public void PrintValue()
    {
        Console.WriteLine("Value: " + value);
    }
}