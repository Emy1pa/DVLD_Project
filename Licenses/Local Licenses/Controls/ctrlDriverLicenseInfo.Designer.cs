namespace DVLD_PresentationLayer.Licenses.Local_Licenses.Controls
{
    partial class ctrlDriverLicenseInfo
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.pbHeaderIcon = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.btnActiveChip = new Guna.UI2.WinForms.Guna2Button();
            this.btnDetainedChip = new Guna.UI2.WinForms.Guna2Button();
            this.pnlPhotoCard = new Guna.UI2.WinForms.Guna2Panel();
            this.pbPerson = new Guna.UI2.WinForms.Guna2PictureBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblDriverTag = new System.Windows.Forms.Label();
            this.pnlDetails = new Guna.UI2.WinForms.Guna2Panel();
            this.lblSectionDetails = new System.Windows.Forms.Label();
            this.pbClass = new System.Windows.Forms.PictureBox();
            this.lblClassCaption = new System.Windows.Forms.Label();
            this.lblClass = new System.Windows.Forms.Label();
            this.pbLicenseID = new System.Windows.Forms.PictureBox();
            this.lblLicenseIDCaption = new System.Windows.Forms.Label();
            this.lblLicenseID = new System.Windows.Forms.Label();
            this.pbNationalNo = new System.Windows.Forms.PictureBox();
            this.lblNationalNoCaption = new System.Windows.Forms.Label();
            this.lblNationalNo = new System.Windows.Forms.Label();
            this.pbGender = new System.Windows.Forms.PictureBox();
            this.lblGenderCaption = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.pbIssueReason = new System.Windows.Forms.PictureBox();
            this.lblIssueReasonCaption = new System.Windows.Forms.Label();
            this.lblIssueReason = new System.Windows.Forms.Label();
            this.pbDateOfBirth = new System.Windows.Forms.PictureBox();
            this.lblDateOfBirthCaption = new System.Windows.Forms.Label();
            this.lblDateOfBirth = new System.Windows.Forms.Label();
            this.pbDriverID = new System.Windows.Forms.PictureBox();
            this.lblDriverIDCaption = new System.Windows.Forms.Label();
            this.lblDriverID = new System.Windows.Forms.Label();
            this.pbIssueDate = new System.Windows.Forms.PictureBox();
            this.lblIssueDateCaption = new System.Windows.Forms.Label();
            this.lblIssueDate = new System.Windows.Forms.Label();
            this.pbExpirationDate = new System.Windows.Forms.PictureBox();
            this.lblExpirationDateCaption = new System.Windows.Forms.Label();
            this.lblExpirationDate = new System.Windows.Forms.Label();
            this.pbIsDetained = new System.Windows.Forms.PictureBox();
            this.lblIsDetainedCaption = new System.Windows.Forms.Label();
            this.lblIsDetained = new System.Windows.Forms.Label();
            this.pbNotes = new System.Windows.Forms.PictureBox();
            this.lblNotesCaption = new System.Windows.Forms.Label();
            this.lblNotes = new System.Windows.Forms.Label();
            this.pnlValidity = new Guna.UI2.WinForms.Guna2Panel();
            this.lblValidityTitle = new System.Windows.Forms.Label();
            this.lblValidityRemaining = new System.Windows.Forms.Label();
            this.pbValidity = new Guna.UI2.WinForms.Guna2ProgressBar();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbHeaderIcon)).BeginInit();
            this.pnlPhotoCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbPerson)).BeginInit();
            this.pnlDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbClass)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLicenseID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbNationalNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbGender)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIssueReason)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDateOfBirth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDriverID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIssueDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbExpirationDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIsDetained)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbNotes)).BeginInit();
            this.pnlValidity.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.pbHeaderIcon);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.btnActiveChip);
            this.pnlHeader.Controls.Add(this.btnDetainedChip);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.pnlHeader.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(40)))), ((int)(((byte)(217)))));
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1290, 142);
            this.pnlHeader.TabIndex = 3;
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
            // 
            // pbHeaderIcon
            // 
            this.pbHeaderIcon.BackColor = System.Drawing.Color.Transparent;
            this.pbHeaderIcon.Image = global::DVLD_PresentationLayer.Properties.Resources.Driver_License_48;
            this.pbHeaderIcon.Location = new System.Drawing.Point(36, 28);
            this.pbHeaderIcon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pbHeaderIcon.Name = "pbHeaderIcon";
            this.pbHeaderIcon.Size = new System.Drawing.Size(84, 86);
            this.pbHeaderIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbHeaderIcon.TabIndex = 0;
            this.pbHeaderIcon.TabStop = false;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 19F);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(135, 18);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(340, 51);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Driver License Info";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(231)))), ((int)(((byte)(255)))));
            this.lblSubtitle.Location = new System.Drawing.Point(141, 83);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(146, 30);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "[License Class]";
            // 
            // btnActiveChip
            // 
            this.btnActiveChip.BackColor = System.Drawing.Color.Transparent;
            this.btnActiveChip.BorderRadius = 14;
            this.btnActiveChip.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnActiveChip.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.btnActiveChip.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnActiveChip.ForeColor = System.Drawing.Color.White;
            this.btnActiveChip.Location = new System.Drawing.Point(840, 48);
            this.btnActiveChip.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnActiveChip.Name = "btnActiveChip";
            this.btnActiveChip.Size = new System.Drawing.Size(186, 46);
            this.btnActiveChip.TabIndex = 3;
            this.btnActiveChip.TabStop = false;
            this.btnActiveChip.Text = "ACTIVE";
            // 
            // btnDetainedChip
            // 
            this.btnDetainedChip.BackColor = System.Drawing.Color.Transparent;
            this.btnDetainedChip.BorderRadius = 14;
            this.btnDetainedChip.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnDetainedChip.FillColor = System.Drawing.Color.White;
            this.btnDetainedChip.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnDetainedChip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnDetainedChip.Location = new System.Drawing.Point(1041, 48);
            this.btnDetainedChip.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnDetainedChip.Name = "btnDetainedChip";
            this.btnDetainedChip.Size = new System.Drawing.Size(213, 46);
            this.btnDetainedChip.TabIndex = 4;
            this.btnDetainedChip.TabStop = false;
            this.btnDetainedChip.Text = "NOT DETAINED";
            // 
            // pnlPhotoCard
            // 
            this.pnlPhotoCard.BackColor = System.Drawing.Color.Transparent;
            this.pnlPhotoCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.pnlPhotoCard.BorderRadius = 14;
            this.pnlPhotoCard.BorderThickness = 1;
            this.pnlPhotoCard.Controls.Add(this.pbPerson);
            this.pnlPhotoCard.Controls.Add(this.lblFullName);
            this.pnlPhotoCard.Controls.Add(this.lblDriverTag);
            this.pnlPhotoCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.pnlPhotoCard.Location = new System.Drawing.Point(36, 172);
            this.pnlPhotoCard.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlPhotoCard.Name = "pnlPhotoCard";
            this.pnlPhotoCard.Size = new System.Drawing.Size(348, 600);
            this.pnlPhotoCard.TabIndex = 2;
            // 
            // pbPerson
            // 
            this.pbPerson.BackColor = System.Drawing.Color.Transparent;
            this.pbPerson.BorderRadius = 12;
            this.pbPerson.ImageRotate = 0F;
            this.pbPerson.Location = new System.Drawing.Point(24, 25);
            this.pbPerson.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pbPerson.Name = "pbPerson";
            this.pbPerson.Size = new System.Drawing.Size(300, 385);
            this.pbPerson.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbPerson.TabIndex = 0;
            this.pbPerson.TabStop = false;
            // 
            // lblFullName
            // 
            this.lblFullName.BackColor = System.Drawing.Color.Transparent;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.lblFullName.Location = new System.Drawing.Point(12, 428);
            this.lblFullName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(324, 86);
            this.lblFullName.TabIndex = 1;
            this.lblFullName.Text = "[Full Name]";
            this.lblFullName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDriverTag
            // 
            this.lblDriverTag.BackColor = System.Drawing.Color.Transparent;
            this.lblDriverTag.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDriverTag.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblDriverTag.Location = new System.Drawing.Point(12, 520);
            this.lblDriverTag.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDriverTag.Name = "lblDriverTag";
            this.lblDriverTag.Size = new System.Drawing.Size(324, 46);
            this.lblDriverTag.TabIndex = 2;
            this.lblDriverTag.Text = "License #[??]";
            this.lblDriverTag.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlDetails
            // 
            this.pnlDetails.BackColor = System.Drawing.Color.Transparent;
            this.pnlDetails.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.pnlDetails.BorderRadius = 14;
            this.pnlDetails.BorderThickness = 1;
            this.pnlDetails.Controls.Add(this.lblSectionDetails);
            this.pnlDetails.Controls.Add(this.pbClass);
            this.pnlDetails.Controls.Add(this.lblClassCaption);
            this.pnlDetails.Controls.Add(this.lblClass);
            this.pnlDetails.Controls.Add(this.pbLicenseID);
            this.pnlDetails.Controls.Add(this.lblLicenseIDCaption);
            this.pnlDetails.Controls.Add(this.lblLicenseID);
            this.pnlDetails.Controls.Add(this.pbNationalNo);
            this.pnlDetails.Controls.Add(this.lblNationalNoCaption);
            this.pnlDetails.Controls.Add(this.lblNationalNo);
            this.pnlDetails.Controls.Add(this.pbGender);
            this.pnlDetails.Controls.Add(this.lblGenderCaption);
            this.pnlDetails.Controls.Add(this.lblGender);
            this.pnlDetails.Controls.Add(this.pbIssueReason);
            this.pnlDetails.Controls.Add(this.lblIssueReasonCaption);
            this.pnlDetails.Controls.Add(this.lblIssueReason);
            this.pnlDetails.Controls.Add(this.pbDateOfBirth);
            this.pnlDetails.Controls.Add(this.lblDateOfBirthCaption);
            this.pnlDetails.Controls.Add(this.lblDateOfBirth);
            this.pnlDetails.Controls.Add(this.pbDriverID);
            this.pnlDetails.Controls.Add(this.lblDriverIDCaption);
            this.pnlDetails.Controls.Add(this.lblDriverID);
            this.pnlDetails.Controls.Add(this.pbIssueDate);
            this.pnlDetails.Controls.Add(this.lblIssueDateCaption);
            this.pnlDetails.Controls.Add(this.lblIssueDate);
            this.pnlDetails.Controls.Add(this.pbExpirationDate);
            this.pnlDetails.Controls.Add(this.lblExpirationDateCaption);
            this.pnlDetails.Controls.Add(this.lblExpirationDate);
            this.pnlDetails.Controls.Add(this.pbIsDetained);
            this.pnlDetails.Controls.Add(this.lblIsDetainedCaption);
            this.pnlDetails.Controls.Add(this.lblIsDetained);
            this.pnlDetails.Controls.Add(this.pbNotes);
            this.pnlDetails.Controls.Add(this.lblNotesCaption);
            this.pnlDetails.Controls.Add(this.lblNotes);
            this.pnlDetails.FillColor = System.Drawing.Color.White;
            this.pnlDetails.Location = new System.Drawing.Point(408, 172);
            this.pnlDetails.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Size = new System.Drawing.Size(846, 489);
            this.pnlDetails.TabIndex = 1;
            // 
            // lblSectionDetails
            // 
            this.lblSectionDetails.AutoSize = true;
            this.lblSectionDetails.BackColor = System.Drawing.Color.Transparent;
            this.lblSectionDetails.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblSectionDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.lblSectionDetails.Location = new System.Drawing.Point(27, 22);
            this.lblSectionDetails.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSectionDetails.Name = "lblSectionDetails";
            this.lblSectionDetails.Size = new System.Drawing.Size(151, 25);
            this.lblSectionDetails.TabIndex = 0;
            this.lblSectionDetails.Text = "LICENSE DETAILS";
            // 
            // pbClass
            // 
            this.pbClass.BackColor = System.Drawing.Color.Transparent;
            this.pbClass.Image = global::DVLD_PresentationLayer.Properties.Resources.License_Type_32;
            this.pbClass.Location = new System.Drawing.Point(30, 80);
            this.pbClass.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pbClass.Name = "pbClass";
            this.pbClass.Size = new System.Drawing.Size(36, 37);
            this.pbClass.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbClass.TabIndex = 1;
            this.pbClass.TabStop = false;
            // 
            // lblClassCaption
            // 
            this.lblClassCaption.AutoSize = true;
            this.lblClassCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblClassCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblClassCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblClassCaption.Location = new System.Drawing.Point(81, 71);
            this.lblClassCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblClassCaption.Name = "lblClassCaption";
            this.lblClassCaption.Size = new System.Drawing.Size(53, 20);
            this.lblClassCaption.TabIndex = 2;
            this.lblClassCaption.Text = "CLASS";
            // 
            // lblClass
            // 
            this.lblClass.AutoEllipsis = true;
            this.lblClass.BackColor = System.Drawing.Color.Transparent;
            this.lblClass.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblClass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblClass.Location = new System.Drawing.Point(81, 95);
            this.lblClass.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(345, 34);
            this.lblClass.TabIndex = 3;
            this.lblClass.Text = "[????]";
            // 
            // pbLicenseID
            // 
            this.pbLicenseID.BackColor = System.Drawing.Color.Transparent;
            this.pbLicenseID.Image = global::DVLD_PresentationLayer.Properties.Resources.License_View_32;
            this.pbLicenseID.Location = new System.Drawing.Point(30, 148);
            this.pbLicenseID.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pbLicenseID.Name = "pbLicenseID";
            this.pbLicenseID.Size = new System.Drawing.Size(36, 37);
            this.pbLicenseID.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbLicenseID.TabIndex = 4;
            this.pbLicenseID.TabStop = false;
            // 
            // lblLicenseIDCaption
            // 
            this.lblLicenseIDCaption.AutoSize = true;
            this.lblLicenseIDCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblLicenseIDCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblLicenseIDCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblLicenseIDCaption.Location = new System.Drawing.Point(81, 138);
            this.lblLicenseIDCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLicenseIDCaption.Name = "lblLicenseIDCaption";
            this.lblLicenseIDCaption.Size = new System.Drawing.Size(87, 20);
            this.lblLicenseIDCaption.TabIndex = 5;
            this.lblLicenseIDCaption.Text = "LICENSE ID";
            // 
            // lblLicenseID
            // 
            this.lblLicenseID.AutoEllipsis = true;
            this.lblLicenseID.BackColor = System.Drawing.Color.Transparent;
            this.lblLicenseID.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblLicenseID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblLicenseID.Location = new System.Drawing.Point(81, 163);
            this.lblLicenseID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLicenseID.Name = "lblLicenseID";
            this.lblLicenseID.Size = new System.Drawing.Size(345, 34);
            this.lblLicenseID.TabIndex = 6;
            this.lblLicenseID.Text = "[????]";
            // 
            // pbNationalNo
            // 
            this.pbNationalNo.BackColor = System.Drawing.Color.Transparent;
            this.pbNationalNo.Image = global::DVLD_PresentationLayer.Properties.Resources.PersonDetails_32;
            this.pbNationalNo.Location = new System.Drawing.Point(30, 215);
            this.pbNationalNo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pbNationalNo.Name = "pbNationalNo";
            this.pbNationalNo.Size = new System.Drawing.Size(36, 37);
            this.pbNationalNo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbNationalNo.TabIndex = 7;
            this.pbNationalNo.TabStop = false;
            // 
            // lblNationalNoCaption
            // 
            this.lblNationalNoCaption.AutoSize = true;
            this.lblNationalNoCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblNationalNoCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblNationalNoCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblNationalNoCaption.Location = new System.Drawing.Point(81, 206);
            this.lblNationalNoCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNationalNoCaption.Name = "lblNationalNoCaption";
            this.lblNationalNoCaption.Size = new System.Drawing.Size(117, 20);
            this.lblNationalNoCaption.TabIndex = 8;
            this.lblNationalNoCaption.Text = "NATIONAL NO.";
            // 
            // lblNationalNo
            // 
            this.lblNationalNo.AutoEllipsis = true;
            this.lblNationalNo.BackColor = System.Drawing.Color.Transparent;
            this.lblNationalNo.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblNationalNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblNationalNo.Location = new System.Drawing.Point(81, 231);
            this.lblNationalNo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNationalNo.Name = "lblNationalNo";
            this.lblNationalNo.Size = new System.Drawing.Size(345, 34);
            this.lblNationalNo.TabIndex = 9;
            this.lblNationalNo.Text = "[????]";
            // 
            // pbGender
            // 
            this.pbGender.BackColor = System.Drawing.Color.Transparent;
            this.pbGender.Image = global::DVLD_PresentationLayer.Properties.Resources.Person_32;
            this.pbGender.Location = new System.Drawing.Point(30, 283);
            this.pbGender.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pbGender.Name = "pbGender";
            this.pbGender.Size = new System.Drawing.Size(36, 37);
            this.pbGender.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbGender.TabIndex = 10;
            this.pbGender.TabStop = false;
            // 
            // lblGenderCaption
            // 
            this.lblGenderCaption.AutoSize = true;
            this.lblGenderCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblGenderCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblGenderCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblGenderCaption.Location = new System.Drawing.Point(81, 274);
            this.lblGenderCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGenderCaption.Name = "lblGenderCaption";
            this.lblGenderCaption.Size = new System.Drawing.Size(69, 20);
            this.lblGenderCaption.TabIndex = 11;
            this.lblGenderCaption.Text = "GENDER";
            // 
            // lblGender
            // 
            this.lblGender.AutoEllipsis = true;
            this.lblGender.BackColor = System.Drawing.Color.Transparent;
            this.lblGender.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblGender.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblGender.Location = new System.Drawing.Point(81, 298);
            this.lblGender.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(345, 34);
            this.lblGender.TabIndex = 12;
            this.lblGender.Text = "[????]";
            // 
            // pbIssueReason
            // 
            this.pbIssueReason.BackColor = System.Drawing.Color.Transparent;
            this.pbIssueReason.Image = global::DVLD_PresentationLayer.Properties.Resources.IssueDrivingLicense_32;
            this.pbIssueReason.Location = new System.Drawing.Point(30, 351);
            this.pbIssueReason.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pbIssueReason.Name = "pbIssueReason";
            this.pbIssueReason.Size = new System.Drawing.Size(36, 37);
            this.pbIssueReason.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbIssueReason.TabIndex = 13;
            this.pbIssueReason.TabStop = false;
            // 
            // lblIssueReasonCaption
            // 
            this.lblIssueReasonCaption.AutoSize = true;
            this.lblIssueReasonCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblIssueReasonCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblIssueReasonCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblIssueReasonCaption.Location = new System.Drawing.Point(81, 342);
            this.lblIssueReasonCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIssueReasonCaption.Name = "lblIssueReasonCaption";
            this.lblIssueReasonCaption.Size = new System.Drawing.Size(113, 20);
            this.lblIssueReasonCaption.TabIndex = 14;
            this.lblIssueReasonCaption.Text = "ISSUE REASON";
            // 
            // lblIssueReason
            // 
            this.lblIssueReason.AutoEllipsis = true;
            this.lblIssueReason.BackColor = System.Drawing.Color.Transparent;
            this.lblIssueReason.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblIssueReason.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblIssueReason.Location = new System.Drawing.Point(81, 366);
            this.lblIssueReason.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIssueReason.Name = "lblIssueReason";
            this.lblIssueReason.Size = new System.Drawing.Size(345, 34);
            this.lblIssueReason.TabIndex = 15;
            this.lblIssueReason.Text = "[????]";
            // 
            // pbDateOfBirth
            // 
            this.pbDateOfBirth.BackColor = System.Drawing.Color.Transparent;
            this.pbDateOfBirth.Image = global::DVLD_PresentationLayer.Properties.Resources.Calendar_32;
            this.pbDateOfBirth.Location = new System.Drawing.Point(438, 80);
            this.pbDateOfBirth.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pbDateOfBirth.Name = "pbDateOfBirth";
            this.pbDateOfBirth.Size = new System.Drawing.Size(36, 37);
            this.pbDateOfBirth.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbDateOfBirth.TabIndex = 16;
            this.pbDateOfBirth.TabStop = false;
            // 
            // lblDateOfBirthCaption
            // 
            this.lblDateOfBirthCaption.AutoSize = true;
            this.lblDateOfBirthCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblDateOfBirthCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDateOfBirthCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblDateOfBirthCaption.Location = new System.Drawing.Point(489, 71);
            this.lblDateOfBirthCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateOfBirthCaption.Name = "lblDateOfBirthCaption";
            this.lblDateOfBirthCaption.Size = new System.Drawing.Size(119, 20);
            this.lblDateOfBirthCaption.TabIndex = 17;
            this.lblDateOfBirthCaption.Text = "DATE OF BIRTH";
            // 
            // lblDateOfBirth
            // 
            this.lblDateOfBirth.AutoEllipsis = true;
            this.lblDateOfBirth.BackColor = System.Drawing.Color.Transparent;
            this.lblDateOfBirth.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblDateOfBirth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblDateOfBirth.Location = new System.Drawing.Point(489, 95);
            this.lblDateOfBirth.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateOfBirth.Name = "lblDateOfBirth";
            this.lblDateOfBirth.Size = new System.Drawing.Size(345, 34);
            this.lblDateOfBirth.TabIndex = 18;
            this.lblDateOfBirth.Text = "[????]";
            // 
            // pbDriverID
            // 
            this.pbDriverID.BackColor = System.Drawing.Color.Transparent;
            this.pbDriverID.Image = global::DVLD_PresentationLayer.Properties.Resources.Driver_License_48;
            this.pbDriverID.Location = new System.Drawing.Point(438, 148);
            this.pbDriverID.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pbDriverID.Name = "pbDriverID";
            this.pbDriverID.Size = new System.Drawing.Size(36, 37);
            this.pbDriverID.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbDriverID.TabIndex = 19;
            this.pbDriverID.TabStop = false;
            // 
            // lblDriverIDCaption
            // 
            this.lblDriverIDCaption.AutoSize = true;
            this.lblDriverIDCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblDriverIDCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblDriverIDCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblDriverIDCaption.Location = new System.Drawing.Point(489, 138);
            this.lblDriverIDCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDriverIDCaption.Name = "lblDriverIDCaption";
            this.lblDriverIDCaption.Size = new System.Drawing.Size(83, 20);
            this.lblDriverIDCaption.TabIndex = 20;
            this.lblDriverIDCaption.Text = "DRIVER ID";
            // 
            // lblDriverID
            // 
            this.lblDriverID.AutoEllipsis = true;
            this.lblDriverID.BackColor = System.Drawing.Color.Transparent;
            this.lblDriverID.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblDriverID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblDriverID.Location = new System.Drawing.Point(489, 163);
            this.lblDriverID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDriverID.Name = "lblDriverID";
            this.lblDriverID.Size = new System.Drawing.Size(345, 34);
            this.lblDriverID.TabIndex = 21;
            this.lblDriverID.Text = "[????]";
            // 
            // pbIssueDate
            // 
            this.pbIssueDate.BackColor = System.Drawing.Color.Transparent;
            this.pbIssueDate.Image = global::DVLD_PresentationLayer.Properties.Resources.Calendar_32;
            this.pbIssueDate.Location = new System.Drawing.Point(438, 215);
            this.pbIssueDate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pbIssueDate.Name = "pbIssueDate";
            this.pbIssueDate.Size = new System.Drawing.Size(36, 37);
            this.pbIssueDate.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbIssueDate.TabIndex = 22;
            this.pbIssueDate.TabStop = false;
            // 
            // lblIssueDateCaption
            // 
            this.lblIssueDateCaption.AutoSize = true;
            this.lblIssueDateCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblIssueDateCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblIssueDateCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblIssueDateCaption.Location = new System.Drawing.Point(489, 206);
            this.lblIssueDateCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIssueDateCaption.Name = "lblIssueDateCaption";
            this.lblIssueDateCaption.Size = new System.Drawing.Size(91, 20);
            this.lblIssueDateCaption.TabIndex = 23;
            this.lblIssueDateCaption.Text = "ISSUE DATE";
            // 
            // lblIssueDate
            // 
            this.lblIssueDate.AutoEllipsis = true;
            this.lblIssueDate.BackColor = System.Drawing.Color.Transparent;
            this.lblIssueDate.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblIssueDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblIssueDate.Location = new System.Drawing.Point(489, 231);
            this.lblIssueDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIssueDate.Name = "lblIssueDate";
            this.lblIssueDate.Size = new System.Drawing.Size(345, 34);
            this.lblIssueDate.TabIndex = 24;
            this.lblIssueDate.Text = "[????]";
            // 
            // pbExpirationDate
            // 
            this.pbExpirationDate.BackColor = System.Drawing.Color.Transparent;
            this.pbExpirationDate.Image = global::DVLD_PresentationLayer.Properties.Resources.Calendar_32;
            this.pbExpirationDate.Location = new System.Drawing.Point(438, 283);
            this.pbExpirationDate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pbExpirationDate.Name = "pbExpirationDate";
            this.pbExpirationDate.Size = new System.Drawing.Size(36, 37);
            this.pbExpirationDate.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbExpirationDate.TabIndex = 25;
            this.pbExpirationDate.TabStop = false;
            // 
            // lblExpirationDateCaption
            // 
            this.lblExpirationDateCaption.AutoSize = true;
            this.lblExpirationDateCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblExpirationDateCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblExpirationDateCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblExpirationDateCaption.Location = new System.Drawing.Point(489, 274);
            this.lblExpirationDateCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblExpirationDateCaption.Name = "lblExpirationDateCaption";
            this.lblExpirationDateCaption.Size = new System.Drawing.Size(140, 20);
            this.lblExpirationDateCaption.TabIndex = 26;
            this.lblExpirationDateCaption.Text = "EXPIRATION DATE";
            // 
            // lblExpirationDate
            // 
            this.lblExpirationDate.AutoEllipsis = true;
            this.lblExpirationDate.BackColor = System.Drawing.Color.Transparent;
            this.lblExpirationDate.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblExpirationDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblExpirationDate.Location = new System.Drawing.Point(489, 298);
            this.lblExpirationDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblExpirationDate.Name = "lblExpirationDate";
            this.lblExpirationDate.Size = new System.Drawing.Size(345, 34);
            this.lblExpirationDate.TabIndex = 27;
            this.lblExpirationDate.Text = "[????]";
            // 
            // pbIsDetained
            // 
            this.pbIsDetained.BackColor = System.Drawing.Color.Transparent;
            this.pbIsDetained.Image = global::DVLD_PresentationLayer.Properties.Resources.Detained_Driving_License_32;
            this.pbIsDetained.Location = new System.Drawing.Point(438, 351);
            this.pbIsDetained.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pbIsDetained.Name = "pbIsDetained";
            this.pbIsDetained.Size = new System.Drawing.Size(36, 37);
            this.pbIsDetained.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbIsDetained.TabIndex = 28;
            this.pbIsDetained.TabStop = false;
            // 
            // lblIsDetainedCaption
            // 
            this.lblIsDetainedCaption.AutoSize = true;
            this.lblIsDetainedCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblIsDetainedCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblIsDetainedCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblIsDetainedCaption.Location = new System.Drawing.Point(489, 342);
            this.lblIsDetainedCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIsDetainedCaption.Name = "lblIsDetainedCaption";
            this.lblIsDetainedCaption.Size = new System.Drawing.Size(83, 20);
            this.lblIsDetainedCaption.TabIndex = 29;
            this.lblIsDetainedCaption.Text = "DETAINED";
            // 
            // lblIsDetained
            // 
            this.lblIsDetained.AutoEllipsis = true;
            this.lblIsDetained.BackColor = System.Drawing.Color.Transparent;
            this.lblIsDetained.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblIsDetained.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblIsDetained.Location = new System.Drawing.Point(489, 366);
            this.lblIsDetained.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIsDetained.Name = "lblIsDetained";
            this.lblIsDetained.Size = new System.Drawing.Size(345, 34);
            this.lblIsDetained.TabIndex = 30;
            this.lblIsDetained.Text = "[????]";
            // 
            // pbNotes
            // 
            this.pbNotes.BackColor = System.Drawing.Color.Transparent;
            this.pbNotes.Image = global::DVLD_PresentationLayer.Properties.Resources.Notes_32;
            this.pbNotes.Location = new System.Drawing.Point(30, 418);
            this.pbNotes.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pbNotes.Name = "pbNotes";
            this.pbNotes.Size = new System.Drawing.Size(36, 37);
            this.pbNotes.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbNotes.TabIndex = 31;
            this.pbNotes.TabStop = false;
            // 
            // lblNotesCaption
            // 
            this.lblNotesCaption.AutoSize = true;
            this.lblNotesCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblNotesCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblNotesCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblNotesCaption.Location = new System.Drawing.Point(81, 409);
            this.lblNotesCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNotesCaption.Name = "lblNotesCaption";
            this.lblNotesCaption.Size = new System.Drawing.Size(56, 20);
            this.lblNotesCaption.TabIndex = 32;
            this.lblNotesCaption.Text = "NOTES";
            // 
            // lblNotes
            // 
            this.lblNotes.AutoEllipsis = true;
            this.lblNotes.BackColor = System.Drawing.Color.Transparent;
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblNotes.Location = new System.Drawing.Point(81, 434);
            this.lblNotes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(750, 34);
            this.lblNotes.TabIndex = 33;
            this.lblNotes.Text = "[????]";
            // 
            // pnlValidity
            // 
            this.pnlValidity.BackColor = System.Drawing.Color.Transparent;
            this.pnlValidity.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.pnlValidity.BorderRadius = 14;
            this.pnlValidity.BorderThickness = 1;
            this.pnlValidity.Controls.Add(this.lblValidityTitle);
            this.pnlValidity.Controls.Add(this.lblValidityRemaining);
            this.pnlValidity.Controls.Add(this.pbValidity);
            this.pnlValidity.FillColor = System.Drawing.Color.White;
            this.pnlValidity.Location = new System.Drawing.Point(408, 680);
            this.pnlValidity.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlValidity.Name = "pnlValidity";
            this.pnlValidity.Size = new System.Drawing.Size(846, 92);
            this.pnlValidity.TabIndex = 0;
            // 
            // lblValidityTitle
            // 
            this.lblValidityTitle.AutoSize = true;
            this.lblValidityTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblValidityTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblValidityTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.lblValidityTitle.Location = new System.Drawing.Point(27, 14);
            this.lblValidityTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblValidityTitle.Name = "lblValidityTitle";
            this.lblValidityTitle.Size = new System.Drawing.Size(87, 25);
            this.lblValidityTitle.TabIndex = 0;
            this.lblValidityTitle.Text = "VALIDITY";
            // 
            // lblValidityRemaining
            // 
            this.lblValidityRemaining.BackColor = System.Drawing.Color.Transparent;
            this.lblValidityRemaining.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblValidityRemaining.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblValidityRemaining.Location = new System.Drawing.Point(300, 11);
            this.lblValidityRemaining.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblValidityRemaining.Name = "lblValidityRemaining";
            this.lblValidityRemaining.Size = new System.Drawing.Size(519, 31);
            this.lblValidityRemaining.TabIndex = 1;
            this.lblValidityRemaining.Text = "[remaining]";
            this.lblValidityRemaining.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pbValidity
            // 
            this.pbValidity.BorderRadius = 5;
            this.pbValidity.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.pbValidity.Location = new System.Drawing.Point(27, 55);
            this.pbValidity.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pbValidity.Name = "pbValidity";
            this.pbValidity.ProgressColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.pbValidity.ProgressColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(92)))), ((int)(((byte)(246)))));
            this.pbValidity.Size = new System.Drawing.Size(792, 15);
            this.pbValidity.TabIndex = 2;
            this.pbValidity.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            // 
            // ctrlDriverLicenseInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlValidity);
            this.Controls.Add(this.pnlDetails);
            this.Controls.Add(this.pnlPhotoCard);
            this.Controls.Add(this.pnlHeader);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "ctrlDriverLicenseInfo";
            this.Size = new System.Drawing.Size(1290, 800);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbHeaderIcon)).EndInit();
            this.pnlPhotoCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbPerson)).EndInit();
            this.pnlDetails.ResumeLayout(false);
            this.pnlDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbClass)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLicenseID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbNationalNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbGender)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIssueReason)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDateOfBirth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDriverID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIssueDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbExpirationDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbIsDetained)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbNotes)).EndInit();
            this.pnlValidity.ResumeLayout(false);
            this.pnlValidity.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2GradientPanel pnlHeader;
        private System.Windows.Forms.PictureBox pbHeaderIcon;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private Guna.UI2.WinForms.Guna2Button btnActiveChip;
        private Guna.UI2.WinForms.Guna2Button btnDetainedChip;
        private Guna.UI2.WinForms.Guna2Panel pnlPhotoCard;
        private Guna.UI2.WinForms.Guna2PictureBox pbPerson;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblDriverTag;
        private Guna.UI2.WinForms.Guna2Panel pnlDetails;
        private System.Windows.Forms.Label lblSectionDetails;
        private System.Windows.Forms.PictureBox pbClass;
        private System.Windows.Forms.Label lblClassCaption;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.PictureBox pbLicenseID;
        private System.Windows.Forms.Label lblLicenseIDCaption;
        private System.Windows.Forms.Label lblLicenseID;
        private System.Windows.Forms.PictureBox pbNationalNo;
        private System.Windows.Forms.Label lblNationalNoCaption;
        private System.Windows.Forms.Label lblNationalNo;
        private System.Windows.Forms.PictureBox pbGender;
        private System.Windows.Forms.Label lblGenderCaption;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.PictureBox pbIssueReason;
        private System.Windows.Forms.Label lblIssueReasonCaption;
        private System.Windows.Forms.Label lblIssueReason;
        private System.Windows.Forms.PictureBox pbDateOfBirth;
        private System.Windows.Forms.Label lblDateOfBirthCaption;
        private System.Windows.Forms.Label lblDateOfBirth;
        private System.Windows.Forms.PictureBox pbDriverID;
        private System.Windows.Forms.Label lblDriverIDCaption;
        private System.Windows.Forms.Label lblDriverID;
        private System.Windows.Forms.PictureBox pbIssueDate;
        private System.Windows.Forms.Label lblIssueDateCaption;
        private System.Windows.Forms.Label lblIssueDate;
        private System.Windows.Forms.PictureBox pbExpirationDate;
        private System.Windows.Forms.Label lblExpirationDateCaption;
        private System.Windows.Forms.Label lblExpirationDate;
        private System.Windows.Forms.PictureBox pbIsDetained;
        private System.Windows.Forms.Label lblIsDetainedCaption;
        private System.Windows.Forms.Label lblIsDetained;
        private System.Windows.Forms.PictureBox pbNotes;
        private System.Windows.Forms.Label lblNotesCaption;
        private System.Windows.Forms.Label lblNotes;
        private Guna.UI2.WinForms.Guna2Panel pnlValidity;
        private System.Windows.Forms.Label lblValidityTitle;
        private System.Windows.Forms.Label lblValidityRemaining;
        private Guna.UI2.WinForms.Guna2ProgressBar pbValidity;
    }
}
