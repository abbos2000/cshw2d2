using System;

namespace cshw2d2;

public class Calculator
{
 public double FirstNumbere{get;set;}
 public double SecondNumber{get;set;}
 public Calculator(double firstNumbere, double secondNumber)
    {
        FirstNumbere = firstNumbere;
        SecondNumber = secondNumber;
    }
    public double Sum()
    {
     return FirstNumbere + SecondNumber;
    }
    public double Subract()
    {
     return FirstNumbere - SecondNumber;
    }
    public double Multiplication()
    {
     return FirstNumbere * SecondNumber;
    }
    public double Division()
    {
     return FirstNumbere / SecondNumber;
    }
}
