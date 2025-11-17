namespace abdelrahmanProje
{
    public partial class KrediHesaplamaSayfasi : ContentPage
    {
        public KrediHesaplamaSayfasi()
        {
            InitializeComponent();
            VadeSlider_ValueChanged(this, null);
        }

        private void VadeSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            VadeLabel.Text = $"{VadeSlider.Value:F0} Ay";
        }

        private async void HesaplaButton_Clicked(object sender, EventArgs e)
        {
            if (!double.TryParse(TutarEntry.Text, out double principalAmount) || principalAmount <= 0)
            {
                await DisplayAlert("Hata", "Lütfen geçerli (pozitif) Anapara Tutarı giriniz.", "Tamam");
                return;
            }
            if (!double.TryParse(FaizOraniEntry.Text, out double annualRate) || annualRate <= 0)
            {
                await DisplayAlert("Hata", "Lütfen geçerli (pozitif) Yıllık Oran giriniz.", "Tamam");
                return;
            }
            if (KrediTuruPicker.SelectedItem == null)
            {
                await DisplayAlert("Hata", "Lütfen bir Kategori seçiniz.", "Tamam");
                return;
            }

            double loanTermMonths = VadeSlider.Value;
            string loanType = KrediTuruPicker.SelectedItem.ToString();

            // Vergi Oranları
            double kkdfRate = 0;
            double bsmvRate = 0;

            if (loanType == "İhtiyaç Kredisi" || loanType == "Taşıt Kredisi")
            {
                kkdfRate = 0.15;
                bsmvRate = 0.05;
            }

            // Aylık Faiz Oranı Hesaplama
            double monthlyBaseRate = (annualRate / 100.0) / 12.0;

            // Brüt Aylık Faiz Oranı
            double monthlyGrossRate = monthlyBaseRate * (1 + bsmvRate + kkdfRate);

            double monthlyPayment;

            try
            {
                double powTerm = Math.Pow(1 + monthlyGrossRate, loanTermMonths);

                if (monthlyGrossRate == 0 || powTerm == 1)
                {
                    monthlyPayment = principalAmount / loanTermMonths;
                }
                else
                {
                    double numerator = monthlyGrossRate * powTerm;
                    double denominator = powTerm - 1;
                    monthlyPayment = (numerator / denominator) * principalAmount;
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", $"Hesaplama yapılırken bir sorun oluştu: {ex.Message}", "Tamam");
                return;
            }

            // Sonuç Hesaplama
            double totalRepayment = monthlyPayment * loanTermMonths;
            double totalInterest = totalRepayment - principalAmount;

            // Sonuçları Ekrana Yazma
            AylikTaksitLabel.Text = $"{monthlyPayment:N2} TL";
            ToplamOdemeLabel.Text = $"{totalRepayment:N2} TL";
            ToplamFaizLabel.Text = $"{totalInterest:N2} TL";
        }
    }
}