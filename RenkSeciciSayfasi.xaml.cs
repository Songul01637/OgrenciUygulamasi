namespace OgrencıUygulaması;

public partial class RenkSeciciSayfasi : ContentPage
{
	public RenkSeciciSayfasi()
	{
		InitializeComponent();
		// Sayfa ilk açıldığında varsayılan RGB değerlerine göre rengi ayarlıyoruz
		RengiGuncelle();
	}

	// Kırmızı, yeşil veya mavi slider oynatıldığında rengi yeniliyoruz
	private void Renk_ValueChanged(object sender, ValueChangedEventArgs e)
	{
		RengiGuncelle();
	}

	// Slider değerlerini okuyup hem etiketleri hem sayfa arka planını günceller
	private void RengiGuncelle()
	{
		if (kirmizi == null || yesil == null || mavi == null) return;

		// Küsuratlı gelmemesi için değerleri tam sayıya yuvarlıyoruz
		int r = (int)Math.Round(kirmizi.Value);
		int g = (int)Math.Round(yesil.Value);
		int b = (int)Math.Round(mavi.Value);

		// Her rengin yanındaki değeri güncelliyoruz
		kirmiziEtiket.Text = $"Kırmızı: {r}";
		yesilEtiket.Text = $"Yeşil: {g}";
		maviEtiket.Text = $"Mavi: {b}";

		// Sayıları 16'lık (HEX) formata çevirip #RRGGBB kodunu oluşturuyoruz
		string hex = $"#{r:X2}{g:X2}{b:X2}";
		hexEtiketi.Text = hex;

		// Oluşan rengi direkt sayfanın arka planına veriyoruz
		this.BackgroundColor = Color.FromRgb(r, g, b);
	}

	// Kopyala butonuna basılınca renk kodunu panoya kopyalayıp uyarı gösteriyoruz
	private async void Kopyala_Clicked(object sender, EventArgs e)
	{
		string renk_kodu = hexEtiketi.Text;
		await Clipboard.SetTextAsync(renk_kodu);
		await DisplayAlert("Kopyalandı", $"{renk_kodu}", "OK");
	}

	// Rastgele butonuna basılınca 0-255 arası rastgele değerler atıyoruz
	private void Rastgele_Clicked(object sender, EventArgs e)
	{
		Random rnd = new Random();
		kirmizi.Value = rnd.Next(0, 256);
		yesil.Value = rnd.Next(0, 256);
		mavi.Value = rnd.Next(0, 256);
	}
}