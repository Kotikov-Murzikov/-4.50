
Console.Write("Введите двузначное число: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите цифру a: ");
double b = Convert.ToDouble(Console.ReadLine());

double i;
i = a / 10;
double r;
r = a % 10;

if (i == 4 || r == 4 || i == 7 || r == 7)
{
    Console.WriteLine($"Одно из цифр равно 4 или 7.");
}
else if (i == 3 || r == 3 || i == 6 || r == 6 || i == 9 || r == 9)
{
    Console.WriteLine($"Одно из цифр равно 3 или 6 или 9.");
}
else
{
    Console.WriteLine($"Ничто.");
}