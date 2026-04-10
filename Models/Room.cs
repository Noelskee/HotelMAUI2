using System.Text.Json.Serialization;

namespace HotelMAUI.Models
{
    public class Room
    {
        // MockAPI auto-generates this as "id" (string)
        [JsonPropertyName("id")]
        public string? ApiId { get; set; }

        public string RoomNumber { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public int Floor { get; set; }
        public int Capacity { get; set; }
        public double Price3Hours { get; set; }
        public double Price12Hours { get; set; }
        public double Price24Hours { get; set; }
        public string Status { get; set; } = "Available";
        public string Description { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}