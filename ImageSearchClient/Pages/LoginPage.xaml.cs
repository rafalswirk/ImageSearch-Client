using ImageSearchClient.PageModels;

namespace ImageSearchClient.Pages;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginPageModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
