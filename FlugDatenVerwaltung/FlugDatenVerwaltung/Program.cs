using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlugDatenVerwaltung
{ internal class Program
    {
        static void Main(string[] args)
        {

            try
            {
                DatabaseModell db = new DatabaseModell();

                db.PassagiereDesFluges("1008", 7020);
                db.NeueKunden("1052", "Joshua", "Gregory", "4568", "Bielefeld", "Krankenhausstr", "15548655", 'M', 'N');
                db.useGehaltProcedure("1002", 6000, 8000);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
   
}
