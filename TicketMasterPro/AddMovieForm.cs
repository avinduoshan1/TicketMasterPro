using System;
using System.Drawing; // Image වැඩ කිරීමට මෙය අත්‍යවශ්‍යයි
using System.Windows.Forms;

namespace TicketMasterPro
{
    public partial class AddMovieForm : Form
    {
        // 1. ගෝලීය විචල්‍යය (Global Variable)
        // මේක තියෙන්න ඕනේ Class එක ඇතුලේ, හැබැයි Methods වලට උඩින්.
        string selectedImagePath = "";

        public AddMovieForm()
        {
            InitializeComponent();
        }

        // 2. Browse Button Code
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog opf = new OpenFileDialog();
            opf.Filter = "Image Files|*.jpg;*.jpeg;*.png;";

            if (opf.ShowDialog() == DialogResult.OK)
            {
                // PictureBox එකට දානවා
                pbPoster.Image = Image.FromFile(opf.FileName);

                // Path එක විචල්‍යයට ගන්නවා (දැන් Error එන්න බෑ)
                selectedImagePath = opf.FileName;

                // Label එකක් තියෙනවා නම් ඒකටත් දාමු
                if (lblPath != null) lblPath.Text = opf.FileName;
            }
        }

        // 3. Save Button Code
        private void btnSave_Click(object sender, EventArgs e)
        {
            // හිස් තැන් පරීක්ෂාව
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(cmbGenre.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            // OOP: Object එකක් හදනවා
            Movie newMovie = new Movie();
            newMovie.Title = txtTitle.Text;
            newMovie.Genre = cmbGenre.Text;
            newMovie.ShowTime = cmbTime.Text;

            // Image Path එක යවනවා
            newMovie.ImagePath = selectedImagePath;

            // Price එක දානවා
            if (decimal.TryParse(txtPrice.Text, out decimal price))
            {
                newMovie.Price = price;
            }
            else
            {
                MessageBox.Show("Invalid Price!");
                return;
            }

            // Save කරනවා
            if (newMovie.SaveMovie())
            {
                MessageBox.Show("Movie Added Successfully!");
                this.Close();
            }
            else
            {
                MessageBox.Show("Error saving movie.");
            }
        }

        // 4. Cancel Button Code
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}