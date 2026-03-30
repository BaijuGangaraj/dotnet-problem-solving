using System;
using System.Collections.Generic;

namespace DotNetProblemSolving.Problems._04_Contains_Duplicate;

public static class Solution
{
    public static bool SolveBruteForce(int[] numbers)
    {
        ArgumentNullException.ThrowIfNull(numbers);

        for (var left = 0; left < numbers.Length - 1; left++)
        {
            for (var right = left + 1; right < numbers.Length; right++)
            {
                if (numbers[left] == numbers[right])
                {
                    return true;
                }
            }
        }

        return false;
    }

    public static bool Solve(int[] numbers)
    {
        ArgumentNullException.ThrowIfNull(numbers);

        var uniqueValues = new HashSet<int>();

        foreach (var number in numbers)
        {
            if (!uniqueValues.Add(number))
            {
                return true;
            }
        }

        return false;
    }
}
