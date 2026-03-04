using ImageSearchClient.PageModels;

namespace ImageSearchClient.Pages;

public partial class PhotoSearchResultsPage : ContentPage
{
    public PhotoSearchResultsPage(PhotoSearchResultsPageModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
