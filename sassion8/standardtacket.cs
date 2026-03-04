using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sassion8
{
    internal class standardtacket : TIcket
    {
        public string _seatnumber;
        public standardtacket(string seatnumber, string moviename, decimal price) : base(moviename, price)
        {
            _seatnumber = seatnumber;
        }
        public override string ToString()
        {
            return base.ToString() + $"seat:{_seatnumber}";
        }
    }
}
