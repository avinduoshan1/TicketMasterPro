using System;
using System.Collections.Generic; // For List
using System.Drawing; // For Color and Size
using System.Windows.Forms;
using System.Drawing.Printing; // for print.

namespace TicketMasterPro
{
    public partial class BookingForm : Form
    {
        // (Global Variables)
        int movieId;
        string movieTitle;
        decimal ticketPrice;
        List<string> selectedSeats = new List<string>(); // Selected seats

        // Constructor
        // The id, title, and price sent from the dashboard are accepted here.
        public BookingForm(int id, string title, decimal price)
        {
            InitializeComponent();

            // The received data is put into variables (to be used later).
            this.movieId = id;
            this.movieTitle = title;
            this.ticketPrice = price;

            // Changing the title of the form
            this.Text = "Booking Movie: " + movieTitle;

            // The seats are being pulled.
            LoadSeats();
        }

        //The method that shows seats
        void LoadSeats()
        {
            pnlSeats.Controls.Clear();

            // Get the pre-booked seat list.
            Booking bookObj = new Booking();
            List<string> bookedList = bookObj.GetBookedSeats(movieId);

            
            for (int i = 1; i <= 40; i++)
            {
                Button btn = new Button();
                btn.Name = "A" + i;
                btn.Text = i.ToString();
                btn.TextAlign = ContentAlignment.BottomCenter;
                btn.Font = new Font("Arial", 8, FontStyle.Bold);
                btn.ForeColor = Color.White;

                btn.Width = 50;
                btn.Height = 50;


                // Large space after the 4th seat in each row

                if (i % 8 == 4)
                {
                    // There is a gap on the right side.
                    btn.Margin = new Padding(5, 5, 60, 5);
                }
                else
                {
                   
                    btn.Margin = new Padding(6);
                }

                // Button Style
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = Color.Transparent;
                btn.BackgroundImageLayout = ImageLayout.Stretch;

                //Image transfer (Booked / Available)
                if (bookedList.Contains(btn.Name))
                {
                    btn.BackgroundImage = Properties.Resources.seat_red;
                    btn.Enabled = false;
                }
                else
                {
                    btn.BackgroundImage = Properties.Resources.seat_green;
                    btn.Click += Seat_Click;
                }

                // Adding to the panel
                pnlSeats.Controls.Add(btn);


                // Send to a new row every 8 seats.
                if (i % 8 == 0)
                {
                    pnlSeats.SetFlowBreak(btn, true); 
                }
            }
        }

        // When a seat is clicked
        private void Seat_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            // Is the seat already on the list?
            if (selectedSeats.Contains(btn.Name))
            {
                // If there is -> Unselect
                btn.BackgroundImage = Properties.Resources.seat_green;
                selectedSeats.Remove(btn.Name);
            }
            else
            {
                // Or -> Select 
                btn.BackgroundImage = Properties.Resources.seat_orange;
                selectedSeats.Add(btn.Name);
            }

            // Updating the total amount.
            lblTotal.Text = "Total: Rs. " + (selectedSeats.Count * ticketPrice).ToString();
        }

        // Global Variable
        Booking currentBooking = null;

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (selectedSeats.Count == 0 || string.IsNullOrEmpty(txtCustomer.Text))
            {
                MessageBox.Show("Please select seats and enter customer name!");
                return;
            }

            // Creating the Booking Object and Saving the Data
            currentBooking = new Booking();
            currentBooking.MovieId = movieId;
            currentBooking.CustomerName = txtCustomer.Text;
            currentBooking.SeatNumbers = string.Join(",", selectedSeats);
            currentBooking.TotalPrice = selectedSeats.Count * ticketPrice;
            currentBooking.BookingDate = DateTime.Now;

            if (currentBooking.SaveBooking())
            {
                MessageBox.Show("Booking Successful! Printing Ticket...");

                // Printing section
                PrintDocument pd = new PrintDocument();

                // Receipt Size
                pd.DefaultPageSettings.PaperSize = new PaperSize("Receipt", 300, 500);

                pd.PrintPage += new PrintPageEventHandler(PrintTicket_Page);

                PrintPreviewDialog ppd = new PrintPreviewDialog();
                ppd.Document = pd;

                // 2. Preview Window size
                ppd.Width = 400;
                ppd.Height = 600;

                
                ppd.StartPosition = FormStartPosition.CenterScreen;

                ppd.ShowDialog();

                this.Close(); 
            }
            else
            {
                MessageBox.Show("Booking Failed!");
            }
        }

        // Receipt Design
        private void PrintTicket_Page(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

            // Fonts
            Font fontHeader = new Font("Courier New", 14, FontStyle.Bold); 
            Font fontBody = new Font("Courier New", 10, FontStyle.Regular);
            Font fontBig = new Font("Courier New", 16, FontStyle.Bold);

            Brush brush = Brushes.Black;

            // Page Width 
            int pageWidth = 300;
            int y = 10;
            int offset = 20;

            
            StringFormat centerFormat = new StringFormat();
            centerFormat.Alignment = StringAlignment.Center;

            
            string line = "--------------------------------";

            // 1. Header
            g.DrawString("TICKETMASTER PRO", fontHeader, brush, new RectangleF(0, y, pageWidth, 25), centerFormat);
            y += offset;
            g.DrawString("Cinema Booking Receipt", new Font("Courier New", 8), brush, new RectangleF(0, y, pageWidth, 20), centerFormat);
            y += offset;
            g.DrawString(line, fontBody, brush, new RectangleF(0, y, pageWidth, 20), centerFormat);
            y += offset;

            // 2. Movie Details
            g.DrawString("Movie: " + movieTitle, new Font("Courier New", 11, FontStyle.Bold), brush, 10, y);
            y += offset;
            g.DrawString("Date: " + DateTime.Now.ToString("yyyy-MM-dd"), fontBody, brush, 10, y);
            y += offset;
            g.DrawString("Time: " + DateTime.Now.ToString("hh:mm tt"), fontBody, brush, 10, y);
            y += offset + 10;

            // 3. Customer Info
            g.DrawString(line, fontBody, brush, new RectangleF(0, y, pageWidth, 20), centerFormat);
            y += offset;
            g.DrawString("Name: " + currentBooking.CustomerName, fontBody, brush, 10, y);
            y += offset;
            g.DrawString("Seats: " + currentBooking.SeatNumbers, new Font("Courier New", 12, FontStyle.Bold), brush, 10, y);
            y += offset + 10;

            // 4. Total Price 
            g.DrawRectangle(Pens.Black, 10, y, 260, 40); 
            g.DrawString("TOTAL AMOUNT", new Font("Courier New", 8), brush, new RectangleF(10, y + 5, 260, 20), centerFormat);
            g.DrawString("Rs. " + currentBooking.TotalPrice, fontBig, brush, new RectangleF(10, y + 18, 260, 25), centerFormat);
            y += 50;

            // 5. Footer
            g.DrawString("Thank You!", fontBody, brush, new RectangleF(0, y, pageWidth, 20), centerFormat);
            y += offset;
            g.DrawString("No Refunds", new Font("Courier New", 7), brush, new RectangleF(0, y, pageWidth, 20), centerFormat);
        }


        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}