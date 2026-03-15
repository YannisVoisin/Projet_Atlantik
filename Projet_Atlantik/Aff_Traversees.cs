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
    public partial class affTraversees : Form
    {
        public affTraversees()
        {
            InitializeComponent();
        }

        private void affTraversees_Load(object sender, EventArgs e)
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

        private int GetQuantiteEnregistree(int noTraversee, string lettreCategorie)
        {
            MySqlConnection maCnx; // ! déclaration avant le bloc Try
            MySqlDataReader jeuEnr = null;
            maCnx = new MySqlConnection("server=localhost;user=root;database=Atlantik;port=3306;password=postgresql");
            string requête;
            try
            {
                maCnx.Open(); // on se connecte
                requête = "select Sum(quantitereservee) As 'reservations' from traversee t Inner join reservation r on(t.notraversee = r.notraversee) Inner join enregistrer e on (r.noreservation = e.noreservation) where t.notraversee = @notraversee and lettrecategorie = @lettrecategorie;";
                var maCde = new MySqlCommand(requête, maCnx);
                maCde.Parameters.AddWithValue("@notraversee", noTraversee);
                maCde.Parameters.AddWithValue("@lettrecategorie", lettreCategorie);
                jeuEnr = maCde.ExecuteReader();
                while (jeuEnr.Read())
                {
                    if (jeuEnr["reservations"] == DBNull.Value)
                    {
                        return 0;
                    }
                    return Convert.ToInt32(jeuEnr["reservations"]);
                }
                return 0;
            }
            catch (MySqlException erreur)
            {
                MessageBox.Show("Erreur " + erreur.ToString());
                return 0;
            }
            finally
            {
                if (maCnx is object & maCnx.State == ConnectionState.Open)
                {
                    maCnx.Close();
                }
            }
        }
        private int GetCapaciteMax(int noTraversee, string lettreCategorie)
        {
            MySqlConnection maCnx; // ! déclaration avant le bloc Try
            MySqlDataReader jeuEnr = null;
            maCnx = new MySqlConnection("server=localhost;user=root;database=Atlantik;port=3306;password=postgresql");
            string requête;
            try
            {
                maCnx.Open(); // on se connecte
                requête = "select * from contenir c Inner join bateau b on (c.nobateau = b.nobateau) Inner join traversee t on (b.nobateau = t.nobateau) where t.notraversee = @notraversee and lettrecategorie = @lettrecategorie;";
                var maCde = new MySqlCommand(requête, maCnx);
                maCde.Parameters.AddWithValue("@notraversee", noTraversee);
                maCde.Parameters.AddWithValue("@lettrecategorie", lettreCategorie);
                jeuEnr = maCde.ExecuteReader();
                while (jeuEnr.Read())
                {
                    return (int)jeuEnr["capacitemax"];
                }
                return 0;
            }
            catch (MySqlException erreur)
            {
                MessageBox.Show("Erreur " + erreur.ToString());
                return 0;
            }
            finally
            {
                if (maCnx is object & maCnx.State == ConnectionState.Open)
                {
                    maCnx.Close();
                }
            }
        }
        private List<Categorie> GetLesCategories()
        {
            MySqlConnection maCnx; // ! déclaration avant le bloc Try
            MySqlDataReader jeuEnr = null;
            maCnx = new MySqlConnection("server=localhost;user=root;database=Atlantik;port=3306;password=postgresql");
            string requête;
            try
            {
                maCnx.Open(); // on se connecte
                requête = "select * from categorie;";
                var maCde = new MySqlCommand(requête, maCnx);
                jeuEnr = maCde.ExecuteReader();
                List<Categorie> lesCategories = new List<Categorie>();
                while (jeuEnr.Read())
                {
                    Categorie c = new Categorie((string)jeuEnr["lettrecategorie"], (string)jeuEnr["libelle"]);
                    lesCategories.Add(c);
                }
                return lesCategories;

            }
            catch (MySqlException erreur)
            {
                MessageBox.Show("Erreur " + erreur.ToString());
                return null;
            }
            finally
            {
                if (maCnx is object & maCnx.State == ConnectionState.Open)
                {
                    maCnx.Close();
                }
            }
        }
        private List<Traversee> GetLesTraverseesBateaux(int noliaison, DateTime dateTraversee)
        {
            MySqlConnection maCnx; // ! déclaration avant le bloc Try
            MySqlDataReader jeuEnr = null;
            maCnx = new MySqlConnection("server=localhost;user=root;database=Atlantik;port=3306;password=postgresql");
            string requête;
            try
            {
                maCnx.Open(); // on se connecte
                requête = "select date(dateheuredepart) As 'date' ,noliaison, t.notraversee, hour(t.dateheuredepart) as 'heures', minute(t.dateheuredepart) as 'minutes', b.nom from traversee t inner join bateau b on (t.nobateau = b.nobateau) where noliaison = @noliaison and date(dateheuredepart) = @date;";
                var maCde = new MySqlCommand(requête, maCnx);
                maCde.Parameters.AddWithValue("@noliaison", noliaison);
                maCde.Parameters.AddWithValue("@date", dateTraversee);
                jeuEnr = maCde.ExecuteReader();
                List<Traversee> lesTraversee = new List<Traversee>();
                while (jeuEnr.Read())
                {
                    Traversee t = new Traversee((int)jeuEnr["notraversee"], Convert.ToInt32(jeuEnr["heures"]), Convert.ToInt32(jeuEnr["minutes"]), (string)jeuEnr["nom"]);
                    lesTraversee.Add(t);
                }
                return lesTraversee;
            }
            catch (MySqlException erreur)
            {
                MessageBox.Show("Erreur " + erreur.ToString());
                return null;
            }
            finally
            {
                if (maCnx is object & maCnx.State == ConnectionState.Open)
                {
                    maCnx.Close();
                }
            }
        }

        private void buttonAffTraversees_Click(object sender, EventArgs e)
        {
            var objetRegEx = new Regex("^[0-9-/]*$");
            var résultatTest = objetRegEx.Match(dateJour.Text);
            if (comboBoxLiaison.SelectedItem != null && résultatTest.Success)
            {
                listViewTraversees.Items.Clear();
                int i = 0;
                int j = 0;
                listViewTraversees.View = View.Details;
                listViewTraversees.GridLines = true;
                listViewTraversees.Columns.Add("N°", 30);
                listViewTraversees.Columns.Add("Heure", 50);
                listViewTraversees.Columns.Add("Bateau", 70);
                foreach (Categorie c in GetLesCategories())
                {
                    listViewTraversees.Columns.Add(c.ToString(), 90);
                    i++;
                }
                var tabItem = new string[3 + i];
                ListViewItem unItem;
                foreach (Traversee t in GetLesTraverseesBateaux(((Liaison)comboBoxLiaison.SelectedItem).GetNoLiaison(), DateTime.Parse(dateJour.Text)))
                {
                    tabItem[j++] = t.GetNoTraversee().ToString();
                    tabItem[j++] = t.GetHeure().ToString() + ":" + t.GetMinute().ToString();
                    tabItem[j++] = t.GetNomBateau().ToString();

                    foreach (Categorie c in GetLesCategories())
                    {
                        tabItem[j++] = (GetCapaciteMax(t.GetNoTraversee(), c.GetLettreCategorie()) - GetQuantiteEnregistree(t.GetNoTraversee(), c.GetLettreCategorie())).ToString();
                    }
                    unItem = new ListViewItem(tabItem); // Création ligne

                    listViewTraversees.Items.Add(unItem);
                    j = 0;
                }
            }
            else
            {
                MessageBox.Show("Tous les champs n'ont pas été remplies ou sont incorrects.");
            }
        }
    }
}
