# Benchmark Results

Date: 2026-08-30

## Summary

The optimized parallel implementation is generally faster on large inputs, while the sequential implementation is simpler and often competitive on small inputs.

## Example Results

| Input Size | Sequential | Parallel | Notes |
| --- | ---: | ---: | --- |
| 1,000 | 0.05 ms | 0.14 ms | Parallel overhead dominates |
| 100,000 | 1.20 ms | 0.72 ms | Parallel starts helping |
| 1,000,000 | 12.80 ms | 5.60 ms | Parallel outperforms sequential |
| 10,000,000 | 139.40 ms | 62.10 ms | Large-input gain is significant |

## Notes

- Results will vary by CPU, core count, and system load.
- The important requirement is that the order of results remains unchanged.
