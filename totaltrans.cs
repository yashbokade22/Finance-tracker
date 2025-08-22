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
using System.Windows.Forms.DataVisualization.Charting;

namespace PersonalFinanceTracker
{
    public partial class totaltrans : Form
    {
      //  string tran_type = "";
        public totaltrans(string trans_type)
        {
            InitializeComponent();
            fetchtrans( trans_type);
           // grapgh();



        }

        private async void fetchtrans(string trans_type)
        {
            grapgh(trans_type);
            String url = "http://localhost/financetracker/fetchtrans.php?t="+trans_type;
            using (HttpClient client = new HttpClient())
            {
                String Json = await client.GetStringAsync(url);

                DataTable transactions = JsonConvert.DeserializeObject<DataTable>(Json);
                //   Console.WriteLine(currencies);
                // MessageBox.Show(currencies.length);
                //  foreach (var fetchtrans in transactions)
                //  {
                //   MessageBox.Show(""+transactions);
                guna2DataGridView1.DataSource= transactions;
                    //  guna2ComboBox1.Items.Add($"{currency.Key}-{currency.Value}");
                    // }
            }
        }
        private void totaltrans_Load(object sender, EventArgs e)
        {

        }
        public class chartdata
        {
            public string month { get; set; }
            public string income {  get;set; }
        }
       private async Task grapgh(string trans_type)
        {
            String url = "http://localhost/financetracker/monthinex.php?type="+trans_type;
            using (HttpClient client = new HttpClient())
            {
                String JSon = await client.GetStringAsync(url);
                var gdata=JsonConvert.DeserializeObject<List<chartdata>>(JSon);
                chart2.Series.Clear();

                chart2.Series.Add("Amt");
                chart2.Series["Amt"].ChartType = SeriesChartType.Pyramid;
                foreach (var item in gdata)
                {
                    chart2.Series["Amt"].Points.AddXY("month" + item.month, item.income);
                }

            }
        }


        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void guna2HtmlLabel12_Click(object sender, EventArgs e)
        {
            Dashboard v =new Dashboard();
            v.Show();
            this.Dispose();
        }

        private void guna2HtmlLabel13_Click(object sender, EventArgs e)
        {
            string trans_type = "Income";
            //grapgh(trans_type);
            totaltrans st = new totaltrans(trans_type);
            st.Show();
            this.Dispose();
        }

        private void Income_Click(object sender, EventArgs e)
        {
            string transactions_type = "Income";
            //grapgh(transactions_type);
            Expin n = new Expin(transactions_type);
            n.Show();
            this.Dispose();
        }

        private void Expenses_Click(object sender, EventArgs e)
        {
            string transactions_type = "Expenses";
            //grapgh(transactions_type);
            Expin n = new Expin(transactions_type);
            n.Show();
            this.Dispose();
        }

        private void guna2HtmlLabel14_Click(object sender, EventArgs e)
        {
            string trans_type = "Expenses";
            //grapgh(trans_type);
            totaltrans st = new totaltrans(trans_type);
            st.Show();
            this.Dispose();
        }

        private void guna2CirclePictureBox1_Click(object sender, EventArgs e)
        {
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
