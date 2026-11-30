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
            string windSpeedSufix;
            string svarJaEllerNej;

            // ----------------------------------------------------------------
            // DEL 3 – MENY OCH LOOP
            // TODO: Håll programmet igång med en while-loop som har en bool
            //       som villkor.
            // TODO: Skriv ut menyn och läs in användarens val.
            // TODO: Hantera valet med en switch-sats. Ogiltigt val ska ge ett
            //       felmeddelande och en ny chans.
            // TIPS: Bygg del 1 nedan först. Lägg den sedan under rätt menyval.
            //
            // PUFF: Menyvalet du läser in med ReadLine() är en string, så du
            //       kan jämföra direkt mot text i dina case. Ta bort // på raderna
            //       nedan och bygg vidare med de delar som saknas.
            //
            bool körProgram = true;

            while (körProgram)
            {
                Console.WriteLine("\n------ MENY ------");
                Console.WriteLine();
                Console.WriteLine("1. Beräkna Wind Chilled-faktorn.");
                Console.WriteLine("2. Avsluta program.");
                Console.WriteLine();
                Console.Write("Välj: ");

                string choice = (Console.ReadLine());
            
                switch (choice)
                {
                    case "1":
                        // Hämtar input från användaren, lägger in i variabeln och konverterar till int
                        Console.WriteLine("Skriv in yttertemperaturen i °C:");
                        temperature = Convert.ToDouble(Console.ReadLine());

                        // Frågar användaren om hen skriver in i km/h eller m/s
                        Console.WriteLine("Vill du skriva vindhastigheten i km/h (tryck 1) eller m/s (tryck 2):");
                        windSpeedSufix = Console.ReadLine();

                        //
                        while (windSpeedSufix != "1" && windSpeedSufix != "2")
                        {
                            Console.WriteLine("Fel, börja om");
                            Console.WriteLine("Vill du skriva vindhastigheten i km/h (tryck 1) eller m/s (tryck 2):");
                            windSpeedSufix = Console.ReadLine();
                        }

                        // En if-sats som svarar och vill ha svar från användaren
                        if (windSpeedSufix == "1")
                        {
                            Console.WriteLine("Skriv in vindhastigheten i km/h:");
                            windSpeed = Convert.ToDouble(Console.ReadLine());
                        }

                        else if (windSpeedSufix == "2")
                        {
                            Console.WriteLine("Skriv in vindhastigheten i m/s:");
                            windSpeed = Convert.ToDouble(Console.ReadLine()) * 3.6;
                        }


                        // DEL 2 - DEBUGG (på rad 57)
                        // Testvärden: T = -5 och V = 8
                        // Locals både före och efter T : -5, för den behöver inte göras om
                        // Locals före : windSpeed : 28.8
                        // Locals efter : windChillTemperature : -12.84...
                        // Reflektion : Spänannde att se hur det fungerar
                        // i programmet. Att värderna kommer fram och 
                        // ändras beroende på vart i koden jag kör ifrån.

                        // Deklarerar en variabel och tillför en Math.Pow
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
                            Console.WriteLine("Mycket kallt. Klä på dig massor av kläder. ULL är bra ! MYCKET !");
                        }
                        else if (windChillTemperature < -35 && windChillTemperature >= -60)
                        {
                            Console.WriteLine("Risk för frostskada. Stanna inne !");
                        }
                        else
                        {
                            Console.WriteLine("Stor risk för frostskada. NEJ ! GÅ INTE UT ! VA INNE OCH DRICK VARM CHOKLAD !");
                        }
                        break;

                    case "2":

                        körProgram = false;
                        Console.WriteLine("Programmet avslutas. Tack för idag!");
                        break;

                    default:
                        Console.WriteLine("Ogiltigt val, försök igen");
                        break;
                        //     // Vilket case behövs för att avsluta? Vad ska hända med
                        //     // din bool då?

                        //
                        //     default:
                        //         // Vad ska användaren få veta här?
                        //         break;
                        // }


                        // DEL 1 – GRUNDLÄGGANDE BERÄKNING
                        // TODO: läs in temperatur, vind ...

                }
            }
        }
    }
}
