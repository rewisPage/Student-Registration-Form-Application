using System;
using System.Collections;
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

            string[] months = { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };
            ArrayList programList = new ArrayList();

            programList.Add("Bachelor of Science in Computer Science");
            programList.Add("Bachelor of Science in Information Technology");
            programList.Add("Bachelor of Science in Information Systems");
            programList.Add("Bachelor of Science in Computer Engineering");

            foreach (string program in programList)
            {
                cbPrograms.Items.Add(program);
            }

            for (int i = 1; i <= 31; i++)
            {
                cbDay.Items.Add(i.ToString());
            }

            foreach (string month in months)
            {
                cbMonth.Items.Add(month);
            }

            int currentYear = DateTime.Now.Year;

            for (int i = currentYear; i >= 1900; i--)
            {
                cbYear.Items.Add(i.ToString());
            }
        }

        // Method 1: Displays full information (First, Middle, Last, Gender, DOB, Program)
        private void DisplayStudentInfo(string firstName, string middleName, string lastName, string gender, string dateOfBirth, string program)
        {
            string message = "Student name: " + firstName + " " + middleName + " " + lastName + "\n" +
                             "Gender: " + gender + "\n" +
                             "Date of birth: " + dateOfBirth + "\n" +
                             "Program: " + program;

            MessageBox.Show(message, "Student Registration");
        }

        // Method 2: Displays Full Name and Program only
        private void DisplayStudentInfo(string firstName, string middleName, string lastName, string program)
        {
            string message = "Student name: " + firstName + " " + middleName + " " + lastName + "\n" +
                             "Program: " + program;

            MessageBox.Show(message, "Student Registration");
        }

        // Method 3: Displays First Name, Last Name, and Program only
        private void DisplayStudentInfo(string firstName, string lastName, string program)
        {
            string message = "Student name: " + firstName + " " + lastName + "\n" +
                             "Program: " + program;

            MessageBox.Show(message, "Student Registration");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String firstName = firstNameTextbox.Text;
            String lastName = lastNameTextbox.Text;
            String middleName = midleNameTextbox.Text;
            String gender = "";
            String dateOfBirth = cbDay.Text + "/" + cbMonth.Text + "/" + cbYear.Text;
            String program = cbPrograms.Text;

            if (string.IsNullOrEmpty(firstName) && string.IsNullOrEmpty(lastName) && string.IsNullOrEmpty(middleName))
            {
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

                DisplayStudentInfo(firstName, middleName, lastName, gender, dateOfBirth, program);

                DisplayStudentInfo(firstName, middleName, lastName, program);

                DisplayStudentInfo(firstName, lastName, program);
            }
        }

        private void browse_btn_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            openFileDialog1.Title = "Select a Student Photo";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);

                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }
    }
}
