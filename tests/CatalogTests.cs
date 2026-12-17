public class CatalogTests
{
    [Fact]
    public void BothImplementationsReturnTheExpectedPrices()
    {
        var catalog = new Catalog(100);
        for (int i = 1; i <= 100; i++)
        {
            Assert.Equal(new Item(i, i * 3), catalog.Scan(i));
            Assert.Equal(catalog.Scan(i), catalog.Indexed(i));
        }
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(101)]
    public void MissesStayMissing(int key)
    {
        var catalog = new Catalog(100);
        Assert.Null(catalog.Scan(key));
        Assert.Null(catalog.Indexed(key));
    }
}
