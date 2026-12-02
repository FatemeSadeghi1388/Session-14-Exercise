//Hesab kardan dastmozd kargar
Console.Clear();
Console.Write("Please enter your salary: ");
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
