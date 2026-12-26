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
           @"Data Source=.\SQLEXPRESS;Initial Catalog=Universal;Integrated Security=True"
       );

        SqlDataAdapter da;
        DataSet ds;
        SqlCommandBuilder builder;
        public Form1()
        {
            InitializeComponent();
            da = new SqlDataAdapter(
                "SELECT * FROM ardayda", con);

            ds = new DataSet();

            builder = new SqlCommandBuilder(da);
        }

        private void bttnSave_Click(object sender, EventArgs e)
        {
            DataTable dt = ds.Tables["ardayda"];

            if (dt == null)
            {
                da.Fill(ds, "ardayda");
                dt = ds.Tables["ardayda"];
            }

            DataRow row = dt.NewRow();

            row["stdID"] = txtID.Text;
            row["fullname"] = txtName.Text;
            row["age"] = txtAge.Text;
            row["gender"] = txtGender.Text;

            dt.Rows.Add(row);

            da.Update(ds, "ardayda");

            MessageBox.Show("Student Saved Successfully");

            dt.Clear();
            da.Fill(ds, "ardayda");
        }

        private void bttnUpdate_Click(object sender, EventArgs e)
        {
            ds.Tables.Clear();

            da.Fill(ds, "ardayda");

            dgvStudents.DataSource = ds.Tables["ardayda"];
        }

        private void bttnDelete_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd4 = new SqlCommand();

            cmd4.Connection = con;
            cmd4.CommandText = "DELETE FROM ardayda WHERE stdID=@stdID";

            cmd4.Parameters.AddWithValue("@stdID", txtID.Text);

            cmd4.ExecuteNonQuery();

            Console.WriteLine("Student Deleted");
            con.Close();
        }
    }
}
