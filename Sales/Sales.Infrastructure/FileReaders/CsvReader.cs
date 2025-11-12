using Sales.Domain.Entities;
using Sales.Infrastructure.Interfaces;

namespace Sales.Infrastructure.FileReaders
{
    public class CsvReader : ICsvReader
    {
        public async Task<IEnumerable<Sale>> ReadAsync(Stream stream)
        {
            using var reader = new StreamReader(stream);
            var records = new List<Sale>();
            string? line;
            bool header = true;

            while ((line = await reader.ReadLineAsync()) != null)
            {
                if (header) { header = false; continue; }

                var parts = line.Split(',');
                records.Add(new Sale
                {
                    Region = parts[0],
                    Country = parts[1],
                    ItemType = parts[2],
                    SalesChannel = parts[3],
                    OrderPriority = parts[4],
                    OrderDate = DateTime.Parse(parts[5]),
                    OrderId = long.Parse(parts[6]),
                    ShipDate = DateTime.Parse(parts[7]),
                    UnitsSold = int.Parse(parts[8]),
                    UnitPrice = decimal.Parse(parts[9]),
                    UnitCost = decimal.Parse(parts[10]),
                    TotalRevenue = decimal.Parse(parts[11]),
                    TotalCost = decimal.Parse(parts[12]),
                    TotalProfit = decimal.Parse(parts[13])
                });
            }

            return records;
        }
    }
}