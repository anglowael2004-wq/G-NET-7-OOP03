using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sassion8
{
    internal class CINMa

    {
        public string _cinmaname { get; set; }
        private TIcket[] ticket = new TIcket[20];
        public CINMa(string cinmaname)
        {
            _cinmaname = cinmaname;
        }
        public void addTicket(TIcket t)
        {
            for (int i = 0; i < ticket.Length; i++)
            {

                if (ticket[i] == null)
                {
                    ticket[i] = t;
                    break;
                }
            }
        }

        public void parintallTicket()
        {
            Console.WriteLine("allticket");
            foreach (TIcket t in ticket)
            {
                if (t == null) { Console.WriteLine(t); }
            }
        }
        public void opencinman() { Console.WriteLine("open cinma"); }
        public void closecinman()
        {
            Console.WriteLine("close cinma");
        }
    }
    }


