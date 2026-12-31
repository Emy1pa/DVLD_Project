using DVLD_BusinessLayer;
using DVLD_PresentationLayer.Applications;
using DVLD_PresentationLayer.Global_Classes;
using DVLD_PresentationLayer.Properties;
using DVLD_PresentationLayer.Users;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer
{
    public partial class frmMain : Form
    {
        // Couleurs du thème (les mêmes que l'écran de connexion)
        static readonly Color clrAccent    = Color.FromArgb(79, 70, 229);
        static readonly Color clrAccentBg  = Color.FromArgb(238, 242, 255);
        static readonly Color clrText      = Color.FromArgb(31, 41, 55);
        static readonly Color clrMuted     = Color.FromArgb(107, 114, 128);
        static readonly Color clrBorder    = Color.FromArgb(229, 231, 235);

        public frmMain(clsUser U)
        {
            InitializeComponent();
            clsGlobal.CurrentUser = U;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            menuStrip1.Renderer = new clsTheme.clsMenuRenderer();

            string UserName = clsGlobal.CurrentUser != null ? clsGlobal.CurrentUser.UserName : "";

            lblGreeting.Text = _GetGreeting() + ", " + UserName;
            lblDate.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy", CultureInfo.GetCultureInfo("en-US"));
            lblCurrentUser.Text = "Logged in as:  " + UserName;

            _LoadQuickActions();
        }

        private string _GetGreeting()
        {
            int Hour = DateTime.Now.Hour;

            if (Hour < 12) return "Good morning";
            if (Hour < 18) return "Good afternoon";
            return "Good evening";
        }

        // ---------------- Les cartes "Quick actions" ----------------
        private void _LoadQuickActions()
        {
            flpTiles.Controls.Clear();

            _AddTile("Local Driving License Applications", "Manage applications, tests and licenses",
                Resources.Manage_Applications_64, localDrivingLicenseApplicationsToolStripMenuItem_Click);

            _AddTile("New Local License", "Start a new local driving license application",
                Resources.Local_32, localLicenseToolStripMenuItem_Click);

            _AddTile("People", "Add, edit and search people",
                Resources.People_64, peopleToolStripMenuItem_Click);

            _AddTile("Users", "Manage system users and permissions",
                Resources.Users_2_400, usersToolStripMenuItem_Click);

            _AddTile("Application Types", "Edit application titles and fees",
                Resources.Application_Types_64, manageApplicationTypesToolStripMenuItem_Click);

            _AddTile("Test Types", "Edit test titles, descriptions and fees",
                Resources.Test_Type_64, manageTestTypesToolStripMenuItem_Click);
        }

        private void _AddTile(string Title, string Description, Image Icon, EventHandler OnClick)
        {
            Guna2Panel Tile = new Guna2Panel();
            Tile.Size = new Size(340, 170);
            Tile.Margin = new Padding(0, 0, 24, 24);
            Tile.BorderRadius = 14;
            Tile.BorderColor = clrBorder;
            Tile.BorderThickness = 1;
            Tile.FillColor = Color.White;
            Tile.BackColor = Color.Transparent;

            Panel IconBox = new Panel();
            IconBox.Size = new Size(60, 60);
            IconBox.Location = new Point(24, 22);
            IconBox.BackColor = clrAccentBg;

            PictureBox Picture = new PictureBox();
            Picture.Image = Icon;
            Picture.SizeMode = PictureBoxSizeMode.Zoom;
            Picture.Size = new Size(40, 40);
            Picture.Location = new Point(10, 10);
            Picture.BackColor = Color.Transparent;
            IconBox.Controls.Add(Picture);

            Label lblTitle = new Label();
            lblTitle.Text = Title;
            lblTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblTitle.ForeColor = clrText;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(300, 32);
            lblTitle.Location = new Point(22, 94);
            lblTitle.AutoEllipsis = true;

            Label lblDescription = new Label();
            lblDescription.Text = Description;
            lblDescription.Font = new Font("Segoe UI", 9.5F);
            lblDescription.ForeColor = clrMuted;
            lblDescription.BackColor = Color.Transparent;
            lblDescription.AutoSize = false;
            lblDescription.Size = new Size(300, 30);
            lblDescription.Location = new Point(22, 128);
            lblDescription.AutoEllipsis = true;

            Tile.Controls.Add(IconBox);
            Tile.Controls.Add(lblTitle);
            Tile.Controls.Add(lblDescription);

            // Toute la carte est cliquable + effet au survol
            foreach (Control c in new Control[] { Tile, IconBox, Picture, lblTitle, lblDescription })
            {
                c.Cursor = Cursors.Hand;
                c.Click += OnClick;
                c.MouseEnter += (s, ev) =>
                {
                    Tile.BorderColor = clrAccent;
                    Tile.FillColor = Color.FromArgb(250, 250, 255);
                };
                c.MouseLeave += (s, ev) =>
                {
                    // On ne quitte la carte que si la souris est vraiment sortie
                    if (!Tile.ClientRectangle.Contains(Tile.PointToClient(Cursor.Position)))
                    {
                        Tile.BorderColor = clrBorder;
                        Tile.FillColor = Color.White;
                    }
                };
            }

            flpTiles.Controls.Add(Tile);
        }

        // ---------------- Les menus (inchangés) ----------------
        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frmManagePeople = new frmManagePeople();
            frmManagePeople.ShowDialog();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frmManageUsers = new frmManageUsers();
            frmManageUsers.ShowDialog();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = null;

            this.Hide();
            frmLoginScreen frmLoginScreen = new frmLoginScreen();
            frmLoginScreen.ShowDialog();
            this.Close();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frmChangePassword = new frmChangePassword(clsGlobal.CurrentUser.UserID);
            frmChangePassword.ShowDialog();
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserLoginInfo frmUserLoginInfo = new frmUserLoginInfo(clsGlobal.CurrentUser.UserID);
            frmUserLoginInfo.ShowDialog();
        }

        private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmApplicationTypes frmApplicationType = new frmApplicationTypes();
            frmApplicationType.ShowDialog();
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageTestTypes frmManageTestTypes = new frmManageTestTypes();
            frmManageTestTypes.ShowDialog();
        }

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewLocalDrivingLicense frmNewLocalDrivingLicense = new frmNewLocalDrivingLicense(-1);
            frmNewLocalDrivingLicense.ShowDialog();
        }

        private void localDrivingLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDrivingLicenseApplications frmLicenseApplications = new frmDrivingLicenseApplications();
            frmLicenseApplications.ShowDialog();
        }
    }
}
