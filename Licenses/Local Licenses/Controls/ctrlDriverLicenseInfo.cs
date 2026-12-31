using DVLD_BusinessLayer;
using DVLD_PresentationLayer.Properties;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace DVLD_PresentationLayer.Licenses.Local_Licenses.Controls
{
    public partial class ctrlDriverLicenseInfo : UserControl
    {
        // Couleurs des badges (chips)
        private readonly Color clrGreen  = Color.FromArgb(34, 197, 94);
        private readonly Color clrRed    = Color.FromArgb(239, 68, 68);
        private readonly Color clrAccent = Color.FromArgb(79, 70, 229);

        private clsLicense _License;

        // Le permis affiché (null si rien n'est chargé)
        public clsLicense SelectedLicense
        {
            get { return _License; }
        }

        public ctrlDriverLicenseInfo()
        {
            InitializeComponent();

            // Les badges ne sont pas des boutons cliquables : même couleur au survol
            _MakeChipStatic(btnActiveChip);
            _MakeChipStatic(btnDetainedChip);
        }

        // ------------------------------------------------------------
        // Charger et afficher un permis à partir de son LicenseID
        // ------------------------------------------------------------
        public bool LoadInfo(int LicenseID)
        {
            // 1) Le permis
            _License = clsLicense.Find(LicenseID);

            if (_License == null)
            {
                MessageBox.Show("No license found with ID = " + LicenseID, "Not found",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // 2) Le conducteur, puis la personne
            clsDriver Driver = clsDriver.FindByDriverID(_License.DriverID);
            clsPerson Person = (Driver != null) ? clsPerson.Find(Driver.PersonID) : null;

            // 3) La classe du permis
            clsLicenseClasses LicenseClass = clsLicenseClasses.Find(_License.LicenseClass);

            _FillLicenseInfo(LicenseClass);
            _FillPersonInfo(Person);
            _FillStatusChips();
            _FillValidity();

            return true;
        }

        // ---------------- Infos du permis ----------------
        private void _FillLicenseInfo(clsLicenseClasses LicenseClass)
        {
            string ClassName = (LicenseClass != null) ? LicenseClass.ClassName : "Unknown";

            lblSubtitle.Text     = ClassName;
            lblClass.Text        = ClassName;
            lblLicenseID.Text    = _License.LicenseID.ToString();
            lblDriverID.Text     = _License.DriverID.ToString();
            lblIssueDate.Text    = _License.IssueDate.ToString("dd/MM/yyyy");
            lblExpirationDate.Text = _License.ExpirationDate.ToString("dd/MM/yyyy");
            lblIssueReason.Text  = _GetIssueReasonText(_License.IssueReason);
            lblNotes.Text        = string.IsNullOrWhiteSpace(_License.Notes) ? "No Notes" : _License.Notes;
            lblDriverTag.Text    = "License #" + _License.LicenseID + "  •  Driver #" + _License.DriverID;
        }

        // ---------------- Infos de la personne ----------------
        private void _FillPersonInfo(clsPerson Person)
        {
            if (Person == null)
            {
                lblFullName.Text = "Unknown";
                lblNationalNo.Text = lblGender.Text = lblDateOfBirth.Text = "-";
                pbPerson.Image = Resources.Male_512;
                return;
            }

            lblFullName.Text = (Person.FirstName + " " + Person.SecondName + " " +
                                Person.ThirdName + " " + Person.LastName).Replace("  ", " ").Trim();
            lblNationalNo.Text  = Person.NationalNo;
            lblGender.Text      = (Person.Gendor == 0) ? "Male" : "Female";
            lblDateOfBirth.Text = Person.DateOfBirth.ToString("dd/MM/yyyy");

            // Photo : l'image de la personne si elle existe, sinon l'image par défaut selon le genre
            if (!string.IsNullOrEmpty(Person.ImagePath) && File.Exists(Person.ImagePath))
                pbPerson.ImageLocation = Person.ImagePath;
            else
                pbPerson.Image = (Person.Gendor == 0) ? Resources.Male_512 : Resources.Female_512;
        }

        // ---------------- Badges Active / Detained ----------------
        private void _FillStatusChips()
        {
            // Active ?
            _SetChip(btnActiveChip,
                _License.IsActive ? "ACTIVE" : "INACTIVE",
                _License.IsActive ? clrGreen : clrRed, Color.White);

            // Detained ?
            bool IsDetained = _License.IsDetained();
            lblIsDetained.Text = IsDetained ? "Yes" : "No";

            if (IsDetained)
            {
                _SetChip(btnDetainedChip, "DETAINED", clrRed, Color.White);
                lblIsDetained.ForeColor = clrRed;
            }
            else
            {
                _SetChip(btnDetainedChip, "NOT DETAINED", Color.White, clrAccent);
            }
        }

        // ---------------- Barre de validité ----------------
        private void _FillValidity()
        {
            double TotalDays   = (_License.ExpirationDate - _License.IssueDate).TotalDays;
            double ElapsedDays = (DateTime.Now - _License.IssueDate).TotalDays;

            // Pourcentage du temps écoulé (entre 0 et 100)
            int Percent = (TotalDays <= 0) ? 100 : (int)(ElapsedDays / TotalDays * 100);
            pbValidity.Value = Math.Max(0, Math.Min(100, Percent));

            if (DateTime.Now > _License.ExpirationDate)
            {
                lblValidityRemaining.Text = "Expired on " + _License.ExpirationDate.ToString("dd/MM/yyyy");
                lblValidityRemaining.ForeColor = clrRed;
                pbValidity.ProgressColor = pbValidity.ProgressColor2 = clrRed;
                return;
            }

            int DaysLeft = (int)(_License.ExpirationDate - DateTime.Now).TotalDays;
            int Years  = DaysLeft / 365;
            int Months = (DaysLeft % 365) / 30;

            if (Years > 0)
                lblValidityRemaining.Text = Years + " year(s), " + Months + " month(s) left";
            else if (Months > 0)
                lblValidityRemaining.Text = Months + " month(s) left";
            else
                lblValidityRemaining.Text = DaysLeft + " day(s) left";
        }

        // ---------------- Petites fonctions d'aide ----------------
        private string _GetIssueReasonText(clsLicense.enIssueReason Reason)
        {
            switch (Reason)
            {
                case clsLicense.enIssueReason.FirstTime:             return "First Time";
                case clsLicense.enIssueReason.Renew:                 return "Renew";
                case clsLicense.enIssueReason.ReplacementForDamaged: return "Replacement for Damaged";
                case clsLicense.enIssueReason.ReplacementForLost:    return "Replacement for Lost";
                default:                                             return "Unknown";
            }
        }

        private void _SetChip(Guna.UI2.WinForms.Guna2Button Chip, string Text, Color Back, Color Fore)
        {
            Chip.Text = Text;
            Chip.FillColor = Back;
            Chip.ForeColor = Fore;
            Chip.HoverState.FillColor = Back;
            Chip.HoverState.ForeColor = Fore;
        }

        private void _MakeChipStatic(Guna.UI2.WinForms.Guna2Button Chip)
        {
            Chip.HoverState.FillColor = Chip.FillColor;
            Chip.HoverState.ForeColor = Chip.ForeColor;
            Chip.PressedColor = Chip.FillColor;
            Chip.Animated = false;
        }

        
    }
}
