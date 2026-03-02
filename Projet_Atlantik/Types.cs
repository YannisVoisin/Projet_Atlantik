using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet_Atlantik
{
    internal class Types
    {
        private int noType;
        private string lettreCategorie;
        private string libelle;

        public Types(int noType, string lettreCategorie, string libelle)
        {
            this.noType = noType;
            this.lettreCategorie = lettreCategorie;
            this.libelle = libelle;
        }

        public int GetNoType() 
        {
            return noType;
        }

        public string GetLettreCategorie()
        {
            return lettreCategorie;
        }

        public string GetLibelle()
        {
            return libelle;
        }

        public override string ToString()
        {
            return lettreCategorie + " - " + libelle + " :";
        }
    }
}
