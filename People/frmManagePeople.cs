using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_BusinessLayer;


namespace DVLD_PresentationLayer
{
    public partial class frmManagePeople : Form
    {

        public frmManagePeople()
        {
            InitializeComponent();
            DVLD_PresentationLayer.Global_Classes.clsTheme.Apply(this);
        }

        private void _RefreshPeopleList()
        {
            dgvAllPeople.DataSource = clsPerson.GetAllPeople();
            lblRecords.Text = dgvAllPeople.Rows.Count.ToString();
        }

        private void _GetPeopleCount()
        {
            int peopleCount = clsPerson.GetALLPeopleCount();
            lblRecords.Text = peopleCount.ToString();
        }

        private void frmManagePeople_Load(object sender, EventArgs e)
        {
            _RefreshPeopleList();
            _GetPeopleCount();
            comboBox1.SelectedIndex = 0;
        }

        private void icnAddNewPerson_Click(object sender, EventArgs e)
        {
            Form AddNewPerson = new frmAddEditPerson(-1);
            AddNewPerson.ShowDialog();

            _RefreshPeopleList();
            _GetPeopleCount();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form PersonDetails = new frmPersonDetails((int)dgvAllPeople.CurrentRow.Cells[0].Value);
            PersonDetails.ShowDialog();

            _RefreshPeopleList();
            _GetPeopleCount();
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            icnAddNewPerson_Click(sender, e);
        }

        public void editToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmAddEditPerson frm = new frmAddEditPerson((int)dgvAllPeople.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

            _RefreshPeopleList();
            _GetPeopleCount();

        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete person [" + dgvAllPeople.CurrentRow.Cells[0].Value + "]", "Confirm Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                //Perform Delele and refresh
                if (clsPerson.DeletePerson((int)dgvAllPeople.CurrentRow.Cells[0].Value)) {
                    
                    MessageBox.Show("Contact Deleted Successfully.");
                    _RefreshPeopleList();
                    _GetPeopleCount();

                }
                else
                    MessageBox.Show("Person was not deleted because it has data linked to it.",
                        "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This functionality is not implemented yet", "Email Handling", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This functionality is not implemented yet", "Phone Handling", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isNone = comboBox1.Text == "None";
            bool isGender = comboBox1.Text == "Gender";

            txtFilter.Visible = !isNone && !isGender;
            cbxGender.Visible = isGender;
            cbxGender.Enabled = isGender;

            txtFilter.Clear();
            if(isGender)
                cbxGender.SelectedIndex = 2;
            
            _RefreshPeopleList();

            if(txtFilter.Visible)
                txtFilter.Focus();
        }

        private void _ShowSinglePerson(clsPerson person)
        {
            if(person == null)
                dgvAllPeople.DataSource = new List<clsPerson>();
            else
                dgvAllPeople.DataSource = new List<clsPerson> { person };
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtFilter.Text))
            {
                _RefreshPeopleList();
                return;
            }

            switch (comboBox1.SelectedIndex) {

                case 1:
                    dgvAllPeople.DataSource = clsPerson.GetPersonByID(int.TryParse(txtFilter.Text, out int PersonID) ? PersonID : -1);
                    //if (int.TryParse(txtFilter.Text, out int PersonID))
                    //   _ShowSinglePerson(clsPerson.Find(PersonID));
                    //else
                    //    _ShowSinglePerson(null);
                    break;
                case 2:
                    dgvAllPeople.DataSource = clsPerson.GetPersonBy_NationaLNO(txtFilter.Text);
                    //_ShowSinglePerson(clsPerson.FindByNationalNo(txtFilter.Text));
                    break;
                case 3: dgvAllPeople.DataSource = clsPerson.GetAllPeopleByFirstName(txtFilter.Text); break;
                case 4: dgvAllPeople.DataSource = clsPerson.GetAllPeopleBySecondName(txtFilter.Text); break;
                case 5: dgvAllPeople.DataSource = clsPerson.GetAllPeopleByThirdName(txtFilter.Text); break;
                case 6: dgvAllPeople.DataSource = clsPerson.GetAllPeopleByLastName(txtFilter.Text); break;
                case 7: dgvAllPeople.DataSource = clsPerson.GetAllPeopleByCountry(txtFilter.Text); break;
                case 9: dgvAllPeople.DataSource = clsPerson.GetAllPeopleByPhone(txtFilter.Text); break;
                case 10: dgvAllPeople.DataSource = clsPerson.GetAllPeopleByEmail(txtFilter.Text); break;


            }

            
         
            //{
            //    dgvAllPeople.DataSource = new List<clsPerson>();
            //    // _RefreshPeopleList();
            //}



        }

        private void cbxGender_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbxGender.SelectedIndex == 2)
            {
                _RefreshPeopleList();
            } else if (cbxGender.SelectedIndex == 0)
            {
                dgvAllPeople.DataSource = clsPerson.GetAllMalePeople();
            } else if (cbxGender.SelectedIndex == 1)
            {
                dgvAllPeople.DataSource = clsPerson.GetAllFemalePeople();
            }
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (dgvAllPeople.CurrentRow == null)
            {
                e.Cancel = true;
            }
        }

        
    }
}
