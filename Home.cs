using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace Hospital_Project
{
    public partial class Home: Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Doctor obj = new Doctor();
            obj.Show();
            
        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Hide();
        }

        private void pationButton_Click(object sender, EventArgs e)
        {
            pationcsForm obj = new pationcsForm();
            obj.Show();
            
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
;        }

        private void Home_Load(object sender, EventArgs e)
        {

        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            Nurses obj = new Nurses();
            obj.Show();

        }
    }
}
