using System;

namespace DotNetProblemSolving.Problems._03_Valid_Anagram;

public static class Solution
{
    public static bool SolveBySorting(string first, string second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);

        if (first.Length != second.Length)
        {
            return false;
        }

        var firstCharacters = first.ToCharArray();
        var secondCharacters = second.ToCharArray();

        Array.Sort(firstCharacters);
        Array.Sort(secondCharacters);

        for (var index = 0; index < firstCharacters.Length; index++)
        {
            if (firstCharacters[index] != secondCharacters[index])
            {
                return false;
            }
        }

        return true;
    }

    public static bool Solve(string first, string second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);

        if (first.Length != second.Length)
        {
            return false;
        }

        var characterCounts = new int[26];

        for (var index = 0; index < first.Length; index++)
        {
            characterCounts[first[index] - 'a']++;
            characterCounts[second[index] - 'a']--;
        }

        foreach (var count in characterCounts)
        {
            if (count != 0)
            {
                return false;
            }
        }

        return true;
    }
}
