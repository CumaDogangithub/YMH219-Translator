using System;
using System.Net.Http;
using System.Text.Json;
using YMH219_Translator.Models;


namespace YMH219_Translator.Services
{
    internal class CeviriServisi
    {
        private readonly HttpClient _httpClient;

        public CeviriServisi()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(10); // 10 saniye cevap gelmezse iptal et
        }
        public async Task<string> CevirAsync(string metin,string kaynakDil,string hedefDil)
        {
            //basit girdi kontrolleri
            if (string.IsNullOrWhiteSpace(metin))
                throw new ArgumentException("Lütfen Çevirilecek bir metin girin");
            if (kaynakDil == hedefDil)
                throw new ArgumentException("Kaynak ve hedeh dil aynı olamaz.");

            //metin url için güvenli hale getir
            string kodlanmisMetin = Uri.EscapeDataString(metin);
            string url = $"https://api.mymemory.translated.net/get?q={kodlanmisMetin}&langpair={kaynakDil}|{hedefDil}";

            //api'ye asenkron GET isteği at ve cevabı bekle
            HttpResponseMessage cevap = await _httpClient.GetAsync(url);
            cevap.EnsureSuccessStatusCode(); // Hata kodu(404,500 vb.) varsa hata fırlat

            //cevaın içindeki json metnini oku ve modelimize dönüştür
            string jsonMetni = await cevap.Content.ReadAsStringAsync();
            CeviriYaniti? sonuc = JsonSerializer.Deserialize<CeviriYaniti>(jsonMetni);
            
            string? ceviri = sonuc?.ResponseData?.TranslatedText;
            if (string.IsNullOrEmpty(ceviri))
                throw new Exception("Çeviri serivisnden geçerli bir yanıt alınamadı.");
            
            
            return ceviri;

        }
    }
}
