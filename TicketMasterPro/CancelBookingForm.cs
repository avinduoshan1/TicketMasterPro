using System;
using System.Data;
using System.Windows.Forms;

namespace TicketMasterPro
{
    public partial class CancelBookingForm : Form
    {
        public CancelBookingForm()
        {
            InitializeComponent();
            LoadAllBookings(); 
        }

        
        void LoadAllBookings(string keyword = "")
        {
            Booking bookObj = new Booking();
            DataTable dt;

            if (keyword == "")
            {
                
                dt = bookObj.SearchBookings("%");
            }
            else
            {
                dt = bookObj.SearchBookings(keyword);
            }

            gridBookings.DataSource = dt;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            
        }

        
        

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            LoadAllBookings(txtSearch.Text);
        }

        private void btnCancelBooking_Click(object sender, EventArgs e)
        {
            {
                // looking at selecting a row.
                if (gridBookings.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a booking to cancel!");
                    return;
                }

                // Takes the selected Booking ID and Customer Name.
                int bookingId = Convert.ToInt32(gridBookings.SelectedRows[0].Cells["booking_id"].Value);
                string customer = gridBookings.SelectedRows[0].Cells["customer_name"].Value.ToString();

                // Asking the staff (Confirmation)
                DialogResult result = MessageBox.Show($"Are you sure you want to cancel {customer}'s booking?", "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    Booking bookObj = new Booking();
                    if (bookObj.DeleteBooking(bookingId))
                    {
                        MessageBox.Show("Booking Cancelled Successfully!");
                        LoadAllBookings(""); 
                    }
                    else
                    {
                        MessageBox.Show("Error cancelling booking.");
                    }
                }
            }
        }
    }
}