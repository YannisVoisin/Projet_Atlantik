namespace Projet_Atlantik
{
    partial class formMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formMenu));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.ajouterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ajouterSecteurToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ajouterPortToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ajouterLiaisonToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ajouterTarifsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ajouterBateauToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ajouterTraverseeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modifierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modifierBateauToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modifierSiteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.afficherToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.afficherTraverseesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.afficherReservationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aProposToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ajouterToolStripMenuItem,
            this.modifierToolStripMenuItem,
            this.afficherToolStripMenuItem,
            this.aProposToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(915, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // ajouterToolStripMenuItem
            // 
            this.ajouterToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ajouterSecteurToolStripMenuItem,
            this.ajouterPortToolStripMenuItem,
            this.ajouterLiaisonToolStripMenuItem,
            this.ajouterTarifsToolStripMenuItem,
            this.ajouterBateauToolStripMenuItem,
            this.ajouterTraverseeToolStripMenuItem});
            this.ajouterToolStripMenuItem.Name = "ajouterToolStripMenuItem";
            this.ajouterToolStripMenuItem.Size = new System.Drawing.Size(72, 24);
            this.ajouterToolStripMenuItem.Text = "Ajouter";
            // 
            // ajouterSecteurToolStripMenuItem
            // 
            this.ajouterSecteurToolStripMenuItem.Name = "ajouterSecteurToolStripMenuItem";
            this.ajouterSecteurToolStripMenuItem.Size = new System.Drawing.Size(411, 26);
            this.ajouterSecteurToolStripMenuItem.Text = "Ajouter un secteur";
            this.ajouterSecteurToolStripMenuItem.Click += new System.EventHandler(this.ajouterSecteurToolStripMenuItem_Click);
            // 
            // ajouterPortToolStripMenuItem
            // 
            this.ajouterPortToolStripMenuItem.Name = "ajouterPortToolStripMenuItem";
            this.ajouterPortToolStripMenuItem.Size = new System.Drawing.Size(411, 26);
            this.ajouterPortToolStripMenuItem.Text = "Ajouter un port";
            this.ajouterPortToolStripMenuItem.Click += new System.EventHandler(this.ajouterPortToolStripMenuItem_Click);
            // 
            // ajouterLiaisonToolStripMenuItem
            // 
            this.ajouterLiaisonToolStripMenuItem.Name = "ajouterLiaisonToolStripMenuItem";
            this.ajouterLiaisonToolStripMenuItem.Size = new System.Drawing.Size(411, 26);
            this.ajouterLiaisonToolStripMenuItem.Text = "Ajouter une liaison";
            this.ajouterLiaisonToolStripMenuItem.Click += new System.EventHandler(this.ajouterLiaisonToolStripMenuItem_Click);
            // 
            // ajouterTarifsToolStripMenuItem
            // 
            this.ajouterTarifsToolStripMenuItem.Name = "ajouterTarifsToolStripMenuItem";
            this.ajouterTarifsToolStripMenuItem.Size = new System.Drawing.Size(411, 26);
            this.ajouterTarifsToolStripMenuItem.Text = "Ajouter les tarifs pour une liaison et une période";
            this.ajouterTarifsToolStripMenuItem.Click += new System.EventHandler(this.ajouterTarifsToolStripMenuItem_Click);
            // 
            // ajouterBateauToolStripMenuItem
            // 
            this.ajouterBateauToolStripMenuItem.Name = "ajouterBateauToolStripMenuItem";
            this.ajouterBateauToolStripMenuItem.Size = new System.Drawing.Size(411, 26);
            this.ajouterBateauToolStripMenuItem.Text = "Ajouter un bateau";
            this.ajouterBateauToolStripMenuItem.Click += new System.EventHandler(this.ajouterBateauToolStripMenuItem_Click);
            // 
            // ajouterTraverseeToolStripMenuItem
            // 
            this.ajouterTraverseeToolStripMenuItem.Name = "ajouterTraverseeToolStripMenuItem";
            this.ajouterTraverseeToolStripMenuItem.Size = new System.Drawing.Size(411, 26);
            this.ajouterTraverseeToolStripMenuItem.Text = "Ajouter une traversée";
            this.ajouterTraverseeToolStripMenuItem.Click += new System.EventHandler(this.ajouterTraverseeToolStripMenuItem_Click);
            // 
            // modifierToolStripMenuItem
            // 
            this.modifierToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.modifierBateauToolStripMenuItem,
            this.modifierSiteToolStripMenuItem});
            this.modifierToolStripMenuItem.Name = "modifierToolStripMenuItem";
            this.modifierToolStripMenuItem.Size = new System.Drawing.Size(80, 24);
            this.modifierToolStripMenuItem.Text = "Modifier";
            // 
            // modifierBateauToolStripMenuItem
            // 
            this.modifierBateauToolStripMenuItem.Name = "modifierBateauToolStripMenuItem";
            this.modifierBateauToolStripMenuItem.Size = new System.Drawing.Size(298, 26);
            this.modifierBateauToolStripMenuItem.Text = "Modifier un bateau";
            this.modifierBateauToolStripMenuItem.Click += new System.EventHandler(this.modifierBateauToolStripMenuItem_Click);
            // 
            // modifierSiteToolStripMenuItem
            // 
            this.modifierSiteToolStripMenuItem.Name = "modifierSiteToolStripMenuItem";
            this.modifierSiteToolStripMenuItem.Size = new System.Drawing.Size(298, 26);
            this.modifierSiteToolStripMenuItem.Text = "Modifier les paramètres du site";
            this.modifierSiteToolStripMenuItem.Click += new System.EventHandler(this.modifierSiteToolStripMenuItem_Click);
            // 
            // afficherToolStripMenuItem
            // 
            this.afficherToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.afficherTraverseesToolStripMenuItem,
            this.afficherReservationToolStripMenuItem});
            this.afficherToolStripMenuItem.Name = "afficherToolStripMenuItem";
            this.afficherToolStripMenuItem.Size = new System.Drawing.Size(75, 24);
            this.afficherToolStripMenuItem.Text = "Afficher";
            // 
            // afficherTraverseesToolStripMenuItem
            // 
            this.afficherTraverseesToolStripMenuItem.Name = "afficherTraverseesToolStripMenuItem";
            this.afficherTraverseesToolStripMenuItem.Size = new System.Drawing.Size(715, 26);
            this.afficherTraverseesToolStripMenuItem.Text = "Afficher les traversées pour une liaison et une date donnée avec places restantes" +
    " par catégorie";
            this.afficherTraverseesToolStripMenuItem.Click += new System.EventHandler(this.afficherTraverseesToolStripMenuItem_Click);
            // 
            // afficherReservationToolStripMenuItem
            // 
            this.afficherReservationToolStripMenuItem.Name = "afficherReservationToolStripMenuItem";
            this.afficherReservationToolStripMenuItem.Size = new System.Drawing.Size(715, 26);
            this.afficherReservationToolStripMenuItem.Text = "Afficher les détails d\'une réservation pour un client";
            this.afficherReservationToolStripMenuItem.Click += new System.EventHandler(this.afficherReservationToolStripMenuItem_Click);
            // 
            // aProposToolStripMenuItem
            // 
            this.aProposToolStripMenuItem.Name = "aProposToolStripMenuItem";
            this.aProposToolStripMenuItem.Size = new System.Drawing.Size(83, 24);
            this.aProposToolStripMenuItem.Text = "A Propos";
            // 
            // formMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(915, 498);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "formMenu";
            this.Text = "Menu";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ajouterToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ajouterSecteurToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ajouterPortToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ajouterLiaisonToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ajouterTarifsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ajouterBateauToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ajouterTraverseeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem modifierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem afficherToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aProposToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem modifierBateauToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem modifierSiteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem afficherTraverseesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem afficherReservationToolStripMenuItem;
    }
}