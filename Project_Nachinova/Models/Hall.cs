using Project_partA_Nachinova.Models;
using System.Collections.Generic;

namespace Project_partA_Nachinova.Models
{
    public class Hall
    {
        public int Number { get; set; }
        public int Capacity { get; set; }

        public List<Seat> Seats { get; }

        public Hall(int number)
        {
            Number = number;
            Seats = new List<Seat>();
        }
    }
}
