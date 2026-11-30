namespace DVLD_PresentationLayer
{
    partial class frmPersonDetails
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
            this.personCard1 = new DVLD_PresentationLayer.PersonCard();
            this.SuspendLayout();
            // 
            // personCard1
            // 
            this.personCard1.AutoSize = true;
            this.personCard1.Location = new System.Drawing.Point(21, 36);
            this.personCard1.Margin = new System.Windows.Forms.Padding(2);
            this.personCard1.Name = "personCard1";
            this.personCard1.Size = new System.Drawing.Size(710, 214);
            this.personCard1.TabIndex = 0;
            // 
            // frmPersonDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(774, 303);
            this.Controls.Add(this.personCard1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmPersonDetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Person Details";
            this.Load += new System.EventHandler(this.frmPersonDetails_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private PersonCard personCard1;
    }
}