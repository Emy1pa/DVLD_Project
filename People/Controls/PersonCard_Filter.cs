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

namespace DVLD_PresentationLayer
{
    public partial class PersonCard_Filter : UserControl
    {
        public int SelectedPersonID { get; private set; } = -1;

        public PersonCard_Filter()
        {
            InitializeComponent();
            DVLD_PresentationLayer.Global_Classes.clsTheme.Apply(this);
        }
        public void LoadPersonInfo(int PersonID)
        {
            clsPerson person = clsPerson.Find(PersonID);
            if (person != null)
            {
                personCard1.LoadPersonInfo(person);
                SelectedPersonID = person.ID; // Store the selected person's ID
            }
            else
            {
                SelectedPersonID = -1; // Reset the selected person's ID
                MessageBox.Show("No person found with the given criteria.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public bool FilterEnabled
        {
            set { groupBox1.Enabled = value; }       // false = combo + textbox + boutons grisés

        }

        private void PersonCard_Filter_Load(object sender, EventArgs e)
        {
            cbxFilterPerson.SelectedIndex = 0;
        }

        private void pctSearchPerson_Click(object sender, EventArgs e)
        {
            clsPerson _Person = null;
            switch (cbxFilterPerson.SelectedIndex)
            {
                
                case 0:
                    // Filter by National No
                     _Person = clsPerson.FindByNationalNo(txtPersonFilter.Text);
                    if (_Person != null)
                    {
                        personCard1.LoadPersonInfo(_Person);
                        SelectedPersonID = _Person.ID; // Store the selected person's ID
                    }
                    else
                    {
                        // No person found with the given National No
                        SelectedPersonID = -1; // Reset the selected person's ID
                        MessageBox.Show("No person found with the given National No.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    break;
                case 1:
                    // Filter by Person ID
                    if (int.TryParse(txtPersonFilter.Text, out int personID))
                    {
                        _Person = clsPerson.Find(personID);

                        if (_Person != null)
                        {
                            personCard1.LoadPersonInfo(_Person);
                            SelectedPersonID = _Person.ID; // Store the selected person's ID
                        }
                        else
                        {
                            // No person found with the given ID
                            SelectedPersonID = -1; // Reset the selected person's ID
                            MessageBox.Show("No person found with the given ID.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        // Invalid ID input
                        SelectedPersonID = -1; // Reset the selected person's ID
                        MessageBox.Show("Please enter a valid numeric ID.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    break;
                default:
                    break;
            }
        }

        private void txtUserFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((cbxFilterPerson.SelectedIndex == 1)
                && !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void pctAddPerson_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frmAddEditPerson = new frmAddEditPerson(-1);
            frmAddEditPerson.PersonSaved += FormPerson_DataBack;

            frmAddEditPerson.ShowDialog();

        }

        private void FormPerson_DataBack(object sender, int PersonID)
        {
            if (PersonID != -1)
            {
                // Afficher le nouvel ID dans le filtre (recherche par Person ID)
                cbxFilterPerson.SelectedIndex = 1;
                txtPersonFilter.Text = PersonID.ToString();

                LoadPersonInfo(PersonID);
            }
        }
    }
}
