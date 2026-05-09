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
    public partial class pationcsForm: Form
    {
        SqlConnection con = new SqlConnection("server=MOHAMED;Database=Hos;Integrated Security=true");
        public pationcsForm()
        {
            InitializeComponent();
            SqlDataAdapter d = new SqlDataAdapter("Select * from Table_patient", con);
            DataTable v = new DataTable();
            d.Fill(v);
            patientdataGridView.DataSource = v;
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            pationcsForm obj = new pationcsForm();
            obj.Close();
            this.Hide();
        }

        private void doctordataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e) 
        {
            
        }

        private void AddPatientButton_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand(
               "INSERT INTO Table_patient(Name, Age, Phone, Gender, Diseases, Cost, Date,Adress) VALUES (@Name, @Age, @Phone, @Gender, @Diseases, @Cost, @Date, @Adress)", con);

            // إضافة القيم من الـ TextBoxes والـ ComboBox
            cmd.Parameters.AddWithValue("@Name", NamePatientTextBox.Text);
            cmd.Parameters.AddWithValue("@Age", patientAgeTextBox.Text);
            cmd.Parameters.AddWithValue("@Phone", PhonePatientTextBox.Text);
            cmd.Parameters.AddWithValue("@Gender", GenderPatientComboBox.Text); 
            cmd.Parameters.AddWithValue("@Diseases", diseasesTextBox.Text);
            cmd.Parameters.AddWithValue("@Cost", CostTextBox.Text);
            cmd.Parameters.AddWithValue("@Date", DateTextBox.Text);   // أو .SelectedItem أو .SelectedValue حسب الإعداد
            cmd.Parameters.AddWithValue("@Adress", "UnKnown");

            // فتح الاتصال وتنفيذ الأمر
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Add patient Successfully...!");
            NamePatientTextBox.Clear();
            patientAgeTextBox.Clear();
            PhonePatientTextBox.Clear();
            GenderPatientComboBox.Text = "";
            diseasesTextBox.Clear();
            CostTextBox.Clear();
            DateTextBox.Clear();

            SqlDataAdapter ad = new SqlDataAdapter("SELECT * FROM  Table_patient", con);
            DataTable d = new DataTable();
            ad.Fill(d);
            patientdataGridView.DataSource = d;


        }

        private void RemovePatientButton_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("delete from Table_patient where ID='" + Convert.ToInt32(patientdataGridView.CurrentRow.Cells[0].Value) + "'", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("delete patient seccsess...!");

            SqlDataAdapter ad = new SqlDataAdapter("SELECT * FROM Table_patient", con);
            DataTable d = new DataTable();
            ad.Fill(d);
            patientdataGridView.DataSource = d;

        }

        private void EditPatientButton_Click(object sender, EventArgs e)
        {
            // التأكد من وجود صف محدد
            if (patientdataGridView.CurrentRow != null)
            {
                int id = Convert.ToInt32(patientdataGridView.CurrentRow.Cells[0].Value); // عمود ID

                // إنشاء أمر SQL للتعديل باستخدام المعاملات
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Table_Patient SET Name = @Name, Age = @Age, Phone = @Phone, Gender = @Gender, Cost = @Cost,@Date = Date WHERE ID = @ID", con);

                // إضافة القيم من الـ TextBoxes والـ ComboBox
                cmd.Parameters.AddWithValue("@Name", NamePatientTextBox.Text);
                cmd.Parameters.AddWithValue("@Age", patientAgeTextBox.Text);
                cmd.Parameters.AddWithValue("@Phone", PhonePatientTextBox.Text);
                cmd.Parameters.AddWithValue("@Gender", GenderPatientComboBox.Text);
                cmd.Parameters.AddWithValue("@Diseases", diseasesTextBox.Text);
                cmd.Parameters.AddWithValue("@Cost", CostTextBox.Text);
                cmd.Parameters.AddWithValue("@Date", DateTextBox.Text);   // أو .SelectedItem أو .SelectedValue حسب الإعداد
                cmd.Parameters.AddWithValue("@Adress", "UnKnown");

                cmd.Parameters.AddWithValue("@ID", id); // تحديد الصف الذي سيتم تعديله

                // تنفيذ الأمر
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Patient updated successfully!");

                // تحديث الجدول
                SqlDataAdapter ad = new SqlDataAdapter("SELECT * FROM Table_patient", con);
                DataTable d = new DataTable();
                ad.Fill(d);
                patientdataGridView.DataSource = d;

                // تنظيف الحقول
                patientAgeTextBox.Clear();
                diseasesTextBox.Clear();
                PhonePatientTextBox.Clear();
                NamePatientTextBox.Clear();
                CostTextBox.Clear();
                DateTextBox.Clear();
                GenderPatientComboBox.Text = "";
            }
            else
            {
                MessageBox.Show("Please select a Patient to update...!");
            }
        }

        private void NamePatientTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

namespace Hospital_Project.Properties
{
    class Resources
    {
        internal static Image pationcs1;
        internal static Image medical_cross;
        internal static Image _switch;
        internal static Image istockphoto_851795334_1024x1024;
        internal static Image patient;
        internal static Image doctor;
    }
}