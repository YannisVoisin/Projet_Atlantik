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
    public partial class modSite : Form
    {
        public modSite()
        {
            InitializeComponent();
        }

        private void modSite_Load(object sender, EventArgs e)
        {
            MySqlConnection maCnx; // ! déclaration avant le bloc Try
            MySqlDataReader jeuEnr = null;
            maCnx = new MySqlConnection("server=localhost;user=root;database=Atlantik;port=3306;password=postgresql");
            string requête;
            try
            {
                maCnx.Open(); // on se connecte
                requête = "Select * from parametres;";
                var maCde = new MySqlCommand(requête, maCnx);
                jeuEnr = maCde.ExecuteReader();
                while (jeuEnr.Read())
                {
                    textBoxSite.Text = jeuEnr["site_pb"].ToString();
                    textBoxRang.Text = jeuEnr["rang_pb"].ToString();
                    textBoxIdentifiant.Text = jeuEnr["identifiant_pb"].ToString();
                    textBoxHMAC.Text = jeuEnr["clehmac_pb"].ToString();
                    checkBoxProduction.Checked = (bool)jeuEnr["enproduction"];
                    textBoxMel.Text = jeuEnr["melsite"].ToString();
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
            foreach (Control c in groupBoxSite.Controls)
            {
                c.Validating += TbxValidating;
            }
        }

        private void TbxValidating(object sender, CancelEventArgs e)
        {
            var objetRegEx = new Regex("^[0-9]*$");
            var objetRegEx2 = new Regex("^[a-zA-Z-0-9]*$");
            var résultatTest = objetRegEx.Match(((TextBox)(sender)).Text);
            var résultatTestHMAC = objetRegEx2.Match(((TextBox)(sender)).Text);
            if (((TextBox)(sender)).Name == "textBoxHMAC" && ((TextBox)(sender)) is TextBox && !résultatTestHMAC.Success)
            {
                ((TextBox)(sender)).BackColor = Color.Red;
                errorProvider.SetError(((TextBox)(sender)), "Champ invalide");
            }
            else if (((TextBox)(sender)).Name != "textBoxHMAC" && ((TextBox)(sender)) is TextBox && !résultatTest.Success)
            {
                ((TextBox)(sender)).BackColor = Color.Red;
                errorProvider.SetError(((TextBox)(sender)), "Champ invalide");

            }
            else
            {
                ((TextBox)(sender)).BackColor = Color.Green;
                errorProvider.Clear();
            }
        }

        private void buttonModifier_Click(object sender, EventArgs e)
        {
            bool error = false;
            foreach (Control c in groupBoxSite.Controls)
            {
                if (c.BackColor == Color.Red) 
                {
                    error = true;
                }
            }
            if (error == false && textBoxMel.BackColor == Color.Green) 
            {
                MySqlConnection maCnx; // ! déclaration avant le bloc Try
                maCnx = new MySqlConnection("server=localhost;user=root;database=Atlantik;port=3306;password=postgresql");
                string requête;
                try
                {
                    int site_pb = int.Parse(textBoxSite.Text);
                    int rang_pb = int.Parse(textBoxRang.Text);
                    string identifiant_pb = textBoxIdentifiant.Text;
                    string clehmac_pb = textBoxHMAC.Text;
                    bool enproduction = checkBoxProduction.Checked;
                    string melsite = textBoxMel.Text;
                    maCnx.Open(); // on se connecte
                    requête = "Update parametres set site_pb = @site_pb, rang_pb = @rang_pb, identifiant_pb = @identifiant_pb, clehmac_pb = @clehmac_pb, enproduction = @enproduction, melsite = @melsite where identifiant_pb = @identifiant_pb ;";
                    var maCde = new MySqlCommand(requête, maCnx);
                    maCde.Parameters.AddWithValue("@site_pb", site_pb);
                    maCde.Parameters.AddWithValue("@rang_pb", rang_pb);
                    maCde.Parameters.AddWithValue("@identifiant_pb", identifiant_pb);
                    maCde.Parameters.AddWithValue("@clehmac_pb", clehmac_pb);
                    maCde.Parameters.AddWithValue("@enproduction", enproduction);
                    maCde.Parameters.AddWithValue("@melsite", melsite);
                    maCde.ExecuteNonQuery();
                    MessageBox.Show("Modification du site effectuer");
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

        private void textBoxMel_Validating(object sender, CancelEventArgs e)
        {
            var objetRegEx = new Regex("^$|^[a-zA-Zéèêëçàâôùûïî.]+@[a-zA-Zéèêëçàâôùûïî.]+$");
            var résultatTest = objetRegEx.Match(((TextBox)(sender)).Text);
            if (((TextBox)(sender)) is TextBox && !résultatTest.Success)
            {
                ((TextBox)(sender)).BackColor = Color.Red;
                errorProvider.SetError(((TextBox)(sender)), "Champ invalide");

            }
            else
            {
                ((TextBox)(sender)).BackColor = Color.Green;
                errorProvider.Clear();
            }
        }
    }
}
