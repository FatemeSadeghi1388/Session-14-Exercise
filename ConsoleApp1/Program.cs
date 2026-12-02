//Hesab kardan dastmozd kargar
Console.Clear();
Console.Write("Please enter your salary: ");
try
{
    var salary = Convert.ToInt32(Console.ReadLine());
    if (salary <= 100)
    {
        Console.WriteLine("Your salary is low; you do not need to pay tax!");
    }
    if (salary > 100 && salary <= 200)
    {
        Console.WriteLine("Your earnings are over $100 but less than $200;you must pay 5% tax!");
        var tax = Convert.ToDouble(salary * 0.05);
        var wages = salary - tax;
        Console.Write($"Your wages: {wages}");
    }
    if (salary > 200)
    {
        Console.WriteLine("Your earnings are over $200; you must pay 9% tax!");
        var tax2 = Convert.ToDouble(salary * 0.09);
        var wages2 = salary - tax2;
        Console.Write($"Your wages: {wages2}");
    }
}
catch (FormatException)
{
    Console.WriteLine("Please enter it as a number!!");
}
catch (OverflowException)
{
    Console.WriteLine("Please enter it as a number!!");
}
catch (IOException)
{
    Console.WriteLine("Please enter it as a number!!");
}
catch (OutOfMemoryException)
{
    Console.WriteLine("Please enter it as a number!!");

}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("Please enter it as a number!!");
}
