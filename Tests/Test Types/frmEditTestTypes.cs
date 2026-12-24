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
    public partial class frmEditTestTypes : Form
    {
        int _TestTypeID;
        clsTestTypes _TestTypes;
        public frmEditTestTypes(int TestTypeID)
        {
            InitializeComponent();
            _TestTypeID = TestTypeID;
        }

        private void _LoadData()
        {


            _TestTypes = clsTestTypes.Find(_TestTypeID);

            if (_TestTypes == null)
            {
                MessageBox.Show("This form will be closed because No Test Type with ID = " + _TestTypeID);
                this.Close();
                return;
            }


            lblID.Text = _TestTypes.ID.ToString();
            txtTitle.Text = _TestTypes.TestTypeTitle;
            txtDescription.Text = _TestTypes.TestTypeDescription;
            txtFees.Text = _TestTypes.TestTypeFees.ToString();
        }


        private void frmEditTestTypes_Load(object sender, EventArgs e)
        {
            _LoadData();

        }

        private bool _IsFormDirty()
        {
            bool isTestTypeTitleChanged =
                txtTitle.Text.Trim() != _TestTypes.TestTypeTitle.Trim();

            bool isTestTypeDescriptionChanged =
                txtDescription.Text.Trim() != _TestTypes.TestTypeDescription.Trim();

            bool isTestTypeFeesChanged =
                txtFees.Text.Trim() != _TestTypes.TestTypeFees.ToString().Trim();

            return isTestTypeTitleChanged || isTestTypeDescriptionChanged || isTestTypeFeesChanged;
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

            _TestTypes.TestTypeTitle = txtTitle.Text;
            _TestTypes.TestTypeDescription = txtDescription.Text;

            string FeesText = txtFees.Text.Trim().Replace(',', '.');

            if (!decimal.TryParse(FeesText, System.Globalization.NumberStyles.Number,
                                  System.Globalization.CultureInfo.InvariantCulture, out decimal fees))
            {
                MessageBox.Show("Invalid Fees Value.");
                txtFees.Focus();
                return;
            }

            _TestTypes.TestTypeFees = fees;


            if (_TestTypes._Save())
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

        private void txtDescription_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtDescription, "Description is required.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtDescription, null);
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
