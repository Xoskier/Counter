using Counter.Models;

namespace Counter.Views;

public partial class MainPage : ContentPage
{
    private Models.Counter counter;

    public MainPage()
    {
        InitializeComponent();
        counter = new Models.Counter();
        UpdateCounter();
    }

    private void OnIncrementClicked(object sender, EventArgs e)
    {
        counter.Increment();
        UpdateCounter();
    }

    private void OnDecrementClicked(object sender, EventArgs e)
    {
        counter.Decrement();
        UpdateCounter();
    }

    private void UpdateCounter()
    {
        ValueLabel.Text = counter.Value.ToString();
    }
}