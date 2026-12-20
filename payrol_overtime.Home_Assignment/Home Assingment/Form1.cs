using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Home_Assingment
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lblTax_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            String EmpName;
 
            try
            {
                EmpName = txtEmpName.Text.Trim();
                if(EmpName == "")
                {
                    MessageBox.Show("Enter your name");
                    return;
                }

                if (EmpName.Any(char.IsDigit))
                {
                    MessageBox.Show("name is not allowed number!");
                    return;
                }

                if (!char.IsUpper(EmpName[0]))
                {
                    MessageBox.Show("name , start with capital latter!");
                    return;
                }
                if(EmpName.Length < 12)
                {
                    MessageBox.Show("minimum of name 12 character!");
                    return;
                }

                  double basicSalary = double.Parse(txtBasicSalary.Text);
                  double overTime = double.Parse(txtOvertime.Text);
                  double bonus = double.Parse(txtBonus.Text);
                  
                if(!validateSalary(basicSalary, overTime, bonus))
                {
                    MessageBox.Show("salary and other looma ogola negative,and iney ka batan 100");
                    return;
                }


                //calling calculate overtime method
                 double overtimepayment = Calculateovertime(overTime);

                //calling gross salary
                 double Grossalary = calculateGrossSalary(basicSalary,overtimepayment, bonus);
                 lblGrossSalary.Text = Grossalary.ToString();

                //calling calculateTax method
                double Tax = calculateTax(Grossalary);
                lblTax.Text=Tax.ToString();


                //caling net salary method
                double netsalary = calcaulateNetSalary(basicSalary, Tax);
                lblNetSalary.Text = netsalary.ToString();


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                MessageBox.Show("Enter numeric!");
            }
        }
        bool validateSalary(double salary, double time , double bonus)
        {
            if(salary < 0 || time < 0 || time >= 100 || bonus < 0 || bonus > 10.000)
            {
                return true;
            }
            return false;
        }

        double Calculateovertime(double overtimeHours)
        {
            double overtimePayment = overtimeHours * 15;
            return overtimePayment;
        }

        double calculateGrossSalary(double salary, double time , double bonus)
        {
            double Grossalary = salary + time + bonus;
            return Grossalary;
        }


        double calculateTax(double Grossalary)
        {
            double tax = Grossalary * 0.05;
            return tax;
        }

        double calcaulateNetSalary(double Grossaalary, double tax)
        {
            double netSalary = Grossaalary - tax;
            return netSalary;
        }
    }
}
