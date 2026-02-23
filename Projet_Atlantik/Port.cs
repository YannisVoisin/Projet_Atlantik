using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projet_Atlantik
{
    internal class Port
    {
        private int id;
        private string nom;

        public Port (int id, string nom)
        {
            this.id = id;
            this.nom = nom;
        }

        public int GetId()
        {
            return id;
        }

        public string GetNom()
        {
            return nom;
        }
        public override string ToString()
        {
            return nom;
        }

    }
}
