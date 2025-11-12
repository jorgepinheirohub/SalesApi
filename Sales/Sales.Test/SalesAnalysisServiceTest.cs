using Moq;
using Sales.Domain.Entities;
using Sales.Infrastructure.Interfaces;
using Sales.Service.Services;

public class SalesAnalysisServiceTest
{
    [Fact]
    public async Task SummarizeCsvData_ReturnsCorrectSummary()
    {
        // Arrange
        var fakeRecords = new List<Sale>
        {
            new() { Region = "Europe", UnitCost = 10, OrderDate = new DateTime(2024,1,1), TotalRevenue = 200 },
            new() { Region = "Europe", UnitCost = 20, OrderDate = new DateTime(2024,1,5), TotalRevenue = 300 },
            new() { Region = "Asia",   UnitCost = 30, OrderDate = new DateTime(2024,1,10), TotalRevenue = 500 }
        };

        var csvReaderMock = new Mock<ICsvReader>();
        csvReaderMock.Setup(r => r.ReadAsync(It.IsAny<Stream>())).ReturnsAsync(fakeRecords);

        var service = new SalesAnalysisService(csvReaderMock.Object);

        // Act
        var result = await service.SummarizeCsvData(new MemoryStream());

        // Assert
        Assert.Equal(20, result?.MedianUnitCost);        
        Assert.Equal("Europe", result?.MostCommonRegion);
        Assert.Equal(9, result?.DaysBetween);            
        Assert.Equal(1000, result?.TotalRevenue);        
    }

    [Fact]
    public async Task SummarizeCsvData_ReturnsNullWhenNoRecords()
    {
        // Arrange
        var fakeRecords = new List<Sale>{};

        var csvReaderMock = new Mock<ICsvReader>();
        csvReaderMock.Setup(r => r.ReadAsync(It.IsAny<Stream>())).ReturnsAsync(fakeRecords);

        var service = new SalesAnalysisService(csvReaderMock.Object);

        // Act
        var result = await service.SummarizeCsvData(new MemoryStream());

        // Assert
        Assert.Null(result);
    }
}