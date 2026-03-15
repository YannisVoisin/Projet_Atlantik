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
            try
            {
                maCnx.Open(); // on se connecte
                requête = "Select * from periode;";
                var maCde = new MySqlCommand(requête, maCnx);
                jeuEnr = maCde.ExecuteReader();
                while (jeuEnr.Read())
                {
                    Periode p = new Periode((short)jeuEnr["noperiode"], (DateTime)jeuEnr["datedebut"], (DateTime)jeuEnr["datefin"]);
                    comboBoxPeriode.Items.Add(p);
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
            try
            {
                maCnx.Open(); // on se connecte
                Label lbl;
                TextBox tbx;
                int i = 2;
                requête = "Select * from type;";
                var maCde = new MySqlCommand(requête, maCnx);
                jeuEnr = maCde.ExecuteReader();
                while (jeuEnr.Read())
                {
                    lbl = new Label();
                    lbl.Text = (string)jeuEnr["lettrecategorie"] + jeuEnr["notype"].ToString() + " - " + (string)jeuEnr["libelle"] + " :";
                    lbl.Location = new Point(15, i * 25);
                    lbl.AutoSize = true;
                    groupBoxTarifs.Controls.Add(lbl);
                    tbx = new TextBox();
                    tbx.Location = new Point(155, i * 25);
                    tbx.Name = "textBox";
                    tbx.Tag = (string)jeuEnr["lettrecategorie"] + ";" + jeuEnr["notype"].ToString();
                    groupBoxTarifs.Controls.Add(tbx);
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
            bool error = false;
            var objetRegEx = new Regex("^[0-9]*$");
            foreach (Control c in groupBoxTarifs.Controls)
            {
                var résultatTest = objetRegEx.Match(c.Text);
                if (c.Name == "textBox" && (!résultatTest.Success || c.Text == ""))
                {
                    errorProvider.SetError(c, "Champ invalide");
                    error = true;
                }
            }
            if (error == false && comboBoxLiaison.SelectedItem != null && comboBoxPeriode.SelectedItem != null)
            {
                errorProvider.Clear();
                MySqlConnection maCnx; // ! déclaration avant le bloc Try
                maCnx = new MySqlConnection("server=localhost;user=root;database=Atlantik;port=3306;password=postgresql");
                string requête;
                try
                {
                    int noperiode = ((Periode)(comboBoxPeriode.SelectedItem)).GetNoPeriode();
                    int noliaison = ((Liaison)(comboBoxLiaison.SelectedItem)).GetNoLiaison();
                    int nbLigneAffectées = 0;
                    maCnx.Open(); // on se connecte
                    requête = "Insert into tarifer (noperiode, lettrecategorie, notype, noliaison, tarif) values (@noperiode, @lettrecategorie, @notype, @noliaison, @tarif);";
                    foreach (Control c in groupBoxTarifs.Controls)
                    {
                        if (c.Name == "textBox")
                        {
                            string type = c.Tag.ToString();
                            string[] words = type.Split(';');
                            string noType = words[1];
                            double tarif = double.Parse(c.Text);
                            string lettreCategorie = words[0];
                            var maCde = new MySqlCommand(requête, maCnx);
                            maCde.Parameters.AddWithValue("@noperiode", noperiode);
                            maCde.Parameters.AddWithValue("@lettrecategorie", lettreCategorie);
                            maCde.Parameters.AddWithValue("@notype", noType);
                            maCde.Parameters.AddWithValue("@noliaison", noliaison);
                            maCde.Parameters.AddWithValue("@tarif", tarif);
                            nbLigneAffectées += 1;
                            maCde.ExecuteNonQuery();
                        }
                    }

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
                MessageBox.Show("Tous les champs n'ont pas été remplies");
            }
        }
    }
}