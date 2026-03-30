# Notes

## Explanation

There are two clean ways to solve this problem.

### Approach 1: Normalize First
Build a new string containing only lowercase alphanumeric characters, then compare from both ends.

### Approach 2: Two Pointers
Use one pointer at the start and another at the end.

- Skip non-alphanumeric characters
- Compare lowercase versions of valid characters
- Move inward until pointers cross

The second approach is more space-efficient because it avoids building a new string.

## Time and Space Complexity

### Normalized String Version
- **Time Complexity:** `O(n)`
- **Space Complexity:** `O(n)`

### Two-Pointer Version
- **Time Complexity:** `O(n)`
- **Space Complexity:** `O(1)`

## Why This Version Is Good For A Portfolio

- Demonstrates input sanitization
- Uses a clean two-pointer technique
- Shows both readable and optimized approaches
- Easy to unit test with multiple edge cases
