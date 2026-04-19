using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassStudent
{
    internal class Student
    {
        private string name;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        private int grade;
        public int Grade
        {
            get { return grade; }
            set { grade = value; }
        }
        private double avgScore;
        public double AvgScore
        {
            get { return avgScore; }
            set { avgScore = value; }
        }
        public Student(string name, int grade, double avgScore)
        {
            this.Name = name;
            this.Grade = grade;
            this.AvgScore = avgScore;
        }
        public Student()
        {
            this.Name = "Unknown";
            this.Grade = 0;
            this.AvgScore = 0.0;
        }
        public double UpdateScore(double newScore)
        {
            this.AvgScore = (this.AvgScore + newScore) / 2;
            return AvgScore;
        }
        public void Introduce()
        {
            Console.WriteLine($"Hello, my name is {this.Name}. I am in grade {this.Grade}. My average score is {this.AvgScore}");
            Console.WriteLine(new string('-', 69));
        }
    }
}
