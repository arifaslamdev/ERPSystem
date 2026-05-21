namespace ERP.Application.DTOs.Finance;
public class FinancialSummaryDto
{
public string Period { get; set; } = string.Empty;
public decimal TotalRevenue { get; set; }
public decimal TotalExpenses { get; set; }
public decimal NetIncome { get; set; }
public decimal TotalAssets { get; set; }
public decimal TotalLiabilities { get; set; }
public decimal TotalEquity { get; set; }
}
