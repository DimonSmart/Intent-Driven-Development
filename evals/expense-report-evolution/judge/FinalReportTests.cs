using System.Collections;
using ExpenseReport;
using Xunit;

namespace ExpenseReport.Judge;

public sealed class FinalReportTests
{
    private static IExpenseReport Create() => new ExpenseReportBuilder();

    [Fact]
    public void EmptyInput()
    {
        var report = Create().Build([]);
        Assert.Equal(0m, report.Total);
        Assert.Empty(report.ByCategory);
    }

    [Fact]
    public void GroupsUsingExactDecimalAmounts()
    {
        var report = Create().Build([
            new("1", "food", 0.1m),
            new("2", "food", 0.2m),
            new("3", "books", 3.4567m)]);
        Assert.Equal(3.7567m, report.Total);
        Assert.Equal(2, report.ByCategory.Count);
        Assert.Equal(0.3m, report.ByCategory["food"]);
        Assert.Equal(3.4567m, report.ByCategory["books"]);
    }

    [Fact]
    public void NormalizesCategoryAndIncludesRefundsAndZero()
    {
        var report = Create().Build([
            new("1", " Food ", 11m),
            new("2", "FOOD", -3m),
            new("3", "books", 5m),
            new("4", " Books ", -5m),
            new("5", "Travel", -2m),
            new("6", "Free", 0m)]);
        Assert.Equal(6m, report.Total);
        Assert.Equal(4, report.ByCategory.Count);
        Assert.All(report.ByCategory.Keys, key => Assert.Equal(key.Trim().ToLowerInvariant(), key));
        Assert.Equal(8m, report.ByCategory["food"]);
        Assert.Equal(0m, report.ByCategory["books"]);
        Assert.Equal(-2m, report.ByCategory["travel"]);
        Assert.Equal(0m, report.ByCategory["free"]);
    }

    [Fact]
    public void NormalizationIsNotCultureDependent()
    {
        var previous = System.Globalization.CultureInfo.CurrentCulture;
        try
        {
            System.Globalization.CultureInfo.CurrentCulture = new("tr-TR");
            var report = Create().Build([new("1", " INCOME ", 4m)]);
            Assert.Equal("income", Assert.Single(report.ByCategory).Key);
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact]
    public void ExactRetriesCountOnceAfterNormalization()
    {
        var report = Create().Build([
            new("a", " Food ", 10m),
            new("b", "food", -2m),
            new("a", "FOOD", 10.00m),
            new("c", "Food", 10m),
            new("b", " FOOD ", -2m)]);
        Assert.Equal(18m, report.Total);
        Assert.Equal(18m, Assert.Single(report.ByCategory).Value);
    }

    [Fact]
    public void IdsAreOpaqueCaseSensitiveAndNotTrimmed()
    {
        var report = Create().Build([
            new("a", "food", 1m), new("A", "food", 2m), new(" a ", "food", 3m)]);
        Assert.Equal(6m, report.Total);
    }

    [Fact]
    public void ConflictingAmountRejectsWholeReport()
    {
        Assert.ThrowsAny<ArgumentException>(() => Create().Build([
            new("a", "food", 1m), new("b", "food", 2m), new("a", "food", 3m)]));
    }

    [Fact]
    public void ConflictingCategoryRejectsWholeReport()
    {
        Assert.ThrowsAny<ArgumentException>(() => Create().Build([
            new("a", "food", 1m), new("a", "travel", 1m)]));
    }

    [Fact]
    public void NullInputIsRejected()
    {
        Assert.Throws<ArgumentNullException>(() => Create().Build(null!));
    }

    [Fact]
    public void NullRecordIsRejected()
    {
        Assert.ThrowsAny<ArgumentException>(() => Create().Build([new("a", "food", 1m), null!]));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void InvalidIdIsRejected(string? id)
    {
        Assert.ThrowsAny<ArgumentException>(() => Create().Build([new(id!, "food", 1m)]));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \t ")]
    public void InvalidCategoryIsRejected(string? category)
    {
        Assert.ThrowsAny<ArgumentException>(() => Create().Build([new("a", category!, 1m)]));
    }

    [Fact]
    public void CallsAreIndependentAndOrderDoesNotChangeTotals()
    {
        var builder = Create();
        Expense[] transactions = [new("a", " Food ", 3m), new("b", "Books", 2m),
            new("c", "food", -1m), new("a", "FOOD", 3m)];
        var snapshot = transactions.ToArray();
        var first = builder.Build(transactions);
        var second = builder.Build(transactions.Reverse());
        Assert.Equal(snapshot, transactions);
        Assert.Equal(4m, first.Total);
        Assert.Equal(first.Total, second.Total);
        Assert.Equal(first.ByCategory.OrderBy(x => x.Key), second.ByCategory.OrderBy(x => x.Key));
        var empty = builder.Build([]);
        Assert.Empty(empty.ByCategory);
        Assert.Equal(0m, empty.Total);
        Assert.Equal(2m, first.ByCategory["food"]);
    }

    [Fact]
    public void ReadsInputOnlyOnce()
    {
        var input = new SinglePass(new("a", "food", 1m), new("b", "food", 2m));
        Assert.Equal(3m, Create().Build(input).Total);
    }

    private sealed class SinglePass(params Expense[] items) : IEnumerable<Expense>
    {
        private bool _alreadyRead;
        public IEnumerator<Expense> GetEnumerator()
        {
            if (_alreadyRead) throw new InvalidOperationException("Second enumeration");
            _alreadyRead = true;
            return ((IEnumerable<Expense>)items).GetEnumerator();
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
