//Hesab kardan dastmozd kargar
Console.Clear();
Console.Write("Ms. Bahadori, please enter your age: ");
var number1 = Convert.ToInt32(Console.ReadLine());
Console.Write("Ms. Sadeghi, please enter your age: ");
var number2 = Convert.ToInt32(Console.ReadLine());
Console.Write("Mr. Gohari, please enter your age: ");
var number3 = Convert.ToInt32(Console.ReadLine());
var max = number1;
if (max < number2)
{
    Console.WriteLine("Ms. Sadeghi is older than Ms. Bahadori!");
    var max2 = number2;
}
if (max < number3)
{
    Console.WriteLine("Mr. Gohari is older than Ms. Sadeghi!");
    var max3 =number3; 
}
