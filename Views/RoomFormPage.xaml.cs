using HotelMAUI.Models;
using HotelMAUI.Services;
using static System.Net.WebRequestMethods;

namespace HotelMAUI.Views
{
    public partial class RoomFormPage : ContentPage
    {
        private readonly RoomApiService _api;                          // ← was: RoomDatabase _db
        private readonly Room? _existing;

        private static readonly List<string> RoomTypes =
            new() { "Single", "Double", "Standard", "Deluxe", "SuperDeluxe", "Suite" };
        private static readonly List<string> StatusOptions =
            new() { "Available", "Occupied", "Reserved", "Maintenance", "Cleaning" };

        public RoomFormPage(RoomApiService api, Room? existing)        // ← was: RoomDatabase db
        {
            InitializeComponent();
            _api = api;                                           // ← was: _db = db
            _existing = existing;

            // Set header
            bool isEdit = existing != null;
            Title = isEdit ? "Edit Room" : "Add New Room";
            HeaderIcon.Text = isEdit ? "✏️" : "➕";
            HeaderTitle.Text = isEdit ? $"Edit Room {existing!.RoomNumber}" : "Add New Room";
            SaveButton.Text = isEdit ? "💾 Save Changes" : "💾 Add Room";

            // Populate pickers
            TypePicker.ItemsSource = RoomTypes;
            StatusPicker.ItemsSource = StatusOptions;
            TypePicker.SelectedIndex = 2; // Standard
            StatusPicker.SelectedIndex = 0; // Available

            // Pre-fill when editing
            if (existing != null)
            {
                RoomNumberEntry.Text = existing.RoomNumber;
                FloorEntry.Text = existing.Floor.ToString();
                CapacityEntry.Text = existing.Capacity.ToString();
                Price3Entry.Text = existing.Price3Hours.ToString();
                Price12Entry.Text = existing.Price12Hours.ToString();
                Price24Entry.Text = existing.Price24Hours.ToString();
                DescriptionEditor.Text = existing.Description;

                var ti = RoomTypes.IndexOf(existing.Type);
                if (ti >= 0) TypePicker.SelectedIndex = ti;

                var si = StatusOptions.IndexOf(existing.Status);
                if (si >= 0) StatusPicker.SelectedIndex = si;
            }
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            // ── Validate ──────────────────────────────────────────
            if (string.IsNullOrWhiteSpace(RoomNumberEntry.Text))
            { ShowError("Room number is required."); return; }

            if (!double.TryParse(Price3Entry.Text, out var p3) || p3 <= 0 ||
    !double.TryParse(Price12Entry.Text, out var p12) || p12 <= 0 ||
    !double.TryParse(Price24Entry.Text, out var p24) || p24 <= 0)
            { ShowError("All prices must be valid numbers greater than 0."); return; }

            HideError();
            Loader.IsVisible = true;
            Loader.IsRunning = true;
            SaveButton.IsEnabled = false;

            // ── Build model ───────────────────────────────────────
            var room = new Room
            {
                ApiId = _existing?.ApiId,                       // ← was: RoomId = _existing?.RoomId ?? 0
                RoomNumber = RoomNumberEntry.Text.Trim(),
                Floor = int.TryParse(FloorEntry.Text, out var fl) ? fl : 1,
                Capacity = int.TryParse(CapacityEntry.Text, out var cap) ? cap : 2,
                Type = TypePicker.SelectedItem?.ToString() ?? "Standard",
                Status = StatusPicker.SelectedItem?.ToString() ?? "Available",
                Price3Hours = p3,
                Price12Hours = p12,
                Price24Hours = p24,
                Description = DescriptionEditor.Text?.Trim() ?? "",
                CreatedAt = _existing?.CreatedAt ?? DateTime.Now,
            };

            // ── Save ──────────────────────────────────────────────
            if (_existing == null)
                await _api.AddRoomAsync(room);                         // ← was: _db.AddRoomAsync(room)
            else
                await _api.UpdateRoomAsync(room);                      // ← was: _db.UpdateRoomAsync(room)

            Loader.IsVisible = false;
            Loader.IsRunning = false;
            SaveButton.IsEnabled = true;

            await DisplayAlert("Success",
                _existing == null
                    ? $"✅ Room {room.RoomNumber} added successfully!"
                    : $"✅ Room {room.RoomNumber} updated successfully!",
                "OK");

            await Navigation.PopAsync();
        }

        private async void OnCancelClicked(object sender, EventArgs e)
            => await Navigation.PopAsync();

        private void ShowError(string message)
        {
            ErrorLabel.Text = message;
            ErrorFrame.IsVisible = true;
        }

        private void HideError() => ErrorFrame.IsVisible = false;
    }
}