using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sassion8
{
    internal class TicketVip : TIcket
    {
        public bool _LoungeAccess { get; set; }
        public decimal _ServiceFee { get; private set; } = 50;
        public TicketVip(bool loungeaccess,string moviename,decimal price): base(moviename, price) 
        {
            _LoungeAccess = loungeaccess;
        }
        public override string ToString() {
            return base.ToString() + $"loung:{_LoungeAccess}| service:{_ServiceFee}";
        }
    }
}
