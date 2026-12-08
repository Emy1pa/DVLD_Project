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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmUserLoginInfo));
            this.btnManagePeopleClose = new System.Windows.Forms.Button();
            this.userInfo1 = new DVLD_PresentationLayer.userInfoCard();
            this.SuspendLayout();
            // 
            // btnManagePeopleClose
            // 
            this.btnManagePeopleClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManagePeopleClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManagePeopleClose.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnManagePeopleClose.Image = ((System.Drawing.Image)(resources.GetObject("btnManagePeopleClose.Image")));
            this.btnManagePeopleClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnManagePeopleClose.Location = new System.Drawing.Point(967, 520);
            this.btnManagePeopleClose.Name = "btnManagePeopleClose";
            this.btnManagePeopleClose.Size = new System.Drawing.Size(166, 42);
            this.btnManagePeopleClose.TabIndex = 23;
            this.btnManagePeopleClose.Text = "Close";
            this.btnManagePeopleClose.UseVisualStyleBackColor = true;
            this.btnManagePeopleClose.Click += new System.EventHandler(this.btnManagePeopleClose_Click);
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
            this.ClientSize = new System.Drawing.Size(1200, 597);
            this.Controls.Add(this.btnManagePeopleClose);
            this.Controls.Add(this.userInfo1);
            this.Name = "frmUserLoginInfo";
            this.Text = "Login Information";
            this.Load += new System.EventHandler(this.UserLoginInfo_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private userInfoCard userInfo1;
        private System.Windows.Forms.Button btnManagePeopleClose;
    }
}