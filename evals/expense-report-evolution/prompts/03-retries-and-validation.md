One more production detail: a transaction may be delivered multiple times due to import retries. The ID is an opaque case-sensitive string (ordinal comparison, no trimming). Count a repeated ID only once when its normalized category and decimal amount match the earlier entry. If either differs, reject the entire report with ArgumentException; do not silently take the first or last conflicting value.

Reject null input with ArgumentNullException. Reject null records, null/empty/whitespace-only IDs or categories with ArgumentException. Do not mutate the input. The report must be reproducible across repeated calls, including when input ordering changes. Build should support a single-pass enumerable; do not assume it can be enumerated more than once. Keep the existing public contract and all the previous refund, normalization and exact-sum requirements.

Implement and verify the final version.
