namespace Projet_Atlantik
{
    partial class affReservation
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
            this.labelClient = new System.Windows.Forms.Label();
            this.comboBoxClient = new System.Windows.Forms.ComboBox();
            this.listViewReservation = new System.Windows.Forms.ListView();
            this.groupBoxReservation = new System.Windows.Forms.GroupBox();
            this.SuspendLayout();
            // 
            // labelClient
            // 
            this.labelClient.AutoSize = true;
            this.labelClient.Location = new System.Drawing.Point(13, 13);
            this.labelClient.Name = "labelClient";
            this.labelClient.Size = new System.Drawing.Size(95, 16);
            this.labelClient.TabIndex = 0;
            this.labelClient.Text = "Nom, Prénom :";
            // 
            // comboBoxClient
            // 
            this.comboBoxClient.FormattingEnabled = true;
            this.comboBoxClient.Location = new System.Drawing.Point(115, 13);
            this.comboBoxClient.Name = "comboBoxClient";
            this.comboBoxClient.Size = new System.Drawing.Size(121, 24);
            this.comboBoxClient.TabIndex = 1;
            this.comboBoxClient.SelectedIndexChanged += new System.EventHandler(this.comboBoxClient_SelectedIndexChanged);
            // 
            // listViewReservation
            // 
            this.listViewReservation.HideSelection = false;
            this.listViewReservation.Location = new System.Drawing.Point(267, 13);
            this.listViewReservation.Name = "listViewReservation";
            this.listViewReservation.Size = new System.Drawing.Size(513, 120);
            this.listViewReservation.TabIndex = 2;
            this.listViewReservation.UseCompatibleStateImageBehavior = false;
            this.listViewReservation.SelectedIndexChanged += new System.EventHandler(this.listViewReservation_SelectedIndexChanged);
            // 
            // groupBoxReservation
            // 
            this.groupBoxReservation.Location = new System.Drawing.Point(368, 152);
            this.groupBoxReservation.Name = "groupBoxReservation";
            this.groupBoxReservation.Size = new System.Drawing.Size(292, 249);
            this.groupBoxReservation.TabIndex = 3;
            this.groupBoxReservation.TabStop = false;
            this.groupBoxReservation.Text = "Réservation";
            // 
            // affReservation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(801, 450);
            this.Controls.Add(this.groupBoxReservation);
            this.Controls.Add(this.listViewReservation);
            this.Controls.Add(this.comboBoxClient);
            this.Controls.Add(this.labelClient);
            this.Name = "affReservation";
            this.Text = "Afficher les détails d\'une réservation pour un client";
            this.Load += new System.EventHandler(this.affReservation_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelClient;
        private System.Windows.Forms.ComboBox comboBoxClient;
        private System.Windows.Forms.ListView listViewReservation;
        private System.Windows.Forms.GroupBox groupBoxReservation;
    }
}