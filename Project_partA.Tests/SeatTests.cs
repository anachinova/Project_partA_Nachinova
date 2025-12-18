using Microsoft.VisualStudio.TestTools.UnitTesting;
using Project_partA_Nachinova.Models;

namespace Project_partA.Tests
{
    [TestClass]
    public class SeatTests
    {
        [TestMethod]
        public void Constructor_CreatesSeatCorrectly()
        {
            // Arrange
            int row = 5;
            int place = 10;
            SeatType type = SeatType.Standard;

            // Act
            Seat seat = new Seat(row, place, type);

            // Assert
            Assert.AreEqual(row, seat.Row);
            Assert.AreEqual(place, seat.Place);
            Assert.AreEqual(type, seat.Type);
        }
    }
}

