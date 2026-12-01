using System.Security.Cryptography;

namespace Windchill_kalkylator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Deklarerar variabler
            double temperature = 0;
            double windSpeed = 0;
            double windChillTemperature = 0;
            string windSpeedChoice;

            Console.WriteLine("\n====== VÄLKOMMEN TILL WIND CHILLED KALKYLATORN ======");

            // While med bool för hela programmet
            bool körProgram = true;

            while (körProgram)
            {
                // Menyn med val 
                Console.WriteLine("\n------ MENY ------");

                Console.WriteLine("\n1. Beräkna Wind Chilled-faktorn (hur kallt det känns ute).");
                Console.WriteLine("2. Avsluta program.");

                Console.Write("\nVälj: ");

                // Deklarerar en variabel med input från valet i menyn
                string choice = Console.ReadLine();
            
                switch (choice)
                {
                    // Programmet körs
                    case "1":
                        // Hämtar input från användaren
                        Console.Write("\nSkriv in yttertemperaturen i °C: ");
                        // While ifall användaren skriver in med bokstäver. TryParse försöker konvertera men om det inte går ges ett nytt försök
                        while (!double.TryParse(Console.ReadLine(), out temperature))
                        {
                            Console.WriteLine("\nFel, börja om");
                            Console.Write("\nSkriv in yttertemperaturen (endast siffror): ");
                        }

                        // Frågar användaren om hen skriver in i km/h eller m/s
                        Console.Write("\nVill du skriva vindhastigheten i km/h (tryck 1) eller m/s (tryck 2): ");
                        windSpeedChoice = Console.ReadLine();

                        //While för att gå tillbaka om användaren skriver fel 
                        while (windSpeedChoice != "1" && windSpeedChoice != "2")
                        {
                            Console.WriteLine("\nFel, börja om");
                            Console.Write("\nVill du skriva vindhastigheten i km/h (tryck 1) eller m/s (tryck 2) :");
                            windSpeedChoice = Console.ReadLine();
                        }

                        // En if-sats som svarar och vill ha svar från användaren
                        if (windSpeedChoice == "1")
                        {
                            Console.Write("\nSkriv in vindhastigheten i km/h: ");
                            // While ifall användaren skriver in med bokstäver. TryParse försöker konvertera men om det inte går ges ett nytt försök
                            while (!double.TryParse(Console.ReadLine(), out windSpeed) || windSpeed < 0)
                            {
                                Console.WriteLine("\nFel, börja om");
                                Console.Write("\nSkriv in vindhastigheten i km/h (endast siffror) :");
                            }
                        }

                        else if (windSpeedChoice == "2")
                        {
                            Console.Write("\nSkriv in vindhastigheten i m/s: ");
                            // While ifall användaren skriver in med bokstäver. TryParse försöker konvertera men om det inte går ges ett nytt försök
                            while (!double.TryParse(Console.ReadLine(), out windSpeed) || windSpeed < 0)
                            {
                                Console.WriteLine("\nFel, börja om");
                                Console.Write("\nSkriv in vindhastigheten i m/s (endast siffror): ");
                            }
                            windSpeed = windSpeed * 3.6;
                        }

                        // DEL 2 - DEBUGG (på rad 95, uträkningen av WCT)
                        // Testvärden: T = -5 och V = 8
                        // Locals både före och efter T : -5, för den behöver inte göras om
                        // Locals före : windSpeed : 28.8
                        // Locals efter : windChillTemperature : -12.84...
                        // Reflektion : Spänannde att se hur det fungerar
                        // i programmet. Att värderna kommer fram och 
                        // ändras beroende på vart i koden jag kör ifrån.

                        // Deklarerar en variabel och tillför en Math.Pow
                        double windSpeedPow = Math.Pow(windSpeed, 0.16);

                        // Räknar ut WCT
                        windChillTemperature = 13.12 + 0.6215 * temperature - 11.37 * windSpeedPow + 0.3965 * temperature * windSpeedPow;

                        // Skriver ut WCT
                        Console.WriteLine($"\nUtifrån din information kommer det kännas som {windChillTemperature.ToString("F1")} °C ute nu.");

                        // Klassifierar de olika WCT graderna
                        if (windChillTemperature > -25)
                        {
                            Console.WriteLine("\nKallt... Klä på dig varma kläder och kom ihåg tossingarna, sockor och vinterskor.");
                        }
                        else if (windChillTemperature <= -25 && windChillTemperature >= -35)
                        {
                            Console.WriteLine("\nMycket kallt. Klä på dig massor av kläder. ULL är bra ! MYCKET !");
                        }
                        else if (windChillTemperature <= -35 && windChillTemperature >= -60)
                        {
                            Console.WriteLine("\nRisk för frostskada. Stanna inne !");
                        }
                        else
                        {
                            Console.WriteLine("\nStor risk för frostskada. NEJ ! GÅ INTE UT ! VA INNE OCH DRICK VARM CHOKLAD !");
                        }
                        break;

                    // Programmet avslutas
                    case "2":
                        // Boolen blir false och programmet avslutas
                        körProgram = false;
                        Console.WriteLine("\nProgrammet avslutas. Tack för idag ! :)");
                        break;

                    // Whilen går om ifall att användaren skriver in ogiltigt svar i menyn
                    default:
                        Console.WriteLine("\nOgiltigt val, försök igen...");
                        break;

                }
            }
        }
    }
}
