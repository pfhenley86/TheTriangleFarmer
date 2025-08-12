using System;

public class Program
{
    public static void Main(string[] args)
    {
        //Write a program that lets you input the triangle's base size and height
        Console.WriteLine("What is the Base of the Triangle?");

        string baseOfTriangle = Console.ReadLine();
        int triangleBase = Int32.Parse(baseOfTriangle);

        Console.WriteLine("What is the Height of the Triangle?");

        string heightofTriangle = Console.ReadLine();
        int triangleHeight = Int32.Parse(heightofTriangle);

        //Compute the area of a trianlge by turning the above quation into code
        int area = (triangleBase * triangleHeight) / 2;

        //Write the result of the computation
        Console.WriteLine($"The area is {area}");
    }
}
