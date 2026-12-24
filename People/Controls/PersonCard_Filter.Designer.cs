namespace DVLD_PresentationLayer
{
    partial class PersonCard_Filter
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.pctAddPerson = new System.Windows.Forms.PictureBox();
            this.pctSearchPerson = new System.Windows.Forms.PictureBox();
            this.txtPersonFilter = new System.Windows.Forms.TextBox();
            this.cbxFilterPerson = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.personCard1 = new DVLD_PresentationLayer.PersonCard();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctAddPerson)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctSearchPerson)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.pctAddPerson);
            this.groupBox1.Controls.Add(this.pctSearchPerson);
            this.groupBox1.Controls.Add(this.txtPersonFilter);
            this.groupBox1.Controls.Add(this.cbxFilterPerson);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(51, 36);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1046, 100);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Filter";
            // 
            // pctAddPerson
            // 
            this.pctAddPerson.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pctAddPerson.Image = global::DVLD_PresentationLayer.Properties.Resources.Add_Person_40;
            this.pctAddPerson.Location = new System.Drawing.Point(796, 40);
            this.pctAddPerson.Name = "pctAddPerson";
            this.pctAddPerson.Size = new System.Drawing.Size(48, 40);
            this.pctAddPerson.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pctAddPerson.TabIndex = 20;
            this.pctAddPerson.TabStop = false;
            this.pctAddPerson.Click += new System.EventHandler(this.pctAddPerson_Click);
            // 
            // pctSearchPerson
            // 
            this.pctSearchPerson.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pctSearchPerson.Image = global::DVLD_PresentationLayer.Properties.Resources.SearchPerson;
            this.pctSearchPerson.Location = new System.Drawing.Point(735, 40);
            this.pctSearchPerson.Name = "pctSearchPerson";
            this.pctSearchPerson.Size = new System.Drawing.Size(48, 40);
            this.pctSearchPerson.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pctSearchPerson.TabIndex = 19;
            this.pctSearchPerson.TabStop = false;
            this.pctSearchPerson.Click += new System.EventHandler(this.pctSearchPerson_Click);
            // 
            // txtPersonFilter
            // 
            this.txtPersonFilter.Location = new System.Drawing.Point(431, 40);
            this.txtPersonFilter.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPersonFilter.Multiline = true;
            this.txtPersonFilter.Name = "txtPersonFilter";
            this.txtPersonFilter.Size = new System.Drawing.Size(270, 35);
            this.txtPersonFilter.TabIndex = 18;
            this.txtPersonFilter.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtUserFilter_KeyPress);
            // 
            // cbxFilterPerson
            // 
            this.cbxFilterPerson.BackColor = System.Drawing.SystemColors.Menu;
            this.cbxFilterPerson.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxFilterPerson.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxFilterPerson.FormattingEnabled = true;
            this.cbxFilterPerson.Items.AddRange(new object[] {
            "National No.",
            "Person ID"});
            this.cbxFilterPerson.Location = new System.Drawing.Point(140, 40);
            this.cbxFilterPerson.Name = "cbxFilterPerson";
            this.cbxFilterPerson.Size = new System.Drawing.Size(270, 33);
            this.cbxFilterPerson.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(26, 43);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(108, 27);
            this.label2.TabIndex = 5;
            this.label2.Text = "Filter By:";
            // 
            // personCard1
            // 
            this.personCard1.AutoSize = true;
            this.personCard1.Location = new System.Drawing.Point(32, 142);
            this.personCard1.Name = "personCard1";
            this.personCard1.Size = new System.Drawing.Size(1065, 335);
            this.personCard1.TabIndex = 0;
            // 
            // PersonCard_Filter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.personCard1);
            this.Name = "PersonCard_Filter";
            this.Size = new System.Drawing.Size(1163, 480);
            this.Load += new System.EventHandler(this.PersonCard_Filter_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctAddPerson)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctSearchPerson)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private PersonCard personCard1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cbxFilterPerson;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pctSearchPerson;
        private System.Windows.Forms.TextBox txtPersonFilter;
        private System.Windows.Forms.PictureBox pctAddPerson;
    }
}
