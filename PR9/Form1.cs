namespace PR9;

using System;
using System.Windows.Forms;
using PR9.Models;

public partial class Form1 : Form
{
    TextBox txtName, txtCar, txtBook, txtRadius;
    Button btnStudent, btnCar, btnBook, btnArea;

    Course course = new Course();
    Library library = new Library();

    public Form1()
    {
        InitializeComponent();

        Text = "PR9 OOP";
        Width = 450;
        Height = 300;

        // ───── STUDENT ─────
        txtName = new TextBox { Top = 20, Left = 20, Width = 150 };
        btnStudent = new Button { Top = 20, Left = 180, Text = "Student" };

        btnStudent.Click += (s, e) =>
        {
            try
            {
                course.AddStudent(new Student { Name = txtName.Text });
                MessageBox.Show("Student added");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        };

        // ───── CAR ─────
        txtCar = new TextBox { Top = 60, Left = 20, Width = 150 };
        btnCar = new Button { Top = 60, Left = 180, Text = "Car" };

        btnCar.Click += (s, e) =>
        {
            try
            {
                new Car { Model = txtCar.Text }.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        };

        // ───── BOOK ─────
        txtBook = new TextBox { Top = 100, Left = 20, Width = 150 };
        btnBook = new Button { Top = 100, Left = 180, Text = "Book" };

        btnBook.Click += (s, e) =>
        {
            try
            {
                library.AddBook(new Book { Title = txtBook.Text });
                MessageBox.Show("Book added");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        };

        // ───── AREA ─────
        txtRadius = new TextBox { Top = 140, Left = 20, Width = 150 };
        btnArea = new Button { Top = 140, Left = 180, Text = "Area" };

        btnArea.Click += (s, e) =>
        {
            try
            {
                double r = double.Parse(txtRadius.Text);
                Shape c = new Circle { Radius = r };
                MessageBox.Show("Area: " + c.Area());
            }
            catch
            {
                MessageBox.Show("Wrong number");
            }
        };

        Controls.AddRange(new Control[]
        {
            txtName, btnStudent,
            txtCar, btnCar,
            txtBook, btnBook,
            txtRadius, btnArea
        });
    }
}