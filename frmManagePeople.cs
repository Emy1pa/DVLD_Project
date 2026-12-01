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
        clsPerson _Person;

        public frmManagePeople()
        {
            InitializeComponent();
        }

        private void _RefreshPeopleList()
        {
            dgvAllPeople.DataSource = clsPerson.GetAllPeople();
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
            if (comboBox1.SelectedIndex == 0)
            {
                txtFilter.Visible = false;
                txtFilter.Clear();
                _RefreshPeopleList();
            }

            else if (comboBox1.SelectedIndex == 8)
            {
                txtFilter.Visible = false;
                txtFilter.Clear();
                _RefreshPeopleList();
                cbxGender.Visible = true;
                cbxGender.Enabled = true;
                cbxGender.SelectedIndex = 2;

            }
            else
            {
                txtFilter.Visible = true;
                txtFilter.Clear();
                _RefreshPeopleList();
                txtFilter.Focus();
            }
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {

            switch (comboBox1.SelectedIndex) {

                case 1:
                int PersonID;
                if (int.TryParse(txtFilter.Text, out PersonID))
                {
                   _Person = clsPerson.Find(PersonID);
                    dgvAllPeople.DataSource = new List<clsPerson> { _Person };
                    }
                    break;
                case 2:
                    string NationalNumber = txtFilter.Text;
                    _Person = clsPerson.FindByNationalNo(NationalNumber);
                    dgvAllPeople.DataSource = new List<clsPerson> { _Person };

                    break;
                case 3:
                    string FirstName = txtFilter.Text;
                    dgvAllPeople.DataSource = clsPerson.GetAllPeopleByFirstName(FirstName);
                    break;
                case 4:
                    string SecondName = txtFilter.Text;
                    dgvAllPeople.DataSource = clsPerson.GetAllPeopleBySecondName(SecondName);
                    break;
                case 5:
                    string ThirdName = txtFilter.Text;
                    dgvAllPeople.DataSource = clsPerson.GetAllPeopleByThirdName(ThirdName);
                    break;
                case 6:
                    string LastName = txtFilter.Text;
                    dgvAllPeople.DataSource = clsPerson.GetAllPeopleByLastName(LastName);
                    break;
                case 7:
                    string NationalityCountry = txtFilter.Text;
                    dgvAllPeople.DataSource = clsPerson.GetAllPeopleByCountry(NationalityCountry);
                    break;
                case 8:
                    cbxGender_SelectedIndexChanged(sender, e);
                    break;
                case 9:
                    string Phone = txtFilter.Text;
                    dgvAllPeople.DataSource = clsPerson.GetAllPeopleByPhone(Phone);
                    break;
                case 10:
                    string Email = txtFilter.Text;
                    dgvAllPeople.DataSource = clsPerson.GetAllPeopleByEmail(Email);
                    break;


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
    }
}
