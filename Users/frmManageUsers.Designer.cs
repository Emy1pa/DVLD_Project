namespace DVLD_PresentationLayer
{
    partial class frmManageUsers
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
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.contextMenuUserStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cbxFilterUser = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtUserFilter = new System.Windows.Forms.TextBox();
            this.lblUserRecords = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvAllUsers = new System.Windows.Forms.DataGridView();
            this.cbxActiveUsers = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllUsers)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Britannic Bold", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(552, 239);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(292, 48);
            this.label1.TabIndex = 2;
            this.label1.Text = "Manage Users";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::DVLD_PresentationLayer.Properties.Resources.Users_2_400;
            this.pictureBox2.Location = new System.Drawing.Point(570, 19);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(256, 208);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 12;
            this.pictureBox2.TabStop = false;
            // 
            // contextMenuUserStrip
            // 
            this.contextMenuUserStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuUserStrip.Name = "contextMenuStrip1";
            this.contextMenuUserStrip.Size = new System.Drawing.Size(61, 4);
            // 
            // cbxFilterUser
            // 
            this.cbxFilterUser.BackColor = System.Drawing.SystemColors.Menu;
            this.cbxFilterUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxFilterUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxFilterUser.FormattingEnabled = true;
            this.cbxFilterUser.Items.AddRange(new object[] {
            "None",
            "UserID",
            "UserName",
            "PersonID",
            "FullName",
            "Is Active"});
            this.cbxFilterUser.Location = new System.Drawing.Point(131, 308);
            this.cbxFilterUser.Name = "cbxFilterUser";
            this.cbxFilterUser.Size = new System.Drawing.Size(270, 33);
            this.cbxFilterUser.TabIndex = 16;
            this.cbxFilterUser.SelectedIndexChanged += new System.EventHandler(this.cbxFilterUser_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(17, 311);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(108, 27);
            this.label2.TabIndex = 15;
            this.label2.Text = "Filter By:";
            // 
            // txtUserFilter
            // 
            this.txtUserFilter.Location = new System.Drawing.Point(422, 307);
            this.txtUserFilter.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtUserFilter.Multiline = true;
            this.txtUserFilter.Name = "txtUserFilter";
            this.txtUserFilter.Size = new System.Drawing.Size(270, 35);
            this.txtUserFilter.TabIndex = 17;
            this.txtUserFilter.Visible = false;
            this.txtUserFilter.TextChanged += new System.EventHandler(this.txtUserFilter_TextChanged);
            // 
            // lblUserRecords
            // 
            this.lblUserRecords.AutoSize = true;
            this.lblUserRecords.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserRecords.Location = new System.Drawing.Point(140, 769);
            this.lblUserRecords.Name = "lblUserRecords";
            this.lblUserRecords.Size = new System.Drawing.Size(25, 27);
            this.lblUserRecords.TabIndex = 19;
            this.lblUserRecords.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 766);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(142, 29);
            this.label3.TabIndex = 18;
            this.label3.Text = "# Records: ";
            // 
            // dgvAllUsers
            // 
            this.dgvAllUsers.AllowUserToAddRows = false;
            this.dgvAllUsers.AllowUserToDeleteRows = false;
            this.dgvAllUsers.AllowUserToOrderColumns = true;
            this.dgvAllUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAllUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllUsers.ContextMenuStrip = this.contextMenuUserStrip;
            this.dgvAllUsers.Location = new System.Drawing.Point(17, 359);
            this.dgvAllUsers.Name = "dgvAllUsers";
            this.dgvAllUsers.ReadOnly = true;
            this.dgvAllUsers.RowHeadersWidth = 62;
            this.dgvAllUsers.RowTemplate.Height = 28;
            this.dgvAllUsers.Size = new System.Drawing.Size(1401, 368);
            this.dgvAllUsers.TabIndex = 14;
            // 
            // cbxActiveUsers
            // 
            this.cbxActiveUsers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxActiveUsers.Enabled = false;
            this.cbxActiveUsers.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxActiveUsers.FormattingEnabled = true;
            this.cbxActiveUsers.Items.AddRange(new object[] {
            "None",
            "Active",
            "Not Active"});
            this.cbxActiveUsers.Location = new System.Drawing.Point(424, 309);
            this.cbxActiveUsers.Name = "cbxActiveUsers";
            this.cbxActiveUsers.Size = new System.Drawing.Size(270, 33);
            this.cbxActiveUsers.TabIndex = 20;
            this.cbxActiveUsers.Visible = false;
            this.cbxActiveUsers.SelectedIndexChanged += new System.EventHandler(this.cbxActiveUsers_SelectedIndexChanged);
            // 
            // frmManageUsers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1448, 813);
            this.Controls.Add(this.cbxActiveUsers);
            this.Controls.Add(this.lblUserRecords);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtUserFilter);
            this.Controls.Add(this.cbxFilterUser);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvAllUsers);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.label1);
            this.Name = "frmManageUsers";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmManageUsers";
            this.Load += new System.EventHandler(this.frmManageUsers_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllUsers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.ContextMenuStrip contextMenuUserStrip;
        private System.Windows.Forms.ComboBox cbxFilterUser;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtUserFilter;
        private System.Windows.Forms.Label lblUserRecords;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvAllUsers;
        private System.Windows.Forms.ComboBox cbxActiveUsers;
    }
}