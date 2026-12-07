using System.Globalization;

namespace OgrencıUygulaması;

public partial class KrediSayfasi : ContentPage
{
	public KrediSayfasi()
	{
		InitializeComponent();
	}

	// Kullanıcı vade çubuğunu kaydırdıkça yanındaki ay yazısını güncelliyoruz
	private void Vade_ValueChanged(object sender, ValueChangedEventArgs e)
	{
		int ay = (int)Math.Round(e.NewValue);
		vadeEtiketi.Text = $"Vade: {ay} Ay";
	}

	// Hesapla butonuna basılınca bilgileri kontrol edip taksiti hesaplıyoruz
	private async void Hesapla_Clicked(object sender, EventArgs e)
	{
		// Kredi türü seçilmemişse kullanıcıya uyarı verip işlemi durduruyoruz
		if (krediTuru.SelectedIndex == -1)
		{
			await DisplayAlert("Uyarı", "Lütfen bir kredi türü seçiniz.", "Tamam");
			return;
		}

		// Virgülle sayı girilirse çevirirken sorun olmasın diye noktaya çevirdik
		string tutarMetin = krediTutari.Text?.Replace(',', '.') ?? "";
		string faizMetin = faizOrani.Text?.Replace(',', '.') ?? "";

		// Kredi tutarı boşsa, sayı değilse veya 0'dan küçükse uyarı gösteriyoruz
		if (!double.TryParse(tutarMetin, NumberStyles.Any, CultureInfo.InvariantCulture, out double tutar) || tutar <= 0)
		{
			await DisplayAlert("Uyarı", "Lütfen geçerli bir kredi tutarı giriniz.", "Tamam");
			return;
		}

		// Faiz oranı geçersiz veya negatif girildiyse uyarı veriyoruz
		if (!double.TryParse(faizMetin, NumberStyles.Any, CultureInfo.InvariantCulture, out double oran) || oran < 0)
		{
			await DisplayAlert("Uyarı", "Lütfen geçerli bir faiz oranı giriniz.", "Tamam");
			return;
		}

		int vadeAy = (int)Math.Round(vade.Value);
		string secilenTur = krediTuru.SelectedItem.ToString() ?? "";

		// Seçilen kredi türüne göre KKDF ve BSMV vergi oranlarını belirliyoruz
		double kkdf = 0;
		double bsmv = 0;

		if (secilenTur == "İhtiyaç Kredisi")
		{
			kkdf = 0.15;
			bsmv = 0.10;
		}
		else if (secilenTur == "Taşıt Kredisi")
		{
			kkdf = 0.15;
			bsmv = 0.05;
		}
		else if (secilenTur == "Ticari Kredi")
		{
			kkdf = 0.0;
			bsmv = 0.05;
		}
		// Konut kredisinde vergi olmadığı için kkdf ve bsmv 0 olarak kalıyor

		// Vergileri de ekleyip brüt faizi ve aylık taksit tutarını hesaplıyoruz
		double brutFaiz = ((oran + (oran * bsmv) + (oran * kkdf)) / 100.0);
		double taksit;

		if (brutFaiz == 0)
			taksit = tutar / vadeAy;
		else
			taksit = ((Math.Pow(1 + brutFaiz, vadeAy) * brutFaiz) / (Math.Pow(1 + brutFaiz, vadeAy) - 1)) * tutar;

		double toplamOdeme = taksit * vadeAy;
		double toplamFaiz = toplamOdeme - tutar;

		// Çıkan sonuçları düzenli şekilde alttaki sonuç alanına yazdırıyoruz
		sonuc.Text = $"Kredi Türü: {secilenTur}\n" +
					 $"Aylık Taksit: {taksit:N2} TL\n" +
					 $"Toplam Ödeme: {toplamOdeme:N2} TL\n" +
					 $"Toplam Faiz: {toplamFaiz:N2} TL";
	}
}