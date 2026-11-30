using System.Security.Cryptography.X509Certificates;

namespace HW_03_Cities
{
    internal class Program
    {
        static string? FindCity(List<string> cities, string searchCity)
        {
            foreach (string city in cities)
            {
                if (city.Equals(searchCity, StringComparison.OrdinalIgnoreCase))
                {
                    return city;
                }
            }
            return null;
        }
        static void Main(string[] args)
        {
            List<string> cities = new List<string>
            {
                "Русе",
                "Разград",
                "Шумен"
            };

            string? result = FindCity(cities, "Русе");

            if (result != null)
            {
                Console.WriteLine($"Градът '{result}' е намерен в списъка.");
            }
            else
            {
                Console.WriteLine("Градът не е намерен в списъка.");
            }

            string? result2 = FindCity(cities, "Варна");

            if (result2 != null)
            {
                Console.WriteLine($"Градът '{result2}' е намерен в списъка.");
            }
            else
            {
                Console.WriteLine("Градът не е намерен в списъка.");
            }
        }
    }
}
