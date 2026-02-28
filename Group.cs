using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace elebele
{
    public class Group 
    {
        string _GroupNo;
        byte _studentlimit;
        Student[] _students = { };

        public Group(string groupNo, byte studentLimit, Student[] students)
        {
            _GroupNo = groupNo;
            StudentLimit = studentLimit;
            Students = students;
        }

        public string GroupNo
        {
            get { return _GroupNo; }
            set { if (value.Length != 5) 
                {
                    Console.WriteLine("error, the group number must have 5 digits");
                    return;
                }
                if (char.IsLetter(value[0])==false || char.IsLetter(value[1]) == false) 
                {
                    Console.WriteLine("error, the group number must have 2 letters at the start");
                    return;

                }
                if (char.IsDigit(value[2]) == false || char.IsDigit(value[3]) == false|| char.IsDigit(value[4]) == false)
                {
                    Console.WriteLine("error, the group number must have 3 numbers");
                    return;

                }
                
                _GroupNo = value;




            }
        }
        public byte StudentLimit
        {
            get { return _studentlimit; }
            set
            {
                if (value > 20)
                {
                    Console.WriteLine("sinif avtomatik 20 olaraq secildi");
                    _studentlimit = 20;
                }

                _studentlimit = value; 
            }
        }
        public Student[] Students
        {
            get { return _students; }
            set
            {
              { _students = value; }
              
           
            }
        }
        public void AddStudent(string fullinfo)
        {
            if (_students.Length >= _studentlimit) { Console.WriteLine("yer zad yoxdu "); return; }
            Student Student = new Student(fullinfo);
            Student.GroupNo = _GroupNo;
            
            Array.Resize( ref _students, _students.Length + 1);
            _students[_students.Length - 1] = Student;
            



        }
        
        public void ShowStudent(int num)
        {
            Console.WriteLine("student full name: " + _students[num-1].FullName);
            Console.WriteLine("student class num: " + _students[num-1].GroupNo);
            Console.WriteLine("student  average: " + _students[num-1].AVG);


        }
        public void ShowAllClass() 
        {
            for (int i = 1; i <= _students.Length; i++)
            {
                ShowStudent(i);
            }
        }


    }
}
