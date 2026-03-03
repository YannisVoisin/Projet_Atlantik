using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Projet_Atlantik
{
    public partial class ajoutSecteur : Form
    {
        public ajoutSecteur()
        {
            InitializeComponent();
        }

        private void buttonAjoutSecteur_Click(object sender, EventArgs e)
        {
            MySqlConnection maCnx; // ! déclaration avant le bloc Try
            maCnx = new MySqlConnection("server=localhost;user=root;database=Atlantik;port=3306;password=postgresql");
            try
            {
                int nbLigneAffectées;
                string secteur;
                secteur = textBoxSecteur.Text;
                string requête;
                maCnx.Open(); // on se connecte
                requête = "Insert into secteur (NOM) values (@NOM);";
                var maCde = new MySqlCommand(requête, maCnx);
                maCde.Parameters.AddWithValue("@NOM", secteur);
                nbLigneAffectées = maCde.ExecuteNonQuery();
                MessageBox.Show("Nombre de ligne affectée(s) :" + nbLigneAffectées.ToString());
            }
            catch (MySqlException erreur)
            {
                MessageBox.Show("Erreur " + erreur.ToString());
            }
            finally
            {
                if (maCnx is object & maCnx.State == ConnectionState.Open)
                {
                    maCnx.Close();
                }
            }
        }
    }
}
