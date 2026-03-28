using System;
using System.Collections.Generic; // For List
using System.Data;

namespace TicketMasterPro
{
    public class Booking
    {
        // 1. Properties (Booking details)
        public int MovieId { get; set; }
        public string CustomerName { get; set; }
        public string SeatNumbers { get; set; } 
        public decimal TotalPrice { get; set; }
        public DateTime BookingDate { get; set; }

        DbConnection db = new DbConnection();

        // 2. Booking Save Method 
        public bool SaveBooking()
        {
            try
            {
                // Entering data into the bookings table
                string query = $"INSERT INTO bookings (movie_id, customer_name, seat_numbers, total_price, booking_date) VALUES ({MovieId}, '{CustomerName}', '{SeatNumbers}', {TotalPrice}, NOW())";

                db.ExecuteQuery(query);
                return true; 
            }
            catch (Exception)
            {
                return false; 
            }
        }

        // 3. Getting seats that are already booked
        public List<string> GetBookedSeats(int id)
        {
            List<string> bookedSeats = new List<string>();

            try
            {
                // Old bookings related to this Movie ID are being taken.
                DataTable dt = db.GetData("SELECT seat_numbers FROM bookings WHERE movie_id = " + id);

                foreach (DataRow row in dt.Rows)
                {
                    // separated by commas (,)
                    string seatString = row["seat_numbers"].ToString();
                    if (!string.IsNullOrEmpty(seatString))
                    {
                        string[] seats = seatString.Split(',');
                        bookedSeats.AddRange(seats);
                    }
                }
            }
            catch
            {
                
            }

            return bookedSeats;
        }

        // 4. Search for a booking by name or ID
        public DataTable SearchBookings(string keyword)
            {
            // Searching for matches by name or ID
            string query = $"SELECT * FROM bookings WHERE customer_name LIKE '%{keyword}%' OR booking_id = '{keyword}'";
                return db.GetData(query);
            }

        // 5. Deleting a booking
        public bool DeleteBooking(int bookingId)
        {
            try
            {
                string query = "DELETE FROM bookings WHERE booking_id = " + bookingId;
                db.ExecuteQuery(query);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
    
}