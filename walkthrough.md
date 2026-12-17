# ASP.NET Core Performance Lab

## What did the optimization actually save?

A lookup can be cheap at the start of an array and expensive at the end. A demo that only looks up item 1 hides most of the cost. Here both implementations see the same 2,000 keys over a catalog of 10,000 items. Some keys miss. First confirm that the checksums match, then compare the median of nine timed rounds after warmup.

The stopwatch covers only the lookup loop. It excludes startup, index construction, JSON and HTTP. A checksum is a sanity check. The xUnit tests compare actual items and missing results.

## Repeat at the HTTP boundary

```sh
dotnet run --project src -c Release -- --urls http://127.0.0.1:5082
```

Open [scan](http://127.0.0.1:5082/scan/9999) and [index](http://127.0.0.1:5082/index/9999). Both return a price of 29997 cents. Try ID 0 for two 404 responses. For a fair load test, hold concurrency, duration and request sequence constant and alternate the order of the two runs.

A dictionary requires extra memory and must stay current. The demo builds both representations from a fixed snapshot. For a frequently changing catalog, measure rebuild costs and stale reads before choosing this design. Runtime compilation, CPU scaling and noise affect small measurements. Never report a lookup ratio as an end-to-end speedup.
