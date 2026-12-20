using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentResultCalculate
{
    public partial class Form1 : Form
    {
   
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            string fullName;
            double marks1, marks2, marks3;

            try
            {
                fullName = textStudentName.Text.Trim();
                if (fullName == "")
                {
                    MessageBox.Show("Enter your name!");
                    return;
                }
                //check full name is contain number
                if (fullName.Any(char.IsDigit))
                {
                    MessageBox.Show("full name is not allowed number");
                }
                //check full name capital letter
                if (!char.IsUpper(fullName[0]))
                {
                    MessageBox.Show("fullname , start with capital letter");
                    return;
                }

                //check length of full name
                if (fullName.Length < 12)
                {
                    MessageBox.Show("minimum of fullname 12 character");
                    return;
                }

                //using conversion
                double programming, database, networking;
                programming= double.Parse(textProgramming.Text);
                database = double.Parse(textDatabase.Text);
                networking = double.Parse(textNetworking.Text);

                //check validation
                if(!validateMarks(programming, database, networking))
                {
                    MessageBox.Show("marks looma ogola negtive or " +
                        "marks looma ogola inuu ka bato 100");
                    return;
                }


                //calculate the sum marks
                double totalMarks;
                //calling method (3 argument)

                totalMarks = sumMarks(programming, database, networking);
                lblTotal.Text = totalMarks.ToString();



                //calling average method
                double Avr;
                Avr = Average(totalMarks);
                lblAverage.Text = Avr.ToString("n2");



                //calling method grade
                string grade;
                grade = Grades(Avr);
                lblGrades.Text = grade;



                //create variable 
                string statuss; 
                statuss = status(Avr); //content method
                lblResultStatus.Text = statuss.ToString();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                MessageBox.Show("marks waxa loogu talagaley number!");
            }
        }
            bool validateMarks(double p, double d, double n)
            {
                //check marks (negative , 100)
                if (p < 0 || p > 100 || d < 0 || d > 100 || n < 0 || n > 100)
                {
                    MessageBox.Show("marks not aloowed negative or negative marks > 0");
                    return false;
                }
                    return true;
            }// end method
             
            // create function is used sum of marks
            double sumMarks(double p, double d, double n)
            {
                   //create variables to store total marks
                   double sum = p + d + n;
                   return sum; 
            }

            public double Average(double Total)
            {
              double Averages = Total / 3;
              return Averages;
            }
            
            public string Grades(double grade)
            {
                if (grade >= 90)
                {
                    return "A";
                }
                else if (grade >= 80)
                {
                    return "B";
                }
                else 
                {
                    return "C";
                }
            }

            public string status(double grade)
        {
                if(grade > 80)
                {
                    return "pass";
                }
                else
                {
                    return "fail";
                }
        }
    }
}
