using Kaffeemaschine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KaffeModellErweitert
{
    internal class KaffeeMenu
    {

        //Wasser, Kaffee, Milch
        private int[] milchkaffee = { 100, 50, 100 };
        private int[] espresso = { 50, 20, 0 };
        private int[] capucino = { 100, 50, 50 };

        Dictionary<String, int[]> MenuDic = new Dictionary<String, int[]>();

        private int[] chosen = new int[3];

        public KaffeeMenu()
        {
            MenuDic.Add("1", milchkaffee);
            MenuDic.Add("2", espresso);
            MenuDic.Add("3", capucino);
        }
        public bool CheckVorrat(KaffeeModell myCoffee, string choice)
        {
            if (!MenuDic.ContainsKey(choice)) { throw new Exception("invalid input"); }
            chosen = MenuDic[choice];
            Console.WriteLine($"{chosen} wurde ausgewählt");

            if (myCoffee.Wasser < chosen[0] || myCoffee.Kaffee < chosen[1] || myCoffee.Milch < chosen[2] || myCoffee.Reinigung < 1) { return false; }

            return true;
        }

        public int[] KaffeeMachen(KaffeeModell myCoffee, string choice)
        {
            if (!CheckVorrat(myCoffee, choice)) { throw new Exception("Kaffee kann nicht gemacht werden, nicht genug Vorrat"); }

            int[] result = new int[3];

            result[0] = myCoffee.Wasser - chosen[0];
            result[1] = myCoffee.Kaffee - chosen[1];
            result[2] = myCoffee.Milch - chosen[2];
            return result;
        }
        public string KaffeeAusgabe()
        {
            string s = "";
            s += "\n Wählen Sie eine Kaffee Sorte \n --------------\n";
            s += $"1 - Milchkaffee\n";
            s += $"2 - Espresso\n";
            s += $"3 - Capucino\n";
            s += $"4 - zurück\n";
            return s;
        }
    }
}
