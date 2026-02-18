using Kaffeemaschine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace KaffeModellErweitert
{
    internal class Program
    {
        public static string Ausgabe()
        {
            string s = "";
            s += "\n INFORMATION \n --------------\n";
            s += $"1 - Wasser auffüllen\n";
            s += $"2 - Kaffee auffüllen\n";
            s += $"3 - Milch auffüllen\n";
            s += $"4 - Maschine reinigen\n";
            s += $"5 - Kaffee machen\n";
            s += $"6 - Daten anzeigen\n";
            s += $"7 - Exit\n";
            return s;
        }
        public static bool CheckUserInput(string a)
        {
            List<string> list = new List<string>() { "0", "1", "2", "3", "4", "5", "6" };
            bool answer = list.Contains(a);
            return answer;
        }
        static void Main(string[] args)
        {
            KaffeeModell myCoffee = new KaffeeModell();

            try
            {
                myCoffee.LoadData("KaffeDaten.txt");
                Console.WriteLine("Loading Data...");
            } catch (Exception e)
            {
                Console.WriteLine($"Fehler: {e.Message}");
            }
            string a = "0";

            while (a != "7")
            {
                Console.WriteLine(Ausgabe());
                a = Console.ReadLine();

                if (CheckUserInput(a))
                {
                    try
                    {
                        switch (a)
                        {
                            case "1":
                                myCoffee.WasserAuffüllen();
                                break;
                            case "2":
                                myCoffee.KaffeeAuffüllen();
                                break;
                            case "3":
                                myCoffee.MilchAuffüllen();
                                break;
                            case "4":
                                myCoffee.MaschineReinigen();
                                break;
                            case "5":
                                myCoffee.KaffeMachen(myCoffee);
                                break;
                            case "6":
                                Console.WriteLine(myCoffee);
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Fehler: {ex.Message}");
                    }
                }
                else
                {
                    Console.WriteLine($"Geben Sie was anständiges ein! was ist denn {a}??");
                }
            }
            myCoffee.SaveData();
        }
    }
}
