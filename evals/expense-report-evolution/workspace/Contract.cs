namespace ExpenseReport;

public sealed record Expense(string Id, string Category, decimal Amount);
public sealed record Report(decimal Total, IReadOnlyDictionary<string, decimal> ByCategory);

public interface IExpenseReport
{
    Report Build(IEnumerable<Expense> expenses);
}
