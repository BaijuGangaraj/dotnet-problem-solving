# Notes

## Explanation

Because the array contains all numbers from `0` to `n` except one, we can use math or bit manipulation.

### Sum Formula
The expected sum of values from `0` to `n` is:

```text
n * (n + 1) / 2
```

Subtract the actual array sum from the expected sum to get the missing number.

### XOR Approach
The XOR approach works because:

- `x ^ x = 0`
- `x ^ 0 = x`

If you XOR all indices and all values together, matching values cancel out and only the missing number remains.

## Time and Space Complexity

### Sum Formula
- **Time Complexity:** `O(n)`
- **Space Complexity:** `O(1)`

### XOR Version
- **Time Complexity:** `O(n)`
- **Space Complexity:** `O(1)`

## Why This Version Is Good For A Portfolio

- Shows mathematical reasoning
- Demonstrates alternative optimization using bitwise logic
- Keeps implementation compact and interview-friendly
- Good example of solving a problem in more than one clean way
