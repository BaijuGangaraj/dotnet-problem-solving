using System;
using System.Text;

namespace DotNetProblemSolving.Problems._02_Palindrome_Check;

public static class Solution
{
    public static bool SolveUsingNormalizedString(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var normalized = new StringBuilder();

        foreach (var character in input)
        {
            if (char.IsLetterOrDigit(character))
            {
                normalized.Append(char.ToLowerInvariant(character));
            }
        }

        var normalizedValue = normalized.ToString();
        var left = 0;
        var right = normalizedValue.Length - 1;

        while (left < right)
        {
            if (normalizedValue[left] != normalizedValue[right])
            {
                return false;
            }

            left++;
            right--;
        }

        return true;
    }

    public static bool Solve(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var left = 0;
        var right = input.Length - 1;

        while (left < right)
        {
            while (left < right && !char.IsLetterOrDigit(input[left]))
            {
                left++;
            }

            while (left < right && !char.IsLetterOrDigit(input[right]))
            {
                right--;
            }

            var leftCharacter = char.ToLowerInvariant(input[left]);
            var rightCharacter = char.ToLowerInvariant(input[right]);

            if (leftCharacter != rightCharacter)
            {
                return false;
            }

            left++;
            right--;
        }

        return true;
    }
}
