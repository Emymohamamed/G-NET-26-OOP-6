using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_OOP_6
{
    internal class StandardTicket : Ticket
    {
    
       
            public string Seat { get; set; }

            public StandardTicket(string movie, double price, string seat)
                : base(movie, price)
            {
                Seat = seat;
            }

            public override double CalculateFinalPrice()
            {
                return Price * 1.14;
            }
        }
    }

