namespace Counter;

public partial class MainPage : ContentPage
{
    private int count = 0;

    public MainPage()
    {
        InitializeComponent();
        CounterLabel.Text = count.ToString();
    }

    private void OnPlusClicked(object sender, EventArgs e)
    {
        count++;
        CounterLabel.Text = count.ToString();
    }

    private void OnMinusClicked(object sender, EventArgs e)
    {
        count--;
        CounterLabel.Text = count.ToString();
    }
}
