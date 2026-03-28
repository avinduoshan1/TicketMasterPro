using System;
using System.Data;

namespace TicketMasterPro
{
    // This is Movie Object 
    public class Movie
    {
        // Data Encapsulation
        public int MovieId { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public decimal Price { get; set; }
        public string ShowTime { get; set; }
        public string ImagePath { get; set; }

        // Database connectivity
        private DbConnection db = new DbConnection();

        //Methods

        
        public bool SaveMovie()
        {
            
            string finalPath = ImagePath.Replace("\\", "\\\\");

            try
            {
                string query = $"INSERT INTO movies (title, genre, price, show_time, image_path) VALUES ('{Title}', '{Genre}', {Price}, '{ShowTime}', '{finalPath}')";
                db.ExecuteQuery(query);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        
        public DataTable GetAllMovies()
        {
            return db.GetData("SELECT * FROM movies");
        }

        // Get the Movie ID and delete the relevant movie
        public bool DeleteMovie(int id)
        {
            try
            {
                
                string query = "DELETE FROM movies WHERE movie_id = " + id;
                db.ExecuteQuery(query);
                return true; 
            }
            catch (Exception)
            {
                return false; 
            }
        }
    }
}