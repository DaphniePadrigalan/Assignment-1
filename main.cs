/******************************************************************************

Welcome to GDB Online.
GDB online is an online compiler and debugger tool for C, C++, Python, Java, PHP, Ruby, Perl,
C#, OCaml, VB, Swift, Pascal, Fortran, Haskell, Objective-C, Assembly, HTML, CSS, JS, SQLite, Prolog.
Code, Compile, Run and Debug online from anywhere in world.

*******************************************************************************/
using System;

class Student
{
    public string studentID;
    public string name;
    public string course;

    public Student(string studentID, string name, string course)
    {
        this.studentID = studentID;
        this.name = name;
        this.course = course;
    }

    public void displayInfo()
    {
        Console.WriteLine("Student ID: " + studentID);
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Course: " + course);
        Console.WriteLine();
    }
}

class BankAccount
{
    private string accountNumber;
    private string accountHolder;
    private double balance;

    public BankAccount(string accountNumber, string accountHolder, double balance)
    {
        this.accountNumber = accountNumber;
        this.accountHolder = accountHolder;
        this.balance = balance;
    }

    public void deposit(double amount)
    {
        if (accountNumber.Length > 0 && accountHolder.Length > 0)
        {
            balance += amount;
            Console.WriteLine("Deposit Successful!");
        }
    }

    public void withdraw(double amount)
    {
        if (accountNumber.Length > 0 && accountHolder.Length > 0)
        {
            if (amount <= balance)
            {
                balance -= amount;
                Console.WriteLine("Withdrawal Successful!");
            }
            else
            {
                Console.WriteLine("Insufficient Balance!");
            }
        }
    }

    public void displayBalance()
    {
        Console.WriteLine("Current Balance: " + balance.ToString("F2"));
    }
}

class Program
{
    static void Main(string[] args)
    {
        Student student1 = new Student("2023304177", "Shane Hollander", "BS Computer Science");
        Student student2 = new Student("2023304379", "Daphnie Padrigalan", "BS Information Technology");

        student1.displayInfo();
        student2.displayInfo();

        BankAccount account = new BankAccount("123456", "Shane Hollander", 5000);

        account.deposit(500);
        account.withdraw(1000);
        account.displayBalance();
    }
}
