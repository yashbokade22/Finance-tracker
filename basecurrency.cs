using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PersonalFinanceTracker
{
    public partial class basecurrency : Form
    {

        public basecurrency()
        {
            
            InitializeComponent();
            BaseCurrency();
        }
        private async void BaseCurrency()
        {
            String url = "https://openexchangerates.org/api/currencies.json";
            using (HttpClient client = new HttpClient())
            { 
                
                String Json = await client.GetStringAsync(url);

                var currencies = JsonConvert.DeserializeObject<Dictionary<string, string>>(Json);
                Console.WriteLine(currencies);
                // MessageBox.Show(currencies.length);
                foreach (var currency in currencies)
                {
                    guna2ComboBox1.Items.Add($"{currency.Key}-{currency.Value}");
                }
            }
        }
        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void basecurrency_Load(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
           Dashboard welcome = new Dashboard();
            welcome.Show();
            this.Dispose();
        }
    }
}
