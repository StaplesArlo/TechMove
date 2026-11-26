using TechMove.Shared.Dtos;

namespace TechMove.Shared.Helpers
{
    public static class SortHelpers
    {
        // ==================== GENERIC SORT ====================

        public static List<T> ApplySorting<T>(
            List<T> items,
            string? sortOrder,
            Func<T, object> defaultSort,
            Dictionary<string, Func<T, object>>? customSorts = null)
        {
            if (items == null || !items.Any())
                return items ?? [];

            if (string.IsNullOrEmpty(sortOrder))
                return [.. items.OrderBy(defaultSort)];

            var isDescending = sortOrder.EndsWith("_desc", StringComparison.OrdinalIgnoreCase);
            var sortField = isDescending ? sortOrder[..^5] : sortOrder;

            if (customSorts != null && customSorts.TryGetValue(sortField, out var sortExpression))
            {
                return isDescending
                    ? items.OrderByDescending(sortExpression).ToList()
                    : items.OrderBy(sortExpression).ToList();
            }

            return isDescending
                ? items.OrderByDescending(defaultSort).ToList()
                : items.OrderBy(defaultSort).ToList();
        }

        // ==================== CONTRACT SORT ====================

        private static readonly Dictionary<string, Func<ContractDto, object>> _contractSortOptions =
            new Dictionary<string, Func<ContractDto, object>>(StringComparer.OrdinalIgnoreCase)
            {
                ["client"] = c => c.ClientName,
                ["clientname"] = c => c.ClientName,
                ["status"] = c => c.Status,
                ["servicelevel"] = c => c.ServiceLevel,
                ["startdate"] = c => c.StartDate,
                ["date"] = c => c.StartDate,
                ["enddate"] = c => c.EndDate,
                ["id"] = c => c.ContractID,
                ["contractid"] = c => c.ContractID
            };

        public static List<ContractDto> SortContracts(List<ContractDto> contracts, string? sortOrder)
        {
            if (contracts == null || !contracts.Any())
                return contracts ?? new List<ContractDto>();

            if (string.IsNullOrEmpty(sortOrder))
                return contracts.OrderByDescending(c => c.StartDate).ToList();

            var isDescending = sortOrder.EndsWith("_desc", StringComparison.OrdinalIgnoreCase);
            var sortField = isDescending ? sortOrder[..^5] : sortOrder;

            if (_contractSortOptions.TryGetValue(sortField, out var sortExpression))
            {
                return isDescending
                    ? contracts.OrderByDescending(sortExpression).ToList()
                    : contracts.OrderBy(sortExpression).ToList();
            }

            return isDescending
                ? contracts.OrderByDescending(c => c.StartDate).ToList()
                : contracts.OrderBy(c => c.StartDate).ToList();
        }

        public static string GetSortParam(string currentSort, string field)
        {
            return currentSort == $"{field}_asc" ? $"{field}_desc" : $"{field}_asc";
        }
    }
}