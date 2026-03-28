using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TicketMasterPro
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
        
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            DbConnection db = new DbConnection();
            
            System.Data.DataTable dt = db.GetData("SELECT * FROM users WHERE username='" + username + "' AND password='" + password + "'");

            if (dt.Rows.Count > 0)
            {
                string role = dt.Rows[0]["role"].ToString(); // Get the role from the database
                MessageBox.Show("Login Successful! Welcome " + role);

                
                Dashboard dash = new Dashboard(role);
                dash.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password!");
            }
        }

        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
    }

