using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace Email_validation
{
    public class DisifyApiClient
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://disify.com/api";

        public DisifyApiClient()
        {
            _httpClient = new HttpClient();
        }

        // Эндпоинт №1: Проверка полного Email
        public async Task<DisifyResponse> CheckEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email не может быть пустым", nameof(email));

            string url = $"{BaseUrl}/email/{email}";
            return await SendRequestAsync(url);
        }

        // Эндпоинт №2: Проверка только Домена
        public async Task<DisifyResponse> CheckDomainAsync(string domain)
        {
            if (string.IsNullOrWhiteSpace(domain))
                throw new ArgumentException("Домен не может быть пустым", nameof(domain));

            string url = $"{BaseUrl}/domain/{domain}";
            return await SendRequestAsync(url);
        }

        // Приватный метод для повторного использования кода (принцип DRY)
        private async Task<DisifyResponse> SendRequestAsync(string url)
        {
            HttpResponseMessage response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            string jsonBody = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<DisifyResponse>(jsonBody);

            return result ?? throw new InvalidOperationException("Не удалось десериализовать ответ от сервера.");
        }
    }
}
