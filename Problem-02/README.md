# Problem 2 — Array Analysis

A C# console program that reads six integer numbers into a one-dimensional array and analyzes them.

## Requirements

1. Count how many numbers are divisible by both 2 and 3.
2. Count how many numbers are strictly negative.
3. Calculate the sum of all positive numbers. If there are no positive numbers, the sum is 0.

## Concepts Practiced

- One-dimensional arrays
- Array traversal
- `for` loops
- Multiple independent `if` conditions
- Counting patterns (counters)
- Accumulator pattern
- Modulo operator (`%))

## Implementation

The program uses one loop to analyze every array element and update the three results.

## Sample Input

```text
6
-4
12
0
5
-9
```

## Sample Output

```text
Numbers divisible by both 2 and 3: 3
Negative numbers: 2
Sum of positive numbers: 23
```

**Note:** Zero is counted as divisible by both 2 and 3 because both remainder checks evaluate to zero. Zero is not counted as positive or negative.

## Language

C#
