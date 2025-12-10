using System;

class Employee
{
    public string EmployeeId { get; set; }
    public string Name { get; set; }
}
class Program
{
    static void Main()
    {
        Employee emp = new Employee
        {
            EmployeeId = "E002",
            Name = "田中花子"
        };
        // Using string interpolation to format the output
        Console.WriteLine($"社員ID：{emp.EmployeeId},名前：{emp.Name}");
    }
}