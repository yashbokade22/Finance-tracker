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
    public partial class OnBrd5cs : Form
    {
        public OnBrd5cs()
        {
            InitializeComponent();
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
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
            
            OnBrd6 welcome = new OnBrd6();
            welcome.Show();
            this.Hide();
        }

        private void guna2PictureBox3_Click(object sender, EventArgs e)
        {
            OnBrd4 welcome = new OnBrd4();
            welcome.Show();
            this.Hide();
        }

        private void OnBrd5cs_Load(object sender, EventArgs e)
        {

        }
    }
}
