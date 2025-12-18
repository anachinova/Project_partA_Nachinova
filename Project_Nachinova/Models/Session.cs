using Project_partA_Nachinova.Models;
using System;

namespace Project_partA_Nachinova.Models
{
    public class Session
    {
        public DateTime StartTime { get; set; }
        public Movie Movie { get; set; }
        public Hall Hall { get; set; }
        public decimal BasePrice { get; set; }

        public Session(Movie movie, Hall hall, DateTime startTime, decimal basePrice)
        {
            Movie = movie;
            Hall = hall;
            StartTime = startTime;
            BasePrice = basePrice;
        }
    }
}

