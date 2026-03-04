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
    public partial class modBateau : Form
    {
        public modBateau()
        {
            InitializeComponent();
        }

        private void modBateau_Load(object sender, EventArgs e)
        {
            MySqlConnection maCnx; // ! déclaration avant le bloc Try
            MySqlDataReader jeuEnr = null;
            maCnx = new MySqlConnection("server=localhost;user=root;database=Atlantik;port=3306;password=postgresql");
            string requête;
            try
            {
                maCnx.Open(); // on se connecte
                requête = "select * from bateau;";
                var maCde = new MySqlCommand(requête, maCnx);
                jeuEnr = maCde.ExecuteReader();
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

        private void comboBoxBateau_SelectedIndexChanged(object sender, EventArgs e)
        {
            MySqlConnection maCnx; // ! déclaration avant le bloc Try
            MySqlDataReader jeuEnr = null;
            maCnx = new MySqlConnection("server=localhost;user=root;database=Atlantik;port=3306;password=postgresql");
            string requête;
            groupBoxBateau.Controls.Clear();
            try
            {
                maCnx.Open(); // on se connecte
                Label lbl;
                TextBox tbx;
                int noBateau = ((Bateau)comboBoxBateau.SelectedItem).GetNoBateau();
                int i = 1;
                requête = "select * from categorie ca inner join contenir co on (ca.lettrecategorie = co.lettrecategorie) where nobateau = @nobateau;";
                var maCde = new MySqlCommand(requête, maCnx);
                maCde.Parameters.AddWithValue("@nobateau", noBateau);
                jeuEnr = maCde.ExecuteReader();
                while (jeuEnr.Read())
                {
                    Contenir c = new Contenir((int)jeuEnr["capacitemax"], (int)jeuEnr["nobateau"], (string)jeuEnr["lettrecategorie"], (string)jeuEnr["libelle"]);
                    lbl = new Label();
                    lbl.Text = c.ToString();
                    lbl.Location = new Point(15, i * 35);
                    lbl.Size = new Size(100, 16);
                    groupBoxBateau.Controls.Add(lbl);
                    tbx = new TextBox();
                    tbx.Location = new Point(115, i * 35);
                    tbx.Name = "textBox";
                    tbx.Tag = c.GetLettreCategorie();
                    tbx.Text = c.GetCapaciteMax().ToString();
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

        private void buttonModifier_Click(object sender, EventArgs e)
        {
            MySqlConnection maCnx; // ! déclaration avant le bloc Try
            maCnx = new MySqlConnection("server=localhost;user=root;database=Atlantik;port=3306;password=postgresql");
            string requête;
            try
            {
                int noBateau = ((Bateau)comboBoxBateau.SelectedItem).GetNoBateau();
                int nbLigneAffectées = 0;
                maCnx.Open(); // on se connecte
                requête = "Update contenir set capacitemax = @capacitemax where nobateau = @nobateau and lettrecategorie = @lettrecategorie;";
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

                MessageBox.Show("Nombre de ligne modifiés(s) : " + nbLigneAffectées.ToString() + "\nN° du bateau concerné : " + noBateau.ToString());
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
