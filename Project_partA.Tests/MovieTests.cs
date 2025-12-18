using Microsoft.VisualStudio.TestTools.UnitTesting;
using Project_partA_Nachinova.Models;

namespace Project_partA.Tests
{
    [TestClass]
    public class MovieTests
    {
        [TestMethod]
        public void Movie_Created_WithValidData()
        {
            var movie = new Movie("Avatar", 162, Genre.Horror);

            Assert.AreEqual("Avatar", movie.Title);
            Assert.AreEqual(162, movie.DurationMinutes);
            Assert.AreEqual(Genre.Horror, movie.Genre);
        }
    }
}
