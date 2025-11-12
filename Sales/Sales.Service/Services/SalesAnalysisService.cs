using Sales.Domain.Dtos.Response;
using Sales.Infrastructure.Interfaces;
using Sales.Service.Interfaces;

namespace Sales.Service.Services
{
    public class SalesAnalysisService : ISalesAnalysisService
    {
        private readonly ICsvReader _csvReader;

        public SalesAnalysisService(ICsvReader csvReader)
        {
            _csvReader = csvReader;
        }

        public async Task<SalesSummary?> SummarizeCsvData(Stream csvStream)
        {
            var records = await _csvReader.ReadAsync(csvStream);

            if (records.Count() == 0)
                return null;

            var medianUnitCost = CalculateMedian(records.Select(r => r.UnitCost));
            var mostCommonRegion = records.GroupBy(r => r.Region)
                                          .OrderByDescending(g => g.Count())
                                          .First().Key;
            var firstOrderDate = records.Min(r => r.OrderDate);
            var lastOrderDate = records.Max(r => r.OrderDate);
            var daysBetween = (lastOrderDate - firstOrderDate).Days;
            var totalRevenue = records.Sum(r => r.TotalRevenue);

            return new SalesSummary
            {
                MedianUnitCost = medianUnitCost,
                MostCommonRegion = mostCommonRegion,
                FirstOrderDate = firstOrderDate,
                LastOrderDate = lastOrderDate,
                DaysBetween = daysBetween,
                TotalRevenue = totalRevenue
            };
        }

        private decimal CalculateMedian(IEnumerable<decimal> numbers)
        {
            var sorted = numbers.OrderBy(n => n).ToList();

            if (sorted.Count == 0) 
                return 0;

            int mid = sorted.Count / 2;

            return sorted.Count % 2 == 0 ? (sorted[mid - 1] + sorted[mid]) / 2 : sorted[mid];
        }
    }
}