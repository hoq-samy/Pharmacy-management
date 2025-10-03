using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmacyManagmentSystem
{
    public partial class PharmacistDashboardForm : Form
    {
        private LoginForm LoginForm { get; set; }
        public PharmacistDashboardForm()
        {
            InitializeComponent();
        }
        public PharmacistDashboardForm(LoginForm loginForm) : this()
        {
            this.LoginForm = loginForm;
        }

        private void btnMedicines_Click(object sender, EventArgs e)
        {
            UCMedicines ucM = new UCMedicines();
            this.PnlMainPHA.Controls.Add(ucM);
            
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {   
            this.PnlMainPHA.Controls.Clear();
            UCCustomers ucC = new UCCustomers();
            this.PnlMainPHA.Controls.Add(ucC);

        }

        private void btnBilling_Click(object sender, EventArgs e)
        {
            this.PnlMainPHA.Controls.Clear();
            UCBilling ucB = new UCBilling();
            this.Controls.Add(ucB);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            MessageBox.Show("Logged out from system");
            this.PnlMainPHA = null;
        }
    }
}
