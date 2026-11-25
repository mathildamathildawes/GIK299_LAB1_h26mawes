using System.Security.Cryptography;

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

            // Deklarerar variabler
            double temperature = 0;
            double windSpeed = 0;
            double windChillTemperature = 0;
            int windSpeedSufix;

            // Hämtar input från användaren, lägger in i variabeln och konverterar till int
            Console.WriteLine("Skriv in yttertemperaturen i °C:");
            temperature = Convert.ToDouble(Console.ReadLine());

            // Frågar användaren om hen skriver in i km/h eller m/s
            Console.WriteLine("Vill du skriva vindhastigheten i km/h (tryck 1) eller m/s (tryck 2):");
            windSpeedSufix = Convert.ToInt32(Console.ReadLine());

            // En if-sats som svarar och vill ha svar från användaren
            if (windSpeedSufix == 1)
            {
                Console.WriteLine("Skriv in vindhastigheten i km/h:");
                windSpeed = Convert.ToDouble(Console.ReadLine());
            }

            else if (windSpeedSufix == 2)
            {
                Console.WriteLine("Skriv in vindhastigheten i m/s:");
                windSpeed = Convert.ToDouble(Console.ReadLine()) * 3.6;
            }
            // Skriver fel
            else
            {
                Console.WriteLine("Fel nummer, försök igen.");
            }

            // DEL 2 - DEBUGG (på rad 57)
            // Testvärden: T = -5 och V = 8
            // Locals både före och efter T : -5, för den behöver inte göras om
            // Locals före : windSpeed : 28.8
            // Locals på efter : windChillTemperature : -12.84...
            // Reflektion : Spänannde att se hur det fungerar
            // i programmet. Att värderna kommer fram och 
            // ändras beroende på vart i koden jag kör ifrån.

            double windSpeedPow = Math.Pow(windSpeed, 0.16);
            windChillTemperature = 13.12 + 0.6215 * temperature - 11.37 * windSpeedPow + 0.3965 * temperature * windSpeedPow;
           


            Console.WriteLine($"Utifrån din information kommer det kännas som {windChillTemperature.ToString("F1")} °C ute nu.");


            // DEL 4 – KLASSIFICERING

            // Klassifierar de olika WCT graderna
            if (windChillTemperature >= -25)
            {
                Console.WriteLine("Kallt... Klä på dig varma kläder och kom ihåg tossingarna, sockor och vinterskor.");
            }
            else if (windChillTemperature < -25 && windChillTemperature >= -35)
            {
                Console.WriteLine("Mycket kallt. Klä på dig massor av kläder. ULL är bra !");
            }
            else if (windChillTemperature < -35 && windChillTemperature >= -60)
            {
                Console.WriteLine("Risk för frostskada. Stanna inne !");
            }
            else 
            {
                Console.WriteLine("Stor risk för frostskada. NEJ ! GÅ INTE UT ! VA INNE OCH DRICK VARM CHOKLAD !");
            }
        }
    }
}
