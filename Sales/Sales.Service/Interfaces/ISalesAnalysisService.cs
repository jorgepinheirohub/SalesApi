using Sales.Domain.Dtos.Response;

namespace Sales.Service.Interfaces
{
    public interface ISalesAnalysisService
    {
        Task<SalesSummary?> SummarizeCsvData(Stream csv);
    }
}