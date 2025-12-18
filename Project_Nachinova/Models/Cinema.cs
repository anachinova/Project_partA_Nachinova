using Project_partA_Nachinova.Models;
using System.Collections.Generic;

namespace Project_partA_Nachinova.Models
{
    public class Cinema
    {
        public string Name { get; set; }
        public string Address { get; set; }

        // агрегація
        public List<Hall> Halls { get; }

        public Cinema(string name, string address)
        {
            Name = name;
            Address = address;
            Halls = new List<Hall>();
        }
    }
}

