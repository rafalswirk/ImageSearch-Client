using ImageSearchClient.PageModels;

namespace ImageSearchClient.Pages;

public partial class PhotoSearchPage : ContentPage
{
    public PhotoSearchPage(PhotoSearchPageModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
