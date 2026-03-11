using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet_Atlantik
{
    internal class Reservation
    {
        private int noReservation;
        private string liaison;
        private int notraversee;
        private DateTime date;

        public Reservation(int noReservation, string liaison, int notraversee, DateTime date)
        {
            this.noReservation = noReservation;
            this.liaison = liaison;
            this.notraversee = notraversee;
            this.date = date;
        }

        public int GetNoReservation() 
        {
            return noReservation;
        }

        public string GetLiaison()
        {
            return liaison;
        }

        public int GetNotraversee()
        {
            return notraversee;
        }

        public DateTime GetDate()
        {
            return date;
        }
    }
}
