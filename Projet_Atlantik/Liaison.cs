using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet_Atlantik
{
    internal class Liaison
    {
        private int noliaison;
        private int noportDepart;
        private int nosecteur;
        private int noportArrivee;
        private double distance;

        public Liaison(int noliaison, int noportDepart, int nosecteur, int noportArrivee, double distance)
        {
            this.noliaison = noliaison;
            this.noportDepart = noportDepart;
            this.nosecteur = nosecteur;
            this.noportArrivee = noportArrivee;
            this.distance = distance;
        }

        public int Getnoliaison()
        {
            return noliaison;
        }

        public int GetnoportDepart() 
        { 
            return noportDepart;
        }

        public int Getnosecteur()
        {
            return nosecteur;
        }

        public int GetnoportArrivee()
        {
            return noportArrivee;
        }

        public double Distance()
        {
            return distance;
        }
    }
}
