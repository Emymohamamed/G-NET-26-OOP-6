using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_26_OOP_6
{
    internal class VIPTicket : Ticket
    {
        
            public bool LoungeAccess { get; set; }
            public double ExtraFee { get; set; }

            public VIPTicket(string movie, double price, bool lounge, double fee)
                : base(movie, price)
            {
                LoungeAccess = lounge;
                ExtraFee = fee;
            }

            public override double CalculateFinalPrice()
            {
                return (Price + ExtraFee) * 1.14;
            }
        }
    }

