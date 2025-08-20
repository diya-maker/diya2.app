// See https://aka.ms/new-console-template for more information
using task2;

Book b1 = new Book("C# Basics " , "  JON DOE ");
Book b2 = new Book(" OOP in Depth ", " JHON DOE ");
Student s1 = new Student("Ahmad", 12);
Teacher t1 = new Teacher("Sara", 13);
s1.BorrowBook(b1);
s1.ReturnBook(b1); Console.WriteLine("4 days later");
Console.WriteLine("The LateFee : " + s1.LateFee(4) +" JOD");
t1.BorrowBook(b2);
t1.ReturnBook(b2); Console.WriteLine("5 days later");
Console.WriteLine("The LateFee : " + t1.LateFee(5) +" JOD");