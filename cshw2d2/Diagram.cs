using System;

namespace cshw2d2;

public class Diagram
{
 public string FirstName {get;set;}
 public string LastName {get;set;}
 public string UserName {get;set;}
private string password;
public Diagram(string firstName, string lastName, string userName ,string Password)
    {
        FirstName = firstName;
        LastName = lastName;
        UserName = userName;
        password = Password;
    }
    public void GetInfo()
    {
        System.Console.WriteLine($"{FirstName} {LastName}");
    }
    public bool Login(string userName, string Pass)
    {
        return userName==UserName && this.password==Pass;
    }
}
