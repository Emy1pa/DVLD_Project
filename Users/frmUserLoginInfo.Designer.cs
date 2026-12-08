namespace DVLD_PresentationLayer
{
    partial class frmUserLoginInfo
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
            this.userInfo1 = new DVLD_PresentationLayer.userInfoCard();
            this.SuspendLayout();
            // 
            // userInfo1
            // 
            this.userInfo1.Location = new System.Drawing.Point(55, 12);
            this.userInfo1.Name = "userInfo1";
            this.userInfo1.Size = new System.Drawing.Size(1112, 535);
            this.userInfo1.TabIndex = 0;
            // 
            // frmUserLoginInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1274, 580);
            this.Controls.Add(this.userInfo1);
            this.Name = "frmUserLoginInfo";
            this.Text = "Login Information";
            this.Load += new System.EventHandler(this.UserLoginInfo_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private userInfoCard userInfo1;
    }
}