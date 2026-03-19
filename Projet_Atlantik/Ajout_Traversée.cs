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
    public partial class ajoutTraversee : Form
    {
        public ajoutTraversee()
        {
            InitializeComponent();
        }

        private void ajoutTraversee_Load(object sender, EventArgs e)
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
                    Secteur s = new Secteur((int)jeuEnr["nosecteur"], jeuEnr["nom"].ToString());
                    listBoxSecteurs.Items.Add(s);
                }
                maCnx.Close();

                maCnx.Open(); // on se connecte
                requête = "select * from bateau;";
                var maCde2 = new MySqlCommand(requête, maCnx);
                jeuEnr = maCde2.ExecuteReader();
                while (jeuEnr.Read())
                {
                    Bateau b = new Bateau((int)jeuEnr["nobateau"], (string)jeuEnr["nom"]);
                    comboBoxBateau.Items.Add(b);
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

        private void listBoxSecteurs_SelectedIndexChanged(object sender, EventArgs e)
        {
            MySqlConnection maCnx; // ! déclaration avant le bloc Try
            MySqlDataReader jeuEnr = null;
            maCnx = new MySqlConnection("server=localhost;user=root;database=Atlantik;port=3306;password=postgresql");
            string requête;
            comboBoxLiaison.Items.Clear();
            int nosecteur = ((Secteur)(listBoxSecteurs.SelectedItem)).GetId();
            try
            {
                maCnx.Open(); // on se connecte
                requête = "select *, p1.nom as 'nomport_depart', p2.nom as 'nomport_arrivee' from liaison l inner join port p1 on (l.noport_depart = p1.noport) inner join port p2 on (l.noport_arrivee = p2.noport) where nosecteur = @nosecteur;";
                var maCde = new MySqlCommand(requête, maCnx);
                maCde.Parameters.AddWithValue("@nosecteur", nosecteur);
                jeuEnr = maCde.ExecuteReader();
                while (jeuEnr.Read())
                {
                    Liaison L = new Liaison((int)jeuEnr["noLiaison"], (string)jeuEnr["nomport_depart"], (int)jeuEnr["nosecteur"], (string)jeuEnr["nomport_arrivee"], (double)jeuEnr["distance"]);
                    comboBoxLiaison.Items.Add(L);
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

        private void buttonAjouter_Click(object sender, EventArgs e)
        {
            var objetRegEx = new Regex("^[0-9-/]*$");
            var objetRegEx2 = new Regex("^[0-9-:]*$");
            var résultatTestDateArrivee = objetRegEx.Match(dateArrivee.Text);
            var résultatTestDateDepart = objetRegEx.Match(dateDepart.Text);
            var résultatTestHeurArrivee = objetRegEx2.Match(heurArrivee.Text);
            if (comboBoxLiaison.SelectedItem != null && comboBoxBateau.SelectedItem != null && dateDepart.BackColor == Color.Green && dateArrivee.BackColor == Color.Green && heurDepart.BackColor == Color.Green && heurArrivee.BackColor == Color.Green)
            {
                MySqlConnection maCnx; // ! déclaration avant le bloc Try
                maCnx = new MySqlConnection("server=localhost;user=root;database=Atlantik;port=3306;password=postgresql");
                string requête;
                try
                {
                    int noLiaison = ((Liaison)(comboBoxLiaison.SelectedItem)).GetNoLiaison();
                    int noBateau = ((Bateau)comboBoxBateau.SelectedItem).GetNoBateau();
                    DateTime dateHeureDepart = DateTime.Parse(dateDepart.Text + " " + heurDepart.Text);
                    DateTime dateHeureArrivee = DateTime.Parse(dateArrivee.Text + " " + heurArrivee.Text);
                    int nbLigneAffectées;
                    maCnx.Open(); // on se connecte
                    requête = "Insert into traversee (noliaison, nobateau, dateheuredepart, dateheurearrivee, clotureembarquement) values (@noliaison, @nobateau, @dateheuredepart, @dateheurearrivee, 0);";
                    var maCde = new MySqlCommand(requête, maCnx);
                    maCde.Parameters.AddWithValue("@noliaison", noLiaison);
                    maCde.Parameters.AddWithValue("@nobateau", noBateau);
                    maCde.Parameters.AddWithValue("@dateheuredepart", dateHeureDepart);
                    maCde.Parameters.AddWithValue("@dateheurearrivee", dateHeureArrivee);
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
            else
            {
                MessageBox.Show("Tous les champs n'ont pas été remplies ou sont incorrects.");
            }
        }

        private void heurDepart_Validating(object sender, CancelEventArgs e)
        {
            var objetRegEx = new Regex("^[0-9-:]*$");
            var résultatTest = objetRegEx.Match(heurDepart.Text);
            if (!résultatTest.Success || heurDepart.Text == "")
            {
                // KO : Fond de la zone de saisie passe en rouge
                heurDepart.BackColor = Color.Red;
                e.Cancel = true;
                errorProvider.SetError(heurDepart, "Nom invalide");
            }
            else
            {
                // OK : Fond de la zone de saisie passe en vert
                heurDepart.BackColor = Color.Green;
                errorProvider.Clear();
                e.Cancel = false;
            }
        }

        private void heurArrivee_Validating(object sender, CancelEventArgs e)
        {
            var objetRegEx = new Regex("^[0-9-:]*$");
            var résultatTest = objetRegEx.Match(heurArrivee.Text);
            if (!résultatTest.Success || heurArrivee.Text == "")
            {
                // KO : Fond de la zone de saisie passe en rouge
                heurArrivee.BackColor = Color.Red;
                e.Cancel = true;
                errorProvider.SetError(heurArrivee, "Nom invalide");
            }
            else
            {
                // OK : Fond de la zone de saisie passe en vert
                heurArrivee.BackColor = Color.Green;
                errorProvider.Clear();
                e.Cancel = false;
            }
        }

        private void dateDepart_Validating(object sender, CancelEventArgs e)
        {
            var objetRegEx = new Regex("^[0-9-/]*$");
            var résultatTest = objetRegEx.Match(dateDepart.Text);
            if (!résultatTest.Success || dateDepart.Text == "")
            {
                // KO : Fond de la zone de saisie passe en rouge
                dateDepart.BackColor = Color.Red;
                e.Cancel = true;
                errorProvider.SetError(dateDepart, "Nom invalide");
            }
            else
            {
                // OK : Fond de la zone de saisie passe en vert
                dateDepart.BackColor = Color.Green;
                errorProvider.Clear();
                e.Cancel = false;
            }
        }

        private void dateArrivee_Validating(object sender, CancelEventArgs e)
        {
            var objetRegEx = new Regex("^[0-9-/]*$");
            var résultatTest = objetRegEx.Match(dateArrivee.Text);
            if (!résultatTest.Success || dateArrivee.Text == "")
            {
                // KO : Fond de la zone de saisie passe en rouge
                dateArrivee.BackColor = Color.Red;
                e.Cancel = true;
                errorProvider.SetError(dateArrivee, "Nom invalide");
            }
            else
            {
                // OK : Fond de la zone de saisie passe en vert
                dateArrivee.BackColor = Color.Green;
                errorProvider.Clear();
                e.Cancel = false;
            }
        }
    }
}
