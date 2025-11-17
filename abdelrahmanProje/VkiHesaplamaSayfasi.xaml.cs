using Microsoft.Maui.Graphics;

namespace abdelrahmanProje
{
    public partial class VkiHesaplamaSayfasi : ContentPage
    {
        public VkiHesaplamaSayfasi()
        {
            InitializeComponent();
            Slider_ValueChanged(null, null);
        }

        private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            // Değişken isimleri değiştirildi
            double weightKg = KiloSlider.Value;
            double heightCm = BoySlider.Value;

            KiloLabel.Text = $"{weightKg:F1} kg";
            BoyLabel.Text = $"{heightCm:F1} cm";

            double heightM = heightCm / 100.0;
            double bmiValue = 0.0;

            if (heightM > 0)
            {
                bmiValue = weightKg / (heightM * heightM);
            }

            VkiDegerLabel.Text = $"{bmiValue:N2}";

            string status;
            Color colorStatus;

            // Mantık değişikliği: Switch ifadesi kullanıldı
            switch (bmiValue)
            {
                case double n when (n < 16):
                    status = "Ileri Düzeyde Zayıf";
                    colorStatus = Colors.DarkRed;
                    break;
                case double n when (n >= 16 && n <= 16.99):
                    status = "Orta Düzeyde Zayıf";
                    colorStatus = Colors.OrangeRed;
                    break;
                case double n when (n >= 17 && n <= 18.49):
                    status = "Hafif Düzeyde Zayıf";
                    colorStatus = Colors.Orange;
                    break;
                case double n when (n >= 18.50 && n <= 24.9):
                    status = "Normal Kilolu";
                    colorStatus = Colors.Green;
                    break;
                case double n when (n >= 25 && n <= 29.99):
                    status = "Hafif Şiman / Fazla Kilolu";
                    colorStatus = Colors.Orange;
                    break;
                case double n when (n >= 30 && n <= 34.99):
                    status = "1. Derecede Obez";
                    colorStatus = Colors.Red;
                    break;
                case double n when (n >= 35 && n <= 39.99):
                    status = "2. Derecede Obez";
                    colorStatus = Colors.DarkRed;
                    break;
                default: // > 40
                    status = "3. Derecede Obez / Morbid Obez";
                    colorStatus = Colors.Black;
                    break;
            }

            VkiDurumLabel.Text = status;
            VkiDurumLabel.TextColor = colorStatus;
        }
    }
}