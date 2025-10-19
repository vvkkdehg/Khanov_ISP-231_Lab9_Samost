using MathLibrary;
using Newtonsoft.Json;
namespace Khanov_ISP_231_Lab9_Samost
{
    internal class Program
    {
        public delegate void Logger(string message);
        static void Main(string[] args)
        {
            //Задание 1
            MathTools math = new MathTools();
            Console.WriteLine(math.Add(2, 3));
            Console.WriteLine(math.Multiply(3, 4));

            //Задание 3
            Logger log = LogToConsole;
            log("Привет");

            //Задание 4
            Thermometer t = new Thermometer();
            t.TemperatureTooHigh += Preduprezhd;
            t.Measure(20);
            t.Measure(110);

            //Задание 5
            PrintLength("Привет");
            PrintLength(null);

            //Задание 6
            SmartLight light = new SmartLight();
            light.OnStateChanged += (state) =>
            {
                Console.WriteLine(state ? "Свет включен" : "Свет выключен");
            };
            light.Toggle();
            light.Toggle();

            string json = JsonConvert.SerializeObject(light);
            Console.WriteLine($"Json: {json}");

            SmartLight light2 = JsonConvert.DeserializeObject<SmartLight>(json);
            Console.WriteLine($"Лампа 2: Включена: {light2.IsOn}, Яркость: {light2.Brightness}");
        }
        public static void LogToConsole(string message)
        {
            Console.WriteLine(message);
        }
        private static void Preduprezhd(int temp)
        {
            Console.WriteLine("Температура привышает норму!");
        }
        public static void PrintLength(string? input)
        {
            if (input != null)
            {
                Console.WriteLine($"Длина строки: {input.Length}");
            }
            else
            {
                Console.WriteLine("Строка отсутствует.");
            }
        }
    }
}
