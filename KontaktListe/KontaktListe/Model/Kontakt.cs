using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace KontaktListe
{
    internal class Kontakt
    {
        private string vorname;
        private string nachname;
        private string adresse;
        private string nummer;
        private string bildPfad;

        public BitmapImage Bild { get; set; }

        public string BildPfad
        {
            get { return bildPfad; }
            set
            {
                bildPfad = value;
                if (!string.IsNullOrEmpty(value) && System.IO.File.Exists(value))
                {
                    try
                    {
                        BitmapImage bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(value, UriKind.Absolute);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        Bild = bitmap;
                    }
                    catch
                    {
                        Bild = null;
                    }
                }
                else
                {
                    Bild = null;
                }
            }
        }

        public string Anzeige => $"{Nachname}, {Vorname} - {Adresse} - {Nummer}";

        public string Vorname
        {
            get { return vorname; }
            set
            {
                if (String.IsNullOrEmpty(value)) { throw new ArgumentNullException("value"); }
                else { vorname = value; }
            }
        }

        public string Nachname
        {
            get { return nachname; }
            set
            {
                if (String.IsNullOrEmpty(value)) { throw new ArgumentNullException("value"); }
                else { nachname = value; }
            }
        }

        public string Adresse
        {
            get { return adresse; }
            set
            {
                if (String.IsNullOrEmpty(value)) { throw new ArgumentNullException("value"); }
                else { adresse = value; }
            }
        }

        public string Nummer
        {
            get { return nummer; }
            set
            {
                if (String.IsNullOrEmpty(value)) { throw new ArgumentNullException("value"); }
                else { nummer = value; }
            }
        }

        public Kontakt(string _vorname, string _nachname, string _adresse, string _nummer, string _bildPfad = null)
        {
            Vorname = _vorname;
            Nachname = _nachname;
            Adresse = _adresse;
            Nummer = _nummer;
            BildPfad = _bildPfad;
        }

        public override string ToString()
        {
            return $"{Nachname}|{Vorname}|{Adresse}|{Nummer}|{bildPfad ?? ""}";
        }
    }
}