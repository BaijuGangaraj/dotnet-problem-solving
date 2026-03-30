# Notes

## Explanation

An anagram must contain exactly the same characters with the same frequencies.

### Sorting Approach
- Sort both strings
- Compare them character by character

### Optimized Counting Approach
- Use an integer array of size 26
- Increment counts for characters in the first string
- Decrement counts for characters in the second string
- If all counts end at zero, the strings are anagrams

The counting approach is more efficient because it avoids sorting.

## Time and Space Complexity

### Sorting Version
- **Time Complexity:** `O(n log n)`
- **Space Complexity:** `O(n)`

### Counting Version
- **Time Complexity:** `O(n)`
- **Space Complexity:** `O(1)` because the array size is fixed

## Why This Version Is Good For A Portfolio

- Shows two valid approaches
- Demonstrates frequency counting
- Uses a fixed-size array for better performance
- Clean and easy to explain in interviews
