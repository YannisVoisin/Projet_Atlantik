using MySql.Data.MySqlClient;
using Mysqlx;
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
    public partial class affReservation : Form
    {
        public affReservation()
        {
            InitializeComponent();
        }

        private void affReservation_Load(object sender, EventArgs e)
        {
            MySqlConnection maCnx; // ! déclaration avant le bloc Try
            MySqlDataReader jeuEnr = null;
            maCnx = new MySqlConnection("server=localhost;user=root;database=Atlantik;port=3306;password=postgresql");
            string requête;
            try
            {
                maCnx.Open(); // on se connecte
                requête = "Select * from client;";
                var maCde = new MySqlCommand(requête, maCnx);
                jeuEnr = maCde.ExecuteReader();
                while (jeuEnr.Read())
                {
                    Client c = new Client((int)jeuEnr["noclient"], (string)jeuEnr["nom"], (string)jeuEnr["prenom"]);
                    comboBoxClient.Items.Add(c);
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
            listViewReservation.View = View.Details;
            listViewReservation.GridLines = true;
            listViewReservation.FullRowSelect = true;
            listViewReservation.Columns.Add("N° Reservation", 80);
            listViewReservation.Columns.Add("Liaison", 100);
            listViewReservation.Columns.Add("n° Traversée", 80);
            listViewReservation.Columns.Add("Date départ", 120);
        }

        private void comboBoxClient_SelectedIndexChanged(object sender, EventArgs e)
        {
            listViewReservation.Items.Clear();
            MySqlConnection maCnx; // ! déclaration avant le bloc Try
            MySqlDataReader jeuEnr = null;
            maCnx = new MySqlConnection("server=localhost;user=root;database=Atlantik;port=3306;password=postgresql");
            string requête;
            try
            {
                string nomClient =((Client)comboBoxClient.SelectedItem).GetNom();
                maCnx.Open(); // on se connecte
                requête = "select r.noreservation, p1.nom As 'port1', p2.nom As 'port2', t.notraversee, t.dateheuredepart from client c inner join reservation r on (c.noclient = r.noclient) Inner join traversee t on (r.notraversee = t.notraversee) inner join liaison l on (t.noliaison = l.noliaison) Inner join port p1 on (l.noport_depart = p1.noport) inner join port p2 on (l.noport_arrivee = p2.noport) where c.nom = @nom ;";
                var maCde = new MySqlCommand(requête, maCnx);
                maCde.Parameters.AddWithValue("@nom", nomClient);
                jeuEnr = maCde.ExecuteReader();
                var tabItem = new string[4];
                ListViewItem unItem;
                while (jeuEnr.Read())
                {
                    tabItem[0] = ((int)jeuEnr["noreservation"]).ToString();
                    tabItem[1] = (string)jeuEnr["port1"] + (string)jeuEnr["port2"];
                    tabItem[2] = ((int)jeuEnr["notraversee"]).ToString();
                    tabItem[3] = ((DateTime)jeuEnr["dateheuredepart"]).ToString();
                    unItem = new ListViewItem(tabItem); // Création ligne
                    listViewReservation.Items.Add(unItem);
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


        private void listViewReservation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewReservation.SelectedItems.Count != 0) 
            {
                MySqlConnection maCnx; // ! déclaration avant le bloc Try
                MySqlDataReader jeuEnr = null;
                maCnx = new MySqlConnection("server=localhost;user=root;database=Atlantik;port=3306;password=postgresql");
                string requête;
                try
                {
                    int noReservation = int.Parse(listViewReservation.SelectedItems[0].SubItems[0].Text);
                    maCnx.Open(); // on se connecte
                    Label lbl1;
                    Label lbl2;
                    int i = 1;
                    requête = "select * from enregistrer e inner join type t on (e.notype = t.notype) inner join reservation r on (e.noreservation = r.noreservation) where e.notype = t.notype and e.lettrecategorie = t.lettrecategorie and e.noreservation = @noreservation;";
                    var maCde = new MySqlCommand(requête, maCnx);
                    maCde.Parameters.AddWithValue("@noreservation", noReservation);
                    jeuEnr = maCde.ExecuteReader();
                    while (jeuEnr.Read())
                    {
                        lbl1 = new Label();
                        lbl1.Text = (string)jeuEnr["libelle"] + " :";
                        lbl1.Location = new Point(15, i * 25);
                        lbl1.AutoSize = true;
                        groupBoxReservation.Controls.Add(lbl1);
                        lbl2 = new Label();
                        lbl2.Text = jeuEnr["quantitereservee"].ToString();
                        lbl2.Location = new Point(155, i * 25);
                        lbl2.AutoSize = true;
                        groupBoxReservation.Controls.Add(lbl2);
                        i += 1;
                    }
                    Label lbl3;
                    Label lbl4;
                    lbl3 = new Label();
                    lbl3.Text = "Montant Totale :";
                    lbl3.Location = new Point(15, i * 25);
                    lbl3.AutoSize = true;
                    lbl4 = new Label();
                    lbl4.Text = "Mode de règlement :";
                    lbl4.Location = new Point(15, (i + 1) * 25);
                    lbl4.AutoSize = true;
                    Label lbl5;
                    Label lbl6;
                    lbl5 = new Label();
                    lbl5.Text = jeuEnr["montanttotal"].ToString();
                    lbl5.Location = new Point(155, i * 25);
                    lbl5.AutoSize = true;
                    lbl6 = new Label();
                    lbl6.Text = jeuEnr["modereglement"].ToString();
                    lbl6.Location = new Point(155, (i + 1) * 25);
                    lbl6.AutoSize = true;
                    groupBoxReservation.Controls.Add(lbl3);
                    groupBoxReservation.Controls.Add(lbl4);
                    groupBoxReservation.Controls.Add(lbl5);
                    groupBoxReservation.Controls.Add(lbl6);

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
}
