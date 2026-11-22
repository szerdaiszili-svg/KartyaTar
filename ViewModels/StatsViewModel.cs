using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using KartyaTar2.Models;
using KartyaTar2.Services;

namespace KartyaTar2.ViewModels;

public partial class StatsViewModel : ObservableObject
{
    private const string Series = "Összes sorozat";
    private readonly IDatabaseService _db;
    private List<Card> _Cards = new List<Card>();

    public StatsViewModel(IDatabaseService databaseService)
    {
        _db = databaseService;
    }

    public ObservableCollection<string> SeriesOptions { get; } = new ObservableCollection<string>();
    public ObservableCollection<Card> FilteredCards { get; } = new ObservableCollection<Card>();

    [ObservableProperty]
    private string? selectedSeries = Series;

    [ObservableProperty]
    private string minPriceText = string.Empty;

    [ObservableProperty]
    private string countText = "0 db";

    [ObservableProperty]
    private string totalText = "0 Ft";

    [ObservableProperty]
    private string topText = "-";

    [ObservableProperty]
    private string errorText = string.Empty;

    partial void OnSelectedSeriesChanged(string? value) => ApplyFilter();
    partial void OnMinPriceTextChanged(string value) => ApplyFilter();

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            _Cards = await _db.GetCardsAsync();

            string current = SelectedSeries ?? Series;
            SeriesOptions.Clear();
            SeriesOptions.Add(Series);

            var seriesList = _Cards
                .Select(c => c.Series)
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct()
                .OrderBy(s => s);

            foreach (var s in seriesList)
            {
                SeriesOptions.Add(s);
            }

            SelectedSeries = SeriesOptions.Contains(current) ? current : Series;
            ApplyFilter();
        }
        catch (Exception ex)
        {
            WeakReferenceMessenger.Default.Send($"Hiba: {ex.Message}");
        }
    }

    private void ApplyFilter()
    {
        IEnumerable<Card> query = _Cards;

        if (!string.IsNullOrEmpty(SelectedSeries) && SelectedSeries != Series)
            query = query.Where(c => c.Series == SelectedSeries);

        ErrorText = string.Empty;
        string cleanPrice = MinPriceText?.Replace(" ", "") ?? string.Empty;

        if (cleanPrice.Length > 0)
        {
            if (int.TryParse(cleanPrice, out int minPrice) && minPrice >= 0)
                query = query.Where(c => c.PriceFt >= minPrice);
            else
                ErrorText = "Érvényes egész számot adj meg!";
        }

        var list = query.OrderByDescending(c => c.PriceFt).ToList();

        FilteredCards.Clear();
        foreach (var item in list)
        {
            FilteredCards.Add(item);
        }

        CountText = $"{list.Count} db";
        TotalText = $"{list.Sum(c => (long)c.PriceFt):N0} Ft";

        var top = list.FirstOrDefault();
        TopText = (top != null && top.PriceFt > 0) ? $"{top.Name} ({top.PriceFt:N0} Ft)" : "-";
    }

    [RelayCommand]
    private async Task EditCardAsync(Card? card)
    {
        if (card == null)
            return;

        await Shell.Current.GoToAsync($"editcard?id={card.Id}");
    }
}
