using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sassion8
{
    internal class TIcket
    {
        public string _moviename { get; set; }
        public decimal _prices { get; set; }
        public int _ticketid { get; private set; }
        private static int _count = 0;
        public TIcket(string moviename, decimal price)
        {
            if (price <= 0) Console.WriteLine("not price");
            _moviename = moviename;
            _prices = price;
            _ticketid = _count++;
        }
        public decimal priceaftertax
        {
            get { return _prices * 1.14m; }

        }
        public static int gettotaltickets() { return _count; }
        public override string ToString()
        {
            return $"Ticket #{_ticketid} | {_moviename} | Price: {_prices} EGP | After Tax: {priceaftertax:F2} EGP";
        }
    }
}
