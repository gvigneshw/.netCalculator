using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calci
{
    public partial class Form1 : Form
    {
        private List<Course> courses;

        public Form1()
        {
            InitializeComponent();
            courses = new List<Course>();
            SetupGrid();
        }

        private void SetupGrid()
        {
            dgvCourses.AutoGenerateColumns = false;
            dgvCourses.Columns.Clear();

            dgvCourses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CourseName",
                HeaderText = "Course Name",
                Width = 250
            });

            dgvCourses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CreditHours",
                HeaderText = "Credits",
                Width = 100
            });

            dgvCourses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Grade",
                HeaderText = "Grade",
                Width = 100
            });

            dgvCourses.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "GradePoint",
                HeaderText = "Points",
                Width = 100
            });
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCourseName.Text))
            {
                MessageBox.Show("Please enter a course name");
                return;
            }

            if (cmbGrade.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a grade");
                return;
            }

            Course course = new Course(
                txtCourseName.Text,
                "",
                (int)numCredits.Value,
                cmbGrade.SelectedItem.ToString()
            );

            courses.Add(course);
            UpdateGrid();
            ClearInputs();
        }

        private void UpdateGrid()
        {
            dgvCourses.DataSource = null;
            dgvCourses.DataSource = courses;
        }

        private void ClearInputs()
        {
            txtCourseName.Clear();
            numCredits.Value = 3;
            cmbGrade.SelectedIndex = -1;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (courses.Count == 0)
            {
                MessageBox.Show("Please add courses first");
                return;
            }

            double totalQualityPoints = 0;
            int totalCredits = 0;

            foreach (Course course in courses)
            {
                totalQualityPoints += course.GetQualityPoints();
                totalCredits += course.CreditHours;
            }

            double gpa = totalQualityPoints / totalCredits;
            lblResult.Text = "GPA: " + gpa.ToString("F2");

            MessageBox.Show("Your GPA is: " + gpa.ToString("F2"));
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            courses.Clear();
            UpdateGrid();
            lblResult.Text = "GPA: 0.00";
            txtStudentName.Clear();
        }
    }
}
