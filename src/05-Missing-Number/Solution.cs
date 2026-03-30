using System;

namespace DotNetProblemSolving.Problems._05_Missing_Number;

public static class Solution
{
    public static int SolveBySumFormula(int[] numbers)
    {
        ArgumentNullException.ThrowIfNull(numbers);

        var n = numbers.Length;
        var expectedSum = n * (n + 1) / 2;
        var actualSum = 0;

        foreach (var number in numbers)
        {
            actualSum += number;
        }

        return expectedSum - actualSum;
    }

    public static int SolveUsingXor(int[] numbers)
    {
        ArgumentNullException.ThrowIfNull(numbers);

        var missingNumber = numbers.Length;

        for (var index = 0; index < numbers.Length; index++)
        {
            missingNumber ^= index;
            missingNumber ^= numbers[index];
        }

        return missingNumber;
    }

    public static int Solve(int[] numbers)
    {
        return SolveUsingXor(numbers);
    }
}
