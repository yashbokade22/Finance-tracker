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
    public partial class OnBrd6 : Form
    {
        public OnBrd6()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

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

        private void guna2PictureBox2_Click(object sender, EventArgs e)
        {
            OnBrd5cs welcome = new OnBrd5cs();
            welcome.Show();
            this.Hide();
        }
    }
}
