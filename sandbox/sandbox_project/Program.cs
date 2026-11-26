using System;

public class Program
{
    static int Multiply(int n = 4)
    {
        if (n == 1)
            return 1;

        return n * Multiply(n - 1);
    }
}