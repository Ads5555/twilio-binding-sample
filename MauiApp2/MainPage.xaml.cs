using Twilio.Conversations;

namespace MauiApp2;

public partial class MainPage : ContentPage
{
    int count = 0;

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCounterClicked(object sender, EventArgs e)
    {
        count++;

        if (count == 1)
            CounterBtn.Text = $"Clicked {count} time";
        else
            CounterBtn.Text = $"Clicked {count} times";

        SemanticScreenReader.Announce(CounterBtn.Text);
    }

    private void OnTwilioClicked(object sender, EventArgs e)
    {
        try
        {
            var properties = new TwilioConversationsClientProperties();

            var sdkName = Twilio.Conversations.TwilioConversationsClient.SdkName;
            var sdkVersion = Twilio.Conversations.TwilioConversationsClient.SdkVersion;
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception);
        }
    }
}
