using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hospital_Project
{
    public partial class Nurses : Form
    {
        SqlConnection con = new SqlConnection("Data Source=MOHAMED;Initial Catalog=Hos;Integrated Security=True");

        public Nurses()
        {
            InitializeComponent();
        }
        void LoadData()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Nurses", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void GenderPatientComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Nurses_Load(object sender, EventArgs e)
        {

        }

        private void guna2TextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void AddPatientButton_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "" || txtAge.Text == "" || txtPhone.Text == "" || txtDepartment.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            SqlCommand cmd = new SqlCommand("INSERT INTO Nurses (Name, Age, phone, Department, Gender) VALUES (@Name, @Age, @Phone, @Dept, @Gender)", con);

            cmd.Parameters.AddWithValue("@Name", txtName.Text);
            cmd.Parameters.AddWithValue("@Age", txtAge.Text);
            cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@Dept", txtDepartment.Text);
            cmd.Parameters.AddWithValue("@Gender", GenderPatientComboBox.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Added Successfully");
            LoadData();
        }

        private void RemovePatientButton_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("DELETE FROM Nurses WHERE Name=@Name", con);
            cmd.Parameters.AddWithValue("@Name", txtName.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Deleted Successfully");
            LoadData();
            ClearFields();
        }

        private void EditPatientButton_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("UPDATE Nurses SET Age=@Age, phone=@Phone, Department=@Dept, Gender=@Gender WHERE Name=@Name", con);

            cmd.Parameters.AddWithValue("@Name", txtName.Text);
            cmd.Parameters.AddWithValue("@Age", txtAge.Text);
            cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@Dept", txtDepartment.Text);
            cmd.Parameters.AddWithValue("@Gender", GenderPatientComboBox.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Updated Successfully");
            LoadData();
            ClearFields();
        }
        void ClearFields()
        {
            txtName.Clear();
            txtAge.Clear();
            txtPhone.Clear();
            txtDepartment.Clear();
            GenderPatientComboBox.SelectedIndex = -1;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtName.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txtAge.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txtPhone.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            txtDepartment.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            GenderPatientComboBox.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            Nurses obj = new Nurses();
            obj.Close();
            this.Hide();
        }

        private void Nurses_Load_1(object sender, EventArgs e)
        {

        }
    }
}
