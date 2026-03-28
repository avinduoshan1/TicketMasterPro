using System;
using System.Data;
using System.Drawing; // For Image 
using System.IO;      // For File Checks 
using System.Windows.Forms;

namespace TicketMasterPro
{
    public partial class Dashboard : Form
    {
        string userRole; // Check who is logged in.

        // Changed the constructor to have a 'role'.
        public Dashboard(string role)
        {
            InitializeComponent();
            userRole = role; 

            LoadMovies();       
            SetupPermissions(); 
        }

        //Controlling Buttons by Role
        void SetupPermissions()
        {
            if (userRole == "Admin")
            {
                
                btnAddMovie.Visible = true;
                btnDelete.Visible = true;
                btnRefresh.Visible = true;

                
                if (btnManageBookings != null) btnManageBookings.Visible = true;

                this.Text = "Admin Dashboard";
            }
            else if (userRole == "Staff")
            {
               
                btnAddMovie.Visible = false;
                btnDelete.Visible = false;
                btnRefresh.Visible = true;

                if (btnManageBookings != null) btnManageBookings.Visible = true;

                this.Text = "Staff Dashboard";
            }
            else 
            {
                
                btnAddMovie.Visible = false;
                btnDelete.Visible = false;
                btnRefresh.Visible = true; 

                
                if (btnManageBookings != null) btnManageBookings.Visible = false;

                
                if (gridMovies.Columns.Contains("movie_id"))
                    gridMovies.Columns["movie_id"].Visible = false;

                this.Text = "TicketMaster Pro - Welcome!";
            }
        }

        // 2. Movies Load Method 
        void LoadMovies()
        {
            try
            {
                Movie movieObj = new Movie();
                DataTable dt = movieObj.GetAllMovies();

                
                gridMovies.DataSource = null;
                gridMovies.Rows.Clear();
                gridMovies.Columns.Clear();

                
                gridMovies.Columns.Add("movie_id", "ID");
                gridMovies.Columns.Add("title", "Title");
                gridMovies.Columns.Add("genre", "Genre");
                gridMovies.Columns.Add("price", "Price");
                gridMovies.Columns.Add("show_time", "Time");

                
                DataGridViewImageColumn imgCol = new DataGridViewImageColumn();
                imgCol.Name = "Poster";
                imgCol.HeaderText = "Poster";
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                gridMovies.Columns.Add(imgCol);

                
                foreach (DataRow row in dt.Rows)
                {
                    Image img = null;
                    try
                    {
                        string path = row["image_path"].ToString();
                        if (!string.IsNullOrEmpty(path) && File.Exists(path))
                        {
                            img = Image.FromFile(path);
                        }
                    }
                    catch { img = null; }

                    gridMovies.Rows.Add(
                        row["movie_id"],
                        row["title"],
                        row["genre"],
                        row["price"],
                        row["show_time"],
                        img
                    );
                }

                
                gridMovies.RowTemplate.Height = 80;
                
                gridMovies.Columns["movie_id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // 3. Button Events

        private void btnAddMovie_Click(object sender, EventArgs e)
        {
            AddMovieForm addForm = new AddMovieForm();
            addForm.ShowDialog();
            LoadMovies(); 
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadMovies();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (gridMovies.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a movie to delete!");
                return;
            }

            int id = Convert.ToInt32(gridMovies.SelectedRows[0].Cells["movie_id"].Value);
            string title = gridMovies.SelectedRows[0].Cells["title"].Value.ToString();

            if (MessageBox.Show("Delete '" + title + "'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                Movie m = new Movie();
                if (m.DeleteMovie(id))
                {
                    MessageBox.Show("Deleted!");
                    LoadMovies();
                }
                else
                {
                    MessageBox.Show("Cannot delete! (Check if bookings exist)");
                }
            }
        }

        //  4. Send Booking Form (Grid Click Event)
        private void gridMovies_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
            if (e.RowIndex < 0) return;

            // Getting details
            int id = Convert.ToInt32(gridMovies.Rows[e.RowIndex].Cells["movie_id"].Value);
            string title = gridMovies.Rows[e.RowIndex].Cells["title"].Value.ToString();
            decimal price = Convert.ToDecimal(gridMovies.Rows[e.RowIndex].Cells["price"].Value);

            // Booking Form Open 
            BookingForm booking = new BookingForm(id, title, price);
            booking.ShowDialog();
        }

        // 5. App Exit 
        private void Dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void gridMovies_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
         
           
            if (e.RowIndex < 0) return;

            // 1. Getting details


            int id = Convert.ToInt32(gridMovies.Rows[e.RowIndex].Cells["movie_id"].Value);
            string title = gridMovies.Rows[e.RowIndex].Cells["title"].Value.ToString();
            decimal price = Convert.ToDecimal(gridMovies.Rows[e.RowIndex].Cells["price"].Value);

            // 2. Opening the booking form (sending data)
            BookingForm booking = new BookingForm(id, title, price);
            booking.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
         
            CancelBookingForm cancelForm = new CancelBookingForm();
            cancelForm.ShowDialog();
            
            LoadMovies();
        }

        private void gridMovies_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
    
}