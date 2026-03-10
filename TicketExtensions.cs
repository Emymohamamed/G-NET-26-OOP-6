using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_OOP_6
{

    public static class TicketExtensions
    {
        public static string GenerateReceipt(this Ticket ticket)
        {
            return $"""
             RECEIPT 
Movie   : {ticket.MovieName}
Type    : {ticket.GetType().Name}
Price   : {ticket.Price}
Final   : {ticket.CalculateFinalPrice():F2}
Status  : {ticket.Status()}

""";
        }

        public static double TotalRevenue(this Ticket[] tickets)
        {
            double total = 0;

            foreach (var t in tickets)
            {
                total += t.CalculateFinalPrice();
            }

            return total;
        }
    }
}