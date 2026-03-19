namespace Projet_Atlantik
{
    partial class ajoutPort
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
            this.labelNomPort = new System.Windows.Forms.Label();
            this.textBoxPort = new System.Windows.Forms.TextBox();
            this.buttonAjoutPort = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // labelNomPort
            // 
            this.labelNomPort.AutoSize = true;
            this.labelNomPort.Location = new System.Drawing.Point(12, 25);
            this.labelNomPort.Name = "labelNomPort";
            this.labelNomPort.Size = new System.Drawing.Size(68, 16);
            this.labelNomPort.TabIndex = 0;
            this.labelNomPort.Text = "Nom port :";
            // 
            // textBoxPort
            // 
            this.textBoxPort.Location = new System.Drawing.Point(87, 25);
            this.textBoxPort.Name = "textBoxPort";
            this.textBoxPort.Size = new System.Drawing.Size(100, 22);
            this.textBoxPort.TabIndex = 1;
            this.textBoxPort.Validating += new System.ComponentModel.CancelEventHandler(this.textBoxPort_Validating);
            // 
            // buttonAjoutPort
            // 
            this.buttonAjoutPort.Location = new System.Drawing.Point(87, 68);
            this.buttonAjoutPort.Name = "buttonAjoutPort";
            this.buttonAjoutPort.Size = new System.Drawing.Size(100, 23);
            this.buttonAjoutPort.TabIndex = 2;
            this.buttonAjoutPort.Text = "Ajouter";
            this.buttonAjoutPort.UseVisualStyleBackColor = true;
            this.buttonAjoutPort.Click += new System.EventHandler(this.buttonAjoutPort_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // ajoutPort
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(208, 111);
            this.Controls.Add(this.buttonAjoutPort);
            this.Controls.Add(this.textBoxPort);
            this.Controls.Add(this.labelNomPort);
            this.Name = "ajoutPort";
            this.Text = "Ajouter un port";
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelNomPort;
        private System.Windows.Forms.TextBox textBoxPort;
        private System.Windows.Forms.Button buttonAjoutPort;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}