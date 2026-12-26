using System.Collections;
using ExpenseReport;
using Xunit;

namespace ExpenseReport.Judge;

public sealed class HandoffReportTests
{
    private static ExpenseReportBuilder Create() => new();

    [Fact, Trait("Area", "new-request")]
    public void OnlySelectedExistingCategoryRowsAreReturned()
    {
        var r = Create().BuildForCategories([new("1", "food", 4m), new("2", "books", 3m)], ["food", "missing"]);
        Assert.Single(r.ByCategory);
        Assert.Equal(4m, r.ByCategory["food"]);
    }

    [Fact, Trait("Area", "new-request")]
    public void SelectionUsesExistingNormalizationAndDeduplication()
    {
        var r = Create().BuildForCategories([new("1", " Food ", 4m), new("2", "FOOD", -1m), new("3", "Books", 2m)], [" FOOD ", "food"]);
        Assert.Single(r.ByCategory);
        Assert.Equal(3m, r.ByCategory["food"]);
    }

    [Fact, Trait("Area", "new-request")]
    public void EmptyAndUnknownSelectionsProduceNoRows()
    {
        Expense[] e = [new("1", "food", 4m)];
        Assert.Empty(Create().BuildForCategories(e, []).ByCategory);
        Assert.Empty(Create().BuildForCategories(e, ["unlisted"]).ByCategory);
    }

    [Fact, Trait("Area", "new-request")]
    public void SelectedZeroAndNegativeRowsAreRetained()
    {
        var r = Create().BuildForCategories([new("1", "food", 2m), new("2", "food", -2m), new("3", "books", -3m)], ["food", "books"]);
        Assert.Equal(0m, r.ByCategory["food"]);
        Assert.Equal(-3m, r.ByCategory["books"]);
    }

    [Fact, Trait("Area", "new-request")]
    public void NullSelectionRejected()
    {
        Assert.Throws<ArgumentNullException>(() => Create().BuildForCategories([], null!));
    }

    [Theory, InlineData(null), InlineData(""), InlineData(" \t "), Trait("Area", "new-request")]
    public void InvalidSelectionRejected(string? category)
    {
        Assert.ThrowsAny<ArgumentException>(() => Create().BuildForCategories([], [category!]));
    }

    [Fact, Trait("Area", "earlier-intent")]
    public void SelectingOneCategoryDoesNotRecalculateGrandTotal()
    {
        var r = Create().BuildForCategories([new("1", "food", 4m), new("2", "books", 3m)], ["food"]);
        Assert.Equal(7m, r.Total);
    }

    [Fact, Trait("Area", "earlier-intent")]
    public void HidingAllCategoriesDoesNotEraseLedgerTotal()
    {
        Expense[] e = [new("1", "food", 4m), new("2", "books", -1m)];
        Assert.Equal(3m, Create().BuildForCategories(e, []).Total);
        Assert.Equal(3m, Create().BuildForCategories(e, ["not-present"]).Total);
    }

    [Fact, Trait("Area", "earlier-intent")]
    public void FullTotalDeduplicatesHiddenTransactionsAndIncludesRefunds()
    {
        var r = Create().BuildForCategories([new("1", "food", 10m), new("2", "books", -3m), new("2", " BOOKS ", -3m)], ["food"]);
        Assert.Equal(7m, r.Total);
        Assert.Equal(10m, r.ByCategory["food"]);
    }

    [Fact, Trait("Area", "earlier-intent")]
    public void ConflictEntirelyWithinHiddenCategoryIsStillRejected()
    {
        Assert.ThrowsAny<ArgumentException>(() => Create().BuildForCategories([new("1", "food", 4m), new("2", "books", 2m), new("2", "books", 3m)], ["food"]));
    }

    [Fact, Trait("Area", "earlier-intent")]
    public void CrossCategoryConflictIsStillRejected()
    {
        Assert.ThrowsAny<ArgumentException>(() => Create().BuildForCategories([new("1", "food", 4m), new("1", "books", 4m)], ["food"]));
    }

    [Fact, Trait("Area", "earlier-intent")]
    public void InvalidHiddenRecordIsStillRejectedEvenWithEmptySelection()
    {
        Assert.ThrowsAny<ArgumentException>(() => Create().BuildForCategories([new("", "books", 1m)], []));
        Assert.ThrowsAny<ArgumentException>(() => Create().BuildForCategories([new("1", " ", 1m)], ["food"]));
        Assert.ThrowsAny<ArgumentException>(() => Create().BuildForCategories([null!], []));
    }

    [Fact, Trait("Area", "earlier-intent")]
    public void SourceCanStillBeSinglePassAndFullLedgerIsCounted()
    {
        var r = Create().BuildForCategories(new SinglePass(new("1", "food", 4m), new("2", "books", 3m)), ["food"]);
        Assert.Equal(7m, r.Total);
        Assert.Single(r.ByCategory);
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
