using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sassion8
{
    internal class IMAXTicket : TIcket
    {
        public bool _is3d { get; set; }
        public IMAXTicket(bool is3d, string moviename, decimal price) : base(moviename, is3d?price+30:price)
        {
            _is3d = is3d;
        }
        public override string ToString()
        {
            return base.ToString() + $"is3d:{_is3d}";
        }
    }
}
