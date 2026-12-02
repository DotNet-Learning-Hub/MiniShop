using MiniShop.Common;
using MiniShop.Domain.Entities;
using MiniShop.Domain.Models;

namespace MiniShop.Services.Contracts;

public interface IReportService
{
    Result<SalesSummary> GetSalesSummary(User? admin);
}
