using System;

public class Program
{
    public static void Main()
    {
        double a, b;
       a= double.Parse(Console.ReadLine());
       b= double.Parse(Console.ReadLine());

        if (a == b)
            Console.WriteLine("iguais");
        else
            Console.WriteLine("diferentes");
    }
}