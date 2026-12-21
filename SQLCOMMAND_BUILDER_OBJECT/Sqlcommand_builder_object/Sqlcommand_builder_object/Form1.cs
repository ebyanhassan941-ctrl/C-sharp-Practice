using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sqlcommand_builder_object
{
    public partial class Form1 : Form
    {
        SqlConnection con = new SqlConnection(
           @"Data Source=.;Initial Catalog=SchoolDB;Integrated Security=True"
       );

        SqlDataAdapter da;
        DataSet ds;
        SqlCommandBuilder builder;
        SqlConnection connectionString = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=just_schools;Integrated Security=True;TrustServerCertificate=True");
        public Form1()
        {
            InitializeComponent();
            da = new SqlDataAdapter(
                "SELECT * FROM Students", con);

            ds = new DataSet();

            builder = new SqlCommandBuilder(da);
        }

        private void bttnSave_Click(object sender, EventArgs e)
        {
            DataTable dt = ds.Tables["Students"];

            if (dt == null)
            {
                da.Fill(ds, "Students");
                dt = ds.Tables["Students"];
            }

            DataRow row = dt.NewRow();

            row["StudentID"] = txtID.Text;
            row["StudentName"] = txtName.Text;
            row["Age"] = txtAge.Text;
            row["Gender"] = txtGender.Text;

            dt.Rows.Add(row);

            da.Update(ds, "Students");

            MessageBox.Show("Student Saved Successfully");

            dt.Clear();
            da.Fill(ds, "Students");
        }

        private void bttnUpdate_Click(object sender, EventArgs e)
        {
            ds.Tables.Clear();

            da.Fill(ds, "Students");

            dgvStudents.DataSource = ds.Tables["Students"];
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
