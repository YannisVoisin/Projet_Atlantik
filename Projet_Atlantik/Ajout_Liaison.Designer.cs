namespace Projet_Atlantik
{
    partial class ajoutLiaison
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
            this.labelSecteur = new System.Windows.Forms.Label();
            this.labelDepart = new System.Windows.Forms.Label();
            this.labelArrivee = new System.Windows.Forms.Label();
            this.labelDistance = new System.Windows.Forms.Label();
            this.listBoxSecteurs = new System.Windows.Forms.ListBox();
            this.comboBoxDepart = new System.Windows.Forms.ComboBox();
            this.comboBoxArrivee = new System.Windows.Forms.ComboBox();
            this.textBoxDistance = new System.Windows.Forms.TextBox();
            this.buttonAjoutLiaison = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // labelSecteur
            // 
            this.labelSecteur.AutoSize = true;
            this.labelSecteur.Location = new System.Drawing.Point(13, 13);
            this.labelSecteur.Name = "labelSecteur";
            this.labelSecteur.Size = new System.Drawing.Size(66, 16);
            this.labelSecteur.TabIndex = 0;
            this.labelSecteur.Text = "Secteurs :";
            // 
            // labelDepart
            // 
            this.labelDepart.AutoSize = true;
            this.labelDepart.Location = new System.Drawing.Point(182, 40);
            this.labelDepart.Name = "labelDepart";
            this.labelDepart.Size = new System.Drawing.Size(54, 16);
            this.labelDepart.TabIndex = 1;
            this.labelDepart.Text = "Départ :";
            // 
            // labelArrivee
            // 
            this.labelArrivee.AutoSize = true;
            this.labelArrivee.Location = new System.Drawing.Point(394, 40);
            this.labelArrivee.Name = "labelArrivee";
            this.labelArrivee.Size = new System.Drawing.Size(56, 16);
            this.labelArrivee.TabIndex = 2;
            this.labelArrivee.Text = "Arrivée :";
            // 
            // labelDistance
            // 
            this.labelDistance.AutoSize = true;
            this.labelDistance.Location = new System.Drawing.Point(394, 146);
            this.labelDistance.Name = "labelDistance";
            this.labelDistance.Size = new System.Drawing.Size(66, 16);
            this.labelDistance.TabIndex = 3;
            this.labelDistance.Text = "Distance :";
            // 
            // listBoxSecteurs
            // 
            this.listBoxSecteurs.FormattingEnabled = true;
            this.listBoxSecteurs.ItemHeight = 16;
            this.listBoxSecteurs.Location = new System.Drawing.Point(16, 40);
            this.listBoxSecteurs.Name = "listBoxSecteurs";
            this.listBoxSecteurs.Size = new System.Drawing.Size(120, 228);
            this.listBoxSecteurs.TabIndex = 4;
            // 
            // comboBoxDepart
            // 
            this.comboBoxDepart.FormattingEnabled = true;
            this.comboBoxDepart.Location = new System.Drawing.Point(243, 40);
            this.comboBoxDepart.Name = "comboBoxDepart";
            this.comboBoxDepart.Size = new System.Drawing.Size(96, 24);
            this.comboBoxDepart.TabIndex = 5;
            // 
            // comboBoxArrivee
            // 
            this.comboBoxArrivee.FormattingEnabled = true;
            this.comboBoxArrivee.Location = new System.Drawing.Point(456, 40);
            this.comboBoxArrivee.Name = "comboBoxArrivee";
            this.comboBoxArrivee.Size = new System.Drawing.Size(96, 24);
            this.comboBoxArrivee.TabIndex = 6;
            // 
            // textBoxDistance
            // 
            this.textBoxDistance.Location = new System.Drawing.Point(467, 146);
            this.textBoxDistance.Name = "textBoxDistance";
            this.textBoxDistance.Size = new System.Drawing.Size(85, 22);
            this.textBoxDistance.TabIndex = 7;
            this.textBoxDistance.Validating += new System.ComponentModel.CancelEventHandler(this.textBoxDistance_Validating);
            // 
            // buttonAjoutLiaison
            // 
            this.buttonAjoutLiaison.Location = new System.Drawing.Point(467, 223);
            this.buttonAjoutLiaison.Name = "buttonAjoutLiaison";
            this.buttonAjoutLiaison.Size = new System.Drawing.Size(85, 23);
            this.buttonAjoutLiaison.TabIndex = 8;
            this.buttonAjoutLiaison.Text = "Ajouter";
            this.buttonAjoutLiaison.UseVisualStyleBackColor = true;
            this.buttonAjoutLiaison.Click += new System.EventHandler(this.buttonAjoutLiaison_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // ajoutLiaison
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(588, 282);
            this.Controls.Add(this.buttonAjoutLiaison);
            this.Controls.Add(this.textBoxDistance);
            this.Controls.Add(this.comboBoxArrivee);
            this.Controls.Add(this.comboBoxDepart);
            this.Controls.Add(this.listBoxSecteurs);
            this.Controls.Add(this.labelDistance);
            this.Controls.Add(this.labelArrivee);
            this.Controls.Add(this.labelDepart);
            this.Controls.Add(this.labelSecteur);
            this.Name = "ajoutLiaison";
            this.Text = "Ajouter une liaison";
            this.Load += new System.EventHandler(this.ajoutLiaison_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelSecteur;
        private System.Windows.Forms.Label labelDepart;
        private System.Windows.Forms.Label labelArrivee;
        private System.Windows.Forms.Label labelDistance;
        private System.Windows.Forms.ListBox listBoxSecteurs;
        private System.Windows.Forms.ComboBox comboBoxDepart;
        private System.Windows.Forms.ComboBox comboBoxArrivee;
        private System.Windows.Forms.TextBox textBoxDistance;
        private System.Windows.Forms.Button buttonAjoutLiaison;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}