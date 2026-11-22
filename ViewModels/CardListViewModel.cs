using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KartyaTar2.Models;
using KartyaTar2.Services;

namespace KartyaTar2.ViewModels;

public partial class CardListViewModel : ObservableObject
{
    private readonly IDatabaseService _db;

    public ObservableCollection<Card> Cards { get; } = new();

    public CardListViewModel(IDatabaseService db)
    {
        _db = db;
    }

    [RelayCommand]
    private async Task LoadCardsAsync()
    {
        try
        {
            var items = await _db.GetCardsAsync();
            Cards.Clear();
            foreach (var item in items)
                Cards.Add(item);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Hiba", $"Nem sikerült betölteni: {ex.Message}", "OK");
        }
    }

    [RelayCommand]
    private async Task AddCardAsync()
    {
        await Shell.Current.GoToAsync("editcard");
    }

    [RelayCommand]
    private async Task EditCardAsync(Card? card)
    {
        if (card == null)
            return;

        await Shell.Current.GoToAsync($"editcard?id={card.Id}");
    }
}
