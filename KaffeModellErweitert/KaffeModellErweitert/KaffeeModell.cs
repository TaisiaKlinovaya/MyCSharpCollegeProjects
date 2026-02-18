using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using KaffeModellErweitert;

namespace Kaffeemaschine
{
    internal class KaffeeModell
    {
        public const int MAX_WASSER = 1000;
        public const int MAX_KAFFEE = 500;
        public const int MAX_MILCH = 300;
        public const int MAX_REINIGUNG = 12;

        private int wasser = 0;
        private int kaffee = 0;
        private int milch = 0;
        private int reinigung = 12;
        private int tassenGemacht = 0;
        KaffeeMenu menu;

        //Wasser, Kaffee, Milch
        private int[] milchkaffee = {100, 50, 100};
        private int[] Espresso = { 50, 20, 0 };
        private int[] Capucino = { 100, 50, 50 };
        public int Wasser
        {
            get { return wasser; }
            set
            {
                if (wasser + value > MAX_WASSER)
                {
                    wasser = MAX_WASSER;
                    throw new Exception("zu viel Wasser!!! Du hast eine Sauerei erstellt >:(");
                }
                else if (value < 0)
                {
                    throw new Exception("soll ich dir jetzt Wasser geben oder was?");
                }
                else
                {
                    wasser = value + wasser;
                }
            }
        }

        public int Kaffee
        {
            get { return kaffee; }
            set
            {
                if (kaffee + value > MAX_KAFFEE)
                {
                    kaffee = MAX_KAFFEE;
                    throw new Exception("Kaffee überschüttet, jetzt ist alles dreckig!");
                }
                else if (value < 0)
                {
                    throw new Exception("negativer Kaffee??");
                }
                else
                {
                    kaffee = value + kaffee;
                }
            }
        }

        public int Milch
        {
            get { return milch; }
            set
            {
                if(milch + value > MAX_MILCH)
                {
                    milch = MAX_MILCH;
                    throw new Exception("zuuuu viel Milch!");
                }
                else if (value < 0)
                {
                    throw new Exception("Milch Diebstahl?");
                }
                else
                {
                    milch = value + milch;
                }
            }
        }

        public int Reinigung { get; private set; }
        public int TassenGemacht { get; set; }
        public KaffeeModell() {
            menu = new KaffeeMenu();
        }

        public void KaffeeAuffüllen()
        {
            Console.WriteLine($"Wie viel Kaffee(g)? Max ist {kaffee}/{MAX_KAFFEE}");
            string menge = Console.ReadLine();
            int m;

            if (int.TryParse(menge, out m))
            {
                Kaffee = m;
            }
            else
            {
                throw new Exception("ungültige Eingabe..");
            }
        }
        public void WasserAuffüllen()
        {
            Console.WriteLine($"Wie viel Wasser(ml)? Max ist {wasser}/{MAX_WASSER}");
            string menge = Console.ReadLine();
            int m;

            if (int.TryParse(menge, out m))
            {
                Wasser = m;
            }
            else
            {
                throw new Exception("ungültige Eingabe..");
            }
        }

        public void MilchAuffüllen()
        {
            Console.WriteLine($"Wie viel Milch(ml)? Max ist {milch}/{MAX_MILCH}");
            string menge = Console.ReadLine();
            int m;

            if(int.TryParse(menge, out m))
            {
                Milch = m;
            }
            else
            {
                throw new Exception("ungültige Eingabe");
            }
        }
        public void MaschineReinigen()
        {
            reinigung = MAX_REINIGUNG;
        }

        public void KaffeMachen(KaffeeModell m)
        {
            Console.WriteLine(menu.KaffeeAusgabe());
            string a = Console.ReadLine();
            int[] result = menu.KaffeeMachen(m, a);
            wasser = result[0];
            kaffee = result[1];
            milch = result[2];
            reinigung--;
            tassenGemacht++;
           
        }
        
        public void SaveData()
        {
            string format = $"{wasser},{kaffee},{reinigung},{tassenGemacht},{milch}";
            File.WriteAllText("KaffeDaten.txt", format);
        }

        public void LoadData(string path)
        {
            if (!File.Exists(path))
            {
                throw new Exception("File nicht gefunden, neuer Save wird gemacht");
            }
            string data = File.ReadAllText(path);
            string[] parts = data.Split(',');

            Wasser = Convert.ToInt32(parts[0]);
            Kaffee = Convert.ToInt32(parts[1]);
            Reinigung = Convert.ToInt32(parts[2]);
            TassenGemacht = Convert.ToInt32(parts[3]);
            Milch = Convert.ToInt32(parts[4]);

        }
        public override string ToString()
        {
            return $"Wasser: {wasser}ml/{MAX_WASSER}ml, Kaffee: {kaffee}g/{MAX_KAFFEE}g, Milch: {milch}/{MAX_MILCH}, Reinigung: {reinigung}/{MAX_REINIGUNG}, Tassen gemacht: {tassenGemacht}";
        }
    }
}
