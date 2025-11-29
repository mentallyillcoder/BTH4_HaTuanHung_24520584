using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai5
{
    public class Student
    {
        public string MaSo { get; set; }
        public string HoTen { get; set; }
        public string Khoa { get; set; }
        public float DiemTB { get; set; }

        public Student() { }

        public Student(string id, string name, string faculty, float score)
        {
            MaSo = id;
            HoTen = name;
            Khoa = faculty;
            DiemTB = score;
        }
    }
}
