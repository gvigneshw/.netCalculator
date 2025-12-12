using System;

namespace calci
{
    public class Course
    {
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public int CreditHours { get; set; }
        public string Grade { get; set; }
        public double GradePoint { get; set; }

        public Course(string courseName, string courseCode, int creditHours, string grade)
        {
            CourseName = courseName;
            CourseCode = courseCode;
            CreditHours = creditHours;
            Grade = grade;
            GradePoint = GetGradePoint(grade);
        }

        public static double GetGradePoint(string grade)
        {
            if (grade == "A") return 4.0;
            if (grade == "B") return 3.0;
            if (grade == "C") return 2.0;
            if (grade == "D") return 1.0;
            return 0.0;
        }

        public double GetQualityPoints()
        {
            return CreditHours * GradePoint;
        }
    }
}
