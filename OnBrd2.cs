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
    public partial class OnBrd2 : Form
    {
        public OnBrd2()
        {
            InitializeComponent();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Sign_up welcome = new Sign_up();
            welcome.Show();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Sign_up welcome = new Sign_up();
            welcome.Show();
        }

        private void guna2PictureBox3_Click(object sender, EventArgs e)
        {
            OnBrd3 welcome = new OnBrd3();  
            welcome.Show();
            this.Hide();
        }

        private void guna2PictureBox4_Click(object sender, EventArgs e)
        {
            Onbrd1 welcome = new Onbrd1();
            welcome.Show();
            this.Hide();
        }
    }
}
