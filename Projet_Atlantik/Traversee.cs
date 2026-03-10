using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet_Atlantik
{
    internal class Traversee
    {
        private int noTraversee;
        private int hour;
        private int minute;
        private string nomBateau;

        public Traversee(int noTraversee, int hour, int minute, string nomBateau)
        {
            this.noTraversee = noTraversee;
            this.hour = hour;
            this.minute = minute;
            this.nomBateau = nomBateau;
        }

        public int GetNoTraversee()
        {
            return noTraversee;
        }

        public int GetHeure()
        {
            return hour;
        }

        public int GetMinute()
        {
            return minute;
        }

        public string GetNomBateau() 
        {
            return nomBateau;
        }
    }
}
