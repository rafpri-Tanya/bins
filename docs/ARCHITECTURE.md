# BinStoreScanner Architecture

```text
[BinStoreScanner.Web MVC] -----> [BinStoreScanner.Api]
         |                             |
         |                             +--> Hangfire Job Server
         |                             |       |
         |                             |       +--> Barcode/OCR/Embedding Services
         |                             |       +--> Seller Connectors (eBay/Walmart/Amazon/Mock)
         +-----------------------------+
                                       |
                                  [SQL Server]
                                       |
                               [Identity + Domain Tables]
```

## Scan Flow
1. Worker uploads 2-6 photos.
2. API stores scan/images and enqueues Hangfire job.
3. Job runs barcode -> OCR -> query connectors -> rank -> persist top 5.
4. Worker opens scan details, confirms match or marks not found.
5. Analytics queries aggregate by time/store/brand/confidence.

## Confidence Fusion
- Barcode exact: +0.65
- OCR text relevance: +0.20
- Visual similarity: +0.15
- Clamped to [0..1]
