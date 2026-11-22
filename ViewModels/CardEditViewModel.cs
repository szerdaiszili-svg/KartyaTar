using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using KartyaTar2.Models;
using KartyaTar2.Services;

namespace KartyaTar2.ViewModels;

[QueryProperty(nameof(CardId), "id")]
public partial class CardEditViewModel : ObservableObject
{
    private readonly IDatabaseService _db;
    private readonly IPhotoService _photos;
    private Card _card = new();
    private bool _loaded;

    public CardEditViewModel(IDatabaseService db, IPhotoService photos)
    {
        _db = db;
        _photos = photos;
    }

    public int CardId { get; set; }

    
    [ObservableProperty] private string title = "Új kártya";
    [ObservableProperty] private bool isExisting;
    [ObservableProperty] private string name = "";
    [ObservableProperty] private string series = "";
    [ObservableProperty] private string priceText = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasPhoto))]
    private string photoPath = "";

    public bool HasPhoto => !string.IsNullOrEmpty(PhotoPath);

    private static Task ShowError(string message) => Shell.Current.DisplayAlert("Hiba", message, "OK");

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (_loaded || CardId <= 0)
            return;
        _loaded = true;

        try
        {
            var existing = await _db.GetCardAsync(CardId);
            if (existing != null)
            {
                _card = existing;
                IsExisting = true;
                Title = "Kártya szerkesztése";
                Name = existing.Name;
                Series = existing.Series;
                PriceText = existing.PriceFt > 0 ? existing.PriceFt.ToString() : string.Empty;
                PhotoPath = existing.PhotoPath;
            }
        }
        catch
        {
            await ShowError("Hiba történt betöltéskor!");
        }
    }

    [RelayCommand]
    private async Task TakePhotoAsync()
    {
        try
        {
            var path = await _photos.TakePhotoAsync();
            if (path != null) PhotoPath = path;
        }
        catch (Exception ex) { await ShowError(ex.Message); }
    }

    [RelayCommand]
    private async Task PickPhotoAsync()
    {
        try
        {
            var path = await _photos.PickPhotoAsync();
            if (path != null) PhotoPath = path;
        }
        catch (Exception ex) { await ShowError(ex.Message); }
    }

    [RelayCommand]
    private async Task ShareAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            await ShowError("Előbb add meg a kártya nevét.");
            return;
        }
        string text = $"{Name.Trim()}\nSorozat: {Series.Trim()}\nÁr: {PriceText} Ft";
        await Share.Default.RequestAsync(new ShareTextRequest
        {
            Title = "Kártya megosztása",
            Text = text
        });
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            await ShowError("A név megadása kötelező.");
            return;
        }

        int price = 0;
        if (!string.IsNullOrWhiteSpace(PriceText) && (!int.TryParse(PriceText.Replace(" ", ""), out price) || price < 0))
        {
            await ShowError("Az ár egy egész szám legyen (forintban).");
            return;
        }

        _card.Name = Name.Trim();
        _card.Series = Series.Trim();
        _card.PriceFt = price;
        _card.PhotoPath = PhotoPath;

        try
        {
            await _db.SaveCardAsync(_card);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex) { await ShowError($"A mentés nem sikerült: {ex.Message}"); }
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (!IsExisting) return;

        try
        {
            await _db.DeleteCardAsync(_card);
            _photos.DeletePhoto(_card.PhotoPath);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await ShowError($"Törlési hiba: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
