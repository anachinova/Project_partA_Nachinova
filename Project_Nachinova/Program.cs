using Project_partA_Nachinova.Models;
using System;

namespace Project_partA_Nachinova
{
    class Program
    {
        static void Main()
        {
            Cinema cinema = new Cinema("Cinema City", "Main Street 10");
            Hall hall = new Hall(1);
            cinema.Halls.Add(hall);

            Movie movie = new Movie("Inception", 148, Genre.Horror);
            Session session = new Session(movie, hall, DateTime.Now.AddHours(2), 120);

            Seat seat = new Seat(5, 8, SeatType.VIP);
            Customer customer = new Customer(1, "Ivan Petrenko", "ivan@mail.com");

            Ticket ticket = new Ticket(session, seat, customer, 150);
            ticket.Pay();

            Console.WriteLine($"Ticket status: {ticket.Status}, price: {ticket.GetTotal()}");
        }
    }
}
