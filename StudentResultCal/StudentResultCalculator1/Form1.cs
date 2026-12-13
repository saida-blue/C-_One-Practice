using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentResultCalculator1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Create variables
            string names;
            int programming, database, networking;

            // Reading student name
            names = txtStudentName.Text.Trim();

            // Checking student name
            if (names == "")
            {
                MessageBox.Show("Please insert your fullname");
                return;

            }

            // Checking capital letters and digits
            if (names.Any(char.IsUpper) || names.Any(char.IsDigit))
            {
                MessageBox.Show("Name must not contain capital letters or digits");
                return;
            }

            try
            {
                // Reading marks
                programming = int.Parse(txtProgramming.Text);
                database = int.Parse(txtDatabase.Text);
                networking = int.Parse(txtNetworking.Text);

                // Checking marks validation
                if (!validatemarks(programming, database, networking))
                {
                    MessageBox.Show("Marks must be between 0 and 100");
                    return;
                }

                // Calculate total
                int total = sum(programming, database, networking);
                lblTotal.Text = total.ToString();

                // Calculate average
                double avg = average(total);
                lblAverage.Text = avg.ToString("F2");

                // Calculate grade
                string grd = grade(avg);
                lblGrade.Text = grd;

                // Display result status
                lblStatus.Text = status(avg);
            }
            catch (Exception)
            {
                MessageBox.Show("Please enter valid values.");
            }
        }

        // Validation method
        public bool validatemarks(int p, int d, int n)
        {
            if (p >= 0 && p <= 100 &&
                d >= 0 && d <= 100 &&
                n >= 0 && n <= 100)
            {
                return true;
            }
            return false;
        }

        // Calculate total
        public int sum(int p, int d, int n)
        {
            return p + d + n;
        }

        // Calculate average
        public double average(int total)
        {
            return total / 3.0;
        }

        // Calculate grade
        public string grade(double avg)
        {
            if (avg >= 90)
                return "A";
            else if (avg >= 80)
                return "B";
            else if (avg >= 70)
                return "C";
            else if (avg >= 60)
                return "D";
            else
                return "F";
        }

        // Calculate status
        public string status(double avg)
        {
            if (avg >= 50)
                return "Passed";
            else
                return "Failed";
        }
    }
}
    
