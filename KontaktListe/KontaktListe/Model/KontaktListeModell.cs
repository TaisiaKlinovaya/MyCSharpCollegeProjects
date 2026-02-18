using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace KontaktListe.Model
{
    internal class KontaktListeModell
    {
        public List<Kontakt> kl;
        string file = "Kontakte.txt";

        public KontaktListeModell()
        {
            kl = new List<Kontakt>();
        }

        public void AddKontakt(Kontakt newKontakt)
        {
            Kontakt existingK = kl.FirstOrDefault(k => k.Vorname == newKontakt.Vorname && k.Nachname == newKontakt.Nachname);

            if (existingK == null)
            {
                kl.Add(newKontakt);
            }
            else
            {
                existingK.Nummer = newKontakt.Nummer;
                existingK.Adresse = newKontakt.Adresse;
                existingK.BildPfad = newKontakt.BildPfad;  // <- WICHTIG: Bildpfad aktualisieren!
            }
        }

        public void RemoveKontakt(Kontakt k)
        {
            if (!kl.Contains(k)) { throw new Exception("Kontakt nicht gefunden"); }
            kl.Remove(k);
        }

        public void WriteMemory()
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(file))
                {
                    foreach (Kontakt k in kl)
                    {
                        writer.WriteLine(k.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void ReadMemory()
        {
            if (!File.Exists(file)) { return; }

            string[] oldList = File.ReadAllLines(file);
            foreach (string k in oldList)
            {
                if (String.IsNullOrEmpty(k))
                    continue;

                string[] daten = k.Split('|');
                if (daten.Length < 4)
                    continue;

                string bildPfad = daten.Length > 4 && !string.IsNullOrEmpty(daten[4]) ? daten[4] : null;
                Kontakt addK = new Kontakt(daten[1], daten[0], daten[2], daten[3], bildPfad);
                AddKontakt(addK);
            }
        }

        public void ShowList()
        {
            kl.ForEach(f => Console.WriteLine(f));
        }
    }
}