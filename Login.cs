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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private async void guna2Button1_Click(object sender, EventArgs e)
        {
            loading vl = new loading();
            vl.Show();
            string url = "http://localhost/financetracker/login.php";
            using (HttpClient client = new HttpClient())
            {
                var email_1 =email.Text;
                var password_1 =password.Text;
                var ldata = new Dictionary<string, string> {
                    {
                        "email_1",email_1
                    },
                    {
                        "password_1",password_1
                    }


                };
                var lencrypt = new FormUrlEncodedContent(ldata);

                HttpResponseMessage response = await client.PostAsync(url, lencrypt);
                response.EnsureSuccessStatusCode();
                string resp = await response.Content.ReadAsStringAsync();
                //  MessageBox.Show(resp);
                vl.Hide();
                if (resp == "1")
                {
                    MessageBox.Show("Login SuccessFul");
                    basecurrency welcome = new basecurrency();
                    welcome.Show();
                    this.Dispose();
                }
                else
                {
                    MessageBox.Show("Invalid  Credentials");


                }



















            }
        }
    }
}
