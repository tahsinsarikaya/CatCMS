using CatCMS.ContentService.Application.Interfaces;

namespace CatCMS.ContentService.Infrastructure.Services
{
    public class UserValidationService : IUserValidationService
    {
        private readonly HttpClient _httpClient;

        public UserValidationService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> UserExistsAsync(Guid userId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"users/{userId}");
                return response.IsSuccessStatusCode;
            }
            catch (HttpRequestException)
            {
                return false;
            }
        }
    }
}