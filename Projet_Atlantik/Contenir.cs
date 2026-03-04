using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet_Atlantik
{
    internal class Contenir : Categorie
    {
        
        private int capaciteMax;
        private int noBateau;

        public Contenir(int capaciteMax, int noBateau, string lettreCategorie, string libelle) : base(lettreCategorie, libelle)
        {
            this.capaciteMax = capaciteMax;
            this.noBateau = noBateau;
        }

        public int GetCapaciteMax()
        {
            return capaciteMax;
        }

        public int GetNoBateau()
        {
            return noBateau;
        }

    }
}
