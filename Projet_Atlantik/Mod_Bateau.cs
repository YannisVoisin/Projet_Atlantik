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
                    lbl = new Label();
                    lbl.Text = (string)jeuEnr["lettrecategorie"] + " (" + (string)jeuEnr["libelle"] + ") :";
                    lbl.Location = new Point(15, i * 35);
                    lbl.AutoSize = true;
                    groupBoxBateau.Controls.Add(lbl);
                    tbx = new TextBox();
                    tbx.Location = new Point(115, i * 35);
                    tbx.Tag = (string)jeuEnr["lettrecategorie"];
                    tbx.Text = jeuEnr["capacitemax"].ToString();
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

        private void buttonModifier_Click(object sender, EventArgs e)
        {
            bool error = false;
            var objetRegEx = new Regex("^[0-9]*$");
            foreach (Control c in groupBoxBateau.Controls)
            {
                var résultatTestControls = objetRegEx.Match(c.Text);
                if (c is TextBox && (!résultatTestControls.Success || c.Text == ""))
                {
                    errorProvider.SetError(c, "Champ invalide");
                    error = true;
                }
            }
            if (error == false && comboBoxBateau.SelectedItem != null)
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
            else
            {
                MessageBox.Show("Tous les champs n'ont pas été remplies ou sont incorrects.");
            }
        }
    }
}
