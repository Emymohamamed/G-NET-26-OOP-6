using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_OOP_6
{
    internal partial class Cinema
    {
      
            private List<Ticket> tickets = new List<Ticket>();

            public void AddTicket(Ticket t)
            {
                tickets.Add(t);
            }

        public Ticket[] GetTickets()
        {
            return tickets.ToArray();
        }

            // ===== Cinema.Reporting.cs =====
    public void PrintAllTickets()
        {
            Console.WriteLine("--- All Tickets ---");

            foreach (var t in tickets)
            {
                Console.WriteLine($"{t.BasicInfo()} | Price: {t.Price} | Final: {t.CalculateFinalPrice():F2} | Booked: {t.Status()}");
            }
        }

        public void Open()
        {
            Console.WriteLine("=== Cinema Opened ===");
            Console.WriteLine("Projector ON");
        }

        public void Close()
        {
            Console.WriteLine("Projector OFF");
            Console.WriteLine("=== Cinema Closed ===");
        }
    }
}
     
