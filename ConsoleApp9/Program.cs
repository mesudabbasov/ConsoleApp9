
using System;

delegate bool NumberCheck(int number);

class Program
{
    static bool IsOdd(int number)
    {
        return number % 2 != 0;
    }

    static bool IsEven(int number)
    {
        return number % 2 == 0;
    }

    static bool IsPositive(int number)
    {
        return number > 0;
    }

    static bool IsNegative(int number)
    {
        return number < 0;
    }

    static void Main(string[] args)
    {

        Console.WriteLine(IsOdd(5));
        Console.WriteLine(IsEven(5));
        Console.WriteLine(IsPositive(5));
        Console.WriteLine(IsNegative(5));

        NumberCheck check = IsOdd;
        check += IsEven;
        check += IsPositive;
        check += IsNegative;
        Console.WriteLine(check(5));

        NumberCheck anonOdd = delegate (int number) { return number % 2 != 0; };
        NumberCheck anonEven = delegate (int number) { return number % 2 == 0; };
        NumberCheck anonPositive = delegate (int number) { return number > 0; };
        NumberCheck anonNegative = delegate (int number) { return number < 0; };

        Console.WriteLine(anonOdd(5));
        Console.WriteLine(anonEven(5));
        Console.WriteLine(anonPositive(5));
        Console.WriteLine(anonNegative(5));

        NumberCheck lambdaOdd = (number) => number % 2 != 0;
        NumberCheck lambdaEven = (number) => number % 2 == 0;
        NumberCheck lambdaPositive = (number) => number > 0;
        NumberCheck lambdaNegative = (number) => number < 0;

        Console.WriteLine(lambdaOdd(5));
        Console.WriteLine(lambdaEven(5));
        Console.WriteLine(lambdaPositive(5));
        Console.WriteLine(lambdaNegative(5));
    }
}