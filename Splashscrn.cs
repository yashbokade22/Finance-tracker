using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PersonalFinanceTracker
{
    public partial class Splashscrn : Form
    {
        Timer timer;
        public Splashscrn()
        {
            InitializeComponent();
            Strttimer();
        }
        private void Strttimer()
        {
           timer =new Timer();
            timer.Interval = 5000;
            timer.Tick += timer1_Tick;
            timer.Start();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer.Stop();
           
            
            Onbrd1 open = new Onbrd1();
            open.Show();
            this.Hide();
          //  this.Dispose();
            // Splashscrn Welcome = new Splashscrn();
            //Welcome.Dispose(); 

        }
    }
}
