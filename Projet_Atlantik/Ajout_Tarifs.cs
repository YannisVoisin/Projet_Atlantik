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
    public partial class ajoutTarifs : Form
    {
        public ajoutTarifs()
        {
            InitializeComponent();
        }

        private void AjoutTarifs_Load(object sender, EventArgs e)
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
                List<Secteur> lesSecteurs = new List<Secteur>();
                while (jeuEnr.Read())
                {
                    Secteur s = new Secteur((int)jeuEnr["nosecteur"], jeuEnr["nom"].ToString());
                    listBoxSecteurs.Items.Add(s);
                    lesSecteurs.Add(s);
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
            /*try
            {
                maCnx.Open(); // on se connecte
                requête = "Select * from periode;";
                var maCde = new MySqlCommand(requête, maCnx);
                jeuEnr = maCde.ExecuteReader();
                List<Periode> lesPeriodes = new List<Periode>();
                while (jeuEnr.Read())
                {
                    Periode p = new Periode((int)jeuEnr["noperiode"], (DateTime)jeuEnr["datedebut"], (DateTime)jeuEnr["datefin"]);
                    comboBoxPeriode.Items.Add(p);
                    lesPeriodes.Add(p);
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
            }*/
            try
            {
                maCnx.Open(); // on se connecte
                Label lbl;
                int i=0;
                requête = "Select * from type;";
                var maCde = new MySqlCommand(requête, maCnx);
                jeuEnr = maCde.ExecuteReader();
                List<Type> lesTypes = new List<Type>();
                while (jeuEnr.Read())
                {
                    Type t = new Type((int)jeuEnr["notype"], jeuEnr["lettrecategorie"].ToString(), jeuEnr["libelle"].ToString());
                    lbl = new Label();
                    lbl.Text = t.ToString();
                    lbl.Location = new Point(2, i * 25);
                    groupBoxTarifs.Controls.Add(lbl);
                    lesTypes.Add(t);
                    i += 1;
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

            int nosecteur = ((Secteur)(listBoxSecteurs.SelectedItem)).GetId();
            try
            {
                maCnx.Open(); // on se connecte

                requête = "Select * from liaison where nosecteur = 3;";
                var maCde = new MySqlCommand(requête, maCnx);
                maCde.Parameters.AddWithValue("@nosecteur", nosecteur);
                jeuEnr = maCde.ExecuteReader();
                List<Liaison> lesLiaisons = new List<Liaison>();
                while (jeuEnr.Read())
                {
                    Liaison L = new Liaison((int)jeuEnr["noLiaison"], (int)jeuEnr["noport_depart"], (int)jeuEnr["nosecteur"], (int)jeuEnr["noport_arrivee"], (double)jeuEnr["distance"]);
                    comboBoxLiaison.Items.Add(L);
                    lesLiaisons.Add(L);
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
    }
}
