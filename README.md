# Technical Assessment 2

This project calculates the square of each number in the input while preserving order.

## Requirements

- .NET 10 SDK

## Run

```powershell
dotnet run -c Release
```

## Benchmark

```powershell
dotnet run -c Release -- benchmark
```

This compares:

- Sequential squaring
- Parallel squaring with `Parallel.For`

## Approach

- The sequential implementation uses a simple loop.
- The optimized implementation uses `Parallel.For` while writing results into fixed array positions, which preserves order.

## Performance Comparison

The repo includes a sample benchmark report in `artifacts/benchmark-results.md`.

## Sample Output

```text
Input:  [1, 2, 3, 4, 5]
Output: [1, 4, 9, 16, 25]
```
