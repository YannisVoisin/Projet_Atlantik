using MySql.Data.MySqlClient;
using Mysqlx;
using Org.BouncyCastle.Asn1.Crmf;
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
                    tbx.Tag = (string)jeuEnr["lettrecategorie"];
                    tbx.Validating += TbxValidating;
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

        private void TbxValidating(object sender, CancelEventArgs e)
        {
            var objetRegEx = new Regex("^[0-9]*$");
            var résultatTestControls = objetRegEx.Match(((TextBox)(sender)).Text);
            if (((TextBox)(sender)) is TextBox && (!résultatTestControls.Success || ((TextBox)(sender)).Text == ""))
            {
                ((TextBox)(sender)).BackColor = Color.Red;
                e.Cancel = true;
                errorProvider.SetError(((TextBox)(sender)), "Champ invalide");
            }
            else
            {
                ((TextBox)(sender)).BackColor = Color.Green;
                errorProvider.Clear();
                e.Cancel = false;
            }
        }

        private void buttonAjouter_Click(object sender, EventArgs e)
        {
            bool error = false;
            foreach (Control c in groupBoxBateau.Controls)
            {
                if (c.Text == "")
                {
                    error = true;
                }
            }
            if (error == false && textBoxBateau != null) 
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
                        if (c is TextBox)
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
                MessageBox.Show("Tous les champs n'ont pas été remplies !");
            }
        }

        private void textBoxBateau_Validating(object sender, CancelEventArgs e)
        {
            var objetRegEx = new Regex("^[a-zA-Zéèêëçàâôù ûïî]*$");
            var résultatTest = objetRegEx.Match(textBoxBateau.Text);
            if (!résultatTest.Success || textBoxBateau.Text == "")
            {
                textBoxBateau.BackColor = Color.Red;
                e.Cancel = true;
                errorProvider.SetError(textBoxBateau, "Nom invalide");
            }
            else
            {
                textBoxBateau.BackColor = Color.Green;
                errorProvider.Clear();
                e.Cancel = false;
            }
        }
    }
}
