using DVLD_BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer.Applications
{
    public partial class frmEditApplicationTypes : Form
    {

        int _ApplicationTypeID;
        clsApplicationTypes _ApplicationTypes;
        public frmEditApplicationTypes(int ApplicationTypeID)
        {
            InitializeComponent();
            _ApplicationTypeID = ApplicationTypeID;

        }

        private void _LoadData()
        {


            _ApplicationTypes = clsApplicationTypes.Find(_ApplicationTypeID);

            if (_ApplicationTypes == null)
            {
                MessageBox.Show("This form will be closed because No Application Type with ID = " + _ApplicationTypeID);
                this.Close();
                return;
            }


            lblID.Text = _ApplicationTypes.ID.ToString();
            txtTitle.Text = _ApplicationTypes.ApplicationTypeTitle;
            txtFees.Text = _ApplicationTypes.ApplicationFees.ToString();
        }

        private void frmEditApplicationTypes_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private bool _IsFormDirty()
        {
            bool isApplicationTitleChanged = 
                txtTitle.Text.Trim() != _ApplicationTypes.ApplicationTypeTitle.Trim();

            bool isApplicationFeesChanged =
                txtFees.Text.Trim() != _ApplicationTypes.ApplicationFees.ToString().Trim();

            return isApplicationTitleChanged || isApplicationFeesChanged;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show(
                    "Some fields are not valid. Hover over the red icons to see the error.", // message
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                ); return;
            }
            
            if (!_IsFormDirty())
            {
                MessageBox.Show("No changes detected.");
                return;
            }

            _ApplicationTypes.ApplicationTypeTitle = txtTitle.Text;

            string FeesText = txtFees.Text.Trim().Replace(',', '.');

            if (!decimal.TryParse(FeesText, System.Globalization.NumberStyles.Number,
                                  System.Globalization.CultureInfo.InvariantCulture, out decimal fees))
            {
                MessageBox.Show("Invalid Fees Value.");
                txtFees.Focus();
                return;
            }

            _ApplicationTypes.ApplicationFees = fees;


            if (_ApplicationTypes._Save())
            {

                MessageBox.Show("Data Saved Successfully.");
            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.");
            }







        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtTitle, "Title is required.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtTitle, null);
            }
        }

        private void txtFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFees.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFees, "Fees is required.");
            }
            else if (!decimal.TryParse(txtFees.Text.Trim().Replace(',', '.'), System.Globalization.NumberStyles.Number,
                                  System.Globalization.CultureInfo.InvariantCulture, out decimal fees))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFees, "Invalid Fees Value.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtFees, null);
            }
        }
    }
}
