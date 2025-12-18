using Project_partA_Nachinova.Models;
using Project_partA_Nachinova.Services;
using System;

namespace Project_partA_Nachinova.Models
{
    public class Ticket : IPayable
    {
        public Guid Id { get; }
        public Session Session { get; set; }
        public Seat Seat { get; set; }
        public Customer Customer { get; set; }
        public TicketStatus Status { get; set; }
        public decimal Price { get; set; }

        public Ticket(Session session, Seat seat, Customer customer, decimal price)
        {
            Id = Guid.NewGuid();
            Session = session;
            Seat = seat;
            Customer = customer;
            Price = price;
            Status = TicketStatus.Booked;
        }

        public void Pay()
        {
            Status = TicketStatus.Paid;
        }

        public decimal GetTotal()
        {
            return Price;
        }
    }
}

