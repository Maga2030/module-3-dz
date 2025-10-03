using System;
using System.Collections.Generic;

class Order
{
    public string ProductName { get; set; }
    public int Quantity { get; set; }
    public double Price { get; set; }
}
class PriceCalculator
{
    public double CalculateTotalPrice(Order order) { return order.Quantity * order.Price * 0.9; }
}
class PaymentProcessor
{
    public void ProcessPayment(string details) { Console.WriteLine("Payment processed using: " + details); }
}
class EmailService
{
    public void SendConfirmation(string email) { Console.WriteLine("Confirmation email sent to: " + email); }
}

abstract class Employee
{
    public string Name { get; set; }
    public double BaseSalary { get; set; }
    public abstract double CalculateSalary();
}
class PermanentEmployee : Employee
{
    public override double CalculateSalary() { return BaseSalary * 1.2; }
}
class ContractEmployee : Employee
{
    public override double CalculateSalary() { return BaseSalary * 1.1; }
}
class InternEmployee : Employee
{
    public override double CalculateSalary() { return BaseSalary * 0.8; }
}

interface IPrinter { void Print(string c); }
interface IScanner { void Scan(string c); }
interface IFax { void Fax(string c); }
class AllInOnePrinter : IPrinter, IScanner, IFax
{
    public void Print(string c) { Console.WriteLine("Printing: " + c); }
    public void Scan(string c) { Console.WriteLine("Scanning: " + c); }
    public void Fax(string c) { Console.WriteLine("Faxing: " + c); }
}
class BasicPrinter : IPrinter
{
    public void Print(string c) { Console.WriteLine("Printing: " + c); }
}

interface IMessageSender { void Send(string m); }
class EmailSender : IMessageSender
{
    public void Send(string m) { Console.WriteLine("Email sent: " + m); }
}
class SmsSender : IMessageSender
{
    public void Send(string m) { Console.WriteLine("SMS sent: " + m); }
}
class NotificationService
{
    private List<IMessageSender> senders;
    public NotificationService(List<IMessageSender> s) { senders = s; }
    public void SendNotification(string m) { foreach (var s in senders) s.Send(m); }
}

class Program
{
    static void Main()
    {
        var order = new Order { ProductName = "Book", Quantity = 2, Price = 100 };
        var calc = new PriceCalculator();
        Console.WriteLine("Total: " + calc.CalculateTotalPrice(order));
        var pay = new PaymentProcessor(); pay.ProcessPayment("Card");
        var mail = new EmailService(); mail.SendConfirmation("user@mail.com");
        Employee e1 = new PermanentEmployee { Name = "Ivan", BaseSalary = 1000 };
        Employee e2 = new ContractEmployee { Name = "Anna", BaseSalary = 800 };
        Employee e3 = new InternEmployee { Name = "Oleg", BaseSalary = 500 };
        Console.WriteLine(e1.Name + " salary: " + e1.CalculateSalary());
        Console.WriteLine(e2.Name + " salary: " + e2.CalculateSalary());
        Console.WriteLine(e3.Name + " salary: " + e3.CalculateSalary());
        var p1 = new AllInOnePrinter(); p1.Print("Doc1"); p1.Scan("Doc1"); p1.Fax("Doc1");
        var p2 = new BasicPrinter(); p2.Print("Doc2");
        var senders = new List<IMessageSender> { new EmailSender(), new SmsSender() };
        var notify = new NotificationService(senders);
        notify.SendNotification("Hello World");
    }
}
