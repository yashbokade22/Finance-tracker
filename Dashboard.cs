using Guna.UI2.WinForms;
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
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            inexp();
        }

        //private void guna2Button1_Click(object sender, EventArgs e)
        //{
        //    string transactions_type = "Expenses";
        //    Expin n = new Expin(transactions_type);
        //    n.Show();
        //}

        private void guna2Button1_Click_1(object sender, EventArgs e)
        {
            string transactions_type = "Income";
            Expin n = new Expin(transactions_type);
            n.Show();
            this.Dispose();
        }

        private void guna2HtmlLabel12_Click(object sender, EventArgs e)
        {
            string transactions_type = "Expenses";
            Expin n = new Expin(transactions_type);
            n.Show();
        }

        private void Income_Click(object sender, EventArgs e)
        {
            string transactions_type = "Income";
            Expin n = new Expin(transactions_type);
            n.Show();
            this.Dispose();
        }
        private async void inexp()
        {
            string url = "http://localhost/financetracker/dshinex.php";
            using (HttpClient client = new HttpClient())
            {

                String Json = await client.GetStringAsync(url);

                dynamic inex = JsonConvert.DeserializeObject(Json);
                // Console.WriteLine(inex);
                // MessageBox.Show(inex.length);
                //foreach (var inexp1 in inex)
                //{
                //    MessageBox.Show($"totalexpenses {inex["totalexpenses"]}");
                guna2HtmlLabel19.Text = inex["totalexpenses"];
                guna2HtmlLabel20.Text = inex["totalincome"];
                todayincome.Text = inex["todaytotalincome"];
                todayexpense.Text = inex["todaytotalexpenses"];
                guna2HtmlLabel22.Text = inex["Yesterdayincome"];
                guna2HtmlLabel21.Text = inex["Yesterdayexpenses"];
                guna2HtmlLabel27.Text = inex["Monthincome"];
                guna2HtmlLabel28.Text = inex["Monthexpense"];
                //    // guna2ComboBox1.Items.Add($"{currency.Key}-{currency.Value}");
                //}  
            }
        }

        private void guna2HtmlLabel5_Click(object sender, EventArgs e)
        {

        }

        private void guna2CirclePictureBox1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void guna2HtmlLabel13_Click(object sender, EventArgs e)
        {
            string trans_type = "Income";
            totaltrans st = new totaltrans(trans_type);
            st.Show();
        }

        private void guna2HtmlLabel14_Click(object sender, EventArgs e)
        {
            string trans_type = "Expenses";
            totaltrans st = new totaltrans(trans_type);
            st.Show();
        }

        private void todayincome_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel20_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void StudentToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel18_Click(object sender, EventArgs e)
        {
            //DialogResult result = MessageBox.Show(
            //    "Are you sure you want to logout?",
            //    "Information",
            //    MessageBoxButtons.YesNo,
            //    MessageBoxIcon.Question
            //);

            //if (result == DialogResult.Yes)
            //{
            //    Sign_up ds = new Sign_up();
            //    ds.Show();
            //    this.Hide(); // optional, hides current form
          //  }
        }


        private void guna2PictureBox18_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel18_Click_1(object sender, EventArgs e)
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
                this.Hide();
            }
        }
    }
}
