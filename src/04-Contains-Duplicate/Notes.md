# Notes

## Explanation

The brute-force approach compares every element with every other element, which becomes expensive as the array grows.

The optimized approach uses a `HashSet<int>`.

- Add each number to the set
- If adding fails, that number already exists
- Return `true` immediately

This gives very fast duplicate detection in practice.

## Time and Space Complexity

### Brute Force
- **Time Complexity:** `O(n^2)`
- **Space Complexity:** `O(1)`

### Optimized HashSet Version
- **Time Complexity:** `O(n)`
- **Space Complexity:** `O(n)`

## Why This Version Is Good For A Portfolio

- Demonstrates use of standard .NET collections
- Includes early return for efficiency
- Shows good naming and straightforward logic
- Easy to extend into related problems such as duplicate counts or frequency maps
