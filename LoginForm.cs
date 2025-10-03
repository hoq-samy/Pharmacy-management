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
    public partial class LoginForm : Form
    {   private DataAccess Da {  get; set; }
        
        public LoginForm()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrEmpty(this.txtUserName.Text) || string.IsNullOrEmpty(this.txtPassword.Text))
                {
                    MessageBox.Show("Please fill all the empty fields");
                    return;
                }

                string sql = "select * from UserInfo where UserName = '" + this.txtUserName.Text + "' and Password = '" + this.txtPassword.Text + "'";
                var ds = this.Da.ExecuteQuery(sql);

                if (ds.Tables[0].Rows.Count == 1)
                {
                    var name = ds.Tables[0].Rows[0]["Name"].ToString();
                    MessageBox.Show("Valid User");
                    this.Hide();
                    if (ds.Tables[0].Rows[0][2].ToString()== "admin")
                    {

                        new AdminDashboardForm(this).Show();
                    }
                    else if(ds.Tables[0].Rows[0][3].ToString().Equals("Pharmacist"))
                    {
                        new PharmacistDashboardForm(this).Show();
                    }

                }
                else
                {
                    MessageBox.Show("Invalid User");
                }

            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured: " + exc.Message);
            }
        }



        private void btnClear_Click(object sender, EventArgs e)
        {
            this.txtUserName.Clear();
            this.txtPassword.Clear();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;


            }
            else 
            {
                txtPassword.UseSystemPasswordChar = true;     
            }
        }
    }


}
