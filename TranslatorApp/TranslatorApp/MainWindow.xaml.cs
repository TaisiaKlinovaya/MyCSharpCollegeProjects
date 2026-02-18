using DeepL;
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

namespace TranslatorApp
{
    public partial class MainWindow : Window
    {
        #region APIkey
        private const string DeepLAPIkey = "9271526d-ae13-4759-8db9-c5026a3d523c:fx";
        #endregion

        DeepL.Translator translator;
        Dictionary<string, string> languages;
        public MainWindow()
        {
            InitializeComponent();
            Initialize_Translator();
        }

        private void Initialize_Translator()
        {
            translator = new DeepL.Translator(DeepLAPIkey);
            languages = new Dictionary<string, string>()
            {
                {"German" , LanguageCode.German },
                {"English" , LanguageCode.English },
                {"Russian", LanguageCode.Russian }

            };

            cb_Source_Language.Items.Clear();
            cb_Target_Language.Items.Clear();

            foreach(var language in languages)
            {
                cb_Source_Language.Items.Add(language.Key);
                cb_Target_Language.Items.Add(language.Key);
            }
            cb_Source_Language.SelectedIndex = 0;
            cb_Target_Language.SelectedIndex = 1;
        }

        private async void Btn_translate_click(object sender, EventArgs e)
        {
            string input = new TextRange(
                rtb_Input.Document.ContentStart,
                rtb_Input.Document.ContentEnd
            ).Text;

            string SourceLang = string.Empty;
            string TargetLang = string.Empty;

            if (languages.ContainsKey(cb_Source_Language.SelectedItem.ToString()))
            {
                SourceLang = languages[cb_Source_Language.SelectedItem.ToString()];
            }
            if(languages.ContainsKey(cb_Target_Language.SelectedItem.ToString()))
            {
                TargetLang = languages[cb_Target_Language.SelectedItem.ToString()];
            }
            if(string.IsNullOrWhiteSpace(input) || string.IsNullOrWhiteSpace(SourceLang) || string.IsNullOrWhiteSpace(TargetLang))
            {
                MessageBox.Show("Please enter a text and select the languages", "Error");
                return;
            }
            var translatedText = await translator.TranslateTextAsync(input, SourceLang, TargetLang);

            rtb_Output.Document.Blocks.Clear();
            rtb_Output.Document.Blocks.Add(
            new Paragraph(new Run(translatedText.ToString())
            ));
        }

    }
}
