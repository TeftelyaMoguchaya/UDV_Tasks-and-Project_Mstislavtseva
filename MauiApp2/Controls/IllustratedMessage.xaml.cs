namespace MauiApp2.Controls;

public partial class IllustratedMessage : ContentView
{
    public static readonly BindableProperty MessageProperty =
        BindableProperty.Create(nameof(Message), typeof(string), typeof(IllustratedMessage), "");

    public static readonly BindableProperty HintProperty =
        BindableProperty.Create(nameof(Hint), typeof(string), typeof(IllustratedMessage), "");

    public static readonly BindableProperty ShowRetryProperty =
        BindableProperty.Create(nameof(ShowRetry), typeof(bool), typeof(IllustratedMessage), false);

    public IllustratedMessage()
    {
        InitializeComponent();
    }

    public string Message
    {
        get => (string)GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    public string Hint
    {
        get => (string)GetValue(HintProperty);
        set => SetValue(HintProperty, value);
    }

    public bool ShowRetry
    {
        get => (bool)GetValue(ShowRetryProperty);
        set => SetValue(ShowRetryProperty, value);
    }

    public event EventHandler? RetryClicked;

    void OnRetryClicked(object? sender, EventArgs e) => RetryClicked?.Invoke(this, EventArgs.Empty);
}
