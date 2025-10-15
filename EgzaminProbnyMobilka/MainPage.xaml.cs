namespace EgzaminProbnyMobilka
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        int index = 1;
        string[] quotes = { "Dzień dobry", "Good morning", "Buenos dias" };

        private void fontSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            int size = Convert.ToInt32(fontSlider.Value);
            fontSize.Text = "Rozmiar: " + size.ToString();
            quote.FontSize = size;
        }

        private void nextQoute_Clicked(object sender, EventArgs e)
        {
            switch (index)
            {
                case 0:
                    quote.Text = quotes[0];
                    index++;
                    break;
                case 1:
                    quote.Text = quotes[1];
                    index++;
                    break;
                case 2:
                    quote.Text = quotes[2];
                    index = 0;
                    break;
            }
        }
    }
}
