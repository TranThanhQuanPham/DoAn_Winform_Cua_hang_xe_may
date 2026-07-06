using System;
using System.Windows.Forms;

namespace DOAN_CNNET
{
    public partial class frmReportViewer : Form
    {
        public frmReportViewer()
        {
            InitializeComponent();
        }

        private void frmReportViewer_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

            crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;

            crystalReportViewer1.Refresh();


        }
    }
}