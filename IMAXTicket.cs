using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_OOP_6
{
    internal class IMAXTicket : Ticket
    {
       
            public bool Is3D { get; set; }

            public IMAXTicket(string movie, double price, bool is3D)
                : base(movie, price)
            {
                Is3D = is3D;
            }

            public override double CalculateFinalPrice()
            {
                return Price * 1.14;
            }
        }
    }

