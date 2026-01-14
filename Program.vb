' My first VB.NET console application
' Prompts user for name, age, and favorite color
' Created to learn Visual Basic and .NET basics

Imports System

Module Program
    Sub Main(args as string())
        Console.WriteLine("Hello, I just need some information from you!!")
        Console.Write("What is your name?: ")
            Dim name as String = Console.ReadLine()
        Console.Write("What is your age?: ")
            Dim age as Integer = Integer.Parse(Console.ReadLine())
        Console.Write("What is your favorite color?: ")
            Dim color as String = Console.ReadLine()
        
        Console.WriteLine("Hello " & name & ", you are " & age & " years old and your favorite color is " & color)
    End Sub
End Module    
    