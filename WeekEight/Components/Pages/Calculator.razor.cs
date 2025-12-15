using Microsoft.AspNetCore.Components;

namespace WeekEight.Components.Pages
{
    public partial class Calculator
    {
        protected double Num1 { get; set; }
        protected double Num2 { get; set; }
        protected double Result { get; set; }

        // Change from 'private' to 'protected' or 'public'
        protected void Add() => Result = Num1 + Num2;
        protected void Subtract() => Result = Num1 - Num2;
        protected void Multiply() => Result = Num1 * Num2;
        protected void Divide() => Result = Num2 != 0 ? Num1 / Num2 : 0;
        
        // Add Clear method - make it protected or public
        protected void Clear()
        {
            Num1 = 0;
            Num2 = 0;
            Result = 0;
        }
    }
}