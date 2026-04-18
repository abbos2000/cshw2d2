using System;

namespace cshw2d2;

public class User
{
    public string FirstName;
    public string LastName;
    public string UserName;
    private string Password;

    public User(string firstName, string lastName, string userName, string password)
    {
        FirstName = firstName;
        LastName = lastName;
        UserName = userName;
        Password = password;
    }

    public void GetInfo()
    {
        Console.WriteLine($"{FirstName} {LastName} ({UserName})");
    }

    public bool Login(string username, string password)
    {
        return UserName == username && Password == password;
    }
}

