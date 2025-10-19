public class Thermometer
{
    public event Action<int> TemperatureTooHigh;
    public void Measure(int value)
    {
        Console.WriteLine($"Температура: {value}°C");
        if (value > 100)
        {
            TemperatureTooHigh?.Invoke(value);
        }
    }
}
