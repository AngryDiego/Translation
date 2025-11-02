using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Text.Encodings.Web;
using System.Windows.Forms;

namespace Translation
{
    public partial class Form1 : Form
    {
        private readonly string apiKey = "0bffabab-8341-453a-a518-3808f64987b8:fx";

        private readonly HttpClient client = new HttpClient() ;

        private void LoadLanguages()
        {
            cmbFrom.Items.AddRange(new string[] { "DE", "EN", "ES", "FR", "RO", "PL", "UK", "IT", "JA" });
            cmbTo.Items.AddRange(new string[] { "DE", "EN", "ES", "FR", "RO", "PL", "UK", "IT", "JA" });

            cmbFrom.SelectedItem = "UK";
            cmbTo.SelectedItem = "EN";
        }


        public Form1()
        {
            InitializeComponent();

            LoadLanguages();
        }

        private async void btnTranslate_Click(object sender, EventArgs e)
        {
            string unTransText = txtInput.Text.Trim();

            if (string.IsNullOrEmpty(unTransText)) { MessageBox.Show("Ti durachok"); return; }

            btnTranslate.Enabled = false;

            labelStatus.Text = "Translating.";
            labelStatus.Text = "Translating..";
            labelStatus.Text = "Translating...";

            try {
                string from = cmbFrom.SelectedItem.ToString();
                string to = cmbTo.SelectedItem.ToString();

                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string> ("auth_key", apiKey),
                    new KeyValuePair<string, string> ("text", unTransText),
                    new KeyValuePair<string, string> ("source_lang", from),
                    new KeyValuePair<string, string> ("target_lang", to)
                });

                var response = await client.PostAsync("https://api-free.deepl.com/v2/translate", content) ;

                var json = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var translation = JsonConvert.DeserializeObject<TranslationResponse>(json);
                    txtOutput.Text = translation.translations[0].text;
                }
                else
                {
                    txtOutput.Text = $"Error - {response.StatusCode}\n{json}";
                }
               
            }
            catch(Exception ex)
            {
                MessageBox.Show($"error {ex.Message}");
            }
            finally
            {
                labelStatus.Text = "Translated";

                btnTranslate.Enabled = true;
            }
        }
    }
}
