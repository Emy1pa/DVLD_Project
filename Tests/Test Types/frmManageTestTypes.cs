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
    public partial class frmManageTestTypes : Form
    {
        public frmManageTestTypes()
        {
            InitializeComponent();
        }

        private void _RefreshTestTypesList()
        {
            dgvAllTestTypes.DataSource = clsTestTypes.GetAllTestTypes();
            lblTestTypesRecords.Text = dgvAllTestTypes.Rows.Count.ToString();
        }

        private void _GetTestTypesCount()
        {
            int TestCount = clsTestTypes.GetAllTestTypesCount();
            lblTestTypesRecords.Text = TestCount.ToString();
        }
        

        private void btnTestTypesClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       

        private void frmManageTestTypes_Load(object sender, EventArgs e)
        {
            _RefreshTestTypesList();
            _GetTestTypesCount();
        }

        private void guna2ContextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (dgvAllTestTypes.CurrentRow == null)
            {
                e.Cancel = true;
            }
        }

        private void editTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditTestTypes frm = new frmEditTestTypes((int)dgvAllTestTypes.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

            _RefreshTestTypesList();
            _GetTestTypesCount();
        }
    }
}
