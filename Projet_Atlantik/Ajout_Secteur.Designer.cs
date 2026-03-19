namespace Projet_Atlantik
{
    partial class ajoutSecteur
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.labelNomSecteur = new System.Windows.Forms.Label();
            this.textBoxSecteur = new System.Windows.Forms.TextBox();
            this.buttonAjoutSecteur = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // labelNomSecteur
            // 
            this.labelNomSecteur.AutoSize = true;
            this.labelNomSecteur.Location = new System.Drawing.Point(13, 27);
            this.labelNomSecteur.Name = "labelNomSecteur";
            this.labelNomSecteur.Size = new System.Drawing.Size(89, 16);
            this.labelNomSecteur.TabIndex = 0;
            this.labelNomSecteur.Text = "Nom secteur :";
            // 
            // textBoxSecteur
            // 
            this.textBoxSecteur.Location = new System.Drawing.Point(109, 27);
            this.textBoxSecteur.Name = "textBoxSecteur";
            this.textBoxSecteur.Size = new System.Drawing.Size(100, 22);
            this.textBoxSecteur.TabIndex = 1;
            this.textBoxSecteur.Validating += new System.ComponentModel.CancelEventHandler(this.textBoxSecteur_Validating);
            // 
            // buttonAjoutSecteur
            // 
            this.buttonAjoutSecteur.Location = new System.Drawing.Point(109, 71);
            this.buttonAjoutSecteur.Name = "buttonAjoutSecteur";
            this.buttonAjoutSecteur.Size = new System.Drawing.Size(100, 23);
            this.buttonAjoutSecteur.TabIndex = 2;
            this.buttonAjoutSecteur.Text = "Ajouter";
            this.buttonAjoutSecteur.UseVisualStyleBackColor = true;
            this.buttonAjoutSecteur.Click += new System.EventHandler(this.buttonAjoutSecteur_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // ajoutSecteur
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(231, 116);
            this.Controls.Add(this.buttonAjoutSecteur);
            this.Controls.Add(this.textBoxSecteur);
            this.Controls.Add(this.labelNomSecteur);
            this.Name = "ajoutSecteur";
            this.Text = "Ajouter un secteur";
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelNomSecteur;
        private System.Windows.Forms.TextBox textBoxSecteur;
        private System.Windows.Forms.Button buttonAjoutSecteur;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}

