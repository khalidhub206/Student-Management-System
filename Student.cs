using Student_Management_System;
using System.Xml.Linq;
using YourProjectName;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

public class Student : Person
{
    public Department Department { get; set; }

    public Student(int id, string name, int age, Department dept)
    {
        ID = id;
        Name = name;
        Age = age;
        Department = dept;
    }
}