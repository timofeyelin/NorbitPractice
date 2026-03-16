void DrawDiamond(int n)
{
    if (n % 2 == 0) throw new ArgumentException("Число должно быть нечетным.", nameof(n));

    if (n < 0) throw new ArgumentOutOfRangeException(nameof(n), "Число должно быть положительным.");

    var middle = n / 2;
    for (var i = 0; i < n; i++)
    {
        var externalSpaces = Math.Abs(middle - i);

        Console.Write(new string(' ', externalSpaces));
        Console.Write("X");

        var internalSpaces = n - 2 * externalSpaces - 2;
        if (internalSpaces >= 0)
        {
            Console.Write(new string(' ', internalSpaces));
            Console.Write("X");
        }

        Console.WriteLine();
    }
}