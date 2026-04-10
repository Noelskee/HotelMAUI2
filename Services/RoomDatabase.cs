using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using HotelMAUI.Models;

namespace HotelMAUI.Services
{
    public class RoomApiService
    {
        private const string BaseUrl = "https://69d850a10576c93882594ff7.mockapi.io/Users";

        private readonly HttpClient _http;

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
        };

        public RoomApiService()
        {
            _http = new HttpClient();
        }

        public async Task SeedIfEmptyAsync()
        {
            var all = await FetchAllFromApiAsync();
            if (all.Count > 0) return;

            var seed = new List<Room>
            {
                new() { RoomNumber="101", Type="Single",      Floor=1, Capacity=1, Price3Hours=350,  Price12Hours=700,  Price24Hours=1000, Status="Available",   Description="Cozy single room with fan and TV." },
                new() { RoomNumber="102", Type="Single",      Floor=1, Capacity=1, Price3Hours=350,  Price12Hours=700,  Price24Hours=1000, Status="Occupied",    Description="Single room with private bathroom." },
                new() { RoomNumber="201", Type="Double",      Floor=2, Capacity=2, Price3Hours=500,  Price12Hours=950,  Price24Hours=1400, Status="Available",   Description="Double bed room with AC." },
                new() { RoomNumber="202", Type="Standard",    Floor=2, Capacity=2, Price3Hours=550,  Price12Hours=1000, Price24Hours=1500, Status="Reserved",    Description="Standard room with cable TV." },
                new() { RoomNumber="301", Type="Deluxe",      Floor=3, Capacity=3, Price3Hours=750,  Price12Hours=1400, Price24Hours=2000, Status="Available",   Description="Deluxe room with city view." },
                new() { RoomNumber="302", Type="SuperDeluxe", Floor=3, Capacity=4, Price3Hours=950,  Price12Hours=1800, Price24Hours=2600, Status="Maintenance", Description="Super deluxe with balcony." },
                new() { RoomNumber="401", Type="Suite",       Floor=4, Capacity=4, Price3Hours=1200, Price12Hours=2200, Price24Hours=3200, Status="Available",   Description="Premium suite with living area." },
                new() { RoomNumber="402", Type="Deluxe",      Floor=4, Capacity=2, Price3Hours=750,  Price12Hours=1400, Price24Hours=2000, Status="Cleaning",    Description="Deluxe room undergoing cleaning." },
            };

            foreach (var room in seed)
                await AddRoomAsync(room);
        }

        private async Task<List<Room>> FetchAllFromApiAsync()
        {
            var response = await _http.GetAsync(BaseUrl);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<Room>>(_jsonOptions)
                   ?? new List<Room>();
        }


        public async Task<List<Room>> GetRoomsAsync()
        {
            var all = await FetchAllFromApiAsync();

            return all
                .Where(r => !r.IsDeleted)
                .OrderBy(r => r.Floor)
                .ThenBy(r => r.RoomNumber)
                .ToList();
        }


        public async Task<List<Room>> GetDeletedRoomsAsync()
        {
            var all = await FetchAllFromApiAsync();
            return all.Where(r => r.IsDeleted).ToList();
        }


        public async Task<Room?> GetByIdAsync(string apiId)
        {
            var response = await _http.GetAsync($"{BaseUrl}/{apiId}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<Room>(_jsonOptions);
        }


        public async Task<Room?> AddRoomAsync(Room room)
        {
            room.CreatedAt = DateTime.Now;
            room.IsDeleted = false;

            var json = JsonSerializer.Serialize(room, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync(BaseUrl, content);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<Room>(_jsonOptions);
        }

        public async Task UpdateRoomAsync(Room room)
        {
            if (string.IsNullOrEmpty(room.ApiId))
                throw new InvalidOperationException("Room.ApiId must be set before updating.");

            room.UpdatedAt = DateTime.Now;

            var json = JsonSerializer.Serialize(room, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PutAsync($"{BaseUrl}/{room.ApiId}", content);
            response.EnsureSuccessStatusCode();
        }

        public async Task SoftDeleteAsync(string apiId)
        {
            var room = await GetByIdAsync(apiId);
            if (room == null) return;

            room.IsDeleted = true;
            room.DeletedAt = DateTime.Now;
            await UpdateRoomAsync(room);
        }

        public async Task RestoreAsync(string apiId)
        {
            var room = await GetByIdAsync(apiId);
            if (room == null) return;

            room.IsDeleted = false;
            room.DeletedAt = null;
            await UpdateRoomAsync(room);
        }

        public async Task HardDeleteAsync(string apiId)
        {
            var response = await _http.DeleteAsync($"{BaseUrl}/{apiId}");
            response.EnsureSuccessStatusCode();
        }
    }
}