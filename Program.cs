namespace gns.temp___Array_
{
    internal class Program
    {

        static void Main(string[] args)
        {
            double[] weatherDay = { 7, 4, 5, 5, 5, 4, 4, 4 };
            double[] weatherNight = { 1, 1, 0, -1, 0, 2, 2, 1 };

            double avg = 0;
            for (int i = 0; i < weatherDay.Length; i++)
            {
                avg += weatherDay[i];
            }

            avg = avg / weatherDay.Length;

            Console.WriteLine($"Den gennemsnitlige temp er {avg}");

            weatherDay.Sort();

            Console.WriteLine($"Den laveste temp er {weatherDay[0]}");

            Console.WriteLine($"Den højeste temp er {weatherDay[weatherDay.Length - 1]}");
        }
    }
}
