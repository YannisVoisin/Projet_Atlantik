namespace Projet_Atlantik
{
    partial class affTraversees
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
            this.comboBoxLiaison = new System.Windows.Forms.ComboBox();
            this.labelLiaison = new System.Windows.Forms.Label();
            this.listBoxSecteurs = new System.Windows.Forms.ListBox();
            this.labelSecteur = new System.Windows.Forms.Label();
            this.listViewTraversees = new System.Windows.Forms.ListView();
            this.labelDate = new System.Windows.Forms.Label();
            this.dateJour = new System.Windows.Forms.DateTimePicker();
            this.buttonAffTraversees = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // comboBoxLiaison
            // 
            this.comboBoxLiaison.FormattingEnabled = true;
            this.comboBoxLiaison.Location = new System.Drawing.Point(12, 315);
            this.comboBoxLiaison.Name = "comboBoxLiaison";
            this.comboBoxLiaison.Size = new System.Drawing.Size(137, 24);
            this.comboBoxLiaison.TabIndex = 12;
            // 
            // labelLiaison
            // 
            this.labelLiaison.AutoSize = true;
            this.labelLiaison.Location = new System.Drawing.Point(9, 287);
            this.labelLiaison.Name = "labelLiaison";
            this.labelLiaison.Size = new System.Drawing.Size(56, 16);
            this.labelLiaison.TabIndex = 11;
            this.labelLiaison.Text = "Liaison :";
            // 
            // listBoxSecteurs
            // 
            this.listBoxSecteurs.FormattingEnabled = true;
            this.listBoxSecteurs.ItemHeight = 16;
            this.listBoxSecteurs.Location = new System.Drawing.Point(12, 38);
            this.listBoxSecteurs.Name = "listBoxSecteurs";
            this.listBoxSecteurs.Size = new System.Drawing.Size(120, 228);
            this.listBoxSecteurs.TabIndex = 10;
            this.listBoxSecteurs.SelectedIndexChanged += new System.EventHandler(this.listBoxSecteurs_SelectedIndexChanged);
            // 
            // labelSecteur
            // 
            this.labelSecteur.AutoSize = true;
            this.labelSecteur.Location = new System.Drawing.Point(9, 11);
            this.labelSecteur.Name = "labelSecteur";
            this.labelSecteur.Size = new System.Drawing.Size(66, 16);
            this.labelSecteur.TabIndex = 9;
            this.labelSecteur.Text = "Secteurs :";
            // 
            // listViewTraversees
            // 
            this.listViewTraversees.HideSelection = false;
            this.listViewTraversees.Location = new System.Drawing.Point(192, 188);
            this.listViewTraversees.Name = "listViewTraversees";
            this.listViewTraversees.Size = new System.Drawing.Size(489, 227);
            this.listViewTraversees.TabIndex = 13;
            this.listViewTraversees.UseCompatibleStateImageBehavior = false;
            // 
            // labelDate
            // 
            this.labelDate.AutoSize = true;
            this.labelDate.Location = new System.Drawing.Point(292, 38);
            this.labelDate.Name = "labelDate";
            this.labelDate.Size = new System.Drawing.Size(186, 16);
            this.labelDate.TabIndex = 14;
            this.labelDate.Text = "Date (par défaut date du jour) :";
            // 
            // dateJour
            // 
            this.dateJour.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateJour.Location = new System.Drawing.Point(499, 38);
            this.dateJour.Name = "dateJour";
            this.dateJour.Size = new System.Drawing.Size(95, 22);
            this.dateJour.TabIndex = 15;
            // 
            // buttonAffTraversees
            // 
            this.buttonAffTraversees.Location = new System.Drawing.Point(348, 111);
            this.buttonAffTraversees.Name = "buttonAffTraversees";
            this.buttonAffTraversees.Size = new System.Drawing.Size(168, 23);
            this.buttonAffTraversees.TabIndex = 16;
            this.buttonAffTraversees.Text = "Afficher les traversées";
            this.buttonAffTraversees.UseVisualStyleBackColor = true;
            this.buttonAffTraversees.Click += new System.EventHandler(this.buttonAffTraversees_Click);
            // 
            // affTraversees
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 427);
            this.Controls.Add(this.buttonAffTraversees);
            this.Controls.Add(this.dateJour);
            this.Controls.Add(this.labelDate);
            this.Controls.Add(this.listViewTraversees);
            this.Controls.Add(this.comboBoxLiaison);
            this.Controls.Add(this.labelLiaison);
            this.Controls.Add(this.listBoxSecteurs);
            this.Controls.Add(this.labelSecteur);
            this.Name = "affTraversees";
            this.Text = "Afficher les traversées pour une liaison et une date donnée avec places restantes" +
    " par catégorie";
            this.Load += new System.EventHandler(this.affTraversees_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxLiaison;
        private System.Windows.Forms.Label labelLiaison;
        private System.Windows.Forms.ListBox listBoxSecteurs;
        private System.Windows.Forms.Label labelSecteur;
        private System.Windows.Forms.ListView listViewTraversees;
        private System.Windows.Forms.Label labelDate;
        private System.Windows.Forms.DateTimePicker dateJour;
        private System.Windows.Forms.Button buttonAffTraversees;
    }
}