using Project_partA_Nachinova.Models;

namespace Project_partA_Nachinova.Models
{
    public class Seat
    {
        public int Row { get; set; }
        public int Place { get; set; }
        public SeatType Type { get; set; }

        public Seat(int row, int place, SeatType type)
        {
            Row = row;
            Place = place;
            Type = type;
        }
    }
}

