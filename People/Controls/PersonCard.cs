using DVLD_BusinessLayer;
using DVLD_PresentationLayer.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PresentationLayer
{
    public partial class PersonCard : UserControl
    {
        
        public PersonCard()
        {
            InitializeComponent();
            DVLD_PresentationLayer.Global_Classes.clsTheme.Apply(this);
        }

        public void LoadPersonInfo(clsPerson Person) {

            lblPersonID.Text = Person.ID.ToString();
            lblName.Text = $"{Person.FirstName} {Person.SecondName} {Person.ThirdName} {Person.LastName}";
            lblNationalNo.Text = Person.NationalNo.ToString();
            lblGendor.Text = Person.Gendor == 0 ? "Male" : "Female";
            lblEmail.Text = Person.Email;
            lblAddress.Text = Person.Address;
            lblDateOfBirth.Text = Person.DateOfBirth.ToShortDateString();
            lblPhone.Text = Person.Phone;
            lblCountry.Text = clsCountry.Find(Person.NationalityCountryID).CountryName;
               
            if (!string.IsNullOrEmpty(Person.ImagePath) && File.Exists(Person.ImagePath))
            {
                pctPersonUserCtrl.ImageLocation = Person.ImagePath;
                //pctPerson.Load(_Person.ImagePath);
            } else
            {
                pctPersonUserCtrl.Image = Resources.Male_512;
            }
           

        }

        private void lnkEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson(int.Parse(lblPersonID.Text));
            frm.ShowDialog();


        }

        
    }
}
