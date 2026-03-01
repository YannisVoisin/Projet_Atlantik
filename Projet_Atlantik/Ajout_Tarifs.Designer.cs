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
            this.listBoxSecteurs = new System.Windows.Forms.ListBox();
            this.labelSecteur = new System.Windows.Forms.Label();
            this.labelLiaison = new System.Windows.Forms.Label();
            this.comboBoxLiaison = new System.Windows.Forms.ComboBox();
            this.labelPeriode = new System.Windows.Forms.Label();
            this.comboBoxPeriode = new System.Windows.Forms.ComboBox();
            this.buttonAjouter = new System.Windows.Forms.Button();
            this.groupBoxTarifs = new System.Windows.Forms.GroupBox();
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
            this.labelPeriode.Location = new System.Drawing.Point(9, 370);
            this.labelPeriode.Name = "labelPeriode";
            this.labelPeriode.Size = new System.Drawing.Size(61, 16);
            this.labelPeriode.TabIndex = 9;
            this.labelPeriode.Text = "Période :";
            // 
            // comboBoxPeriode
            // 
            this.comboBoxPeriode.FormattingEnabled = true;
            this.comboBoxPeriode.Location = new System.Drawing.Point(108, 367);
            this.comboBoxPeriode.Name = "comboBoxPeriode";
            this.comboBoxPeriode.Size = new System.Drawing.Size(240, 24);
            this.comboBoxPeriode.TabIndex = 10;
            // 
            // buttonAjouter
            // 
            this.buttonAjouter.Location = new System.Drawing.Point(468, 370);
            this.buttonAjouter.Name = "buttonAjouter";
            this.buttonAjouter.Size = new System.Drawing.Size(109, 23);
            this.buttonAjouter.TabIndex = 11;
            this.buttonAjouter.Text = "Ajouter";
            this.buttonAjouter.UseVisualStyleBackColor = true;
            // 
            // groupBoxTarifs
            // 
            this.groupBoxTarifs.Location = new System.Drawing.Point(259, 12);
            this.groupBoxTarifs.Name = "groupBoxTarifs";
            this.groupBoxTarifs.Size = new System.Drawing.Size(261, 289);
            this.groupBoxTarifs.TabIndex = 12;
            this.groupBoxTarifs.TabStop = false;
            this.groupBoxTarifs.Text = "Tarifs par Catégorie-Type";
            // 
            // ajoutTarifs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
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
    }
}