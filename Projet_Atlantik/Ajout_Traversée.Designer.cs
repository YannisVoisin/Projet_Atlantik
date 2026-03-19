namespace Projet_Atlantik
{
    partial class ajoutTraversee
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
            this.comboBoxLiaison = new System.Windows.Forms.ComboBox();
            this.labelLiaison = new System.Windows.Forms.Label();
            this.listBoxSecteurs = new System.Windows.Forms.ListBox();
            this.labelSecteur = new System.Windows.Forms.Label();
            this.labelBateau = new System.Windows.Forms.Label();
            this.labelHeureDepart = new System.Windows.Forms.Label();
            this.labelHeureArrivee = new System.Windows.Forms.Label();
            this.heurDepart = new System.Windows.Forms.DateTimePicker();
            this.heurArrivee = new System.Windows.Forms.DateTimePicker();
            this.dateDepart = new System.Windows.Forms.DateTimePicker();
            this.dateArrivee = new System.Windows.Forms.DateTimePicker();
            this.comboBoxBateau = new System.Windows.Forms.ComboBox();
            this.buttonAjouter = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // comboBoxLiaison
            // 
            this.comboBoxLiaison.FormattingEnabled = true;
            this.comboBoxLiaison.Location = new System.Drawing.Point(12, 316);
            this.comboBoxLiaison.Name = "comboBoxLiaison";
            this.comboBoxLiaison.Size = new System.Drawing.Size(137, 24);
            this.comboBoxLiaison.TabIndex = 12;
            // 
            // labelLiaison
            // 
            this.labelLiaison.AutoSize = true;
            this.labelLiaison.Location = new System.Drawing.Point(9, 288);
            this.labelLiaison.Name = "labelLiaison";
            this.labelLiaison.Size = new System.Drawing.Size(56, 16);
            this.labelLiaison.TabIndex = 11;
            this.labelLiaison.Text = "Liaison :";
            // 
            // listBoxSecteurs
            // 
            this.listBoxSecteurs.FormattingEnabled = true;
            this.listBoxSecteurs.ItemHeight = 16;
            this.listBoxSecteurs.Location = new System.Drawing.Point(12, 39);
            this.listBoxSecteurs.Name = "listBoxSecteurs";
            this.listBoxSecteurs.Size = new System.Drawing.Size(120, 228);
            this.listBoxSecteurs.TabIndex = 10;
            this.listBoxSecteurs.SelectedIndexChanged += new System.EventHandler(this.listBoxSecteurs_SelectedIndexChanged);
            // 
            // labelSecteur
            // 
            this.labelSecteur.AutoSize = true;
            this.labelSecteur.Location = new System.Drawing.Point(9, 12);
            this.labelSecteur.Name = "labelSecteur";
            this.labelSecteur.Size = new System.Drawing.Size(66, 16);
            this.labelSecteur.TabIndex = 9;
            this.labelSecteur.Text = "Secteurs :";
            // 
            // labelBateau
            // 
            this.labelBateau.AutoSize = true;
            this.labelBateau.Location = new System.Drawing.Point(166, 13);
            this.labelBateau.Name = "labelBateau";
            this.labelBateau.Size = new System.Drawing.Size(87, 16);
            this.labelBateau.TabIndex = 13;
            this.labelBateau.Text = "Nom bateau :";
            // 
            // labelHeureDepart
            // 
            this.labelHeureDepart.AutoSize = true;
            this.labelHeureDepart.Location = new System.Drawing.Point(166, 196);
            this.labelHeureDepart.Name = "labelHeureDepart";
            this.labelHeureDepart.Size = new System.Drawing.Size(135, 16);
            this.labelHeureDepart.TabIndex = 14;
            this.labelHeureDepart.Text = "Date et heure départ :";
            // 
            // labelHeureArrivee
            // 
            this.labelHeureArrivee.AutoSize = true;
            this.labelHeureArrivee.Location = new System.Drawing.Point(166, 241);
            this.labelHeureArrivee.Name = "labelHeureArrivee";
            this.labelHeureArrivee.Size = new System.Drawing.Size(138, 16);
            this.labelHeureArrivee.TabIndex = 15;
            this.labelHeureArrivee.Text = "Date et heure arrivée :";
            // 
            // heurDepart
            // 
            this.heurDepart.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.heurDepart.Location = new System.Drawing.Point(319, 196);
            this.heurDepart.Name = "heurDepart";
            this.heurDepart.Size = new System.Drawing.Size(91, 22);
            this.heurDepart.TabIndex = 16;
            this.heurDepart.Validating += new System.ComponentModel.CancelEventHandler(this.heurDepart_Validating);
            // 
            // heurArrivee
            // 
            this.heurArrivee.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.heurArrivee.Location = new System.Drawing.Point(319, 241);
            this.heurArrivee.Name = "heurArrivee";
            this.heurArrivee.Size = new System.Drawing.Size(91, 22);
            this.heurArrivee.TabIndex = 17;
            this.heurArrivee.Validating += new System.ComponentModel.CancelEventHandler(this.heurArrivee_Validating);
            // 
            // dateDepart
            // 
            this.dateDepart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateDepart.Location = new System.Drawing.Point(413, 196);
            this.dateDepart.Name = "dateDepart";
            this.dateDepart.Size = new System.Drawing.Size(92, 22);
            this.dateDepart.TabIndex = 19;
            this.dateDepart.Validating += new System.ComponentModel.CancelEventHandler(this.dateDepart_Validating);
            // 
            // dateArrivee
            // 
            this.dateArrivee.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateArrivee.Location = new System.Drawing.Point(413, 241);
            this.dateArrivee.Name = "dateArrivee";
            this.dateArrivee.Size = new System.Drawing.Size(92, 22);
            this.dateArrivee.TabIndex = 20;
            this.dateArrivee.Validating += new System.ComponentModel.CancelEventHandler(this.dateArrivee_Validating);
            // 
            // comboBoxBateau
            // 
            this.comboBoxBateau.FormattingEnabled = true;
            this.comboBoxBateau.Location = new System.Drawing.Point(307, 13);
            this.comboBoxBateau.Name = "comboBoxBateau";
            this.comboBoxBateau.Size = new System.Drawing.Size(91, 24);
            this.comboBoxBateau.TabIndex = 21;
            // 
            // buttonAjouter
            // 
            this.buttonAjouter.Location = new System.Drawing.Point(372, 317);
            this.buttonAjouter.Name = "buttonAjouter";
            this.buttonAjouter.Size = new System.Drawing.Size(100, 23);
            this.buttonAjouter.TabIndex = 22;
            this.buttonAjouter.Text = "Ajouter";
            this.buttonAjouter.UseVisualStyleBackColor = true;
            this.buttonAjouter.Click += new System.EventHandler(this.buttonAjouter_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // ajoutTraversee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 423);
            this.Controls.Add(this.buttonAjouter);
            this.Controls.Add(this.comboBoxBateau);
            this.Controls.Add(this.dateArrivee);
            this.Controls.Add(this.dateDepart);
            this.Controls.Add(this.heurArrivee);
            this.Controls.Add(this.heurDepart);
            this.Controls.Add(this.labelHeureArrivee);
            this.Controls.Add(this.labelHeureDepart);
            this.Controls.Add(this.labelBateau);
            this.Controls.Add(this.comboBoxLiaison);
            this.Controls.Add(this.labelLiaison);
            this.Controls.Add(this.listBoxSecteurs);
            this.Controls.Add(this.labelSecteur);
            this.Name = "ajoutTraversee";
            this.Text = "Ajouter une traversée";
            this.Load += new System.EventHandler(this.ajoutTraversee_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxLiaison;
        private System.Windows.Forms.Label labelLiaison;
        private System.Windows.Forms.ListBox listBoxSecteurs;
        private System.Windows.Forms.Label labelSecteur;
        private System.Windows.Forms.Label labelBateau;
        private System.Windows.Forms.Label labelHeureDepart;
        private System.Windows.Forms.Label labelHeureArrivee;
        private System.Windows.Forms.DateTimePicker heurDepart;
        private System.Windows.Forms.DateTimePicker heurArrivee;
        private System.Windows.Forms.DateTimePicker dateDepart;
        private System.Windows.Forms.DateTimePicker dateArrivee;
        private System.Windows.Forms.ComboBox comboBoxBateau;
        private System.Windows.Forms.Button buttonAjouter;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}