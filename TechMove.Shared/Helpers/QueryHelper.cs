namespace TechMove.Shared.Helpers
{
    public static class QueryHelper
    {
        public static string BuildQueryString(params (string key, string? value)[] parameters)
        {
            var filtered = parameters.Where(p => !string.IsNullOrEmpty(p.value))
                                     .Select(p => $"{p.key}={Uri.EscapeDataString(p.value!)}");
            return filtered.Any() ? $"?{string.Join("&", filtered)}" : "";
        }
    }
}
