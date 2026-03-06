using MySql.Data.MySqlClient;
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

        private void buttonAffTraversees_Click(object sender, EventArgs e)
        {
            MySqlConnection maCnx; // ! déclaration avant le bloc Try
            MySqlDataReader jeuEnr = null;
            maCnx = new MySqlConnection("server=localhost;user=root;database=Atlantik;port=3306;password=postgresql");
            string requête;
            int GetQuantiteEnregistree(int noTraversee, string lettreCategorie)
            {
                try
                {
                    maCnx.Open(); // on se connecte
                    requête = "select Sum(quantitereservee) As 'reservations' from traversee t Inner join reservation r on(t.notraversee = r.notraversee) Inner join enregistrer e on (r.noreservation = e.noreservation) where t.notraversee = 1 and lettrecategorie = 'A';";
                    var maCde = new MySqlCommand(requête, maCnx);
                    jeuEnr = maCde.ExecuteReader();
                    return (int)jeuEnr["reservations"];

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

            int GetCapaciteMax(int noTraversee, string lettreCategorie)
            {
                try
                {
                    maCnx.Open(); // on se connecte
                    requête = "select * from contenir c Inner join bateau b on (c.nobateau = b.nobateau) Inner join traversee t on (b.nobateau = t.nobateau) where t.notraversee = 1 and lettrecategorie = 'a';";
                    var maCde = new MySqlCommand(requête, maCnx);
                    jeuEnr = maCde.ExecuteReader();
                    return (int)jeuEnr["capacitemax"];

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

            List <Categorie> GetLesCategories()
            {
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

            Traversee GetLesTraverseesBateaux(int noliaison, DateTime dateTraversee)
            {
                try
                {
                    maCnx.Open(); // on se connecte
                    requête = "select t.notraversee, hour(t.dateheuredepart) as 'heures', minute(t.dateheuredepart) as 'minutes', b.nom from traversee t inner join bateau b on (t.nobateau = b.nobateau);";
                    var maCde = new MySqlCommand(requête, maCnx);
                    jeuEnr = maCde.ExecuteReader();
                    Traversee t = new Traversee((int)jeuEnr["t.notraverse"], (int)jeuEnr["heures"], (int)jeuEnr["minutes"], (string)jeuEnr["b.nom"]);
                    return t;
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

            listViewTraversees.View = View.Details;
            listViewTraversees.GridLines = true;
            GetLesTraverseesBateaux(((Liaison)comboBoxLiaison.SelectedItem).GetNoLiaison(), dateJour.Value);

        }

        
    }
}
