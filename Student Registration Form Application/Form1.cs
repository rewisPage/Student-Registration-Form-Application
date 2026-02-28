using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Student_Registration_Form_Application
{
    public partial class frmStudentRegistration : Form
    {
        public frmStudentRegistration()
        {
            InitializeComponent();

            for (int i = 1; i <= 31; i++)
            {
                cbDay.Items.Add(i.ToString());
            }

            for (int i = 1; i <= 12; i++)
            {
                cbMonth.Items.Add(i.ToString());
            }

            int currentYear = DateTime.Now.Year;

            for (int i = 1900; i <= currentYear; i++)
            {
                cbYear.Items.Add(i.ToString());
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String firstName = firstNameTextbox.Text;
            String lastName = lastNameTextbox.Text;
            String middleName = midleNameTextbox.Text;
            String gender="";
            String dateOfBirth = cbDay.Text + "/" + cbMonth.Text + "/" + cbYear.Text;

            if (string.IsNullOrEmpty(firstName) && string.IsNullOrEmpty(lastName) && string.IsNullOrEmpty(middleName))
            {
                // All fields are filled, proceed with processing
                MessageBox.Show("Please fill in all the fields.", "Error");
                return;
            }

            else
            {
                if (radioMale.Checked == true)
                {
                    gender = "Male";
                }

                else if (radioFemale.Checked == true)
                {
                    gender = "Female";
                }

                String result = "Student Name: " + firstName + " " + middleName + " " + lastName +
                    "\nGender: " + gender +
                    "\nDate of Birth: " + dateOfBirth;
                MessageBox.Show(result, "Student Information");
            }
        }
    }
}
