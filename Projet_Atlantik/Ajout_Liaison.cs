using MySql.Data.MySqlClient;
using Mysqlx;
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
    public partial class ajoutLiaison : Form
    {
        public ajoutLiaison()
        {
            InitializeComponent();
        }

        private void ajoutLiaison_Load(object sender, EventArgs e)
        {
            MySqlConnection maCnx; // ! déclaration avant le bloc Try
            MySqlDataReader jeuEnr = null;
            maCnx = new MySqlConnection("server=localhost;user=root;database=Atlantik;port=3306;password=postgresql");
            string requête;
            try
            {
                maCnx.Open(); // on se connecte
                requête = "Select * from secteur;";
                var maCde = new MySqlCommand(requête, maCnx);
                jeuEnr = maCde.ExecuteReader();
                while (jeuEnr.Read())
                {
                    Secteur s = new Secteur((int)jeuEnr["nosecteur"], (string)jeuEnr["nom"]);
                    listBoxSecteurs.Items.Add(s);
                }
                maCnx.Close();

                maCnx.Open(); // on se connecte
                requête = "Select * from port;";
                var maCde2 = new MySqlCommand(requête, maCnx);
                jeuEnr = maCde2.ExecuteReader();
                while (jeuEnr.Read())
                {
                    Port p = new Port((int)jeuEnr["noport"], jeuEnr["nom"].ToString());
                    comboBoxDepart.Items.Add(p);
                    comboBoxArrivee.Items.Add(p);
                }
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

        private void textBoxDistance_Validating(object sender, CancelEventArgs e)
        {
            var objetRegEx = new Regex("^[0-9]*$");
            // Nombre : ^[0-9]*$
            // Alphabétique (sans accent, sans blanc : ^[a-zA-Z]*$
            // Alphabétique (avec accent) : ^[a-zA-Zéèêëçàâôù ûïî]*$

            var résultatTest = objetRegEx.Match(textBoxDistance.Text);
            if (!résultatTest.Success || textBoxDistance.Text == "")
            {
                // KO : Fond de la zone de saisie passe en rouge
                textBoxDistance.BackColor = Color.Red;
                e.Cancel = true;
                errorProvider.SetError(textBoxDistance, "Nom invalide");
            }
            else
            {
                // OK : Fond de la zone de saisie passe en vert
                textBoxDistance.BackColor = Color.Green;
                errorProvider.Clear();
            }
        }

        private void buttonAjoutLiaison_Click(object sender, EventArgs e)
        {
            if (listBoxSecteurs.SelectedItem != null && comboBoxDepart.SelectedItem != null && comboBoxArrivee.SelectedItem != null && textBoxDistance.BackColor == Color.Green)
            {
                    errorProvider.Clear();
                    MySqlConnection maCnx; // ! déclaration avant le bloc Try
                    maCnx = new MySqlConnection("server=localhost;user=root;database=Atlantik;port=3306;password=postgresql");
                    string requête;
                    try
                    {
                        int noport_depart = ((Port)(comboBoxDepart.SelectedItem)).GetId();
                        int noport_arrivee = ((Port)(comboBoxArrivee.SelectedItem)).GetId();
                        int nosecteur = ((Secteur)(listBoxSecteurs.SelectedItem)).GetId();
                        double distance = double.Parse(textBoxDistance.Text);
                        maCnx.Open(); // on se connecte
                        requête = "Insert into liaison (noport_depart, nosecteur, noport_arrivee, distance) Values (@noport_depart, @nosecteur, @noport_arrivee, @distance);";
                        var maCde = new MySqlCommand(requête, maCnx);
                        maCde.Parameters.AddWithValue("@noport_depart", noport_depart);
                        maCde.Parameters.AddWithValue("@nosecteur", nosecteur);
                        maCde.Parameters.AddWithValue("@noport_arrivee", noport_arrivee);
                        maCde.Parameters.AddWithValue("@distance", distance);
                        maCde.ExecuteScalar();
                        MessageBox.Show("Ajout effectué");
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
            else
            {
                MessageBox.Show("Tous les champs n'ont pas été remplies ou sont incorrects.");
            }
        }
    }
}
