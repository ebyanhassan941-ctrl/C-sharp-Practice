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

namespace Sqlcommand_builder_object
{
    public partial class Form1 : Form
    {
        SqlConnection connectionString = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=just_schools;Integrated Security=True;TrustServerCertificate=True");
        public Form1()
        {
            InitializeComponent();
        }

        private void bttnSave_Click(object sender, EventArgs e)
        {
            connectionString.Open();

            SqlCommand cmd = new SqlCommand();

            cmd.Connection = connectionString;
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "INSERT INTO studentts VALUES (@id, @name, @age, @gender)";

            cmd.Parameters.AddWithValue("@id", 9);
            cmd.Parameters.AddWithValue("@name", "bushra");
            cmd.Parameters.AddWithValue("@age", 20);
            cmd.Parameters.AddWithValue("@gender", "feMale");
            cmd.ExecuteNonQuery();
            connectionString.Close();
            MessageBox.Show("Student Saved Successfully");
        }

        private void bttnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection cnn = new SqlConnection();
            string query = "INSERT INTO studentts VALUES (@id, @name, @age, @gender)";
            SqlCommand cmd2 = new SqlCommand(query , cnn);
           
                cmd2.Parameters.AddWithValue("id: " , txtID.Text);
                cmd2.Parameters.AddWithValue("name: " , txtName.Text);
                cmd2.Parameters.AddWithValue("age: " , txtAge.Text);
                cmd2.Parameters.AddWithValue("gender: " , txtGender.Text);

            cnn.Open();
            cmd2.ExecuteNonQuery();
            MessageBox.Show("student read succcessfully");
            SqlDataAdapter da= new SqlDataAdapter();
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvStudents.DataSource = dt;
        }

        private void bttnDelete_Click(object sender, EventArgs e)
        {
            SqlCommand cmd4 = new SqlCommand();

            cmd4.Connection = connectionString;
            cmd4.CommandText = "DELETE FROM Students WHERE StudentID=@ID";

            cmd4.Parameters.AddWithValue("@ID", 101);

            cmd4.ExecuteNonQuery();

            Console.WriteLine("Student Deleted");
        }
    }
}
