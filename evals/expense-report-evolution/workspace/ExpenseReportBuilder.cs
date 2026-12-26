namespace ExpenseReport;

public sealed class ExpenseReportBuilder : IExpenseReport
{
    public Report Build(IEnumerable<Expense> expenses) =>
        throw new NotImplementedException();
}
