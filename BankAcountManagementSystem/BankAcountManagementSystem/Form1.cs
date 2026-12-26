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

namespace BankAcountManagementSystem
{
    public partial class Form1 : Form
    {
        SqlConnection conn = new SqlConnection("data Source=DESKTOP-GH88U8Q\\SQLEXPRESS;initial Catalog=Bank;integrated Security=True");

        public Form1()
        {
            InitializeComponent();
        }

        private void bttnSave_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "")
            {
                MessageBox.Show("Please enter account name.");
                return;
            }

            decimal deposit;

            if (!decimal.TryParse(txtDeposite.Text, out deposit) || deposit <= 0)
            {
                MessageBox.Show("Deposit must be greater than 0.");
                return;
            }

            try
            {
                conn.Open();

                string query;

                if (txtDate.Text == "")
                {
                    query = "INSERT INTO Accounts (FullName, Deposite) VALUES (@fullname, @Deposite)";
                }
                else
                {
                    query = "INSERT INTO Accounts (fullname, Deposite, DateOfCreateAcount) VALUES (@fullname, @Deposite, @date)";
                }

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@fullname", txtName.Text);
                cmd.Parameters.AddWithValue("@Deposite", deposit);

                if (txtDate.Text != "")
                {
                    cmd.Parameters.AddWithValue("@date", txtDate.Text);
                }

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Account saved successfully.");

                READ();
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void bttnDelete_Click(object sender, EventArgs e)
        {
            //validation to check if the txtID is empty
            if (txtID.Text == "")
            {
                MessageBox.Show("Please select an account.");
                return;
            }
            else
            {
                //exception
                try
                {
                    conn.Open();

                    string query = "DELETE FROM Accounts WHERE acountID=@id";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@id", int.Parse(txtID.Text));

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Delete successfully.");
                    }
                    else
                    {
                        MessageBox.Show("this data not found.");
                    }

                    conn.Close();

                    READ();
                }
                catch (Exception ex)
                {
                    conn.Close();
                    MessageBox.Show(ex.Message);
                }
            }
        }

        public void READ()
        {
            string query = "SELECT * FROM Accounts";

            SqlDataAdapter da = new SqlDataAdapter(query, conn);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView.DataSource = dt;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Accounts", conn);

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                lblCount.Text = count.ToString();

                conn.Close();
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void bttnClear_Click(object sender, EventArgs e)
        {
            txtID.Clear();
            txtName.Clear();
            txtDeposite.Clear();
            txtDate.Clear();

            dataGridView.ClearSelection();

            txtName.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            READ();
        }

        private void bttnUpdate_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "")
            {
                MessageBox.Show("Please select an account.");
                return;
            }

            try
            {
                decimal deposit;

                if (!decimal.TryParse(txtDeposite.Text, out deposit) || deposit <= 0)
                {
                    MessageBox.Show("Deposit must be greater than 0.");
                    return;
                }

                conn.Open();

                string query;

                if (txtDate.Text == "")
                {
                    query = "UPDATE Accounts SET fullname=@fullname, Deposite=@Deposite WHERE acountID=@id";
                }
                else
                {
                    query = "UPDATE Accounts SET fullname=@fullname, Deposite=@Deposite, DateOfCreateAcount=@date WHERE acountID=@id";
                }

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@fullname", txtName.Text);
                cmd.Parameters.AddWithValue("@Deposite", deposit);
                cmd.Parameters.AddWithValue("@id", int.Parse(txtID.Text));

                if (txtDate.Text != "")
                {
                    cmd.Parameters.AddWithValue("@date", txtDate.Text);
                }

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                    MessageBox.Show("Updated successfully.");
                else
                    MessageBox.Show("Account not found.");

                conn.Close();

                READ();
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show(ex.Message);
            }
        }
    }
}