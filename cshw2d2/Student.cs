using System;

namespace cshw2d2;

public class Student
{
    public int Id;
    public string Name;
    public int Age;
    public double Avarage;

    public Student(int id, string name, int age, double avarage)
    {
        Id = id;
        Name = name;
        Age = age;
        Avarage = avarage;
    }

    public void GetInfo()
    {
        Console.WriteLine($"Id={Id}; Name: {Name}, Age: {Age}, Average Grade: {Avarage}");
    }

    public bool IsExcellentStudent()
    {
        return Avarage > 4.0;
    }
}

