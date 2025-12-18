using Microsoft.VisualStudio.TestTools.UnitTesting;
using Project_partA_Nachinova.Models;
using System;

namespace Project_partA.Tests
{
    [TestClass]
    public class SessionTests
    {
        [TestMethod]
        public void Session_Created_WithValidData()
        {
            var movie = new Movie("Inception", 148, Genre.Comedy);
            var hall = new Hall(1);
            var time = DateTime.Now;

            var session = new Session(movie, hall, time, 120);

            Assert.AreEqual(movie, session.Movie);
            Assert.AreEqual(hall, session.Hall);
            Assert.AreEqual(time, session.StartTime);
            Assert.AreEqual(120, session.BasePrice);
        }
    }
}
