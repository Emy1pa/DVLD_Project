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
    public partial class frmApplicationTypes : Form
    {
        public frmApplicationTypes()
        {
            InitializeComponent();
        }

        private void _RefreshApplicationTypesList()
        {
            dgvAllApplicationTypes.DataSource = clsApplicationTypes.GetAllApplicationTypes();
            lblApplicationTypesRecords.Text = dgvAllApplicationTypes.Rows.Count.ToString();
        }

        private void _GetApplicationTypesCount()
        {
            int ApplicationTypesCount = clsApplicationTypes.GetALLApplicationTypesCount();
            lblApplicationTypesRecords.Text = ApplicationTypesCount.ToString();
        }
        private void frmApplicationTypes_Load(object sender, EventArgs e)
        {
            _RefreshApplicationTypesList();
            _GetApplicationTypesCount();
        }

        private void btnApplicationTypesClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditApplicationTypes frm = new frmEditApplicationTypes((int)dgvAllApplicationTypes.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

            _RefreshApplicationTypesList();
            _GetApplicationTypesCount();
        }

        private void guna2ContextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (dgvAllApplicationTypes.CurrentRow == null)
            {
                e.Cancel = true;
            }
        }
    }
}
