using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Graphics;

namespace abdelrahmanProje
{
    public partial class RenkSeciciSayfasi : ContentPage
    {
        public RenkSeciciSayfasi()
        {
            InitializeComponent();
            RgbSlider_ValueChanged(null, null);
        }

        private void RgbSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            int redValue = (int)RedSlider.Value;
            int greenValue = (int)GreenSlider.Value;
            int blueValue = (int)BlueSlider.Value;

            RedLabel.Text = redValue.ToString();
            GreenLabel.Text = greenValue.ToString();
            BlueLabel.Text = blueValue.ToString();

            Color activeColor = Color.FromRgb(redValue, greenValue, blueValue);

            // Hata çözümü için basit ToHex() metodu kullanıldı.
            string hexCode = activeColor.ToHex().ToUpper();

            HexCodeLabel.Text = hexCode;

            BackgroundColor = activeColor;
        }

        private async void KopyalaButton_Clicked(object sender, EventArgs e)
        {
            string hexValue = HexCodeLabel.Text;
            await Clipboard.SetTextAsync(hexValue);
            await DisplayAlert("Kopyalandı", $"{hexValue} panoya kopyalandı.", "OK");
        }

        private void RandomButton_Clicked(object sender, EventArgs e)
        {
            Random rnd = new Random();

            RedSlider.Value = rnd.Next(0, 256);
            GreenSlider.Value = rnd.Next(0, 256);
            BlueSlider.Value = rnd.Next(0, 256);
        }
    }
}