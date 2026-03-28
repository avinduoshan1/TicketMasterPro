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
    public partial class SplashScreen : Form
    {
        public SplashScreen()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            // Increasing the Progress Bar
            progressBar1.Value += 1;

            // When it reaches 100%, go to the Login Form.
            if (progressBar1.Value >= 100)
            {
                timer1.Stop(); // Stopping the timer

                LoginForm login = new LoginForm();
                login.Show(); 

                this.Hide(); 
            }
        }

        private void SplashScreen_Load(object sender, EventArgs e)
        {

        }
    }
    
}
