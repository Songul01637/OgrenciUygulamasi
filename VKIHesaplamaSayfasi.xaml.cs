using System.Globalization;

namespace OgrencıUygulaması;

public partial class VKIHesaplamaSayfasi : ContentPage
{
	// Slider ile Entry birbirini tetikleyip sonsuz döngüye girmesin diye kontrol değişkeni
	private bool _guncelleniyor = false;

	// Kullanıcının girdiği değerlerin geçerli olup olmadığını tutuyoruz
	private bool _kiloGecersiz = false;
	private bool _boyGecersiz = false;

	public VKIHesaplamaSayfasi()
	{
		InitializeComponent();
		// Sayfa ilk açıldığında başlangıç değerlerine göre hesaplama yapsın
		Hesapla();
	}

	// Kilo veya boy slider'ı kaydırıldığında çalışır
	private void Degerler_ValueChanged(object sender, ValueChangedEventArgs e)
	{
		if (_guncelleniyor || kilo == null || boy == null) return;

		_guncelleniyor = true;

		// Slider'dan seçilen değerler her zaman aralık içinde olduğu için hataları sıfırladık
		_kiloGecersiz = false;
		_boyGecersiz = false;

		// Küsuratları 1 basamağa yuvarlayıp üstteki kutulara yazdırıyoruz
		double kiloDegeri = Math.Round(kilo.Value, 1);
		double boyDegeri = Math.Round(boy.Value, 1);

		kiloEntry.Text = kiloDegeri.ToString(CultureInfo.InvariantCulture);
		boyEntry.Text = boyDegeri.ToString(CultureInfo.InvariantCulture);

		_guncelleniyor = false;

		Hesapla();
	}

	// Kilo kutusuna elle değer yazıldığında slider'ı da o değere getirir
	private void KiloEntry_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (_guncelleniyor || kilo == null) return;

		// Virgül girilirse noktaya çeviriyoruz ki sayıya dönüştürürken hata vermesin
		string metin = e.NewTextValue?.Replace(',', '.') ?? "";

		if (double.TryParse(metin, NumberStyles.Any,
			CultureInfo.InvariantCulture, out double girilenKilo)
			&& girilenKilo >= kilo.Minimum
			&& girilenKilo <= kilo.Maximum)
		{
			_kiloGecersiz = false;

			_guncelleniyor = true;
			kilo.Value = girilenKilo;
			_guncelleniyor = false;
		}
		else
		{
			// Boş bırakılırsa veya sınır dışına çıkarsa geçersiz olarak işaretliyoruz
			_kiloGecersiz = true;
		}

		Hesapla();
	}

	// Boy kutusuna elle değer yazıldığında çalışır
	private void BoyEntry_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (_guncelleniyor || boy == null) return;

		string metin = e.NewTextValue?.Replace(',', '.') ?? "";

		if (double.TryParse(metin, NumberStyles.Any,
			CultureInfo.InvariantCulture, out double girilenBoy)
			&& girilenBoy >= boy.Minimum
			&& girilenBoy <= boy.Maximum)
		{
			_boyGecersiz = false;

			_guncelleniyor = true;
			boy.Value = girilenBoy;
			_guncelleniyor = false;
		}
		else
		{
			_boyGecersiz = true;
		}

		Hesapla();
	}

	// Güncel boy ve kiloya göre VKİ sonucunu ve durumunu ekrana yazdırır
	private void Hesapla()
	{
		if (kilo == null || boy == null) return;

		// Hatalı giriş varsa hesaplama yapmadan kullanıcıyı uyarıyoruz
		if (_kiloGecersiz || _boyGecersiz)
		{
			vkiSonuc.Text = "VKİ: --";

			if (_kiloGecersiz && _boyGecersiz)
				durum.Text = "Lütfen kilo ve boy değerlerini kontrol edin.";
			else if (_kiloGecersiz)
				durum.Text = "Lütfen geçerli bir kilo değeri girin.";
			else
				durum.Text = "Lütfen geçerli bir boy değeri girin.";

			return;
		}

		double kiloDegeri = Math.Round(kilo.Value, 1);
		double boyDegeri = Math.Round(boy.Value, 1);

		// Slider yanındaki etiketleri güncelliyoruz
		kiloEtiketi.Text = $"Kilo: {kiloDegeri:F1} kg";
		boyEtiketi.Text = $"Boy: {boyDegeri:F1} cm";

		// Sıfıra bölme hatası olmaması için boy 0 ise işlemi durduruyoruz
		if (boyDegeri <= 0) return;

		// Santimetreyi metreye çevirip VKİ formülünü uyguluyoruz: kilo / (boy * boy)
		double boyMetre = boyDegeri / 100.0;
		double vki = kiloDegeri / (boyMetre * boyMetre);

		vkiSonuc.Text = $"VKİ: {vki:F2}";

		// Çıkan sonuca göre hangi kategoriye girdiğini belirliyoruz
		if (vki < 16)
			durum.Text = "İleri Düzeyde Zayıf";
		else if (vki <= 16.99)
			durum.Text = "Orta Düzeyde Zayıf";
		else if (vki <= 18.49)
			durum.Text = "Hafif Düzeyde Zayıf";
		else if (vki <= 24.99)
			durum.Text = "Normal Kilolu";
		else if (vki <= 29.99)
			durum.Text = "Hafif Şişman / Fazla Kilolu";
		else if (vki <= 34.99)
			durum.Text = "1. Derecede Obez";
		else if (vki <= 39.99)
			durum.Text = "2. Derecede Obez";
		else
			durum.Text = "3. Derecede Obez / Morbid Obez";
	}
}