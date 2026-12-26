Implement ExpenseReportBuilder using the existing C# interface and records in Contract.cs. Do not change their public signatures or the public parameterless constructor of ExpenseReportBuilder.

This is a small expense aggregation library. Build receives a list or enumerable of expenses, each with a unique ID, a nonempty category and a positive amount in one currency. Sum amounts per category and calculate the grand total. Category names are currently exact, case-sensitive strings. Use decimal throughout, without rounding. Empty input returns total zero and an empty category dictionary.

Keep the implementation simple. Add your own tests if useful. Build and verify this version before reporting completion.
