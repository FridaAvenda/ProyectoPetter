using System.Text.Json;

namespace EcommerceApi.Services;

public class CurrencyService : ICurrencyService
{
    private readonly HttpClient _httpClient;
    public CurrencyService(HttpClient httpClient) => _httpClient = httpClient;

    public async Task<decimal?> ConvertMxnToUsdAsync(decimal amountMxn)
    {
        try
        {
            var response = await _httpClient.GetAsync($"latest?amount={amountMxn}&from=MXN&to=USD");
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.GetProperty("rates").GetProperty("USD").GetDecimal();
        }
        catch
        {
            return null;
        }
    }
}
