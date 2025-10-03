using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmacyManagmentSystem
{
    public partial class AdminDashboardForm : Form
    {   private LoginForm LoginForm { get; set; }
        public AdminDashboardForm()
        {
            InitializeComponent();
        }
        public AdminDashboardForm(LoginForm loginForm) : this()
        {
            this.LoginForm = loginForm;
        }

        private void btnMedicines_Click(object sender, EventArgs e)
        {
            UCMedicines ucM = new UCMedicines();
            this.pnlMainAD.Controls.Add(ucM);
        }

        private void btnsuppliers_Click(object sender, EventArgs e)
        {
            this.pnlMainAD.Controls.Clear();
            UCSuppliers ucS = new UCSuppliers();
            this.pnlMainAD.Controls.Add(ucS);
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            this.pnlMainAD.Controls.Clear();
            UCCustomers ucC = new UCCustomers();
            this.pnlMainAD.Controls.Add(ucC);
        }

        private void btnBilling_Click(object sender, EventArgs e)
        {
            this.pnlMainAD.Controls.Clear();
            UCBilling ucB = new UCBilling();
            this.pnlMainAD.Controls.Add(ucB);
        }

        private void btnUser_Click(object sender, EventArgs e)
        {

            this.pnlMainAD.Controls.Clear();
            UCUser ucU = new UCUser();
            this.pnlMainAD.Controls.Add(ucU);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            MessageBox.Show("Logged out from system");
            this.pnlMainAD = null;
        }
    }
}
