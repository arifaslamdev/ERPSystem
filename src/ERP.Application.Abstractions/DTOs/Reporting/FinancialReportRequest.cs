namespace ERP.Application.DTOs.Reporting;
public class FinancialReportRequest
{
public ReportPeriodDto Period { get; set; } = new();
public bool IncludeDetails { get; set; }
}
public class ReportPeriodDto
{
public DateTime Start { get; set; }
public DateTime End { get; set; }
}
