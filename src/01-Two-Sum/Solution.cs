using System;
using System.Collections.Generic;

namespace DotNetProblemSolving.Problems._01_Two_Sum;

public static class Solution
{
    public static int[] SolveBruteForce(int[] numbers, int target)
    {
        ArgumentNullException.ThrowIfNull(numbers);

        for (var left = 0; left < numbers.Length - 1; left++)
        {
            for (var right = left + 1; right < numbers.Length; right++)
            {
                if (numbers[left] + numbers[right] == target)
                {
                    return new[] { left, right };
                }
            }
        }

        return Array.Empty<int>();
    }

    public static int[] Solve(int[] numbers, int target)
    {
        ArgumentNullException.ThrowIfNull(numbers);

        var seenNumbers = new Dictionary<int, int>();

        for (var index = 0; index < numbers.Length; index++)
        {
            var currentNumber = numbers[index];
            var complement = target - currentNumber;

            if (seenNumbers.TryGetValue(complement, out var complementIndex))
            {
                return new[] { complementIndex, index };
            }

            if (!seenNumbers.ContainsKey(currentNumber))
            {
                seenNumbers[currentNumber] = index;
            }
        }

        return Array.Empty<int>();
    }
}
