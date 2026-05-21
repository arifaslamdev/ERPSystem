namespace ERP.API.Authorization;

// TODO: Consider hierarchical permissions (e.g., write implies read)
// For now, keeping flat structure to match current RBAC implementation
// May refactor after user feedback on permission management
public static class Permissions
{
    // Finance
    public const string FinanceRead = "finance:read";
    public const string FinanceWrite = "finance:write";
    public const string FinancePost = "finance:post";
    public const string FinanceApprove = "finance:approve";

    // Inventory - note: transfer is implicitly a write operation
    public const string InventoryRead = "inventory:read";
    public const string InventoryWrite = "inventory:write";
    public const string InventoryTransfer = "inventory:transfer";

    // HR
    public const string HRRead = "hr:read";
    public const string HRWrite = "hr:write";
    public const string HRPayroll = "hr:payroll";

    // System - combined for simplicity
    public const string ReportsView = "reports:view";
    public const string UsersManage = "users:manage";
    public const string SettingsManage = "settings:manage";

    // Legacy - keep for backward compatibility with old clients
    // Can be removed after client migration
    [Obsolete("Use FinanceRead instead")]
    public const string ViewFinancials = "finance:read";
}