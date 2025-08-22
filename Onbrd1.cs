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
    public partial class Onbrd1 : Form
    {
        public Onbrd1()
        {
            InitializeComponent();
        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {

        }

        private void Onbrd1_Load(object sender, EventArgs e)
        {

        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Sign_up welcome =new Sign_up();
            welcome.Show();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Sign_up welcome = new Sign_up();
            welcome.Show();
        }

        private void guna2PictureBox2_Click(object sender, EventArgs e)
        {
            OnBrd2 welcome = new OnBrd2();
            welcome.Show();
            this.Dispose();
        }

        private void guna2PictureBox2_MouseClick(object sender, MouseEventArgs e)
        {

        }
    }
}
