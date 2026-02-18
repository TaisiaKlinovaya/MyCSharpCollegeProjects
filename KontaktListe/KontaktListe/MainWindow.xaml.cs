using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using KontaktListe.Model;

namespace KontaktListe
{
    public partial class MainWindow : Window
    {
        private KontaktListeModell liste;
        private string _selectedImagePath;

        public MainWindow()
        {
            InitializeComponent();
            liste = new KontaktListeModell();
            UpdateList();
        }

        private void SaveKontaktData(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Vorname.Text) || string.IsNullOrWhiteSpace(Nachname.Text) ||
                string.IsNullOrWhiteSpace(Adresse.Text) || string.IsNullOrWhiteSpace(Nummer.Text))
            {
                MessageBox.Show("Vorname, Nachname, Adresse und Nummer müssen ausgefüllt sein!");
                return;
            }

            Kontakt k = new Kontakt(Vorname.Text, Nachname.Text, Adresse.Text, Nummer.Text, _selectedImagePath);
            liste.AddKontakt(k);
            UpdateList();
        }

        private void ListBoxKontakte_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Kontakt selectedKontakt = KontaktListBox.SelectedItem as Kontakt;

            if (selectedKontakt != null)
            {
                Vorname.Text = selectedKontakt.Vorname;
                Nachname.Text = selectedKontakt.Nachname;
                Adresse.Text = selectedKontakt.Adresse;
                Nummer.Text = selectedKontakt.Nummer;
                img_Kontakt.Source = selectedKontakt.Bild;
                _selectedImagePath = selectedKontakt.BildPfad;
            }
        }

        private void RemoveKontakt(object sender, RoutedEventArgs e)
        {
            Kontakt selectedKontakt = KontaktListBox.SelectedItem as Kontakt;
            if (selectedKontakt != null)
            {
                liste.kl.Remove(selectedKontakt);
            }
            UpdateList();
        }

        private void UpdateList()
        {
            KontaktListBox.Items.Clear();
            foreach (var item in liste.kl)
            {
                KontaktListBox.Items.Add(item);
            }
            Vorname.Clear();
            Nachname.Clear();
            Adresse.Clear();
            Nummer.Clear();
            img_Kontakt.Source = null;
            _selectedImagePath = null; 
        }

        private void ClearInputFields(object sender, RoutedEventArgs e)
        {
            Vorname.Clear();
            Nachname.Clear();
            Adresse.Clear();
            Nummer.Clear();
            img_Kontakt.Source = null; 
            _selectedImagePath = null;
        }

        private void SaveDataToFile(object sender, System.ComponentModel.CancelEventArgs e)
        {
            liste.WriteMemory();
        }

        private void LoadData(object sender, RoutedEventArgs e)
        {
            liste.ReadMemory();
            UpdateList();
        }

        private void Btn_SelectImage_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp|All Files|*.*";

            bool? result = dlg.ShowDialog();

            if (result == true)
            {
                _selectedImagePath = dlg.FileName;  // Bild Pfad speichern

                try
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(_selectedImagePath, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();

                    img_Kontakt.Source = bitmap;
                }
                catch
                {
                    MessageBox.Show("Fehler beim Laden des Bildes", "Error");
                }
            }
        }
    }
}