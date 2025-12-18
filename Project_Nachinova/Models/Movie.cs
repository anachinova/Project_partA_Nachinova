using Project_partA_Nachinova.Models;

namespace Project_partA_Nachinova.Models
{
    public class Movie
    {
        public string Title { get; set; }
        public int DurationMinutes { get; set; }
        public Genre Genre { get; set; }

        public Movie(string title, int durationMinutes, Genre genre)
        {
            Title = title;
            DurationMinutes = durationMinutes;
            Genre = genre;
        }
    }
}

