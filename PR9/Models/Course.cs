namespace PR9.Models;

using System;
using System.Collections.Generic;

public class Course
{
    public List<Student> Students { get; set; } = new();

    public void AddStudent(Student s)
    {
        if (string.IsNullOrWhiteSpace(s.Name))
            throw new Exception("Ім'я студента не може бути порожнім");

        Students.Add(s);
    }
}