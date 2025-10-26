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

                var content = new StringContent(
                    $"DeepL-Auth-Key={apiKey}&source_lang={from}&target_lang={to}", Encoding.UTF8, "application/x-www-form-urlencoded"
                    );

                var response = await client.PostAsync("https://api.deepl.com/v2/translate", content) ;

                var json = await response.Content.ReadAsStringAsync();

                var translation = JsonConvert.DeserializeObject<TranslationResponse>(json);
                txtOutput.Text = translation?.results?[0].text ?? $"{response.StatusCode}";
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
