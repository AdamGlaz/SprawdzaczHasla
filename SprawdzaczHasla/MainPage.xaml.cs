namespace SprawdzaczHasla;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void hasloEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
        string haslo = hasloEntry.Text;

        int dlugosc = haslo.Length;

      
        if (dlugosc < 5)
        {
            wynikLabel.Text = "Słabe";
            wynikLabel.TextColor = Colors.Red;
        }

        
        else if (dlugosc <= 8)
        {
            wynikLabel.Text = "Średnie";
            wynikLabel.TextColor = Colors.Orange;
        }

    
        else
        {
            wynikLabel.Text = "Silne";
            wynikLabel.TextColor = Colors.Green;
        }
    }
}