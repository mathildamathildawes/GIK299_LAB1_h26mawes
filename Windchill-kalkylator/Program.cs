namespace Windchill_kalkylator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TODO: Deklarera variabler ...
            // DEL 3 – MENY OCH LOOP
            // TODO: while-loop med bool ...
            // PUFF: switch (choice) { ... }

            // DEL 1 – GRUNDLÄGGANDE BERÄKNING
            // TODO: läs in temperatur, vind ...

            //Deklarerar variabler
            double temperature;
            double windSpeed;
            double windChillTemperature;
            int windSpeedSufix;

            //Hämtar input från användaren, lägger in i variabeln och konverterar till int
            Console.WriteLine("Skriv in yttertemperaturen i °C:");
            temperature = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Vill du skriva vindhastigheten i km/h (tryck 1) eller m/s (tryck 2):");
            windSpeedSufix = Convert.ToInt32(Console.ReadLine());

            if (windSpeedSufix == 1)
            {
                Console.WriteLine("Skriv in vindhastigheten i km/h:");
                windSpeed = Convert.ToDouble(Console.ReadLine());

            }

            else if (windSpeedSufix == 2)
            {
                Console.WriteLine("Skriv in vindhastigheten i m/s:");
                windSpeed = Convert.ToDouble(Console.ReadLine()) * 3;

            }
            else
            {
                Console.WriteLine("Fel nummer, försök igen.");
            }

            windChillTemperature = 13.12 + 0.6215 * temperature - 11.37 * Math.Pow(windSpeed, 0.16) + 0.3965 * temperature * Math.Pow(windSpeed, 0.16);



            Console.WriteLine($"Utifrån din information kommer det kännas som {windChillTemperature} °C ute nu.");




            // DEBUG (del 2): <fyll i ...>
            // TODO: Beräkna WCT ...

            // DEL 4 – KLASSIFICERING
            // TODO: if-else-kedja ..
        }
    }
}
