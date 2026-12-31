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
    public partial class frmPersonDetails : Form
    {
        int _PersonID;
        clsPerson _Person;
        public frmPersonDetails(int PersonID)
        {
            _PersonID = PersonID;
            InitializeComponent();
            DVLD_PresentationLayer.Global_Classes.clsTheme.Apply(this);
        }

       

        private void frmPersonDetails_Load(object sender, EventArgs e)
        {
            _Person = clsPerson.Find(_PersonID);

            if (_Person == null)
            {
                MessageBox.Show("Person not found.");
                this.Close();
                return;
            }
            personCard1.LoadPersonInfo(_Person);
        }
    }
}
