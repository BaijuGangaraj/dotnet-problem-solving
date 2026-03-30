# Notes

## Explanation

The brute-force solution checks every pair of numbers and returns the indices when the sum matches the target.

The optimized solution uses a dictionary to store previously seen numbers and their indices.

For each number:

1. Calculate the complement: `target - currentNumber`
2. Check whether the complement already exists in the dictionary
3. If yes, return the stored index and current index
4. Otherwise, store the current number and continue

This reduces the number of comparisons significantly.

## Time and Space Complexity

### Brute Force
- **Time Complexity:** `O(n^2)`
- **Space Complexity:** `O(1)`

### Optimized Version
- **Time Complexity:** `O(n)`
- **Space Complexity:** `O(n)`

## Why This Version Is Good For A Portfolio

- Uses meaningful variable names
- Uses guard clauses
- Keeps logic simple and testable
- Demonstrates understanding of hash-based lookup optimization
