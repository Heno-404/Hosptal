using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace Hospital_Project
{
    public partial class Doctor: Form
    {
      SqlConnection con = new SqlConnection("server=MOHAMED;DataBase=HOS;Integrated Security=true");

        public Doctor()
        {
            InitializeComponent();
            SqlDataAdapter ad = new SqlDataAdapter("SELECT * FROM Doctor", con);
            DataTable d = new DataTable();
            ad.Fill(d);
            doctordataGridView.DataSource = d;
        }

        private void doctordataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Doctor_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            Doctor obj = new Doctor();
            obj.Close();
            this.Hide();
        }

        private void AddDoctroButton_Click(object sender, EventArgs e)
        {
            // إنشاء أمر SQL باستخدام المعاملات
            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Doctor (Name, Age, Phone, Section,Gender) VALUES (@Name, @Age, @Phone, @Section, @Gender)", con);
            
            // إضافة القيم من الـ TextBoxes والـ ComboBox
            cmd.Parameters.AddWithValue("@Name", DoctorNameTextBox.Text);
            cmd.Parameters.AddWithValue("@Age", DoctorAgeTextBox.Text);
            cmd.Parameters.AddWithValue("@Phone", DoctorPhoneTextBox.Text);
            cmd.Parameters.AddWithValue("@Section", SectionComboBox.Text); // أو .SelectedItem أو .SelectedValue حسب الإعداد
            cmd.Parameters.AddWithValue("@Gender", "UnKnown");
            // فتح الاتصال وتنفيذ الأمر
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Add Doctor Successfully...!");
            DoctorNameTextBox.Clear();
            DoctorAgeTextBox.Clear();
            DoctorPhoneTextBox.Clear();
            SectionComboBox.Text = "";

            SqlDataAdapter ad = new SqlDataAdapter("SELECT * FROM Doctor", con);
            DataTable d = new DataTable();
            ad.Fill(d);
            doctordataGridView.DataSource = d;

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("delete from Doctor where ID='" + Convert.ToInt32(doctordataGridView.CurrentRow.Cells[0].Value) +"'",con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("delete doctor seccsess...!");

            SqlDataAdapter ad = new SqlDataAdapter("SELECT * FROM Doctor", con);
            DataTable d = new DataTable();
            ad.Fill(d);
            doctordataGridView.DataSource = d;
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            // التأكد من وجود صف محدد
            if (doctordataGridView.CurrentRow != null)
            {
                int id = Convert.ToInt32(doctordataGridView.CurrentRow.Cells[0].Value); // عمود ID

                // إنشاء أمر SQL للتعديل باستخدام المعاملات
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Doctor SET Name = @Name, Age = @Age, Phone = @Phone, Section = @Section WHERE ID = @ID", con);

                // إضافة القيم من الـ TextBoxes والـ ComboBox
                cmd.Parameters.AddWithValue("@Name", DoctorNameTextBox.Text);
                cmd.Parameters.AddWithValue("@Age", DoctorAgeTextBox.Text);
                cmd.Parameters.AddWithValue("@Phone", DoctorPhoneTextBox.Text);
                cmd.Parameters.AddWithValue("@Section", SectionComboBox.Text);
                cmd.Parameters.AddWithValue("@ID", id); // تحديد الصف الذي سيتم تعديله

                // تنفيذ الأمر
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Doctor updated successfully!");

                // تحديث الجدول
                SqlDataAdapter ad = new SqlDataAdapter("SELECT * FROM Doctor", con);
                DataTable d = new DataTable();
                ad.Fill(d);
                doctordataGridView.DataSource = d;

                // تنظيف الحقول
                DoctorNameTextBox.Clear();
                DoctorAgeTextBox.Clear();
                DoctorPhoneTextBox.Clear();
                SectionComboBox.Text = "";
            }
            else
            {
                MessageBox.Show("Please select a doctor to update...!");
            }

        }

    }
}
