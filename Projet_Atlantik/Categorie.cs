using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet_Atlantik
{
    internal class Categorie
    {
        private string lettreCategorie;
        private string libelle;

        public Categorie(string lettreCategorie, string libelle)
        {
            this.lettreCategorie = lettreCategorie;
            this.libelle = libelle;
        }

        public string GetLettreCategorie()
        {
            return lettreCategorie;
        }

        public string GetLieblle()
        {
            return libelle;
        }

        public override string ToString()
        {
            return lettreCategorie + " (" + libelle + ") :";
        }
    }
}
