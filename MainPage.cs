namespace Workshop;

public class MainPage : ContentPage
{
    readonly WebView browser = new() { Source = "index.html" };

    public MainPage()
    {
        SafeAreaEdges = SafeAreaEdges.All;
        Content = browser;
    }

    protected override bool OnBackButtonPressed()
    {
        if (!browser.CanGoBack) return base.OnBackButtonPressed();
        browser.GoBack();
        return true;
    }
}
