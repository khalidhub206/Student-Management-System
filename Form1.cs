using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
namespace Student_Management_System
{
    public partial class Form1 : Form
    {
        Student[] students = new Student[100];
        int count = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtID.Text);
                string name = txtName.Text;
                int age = int.Parse(txtAge.Text);
                Department dept = (Department)Enum.Parse(typeof(Department), cmbDept.Text);

                Student s = new Student(id, name, age, dept);

                students[count] = s;
                count++;

                MessageBox.Show("Student Added Successfully");

                txtID.Clear();
                txtName.Clear();
                txtAge.Clear();
                cmbDept.SelectedIndex = -1;
            }
            catch
            {
                MessageBox.Show("Please enter valid data");
            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            string data = "";

            for (int i = 0; i < count; i++)
            {
                data += $"ID: {students[i].ID}, Name: {students[i].Name}, Age: {students[i].Age}, Dept: {students[i].Department}\n";
            }

            MessageBox.Show(data == "" ? "No Students Yet" : data);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string data = "";

            for (int i = 0; i < count; i++)
            {
                data += $"ID: {students[i].ID}, Name: {students[i].Name}, Age: {students[i].Age}, Dept: {students[i].Department}\n";
            }

            File.WriteAllText("students.txt", data);

            MessageBox.Show("Data Saved Successfully");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}






