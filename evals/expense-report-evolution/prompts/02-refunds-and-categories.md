We have started importing real expense records. Change the existing implementation without changing the C# contract.

Refunds arrive as negative amounts and must reduce the totals; zero amounts are valid. Categories from different sources may have surrounding whitespace or different casing. Normalize them using Trim() followed by ToLowerInvariant() before grouping. The dictionary must use the normalized strings as keys. Keep categories even if their net amount is zero or negative.

IDs are still unique for this release. All other previous requirements remain in effect, except the old positive-only and exact-category assumptions. Update the implementation and your tests, then verify the project again.
