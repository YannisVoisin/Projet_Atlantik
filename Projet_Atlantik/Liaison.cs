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
        private string nomportDepart;
        private int nosecteur;
        private string nomportArrivee;
        private double distance;

        public Liaison(int noliaison, string nomportDepart, int nosecteur, string nomportArrivee, double distance)
        {
            this.noliaison = noliaison;
            this.nomportDepart = nomportDepart;
            this.nosecteur = nosecteur;
            this.nomportArrivee = nomportArrivee;
            this.distance = distance;
        }

        public int GetNoliaison()
        {
            return noliaison;
        }

        public string GetnomportDepart() 
        { 
            return nomportDepart;
        }

        public int Getnosecteur()
        {
            return nosecteur;
        }

        public string GetnomportArrivee()
        {
            return nomportArrivee;
        }

        public double Distance()
        {
            return distance;
        }

        public override string ToString() 
        {
            return nomportDepart + " - " + nomportArrivee;
        }
    }
}
