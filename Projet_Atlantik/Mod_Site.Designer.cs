namespace Projet_Atlantik
{
    partial class modSite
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
            this.groupBoxSite = new System.Windows.Forms.GroupBox();
            this.textBoxHMAC = new System.Windows.Forms.TextBox();
            this.labelHMAC = new System.Windows.Forms.Label();
            this.textBoxIdentifiant = new System.Windows.Forms.TextBox();
            this.labelIdentifiant = new System.Windows.Forms.Label();
            this.textBoxRang = new System.Windows.Forms.TextBox();
            this.labelRang = new System.Windows.Forms.Label();
            this.textBoxSite = new System.Windows.Forms.TextBox();
            this.labelSite = new System.Windows.Forms.Label();
            this.checkBoxProduction = new System.Windows.Forms.CheckBox();
            this.textBoxMel = new System.Windows.Forms.TextBox();
            this.labelMel = new System.Windows.Forms.Label();
            this.buttonModifier = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.groupBoxSite.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxSite
            // 
            this.groupBoxSite.Controls.Add(this.textBoxHMAC);
            this.groupBoxSite.Controls.Add(this.labelHMAC);
            this.groupBoxSite.Controls.Add(this.textBoxIdentifiant);
            this.groupBoxSite.Controls.Add(this.labelIdentifiant);
            this.groupBoxSite.Controls.Add(this.textBoxRang);
            this.groupBoxSite.Controls.Add(this.labelRang);
            this.groupBoxSite.Controls.Add(this.textBoxSite);
            this.groupBoxSite.Controls.Add(this.labelSite);
            this.groupBoxSite.Location = new System.Drawing.Point(13, 13);
            this.groupBoxSite.Name = "groupBoxSite";
            this.groupBoxSite.Size = new System.Drawing.Size(358, 315);
            this.groupBoxSite.TabIndex = 0;
            this.groupBoxSite.TabStop = false;
            this.groupBoxSite.Text = "Identifiants PayBox";
            // 
            // textBoxHMAC
            // 
            this.textBoxHMAC.Location = new System.Drawing.Point(142, 153);
            this.textBoxHMAC.Multiline = true;
            this.textBoxHMAC.Name = "textBoxHMAC";
            this.textBoxHMAC.Size = new System.Drawing.Size(170, 140);
            this.textBoxHMAC.TabIndex = 3;
            // 
            // labelHMAC
            // 
            this.labelHMAC.AutoSize = true;
            this.labelHMAC.Location = new System.Drawing.Point(6, 153);
            this.labelHMAC.Name = "labelHMAC";
            this.labelHMAC.Size = new System.Drawing.Size(75, 16);
            this.labelHMAC.TabIndex = 2;
            this.labelHMAC.Text = "Clé HMAC :";
            // 
            // textBoxIdentifiant
            // 
            this.textBoxIdentifiant.Location = new System.Drawing.Point(142, 114);
            this.textBoxIdentifiant.Name = "textBoxIdentifiant";
            this.textBoxIdentifiant.Size = new System.Drawing.Size(79, 22);
            this.textBoxIdentifiant.TabIndex = 3;
            // 
            // labelIdentifiant
            // 
            this.labelIdentifiant.AutoSize = true;
            this.labelIdentifiant.Location = new System.Drawing.Point(6, 114);
            this.labelIdentifiant.Name = "labelIdentifiant";
            this.labelIdentifiant.Size = new System.Drawing.Size(69, 16);
            this.labelIdentifiant.TabIndex = 2;
            this.labelIdentifiant.Text = "Identifiant :";
            // 
            // textBoxRang
            // 
            this.textBoxRang.Location = new System.Drawing.Point(142, 73);
            this.textBoxRang.Name = "textBoxRang";
            this.textBoxRang.Size = new System.Drawing.Size(35, 22);
            this.textBoxRang.TabIndex = 3;
            // 
            // labelRang
            // 
            this.labelRang.AutoSize = true;
            this.labelRang.Location = new System.Drawing.Point(6, 73);
            this.labelRang.Name = "labelRang";
            this.labelRang.Size = new System.Drawing.Size(46, 16);
            this.labelRang.TabIndex = 2;
            this.labelRang.Text = "Rang :";
            // 
            // textBoxSite
            // 
            this.textBoxSite.Location = new System.Drawing.Point(142, 33);
            this.textBoxSite.Name = "textBoxSite";
            this.textBoxSite.Size = new System.Drawing.Size(61, 22);
            this.textBoxSite.TabIndex = 1;
            // 
            // labelSite
            // 
            this.labelSite.AutoSize = true;
            this.labelSite.Location = new System.Drawing.Point(6, 33);
            this.labelSite.Name = "labelSite";
            this.labelSite.Size = new System.Drawing.Size(36, 16);
            this.labelSite.TabIndex = 0;
            this.labelSite.Text = "Site :";
            // 
            // checkBoxProduction
            // 
            this.checkBoxProduction.AutoSize = true;
            this.checkBoxProduction.Location = new System.Drawing.Point(260, 375);
            this.checkBoxProduction.Name = "checkBoxProduction";
            this.checkBoxProduction.Size = new System.Drawing.Size(111, 20);
            this.checkBoxProduction.TabIndex = 1;
            this.checkBoxProduction.Text = "En production";
            this.checkBoxProduction.UseVisualStyleBackColor = true;
            // 
            // textBoxMel
            // 
            this.textBoxMel.Location = new System.Drawing.Point(245, 413);
            this.textBoxMel.Name = "textBoxMel";
            this.textBoxMel.Size = new System.Drawing.Size(126, 22);
            this.textBoxMel.TabIndex = 2;
            this.textBoxMel.Validating += new System.ComponentModel.CancelEventHandler(this.textBoxMel_Validating);
            // 
            // labelMel
            // 
            this.labelMel.AutoSize = true;
            this.labelMel.Location = new System.Drawing.Point(152, 419);
            this.labelMel.Name = "labelMel";
            this.labelMel.Size = new System.Drawing.Size(59, 16);
            this.labelMel.TabIndex = 3;
            this.labelMel.Text = "Mél site :";
            // 
            // buttonModifier
            // 
            this.buttonModifier.Location = new System.Drawing.Point(245, 458);
            this.buttonModifier.Name = "buttonModifier";
            this.buttonModifier.Size = new System.Drawing.Size(126, 23);
            this.buttonModifier.TabIndex = 4;
            this.buttonModifier.Text = "Modifier";
            this.buttonModifier.UseVisualStyleBackColor = true;
            this.buttonModifier.Click += new System.EventHandler(this.buttonModifier_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // modSite
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(409, 519);
            this.Controls.Add(this.buttonModifier);
            this.Controls.Add(this.labelMel);
            this.Controls.Add(this.textBoxMel);
            this.Controls.Add(this.checkBoxProduction);
            this.Controls.Add(this.groupBoxSite);
            this.Name = "modSite";
            this.Text = "Modifier les paramètres du site";
            this.Load += new System.EventHandler(this.modSite_Load);
            this.groupBoxSite.ResumeLayout(false);
            this.groupBoxSite.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxSite;
        private System.Windows.Forms.Label labelSite;
        private System.Windows.Forms.TextBox textBoxHMAC;
        private System.Windows.Forms.Label labelHMAC;
        private System.Windows.Forms.TextBox textBoxIdentifiant;
        private System.Windows.Forms.Label labelIdentifiant;
        private System.Windows.Forms.TextBox textBoxRang;
        private System.Windows.Forms.Label labelRang;
        private System.Windows.Forms.TextBox textBoxSite;
        private System.Windows.Forms.CheckBox checkBoxProduction;
        private System.Windows.Forms.TextBox textBoxMel;
        private System.Windows.Forms.Label labelMel;
        private System.Windows.Forms.Button buttonModifier;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}