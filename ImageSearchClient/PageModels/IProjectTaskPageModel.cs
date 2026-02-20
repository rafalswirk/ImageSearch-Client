using CommunityToolkit.Mvvm.Input;
using ImageSearchClient.Models;

namespace ImageSearchClient.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}