using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TradeMatrix.Models;

namespace TradeMatrix.ViewModels;

public partial class FeedReelDisplay : ObservableObject
{
    public FeedReel Reel { get; }

    public ObservableCollection<FeedComment> Comments { get; } = new();

    [ObservableProperty]
    private string _newCommentText = string.Empty;

    public FeedReelDisplay(FeedReel reel)
    {
        Reel = reel;
        foreach (var c in reel.SeedComments)
            Comments.Add(c);
    }

    [RelayCommand]
    private void AddComment()
    {
        var text = NewCommentText.Trim();
        if (text.Length == 0)
        {
            MessageBox.Show("Write something before posting.", "Comments", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        Comments.Add(new FeedComment
        {
            Author = "You",
            Text = text,
            PostedAt = DateTime.Now
        });
        NewCommentText = string.Empty;
    }

    [RelayCommand]
    private void OpenLink(ReelInfoLink? link)
    {
        if (link is null || string.IsNullOrWhiteSpace(link.Url))
            return;

        try
        {
            Process.Start(new ProcessStartInfo(link.Url) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not open link: {ex.Message}", "Feed", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
