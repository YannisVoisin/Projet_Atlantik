namespace Projet_Atlantik
{
    partial class ajoutTarifs
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.listBoxSecteurs = new System.Windows.Forms.ListBox();
            this.labelSecteur = new System.Windows.Forms.Label();
            this.labelLiaison = new System.Windows.Forms.Label();
            this.comboBoxLiaison = new System.Windows.Forms.ComboBox();
            this.labelPeriode = new System.Windows.Forms.Label();
            this.comboBoxPeriode = new System.Windows.Forms.ComboBox();
            this.buttonAjouter = new System.Windows.Forms.Button();
            this.groupBoxTarifs = new System.Windows.Forms.GroupBox();
            this.labelTarif = new System.Windows.Forms.Label();
            this.labelCategorie = new System.Windows.Forms.Label();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.groupBoxTarifs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // listBoxSecteurs
            // 
            this.listBoxSecteurs.FormattingEnabled = true;
            this.listBoxSecteurs.ItemHeight = 16;
            this.listBoxSecteurs.Location = new System.Drawing.Point(12, 36);
            this.listBoxSecteurs.Name = "listBoxSecteurs";
            this.listBoxSecteurs.Size = new System.Drawing.Size(120, 228);
            this.listBoxSecteurs.TabIndex = 6;
            this.listBoxSecteurs.SelectedIndexChanged += new System.EventHandler(this.listBoxSecteurs_SelectedIndexChanged);
            // 
            // labelSecteur
            // 
            this.labelSecteur.AutoSize = true;
            this.labelSecteur.Location = new System.Drawing.Point(9, 9);
            this.labelSecteur.Name = "labelSecteur";
            this.labelSecteur.Size = new System.Drawing.Size(66, 16);
            this.labelSecteur.TabIndex = 5;
            this.labelSecteur.Text = "Secteurs :";
            // 
            // labelLiaison
            // 
            this.labelLiaison.AutoSize = true;
            this.labelLiaison.Location = new System.Drawing.Point(9, 285);
            this.labelLiaison.Name = "labelLiaison";
            this.labelLiaison.Size = new System.Drawing.Size(56, 16);
            this.labelLiaison.TabIndex = 7;
            this.labelLiaison.Text = "Liaison :";
            // 
            // comboBoxLiaison
            // 
            this.comboBoxLiaison.FormattingEnabled = true;
            this.comboBoxLiaison.Location = new System.Drawing.Point(12, 313);
            this.comboBoxLiaison.Name = "comboBoxLiaison";
            this.comboBoxLiaison.Size = new System.Drawing.Size(137, 24);
            this.comboBoxLiaison.TabIndex = 8;
            // 
            // labelPeriode
            // 
            this.labelPeriode.AutoSize = true;
            this.labelPeriode.Location = new System.Drawing.Point(11, 390);
            this.labelPeriode.Name = "labelPeriode";
            this.labelPeriode.Size = new System.Drawing.Size(61, 16);
            this.labelPeriode.TabIndex = 9;
            this.labelPeriode.Text = "Période :";
            // 
            // comboBoxPeriode
            // 
            this.comboBoxPeriode.FormattingEnabled = true;
            this.comboBoxPeriode.Location = new System.Drawing.Point(110, 387);
            this.comboBoxPeriode.Name = "comboBoxPeriode";
            this.comboBoxPeriode.Size = new System.Drawing.Size(240, 24);
            this.comboBoxPeriode.TabIndex = 10;
            // 
            // buttonAjouter
            // 
            this.buttonAjouter.Location = new System.Drawing.Point(446, 390);
            this.buttonAjouter.Name = "buttonAjouter";
            this.buttonAjouter.Size = new System.Drawing.Size(109, 23);
            this.buttonAjouter.TabIndex = 11;
            this.buttonAjouter.Text = "Ajouter";
            this.buttonAjouter.UseVisualStyleBackColor = true;
            this.buttonAjouter.Click += new System.EventHandler(this.buttonAjouter_Click);
            // 
            // groupBoxTarifs
            // 
            this.groupBoxTarifs.Controls.Add(this.labelTarif);
            this.groupBoxTarifs.Controls.Add(this.labelCategorie);
            this.groupBoxTarifs.Location = new System.Drawing.Point(189, 12);
            this.groupBoxTarifs.Name = "groupBoxTarifs";
            this.groupBoxTarifs.Size = new System.Drawing.Size(366, 325);
            this.groupBoxTarifs.TabIndex = 12;
            this.groupBoxTarifs.TabStop = false;
            this.groupBoxTarifs.Text = "Tarifs par Catégorie-Type";
            // 
            // labelTarif
            // 
            this.labelTarif.AutoSize = true;
            this.labelTarif.Location = new System.Drawing.Point(200, 25);
            this.labelTarif.Name = "labelTarif";
            this.labelTarif.Size = new System.Drawing.Size(34, 16);
            this.labelTarif.TabIndex = 1;
            this.labelTarif.Text = "Tarif";
            // 
            // labelCategorie
            // 
            this.labelCategorie.AutoSize = true;
            this.labelCategorie.Location = new System.Drawing.Point(15, 25);
            this.labelCategorie.Name = "labelCategorie";
            this.labelCategorie.Size = new System.Drawing.Size(108, 16);
            this.labelCategorie.TabIndex = 0;
            this.labelCategorie.Text = "Catégorie - Type";
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // ajoutTarifs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(579, 450);
            this.Controls.Add(this.groupBoxTarifs);
            this.Controls.Add(this.buttonAjouter);
            this.Controls.Add(this.comboBoxPeriode);
            this.Controls.Add(this.labelPeriode);
            this.Controls.Add(this.comboBoxLiaison);
            this.Controls.Add(this.labelLiaison);
            this.Controls.Add(this.listBoxSecteurs);
            this.Controls.Add(this.labelSecteur);
            this.Name = "ajoutTarifs";
            this.Text = "Ajouter les tarifs pour une liaison et une période";
            this.Load += new System.EventHandler(this.AjoutTarifs_Load);
            this.groupBoxTarifs.ResumeLayout(false);
            this.groupBoxTarifs.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxSecteurs;
        private System.Windows.Forms.Label labelSecteur;
        private System.Windows.Forms.Label labelLiaison;
        private System.Windows.Forms.ComboBox comboBoxLiaison;
        private System.Windows.Forms.Label labelPeriode;
        private System.Windows.Forms.ComboBox comboBoxPeriode;
        private System.Windows.Forms.Button buttonAjouter;
        private System.Windows.Forms.GroupBox groupBoxTarifs;
        private System.Windows.Forms.Label labelCategorie;
        private System.Windows.Forms.Label labelTarif;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}