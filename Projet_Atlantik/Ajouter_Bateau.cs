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
                    Categorie c = new Categorie((string)jeuEnr["lettrecategorie"], (string)jeuEnr["libelle"]);
                    lbl = new Label();
                    lbl.Text = c.ToString();
                    lbl.Location = new Point(15, i * 35);
                    lbl.Size = new Size(100, 16);
                    groupBoxBateau.Controls.Add(lbl);
                    tbx = new TextBox();
                    tbx.Location = new Point(115, i * 35);
                    tbx.Name = "textBox";
                    tbx.Tag = c.GetLettreCategorie();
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
            MySqlConnection maCnx; // ! déclaration avant le bloc Try
            MySqlDataReader jeuEnr = null;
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
                requête = "Select * from bateau where nom = @nom";
                var maCde = new MySqlCommand(requête, maCnx);
                maCde.Parameters.AddWithValue("@nom", nomBateau);
                jeuEnr = maCde.ExecuteReader();
                while (jeuEnr.Read())
                {
                    noBateau = (int)jeuEnr["nobateau"];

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
    }
}
