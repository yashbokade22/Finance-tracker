using Guna.UI2.WinForms;
using MySql.Data.MySqlClient;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace PersonalFinanceTracker
{
    public partial class Sign_up : Form
    {
        MySqlConnection connection;
        public Sign_up()
        {
            InitializeComponent();
            string connectionstring = "server=localhost;user=root;password=;database=financetracker;port=3307";
            connection = new MySqlConnection(connectionstring);
        }

        private void Sign_up_Load(object sender, EventArgs e)
        {
            Login welcome = new Login();
            welcome.Show();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            basecurrency welcome = new basecurrency();
            welcome.Show();
        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel3_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void guna2TextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel1_Click_1(object sender, EventArgs e)
        {

        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
        }

       private async Task Guna2Button2_Click(object sender, EventArgs e)
        {


            var user_name = username.Text;
            var email_1 = email.Text;
            var password_1 = password.Text;
            var con_password1 = con_password.Text;

            if (user_name == "")
            {
                MessageBox.Show("Enter the password");
            }
            else if (email_1 == "")
            {
                MessageBox.Show("Enter the email");
            }
            else if (password_1 == "")
            {
                MessageBox.Show("Enter the Password");
            }
            else if (con_password1 == "")
            {
                MessageBox.Show("Enter the Confirm Password");
            }
            else if (password_1 != con_password1)
            {
                MessageBox.Show("Confirm Password Don't Match");
            }
            else
            {
                String url = "http://localhost/financetracker/sign_up.php?user_name=yash&user_email=boakdeyash@gmail.com&user_password=12334";
                using (HttpClient client = new HttpClient())
                {
                    String Json = await client.GetStringAsync(url);
                    var udata = JsonConvert.DeserializeObject<Dictionary<string, string>>(Json);
                    Console.WriteLine(udata);
                    MessageBox.Show("created succesfully");
                    // MessageBox.Show(currencies.length);
                    /* foreach (var userdata in udata)
                     {
                         MessageBox.Show("created succesfully");
                         //guna2ComboBox1.Items.Add($"{currency.Key}-{currency.Value}");
                     }
                 }
                     // MessageBox.Show("Succeasfully crerated account");




                     /*
                          connection.Open();
                     string checkQuery = "Select Count(*) From sign_up Where trim(user_email)=@Email";
                     MySqlCommand checkcmd = new MySqlCommand(checkQuery, connection);
                     checkcmd.Parameters.AddWithValue("@Email", email_1);
                     int count = Convert.ToInt32(checkcmd.ExecuteScalar());
                     if (count > 0)
                     {
                         MessageBox.Show("email already exist");
                     }
                     else
                     {


                         //  var cmd1 =new MySqlCommand(checkQuery,connection);

                         //  int totaluser =Convert.ToInt32(cmd1.ExecuteScalar());
                         //  MessageBox.Show("" + count);



                         string Query = "INSERT INTO sign_up(`user_name`, `user_email`, `user_password`,) VALUES ('" +user_name+ "','"+email_1+"','"+password_1+"')";
                         MySqlCommand cmd = new MySqlCommand(Query,connection);
                         cmd.ExecuteNonQuery();

                         connection.Close();
                         MessageBox.Show("Successfully Created Account");*/

                }

            }
        }






        private void guna2Button1_Click_1(object sender, EventArgs e)
        {
            Login welcome = new Login();
            welcome.Show();
            this.Hide();
        }

        private void email_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {

        }

        private async void guna2Button2_ClickAsync(object sender, EventArgs e)
        {
            var user_name = username.Text;
            var email_1 = email.Text;
            var password_1 = password.Text;
            var con_password1 = con_password.Text;

            if (user_name == "")
            {
                MessageBox.Show("Enter the password");
            }
            else if (email_1 == "")
            {
                MessageBox.Show("Enter the email");
            }
            else if (password_1 == "")
            {
                MessageBox.Show("Enter the Password");
            }
            else if (con_password1 == "")
            {
                MessageBox.Show("Enter the Confirm Password");
            }
            else if (password_1 != con_password1)
            {
                MessageBox.Show("Confirm Password Don't Match");
            }
            else
            {
                String url = "https://collegeproject.site/financetracker/singup.php";
                using (HttpClient client = new HttpClient())
                {

                    var username_2= username.Text;
                    var email_2 = email.Text;
                    var password_2= password.Text;
                    //var con_password_1 = con_password.Text;
                    var ldata = new Dictionary<string, string> {
                    {
                        "user_email",email_2
                    },
                        {
                        "user_password",password_2},
                    {
                        "user_name",username_2
                    }


                };
                    var lencrypt = new FormUrlEncodedContent(ldata);

                    HttpResponseMessage response = await client.PostAsync(url, lencrypt);
                    response.EnsureSuccessStatusCode();
                    string resp = await response.Content.ReadAsStringAsync();
                    //  MessageBox.Show(resp);
                    //vl.Hide();
                    if (resp == "1")
                    {
                        MessageBox.Show("Created Successfully");
                        basecurrency welcome = new basecurrency();
                        welcome.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid  Credentials");


                    }


                    // MessageBox.Show(currencies.length);
                    /* foreach (var userdata in udata)
                     {
                         MessageBox.Show("created succesfully");
                         //guna2ComboBox1.Items.Add($"{currency.Key}-{currency.Value}");
                     }
                 }
                     // MessageBox.Show("Succeasfully crerated account");




                     /*
                          connection.Open();
                     string checkQuery = "Select Count(*) From sign_up Where trim(user_email)=@Email";
                     MySqlCommand checkcmd = new MySqlCommand(checkQuery, connection);
                     checkcmd.Parameters.AddWithValue("@Email", email_1);
                     int count = Convert.ToInt32(checkcmd.ExecuteScalar());
                     if (count > 0)
                     {
                         MessageBox.Show("email already exist");
                     }
                     else
                     {


                         //  var cmd1 =new MySqlCommand(checkQuery,connection);

                         //  int totaluser =Convert.ToInt32(cmd1.ExecuteScalar());
                         //  MessageBox.Show("" + count);



                         string Query = "INSERT INTO sign_up(`user_name`, `user_email`, `user_password`,) VALUES ('" +user_name+ "','"+email_1+"','"+password_1+"')";
                         MySqlCommand cmd = new MySqlCommand(Query,connection);
                         cmd.ExecuteNonQuery();

                         connection.Close();
                         MessageBox.Show("Successfully Created Account");*/
                }

              
            }
        }

        private void guna2Button1_Click_2(object sender, EventArgs e)
        {
            Login welcome = new Login();
            welcome.Show();
            this.Hide();
        }
    }
}