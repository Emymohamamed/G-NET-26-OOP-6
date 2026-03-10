using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_OOP_6
{
    public abstract class Ticket
    {


        private static int counter = 1;

        public int TicketNumber { get; }
        public string MovieName { get; set; }
        public double Price { get; set; }
        public bool IsBooked { get; private set; }

        public Ticket(string movieName, double price)
        {
            TicketNumber = counter++;
            MovieName = movieName;
            Price = price;
        }

        public void Book()
        {
            IsBooked = true;
        }

        public void Cancel()
        {
            IsBooked = false;
        }

        public virtual string Status()
        {
            return IsBooked ? "Booked" : "Available";
        }

        public abstract double CalculateFinalPrice();

        public string BasicInfo()
        {
            return $"[Ticket #{TicketNumber}] {MovieName}";
        }
    }
}

