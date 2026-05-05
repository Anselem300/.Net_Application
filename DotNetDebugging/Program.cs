using System.Diagnostics;

int result = Fibonacci(5);
Console.WriteLine(); // move to new line if needed

static int Fibonacci(int n)
{
    Debug.WriteLine($"Entering {nameof(Fibonacci)} method");
    Debug.WriteLine($"We are looking for the {n}th number");

    int n1 = 0;
    int n2 = 1;
    int sum = 0;

    // print first value
    Console.Write($"{n1} (0)");

    if (n >= 1)
        Console.Write($", {n2} (1)");

    for (int i = 2; i <= n; i++)
    {                  
        sum = n1 + n2;
        Console.Write($", {sum} ({i})");   // ✅ print sequence

        n1 = n2;
        n2 = sum;

        Debug.WriteLineIf(sum == 1, $"sum is 1, n1 is {n1}, n2 is {n2}");
    }

    // ✅ Assertion (as required in exercise)
    Debug.Assert(n2 == 5, "The return value is not 5 and it should be.");

    return n == 0 ? n1 : n2;
}