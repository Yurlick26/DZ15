using System;
using System.IO; 

class Program
{
    static void Main()
    {
        Console.Write(" Enter the path to the source file: ");
        string sourcePath = Console.ReadLine(); 
        Console.Write("Enter the path to the file you want to copy the data to.: ");
        string destinationPath = Console.ReadLine(); 

        
        File.Copy(sourcePath, destinationPath, true);

        Console.WriteLine("File copied successfully!");
    }
}
