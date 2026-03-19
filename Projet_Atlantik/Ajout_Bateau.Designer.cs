namespace Projet_Atlantik
{
    partial class ajoutBateau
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
            this.labelBateau = new System.Windows.Forms.Label();
            this.textBoxBateau = new System.Windows.Forms.TextBox();
            this.groupBoxBateau = new System.Windows.Forms.GroupBox();
            this.buttonAjouter = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // labelBateau
            // 
            this.labelBateau.AutoSize = true;
            this.labelBateau.Location = new System.Drawing.Point(13, 13);
            this.labelBateau.Name = "labelBateau";
            this.labelBateau.Size = new System.Drawing.Size(87, 16);
            this.labelBateau.TabIndex = 0;
            this.labelBateau.Text = "Nom bateau :";
            // 
            // textBoxBateau
            // 
            this.textBoxBateau.Location = new System.Drawing.Point(107, 13);
            this.textBoxBateau.Name = "textBoxBateau";
            this.textBoxBateau.Size = new System.Drawing.Size(145, 22);
            this.textBoxBateau.TabIndex = 1;
            this.textBoxBateau.Validating += new System.ComponentModel.CancelEventHandler(this.textBoxBateau_Validating);
            // 
            // groupBoxBateau
            // 
            this.groupBoxBateau.Location = new System.Drawing.Point(276, 13);
            this.groupBoxBateau.Name = "groupBoxBateau";
            this.groupBoxBateau.Size = new System.Drawing.Size(307, 164);
            this.groupBoxBateau.TabIndex = 2;
            this.groupBoxBateau.TabStop = false;
            this.groupBoxBateau.Text = "Capacités Maximales";
            // 
            // buttonAjouter
            // 
            this.buttonAjouter.Location = new System.Drawing.Point(107, 154);
            this.buttonAjouter.Name = "buttonAjouter";
            this.buttonAjouter.Size = new System.Drawing.Size(145, 23);
            this.buttonAjouter.TabIndex = 3;
            this.buttonAjouter.Text = "Ajouter";
            this.buttonAjouter.UseVisualStyleBackColor = true;
            this.buttonAjouter.Click += new System.EventHandler(this.buttonAjouter_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // ajoutBateau
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(595, 192);
            this.Controls.Add(this.buttonAjouter);
            this.Controls.Add(this.groupBoxBateau);
            this.Controls.Add(this.textBoxBateau);
            this.Controls.Add(this.labelBateau);
            this.Name = "ajoutBateau";
            this.Text = "Ajouter un bateau";
            this.Load += new System.EventHandler(this.ajoutBateau_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelBateau;
        private System.Windows.Forms.TextBox textBoxBateau;
        private System.Windows.Forms.GroupBox groupBoxBateau;
        private System.Windows.Forms.Button buttonAjouter;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}