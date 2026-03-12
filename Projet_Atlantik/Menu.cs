using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projet_Atlantik
{
    public partial class formMenu : Form
    {
        public formMenu()
        {
            InitializeComponent();
        }

        private void ajouterSecteurToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ajoutSecteur ajoutSecteur = new ajoutSecteur();
            ajoutSecteur.ShowDialog();
        }

        private void ajouterPortToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ajoutPort ajoutPort = new ajoutPort();
            ajoutPort.ShowDialog();
        }

        private void ajouterLiaisonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ajoutLiaison ajoutLiaison = new ajoutLiaison();
            ajoutLiaison.ShowDialog();
        }

        private void ajouterTarifsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ajoutTarifs ajoutTarifs = new ajoutTarifs();
            ajoutTarifs.ShowDialog();
        }

        private void ajouterBateauToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ajoutBateau ajoutBateau = new ajoutBateau();
            ajoutBateau.ShowDialog();
        }

        private void ajouterTraverseeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ajoutTraversee ajoutTraversee = new ajoutTraversee();
            ajoutTraversee.ShowDialog();
        }

        private void modifierBateauToolStripMenuItem_Click(object sender, EventArgs e)
        {
            modBateau modBateau = new modBateau();
            modBateau.ShowDialog();
        }

        private void modifierSiteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            modSite modSite = new modSite();
            modSite.ShowDialog();
        }

        private void afficherTraverseesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            affTraversees affTraversees = new affTraversees();
            affTraversees.ShowDialog();
        }

        private void afficherReservationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            affReservation affReservation = new affReservation();
            affReservation.ShowDialog();
        }
    }
}
