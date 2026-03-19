using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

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
            if (textBoxSecteur.BackColor == Color.Green)
            {
                // OK : Fond de la zone de saisie passe en vert
                errorProvider.Clear();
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

        private void textBoxSecteur_Validating(object sender, CancelEventArgs e)
        {
            var objetRegEx = new Regex("^[a-zA-Zéèêëçàâôù ûïî]*$");
            // Nombre : ^[0-9]*$
            // Alphabétique (sans accent, sans blanc : ^[a-zA-Z]*$
            // Alphabétique (avec accent) : ^[a-zA-Zéèêëçàâôù ûïî]*$

            var résultatTest = objetRegEx.Match(textBoxSecteur.Text);
            if (!résultatTest.Success || textBoxSecteur.Text == "")
            {
                // KO : Fond de la zone de saisie passe en rouge
                textBoxSecteur.BackColor = Color.Red;
                e.Cancel = true;
                errorProvider.SetError(textBoxSecteur, "Nom invalide");
            }
            else
            {
                // OK : Fond de la zone de saisie passe en vert
                textBoxSecteur.BackColor = Color.Green;
                errorProvider.Clear();
                e.Cancel = false;
            }
        }
    }
}
