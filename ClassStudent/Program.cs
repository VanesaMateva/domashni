using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassStudent
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student("Vanessa", 9, 5.4);
            Student s2 = new Student("Katrin", 10, 5.8);
            Student s3 = new Student("Ivan", 8, 3.8);
            s1.Introduce();
            s2.Introduce();
            s3.Introduce();
            s1.UpdateScore(6.0);
            s1.Introduce();
            s2.UpdateScore(6.0);
            s2.Introduce();
            s3.UpdateScore(2.0);
            s3.Introduce();
        }
    }
}
