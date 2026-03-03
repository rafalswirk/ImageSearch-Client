using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ImageSearchClient.PageModels;

public class LoginPageModel : ObservableObject
{
    private const string ServerUrlPreferenceKey = "ServerUrl";
    private const string NickNamePreferenceKey = "NickName";
    private readonly IPhotoSearchService _photoSearchService;
    private string _serverUrl = Consts.DefaultServerUrl;
    private string _nickName = string.Empty;
    private bool _isBusy;
    private string _statusMessage = string.Empty;

    public string ServerUrl
    {
        get => _serverUrl;
        set => SetProperty(ref _serverUrl, value);
    }

    public string NickName
    {
        get => _nickName;
        set => SetProperty(ref _nickName, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public ICommand LoginCommand { get; }

    public LoginPageModel(IPhotoSearchService photoSearchService)
    {
        // Load saved values from preferences
        _serverUrl = Preferences.Default.Get(ServerUrlPreferenceKey, Consts.DefaultServerUrl);
        _nickName = Preferences.Default.Get(NickNamePreferenceKey, string.Empty);
        _photoSearchService = photoSearchService;

        LoginCommand = new Command(async () => await LoginAsync());
    }

    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(ServerUrl))
        {
            StatusMessage = "Please enter a server URL";
            return;
        }

        if (string.IsNullOrWhiteSpace(NickName))
        {
            StatusMessage = "Please enter a nick name";
            return;
        }

        try
        {
            IsBusy = true;
            StatusMessage = "Logging in...";
            _photoSearchService.Initialize(ServerUrl);
            var isOnline = await _photoSearchService.CheckHealthAsync();
            if (isOnline)
            {
                StatusMessage = "Server is online";
                // Save preferences
                Preferences.Default.Set(ServerUrlPreferenceKey, ServerUrl);
                Preferences.Default.Set(NickNamePreferenceKey, NickName);

                // Navigate to PhotoSearchPage
                await Shell.Current.GoToAsync("///photosearch", animate: true);
            }
            else
            {
                StatusMessage = "Server is offline";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Login failed: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
