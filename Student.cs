using System;
using System.Collections.Generic;
using System.Text;

namespace elebele
{
    public class Student
    {
        public string FullName;
        public string GroupNo;
        public double AVG;

        public Student(string fullName)
        {
            FullName = fullName; 
            GroupNo = "";        
            AVG = 0;             
        }
    }
}
