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
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;

namespace Projet_Atlantik
{
    public partial class ajoutBateau : Form
    {
        public ajoutBateau()
        {
            InitializeComponent();
        }

        private void ajoutBateau_Load(object sender, EventArgs e)
        {
            MySqlConnection maCnx; // ! déclaration avant le bloc Try
            MySqlDataReader jeuEnr = null;
            maCnx = new MySqlConnection("server=localhost;user=root;database=Atlantik;port=3306;password=postgresql");
            string requête;
            try
            {
                maCnx.Open(); // on se connecte
                Label lbl;
                TextBox tbx;
                int i = 1;
                requête = "Select * from categorie;";
                var maCde = new MySqlCommand(requête, maCnx);
                jeuEnr = maCde.ExecuteReader();
                while (jeuEnr.Read())
                {
                    lbl = new Label();
                    lbl.Text = (string)jeuEnr["lettrecategorie"] + " (" + (string)jeuEnr["libelle"] + ") :";
                    lbl.Location = new Point(15, i * 35);
                    lbl.AutoSize = true;
                    groupBoxBateau.Controls.Add(lbl);
                    tbx = new TextBox();
                    tbx.Location = new Point(115, i * 35);
                    tbx.Name = "textBox";
                    tbx.Tag = (string)jeuEnr["lettrecategorie"];
                    groupBoxBateau.Controls.Add(tbx);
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

        private void buttonAjouter_Click(object sender, EventArgs e)
        {
            bool error = false;
            var objetRegEx = new Regex("^[0-9]*$");
            foreach (Control c in groupBoxBateau.Controls)
            {
                var résultatTestControls = objetRegEx.Match(c.Text);
                if (c.Name == "textBox" && (!résultatTestControls.Success || c.Text == ""))
                {
                    errorProvider.SetError(c, "Champ invalide");
                    error = true;
                }
            }
            var objetRegEx2 = new Regex("^[a-zA-Zéèêëçàâôù ûïî]*$");
            var résultatTestBateau = objetRegEx2.Match(textBoxBateau.Text);
            if (error == false && résultatTestBateau.Success && textBoxBateau.Text != "")
            {
                MySqlConnection maCnx; // ! déclaration avant le bloc Try
                maCnx = new MySqlConnection("server=localhost;user=root;database=Atlantik;port=3306;password=postgresql");
                string requête;
                string nomBateau = textBoxBateau.Text;
                int noBateau = 0;
                try
                {
                    maCnx.Open(); // on se connecte
                    requête = "Insert into Bateau (nom) values (@nom);";
                    var maCde = new MySqlCommand(requête, maCnx);
                    maCde.Parameters.AddWithValue("@nom", nomBateau);
                    maCde.ExecuteNonQuery();
                    noBateau = int.Parse(maCde.LastInsertedId.ToString());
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
                    int nbLigneAffectées = 0;
                    maCnx.Open(); // on se connecte
                    requête = "Insert into contenir (lettrecategorie, nobateau, capacitemax) values (@lettrecategorie, @nobateau, @capacitemax);";
                    foreach (Control c in groupBoxBateau.Controls)
                    {
                        if (c.Name == "textBox")
                        {
                            string lettreCategorie = c.Tag.ToString();
                            double capaciteMax = double.Parse(c.Text);
                            var maCde = new MySqlCommand(requête, maCnx);
                            maCde.Parameters.AddWithValue("@lettrecategorie", lettreCategorie);
                            maCde.Parameters.AddWithValue("@nobateau", noBateau);
                            maCde.Parameters.AddWithValue("@capacitemax", capaciteMax);
                            nbLigneAffectées += 1;
                            maCde.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Nombre de ligne affectée(s) : " + nbLigneAffectées.ToString() + "\nN° du bateau assigné : " + noBateau.ToString());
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
