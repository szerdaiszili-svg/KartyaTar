using KartyaTar2.ViewModels;

namespace KartyaTar2.Views;

public partial class CardEditPage : ContentPage
{
    private readonly CardEditViewModel _viewModel;

    public CardEditPage(CardEditViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }
}