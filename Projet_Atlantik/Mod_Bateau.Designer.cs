namespace Projet_Atlantik
{
    partial class modBateau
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
            this.buttonModifier = new System.Windows.Forms.Button();
            this.groupBoxBateau = new System.Windows.Forms.GroupBox();
            this.labelBateau = new System.Windows.Forms.Label();
            this.comboBoxBateau = new System.Windows.Forms.ComboBox();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonModifier
            // 
            this.buttonModifier.Location = new System.Drawing.Point(100, 153);
            this.buttonModifier.Name = "buttonModifier";
            this.buttonModifier.Size = new System.Drawing.Size(145, 23);
            this.buttonModifier.TabIndex = 7;
            this.buttonModifier.Text = "Modifier";
            this.buttonModifier.UseVisualStyleBackColor = true;
            this.buttonModifier.Click += new System.EventHandler(this.buttonModifier_Click);
            // 
            // groupBoxBateau
            // 
            this.groupBoxBateau.Location = new System.Drawing.Point(269, 12);
            this.groupBoxBateau.Name = "groupBoxBateau";
            this.groupBoxBateau.Size = new System.Drawing.Size(307, 164);
            this.groupBoxBateau.TabIndex = 6;
            this.groupBoxBateau.TabStop = false;
            this.groupBoxBateau.Text = "Capacités Maximales";
            // 
            // labelBateau
            // 
            this.labelBateau.AutoSize = true;
            this.labelBateau.Location = new System.Drawing.Point(6, 12);
            this.labelBateau.Name = "labelBateau";
            this.labelBateau.Size = new System.Drawing.Size(87, 16);
            this.labelBateau.TabIndex = 4;
            this.labelBateau.Text = "Nom bateau :";
            // 
            // comboBoxBateau
            // 
            this.comboBoxBateau.FormattingEnabled = true;
            this.comboBoxBateau.Location = new System.Drawing.Point(100, 13);
            this.comboBoxBateau.Name = "comboBoxBateau";
            this.comboBoxBateau.Size = new System.Drawing.Size(90, 24);
            this.comboBoxBateau.TabIndex = 8;
            this.comboBoxBateau.SelectedIndexChanged += new System.EventHandler(this.comboBoxBateau_SelectedIndexChanged);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // modBateau
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(585, 182);
            this.Controls.Add(this.comboBoxBateau);
            this.Controls.Add(this.buttonModifier);
            this.Controls.Add(this.groupBoxBateau);
            this.Controls.Add(this.labelBateau);
            this.Name = "modBateau";
            this.Text = "Modifier un bateau";
            this.Load += new System.EventHandler(this.modBateau_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonModifier;
        private System.Windows.Forms.GroupBox groupBoxBateau;
        private System.Windows.Forms.Label labelBateau;
        private System.Windows.Forms.ComboBox comboBoxBateau;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}