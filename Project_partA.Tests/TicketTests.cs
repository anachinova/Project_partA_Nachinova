using Microsoft.VisualStudio.TestTools.UnitTesting;
using Project_partA_Nachinova;
using Project_partA_Nachinova.Models;
using System;

namespace Project_partA.Tests
{
    [TestClass]
    public class TicketTests
    {
        [TestMethod]
        public void Ticket_Created_Correctly()
        {
            var customer = new Customer(1, "Anna", "anna@mail.com");
            var movie = new Movie("Matrix", 136, Genre.Action);
            var hall = new Hall(2);
            var session = new Session(movie, hall, DateTime.Now, 150);
            var seat = new Seat(5, 7, SeatType.VIP);

            var ticket = new Ticket(session, seat, customer, 150m);

            Assert.AreEqual(customer, ticket.Customer);
            Assert.AreEqual(session, ticket.Session);
            Assert.AreEqual(seat, ticket.Seat);
        }
    }
}
