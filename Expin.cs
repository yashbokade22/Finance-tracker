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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace PersonalFinanceTracker
{
    public partial class Expin : Form
    {
        string t_type = "";
        public Expin(string transactions_type)
        {
            InitializeComponent();
            t_type= transactions_type;

        }
        public async Task savedataAsync()
        {
            String url = "http://localhost/financetracker/transactions.php";
            using (HttpClient client = new HttpClient())
            {
                
                var trans_type = t_type;
                var amount = amtexpin.Text;
                var descrption = descrpexpin.Text;
                var paymntmod = pytmodexpin.Text;
                //var con_password_1 = con_password.Text;
                var ldata = new Dictionary<string, string> {
                    {
                        "transaction_type",trans_type
                    },
                        {
                        "amount",amount},
                    {
                        "description",descrption
                    },
                    {
                        "payment_mode",paymntmod
                    }


                };
                var lencrypt = new FormUrlEncodedContent(ldata);

                HttpResponseMessage response = await client.PostAsync(url, lencrypt);
                response.EnsureSuccessStatusCode();
                string resp = await response.Content.ReadAsStringAsync();
                MessageBox.Show("Data Stored Successfully");


                //vl.Hide();
             /*   if (resp == "1")
                {
                    MessageBox.Show("Created Successfully");
                    basecurrency welcome = new basecurrency();
                    welcome.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid  Credentials");


                }*/

            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            savedataAsync();
        }

        private void Expin_Load(object sender, EventArgs e)
        {

        }

        private void amtexpin_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel12_Click(object sender, EventArgs e)
        {
            Dashboard ds = new Dashboard();
            ds.Show();
        }

        private void guna2HtmlLabel13_Click(object sender, EventArgs e)
        {
            string trans_type = "Income";
            totaltrans sg = new totaltrans(trans_type);
            sg.Show();
        }

        private void guna2HtmlLabel14_Click(object sender, EventArgs e)
        {
           string trans_type = "Expenses";
            totaltrans sg = new totaltrans(trans_type);
            sg.Show();
        }

        private void Income_Click(object sender, EventArgs e)
        {

            Dashboard cfd =new Dashboard();
                cfd.Show();
        }

        private void Expenses_Click(object sender, EventArgs e)
        {
            Dashboard cfd = new Dashboard();
            cfd.Show();
        }

        private void guna2CirclePictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            this.Dispose();
        }

       
        private void guna2HtmlLabel4_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Information",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Sign_up ds = new Sign_up();
                ds.Show();
                this.Hide(); // optional, hides current form
            }
        }

    }
}

