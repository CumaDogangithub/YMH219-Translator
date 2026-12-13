using System.Net.Http;
using YMH219_Translator.Services;

namespace YMH219_Translator
{
    public partial class Form1 : Form
    {
        private readonly CeviriServisi _ceviriServisi = new CeviriServisi();

        //ekranda görünen ad-> API'nin beklediği dil kodu
        private readonly Dictionary<string, string> _diller = new()
        {
            {"Türkçe","tr" },
            {"İngilizce","en" },
            {"Almanca","de" },
            {"Fransızca","fr" },
            {"İspanyolca","es" },
            {"İtalyanca","it" }
        };
        public Form1()
        {
            InitializeComponent();
            DilleriYukle();
        }
        private void DilleriYukle()
        {
            //iki combobox birbirinden ayrı seçilebilsin diye ayrı BindingSource veriyoruz
            cmbKaynakDil.DisplayMember = "Key";
            cmbKaynakDil.ValueMember = "Value";
            cmbKaynakDil.DataSource = new BindingSource(_diller, null);
            cmbKaynakDil.SelectedIndex = 0; // varsayılan türkçe

            cmbHedefDil.DisplayMember = "Key";
            cmbHedefDil.ValueMember = "Value";
            cmbHedefDil.DataSource = new BindingSource(_diller, null);
            cmbHedefDil.SelectedIndex = 1; // varsayılan ingilizce

        }
        //await kullanımı için async eklendi
        private async void btnCevir_Click(object sender, EventArgs e)
        {
            string kaynakKod = cmbKaynakDil.SelectedValue?.ToString() ?? "tr";
            string hedefKod = cmbHedefDil.SelectedValue?.ToString() ?? "en";
            string metin = txtKaynakMetin.Text;

            //kullanıcıya geri bildirim ver ve üst üste tıklamayı engelle
            btnCevir.Enabled = false;
            lblDurum.Text = "Çevriliyor...";
            txtHedefMetin.Clear();

            try
            {
                string ceviriSonucu = await _ceviriServisi.CevirAsync(metin,kaynakKod, hedefKod);
                txtHedefMetin.Text = ceviriSonucu;
                lblDurum.Text = "Çeviri Tamamlandı";
            }
            catch (ArgumentException ex)
            {
                //boş metin veya kaynak/hewdef dil aynıysa
                lblDurum.Text = "Girdi Hatası.";
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            catch (HttpRequestException)
            {
                //internet bağlantısı yoksa veya suncuya ulaşılamıyorsa
                lblDurum.Text = "Bağlantı Hatası";
                MessageBox.Show(
                    "Çeviri Servisine Ulaşılamadı.İnternet bağlantınızı kontrol ediniz",
                    "Ağ Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                    );
            }
            catch (TaskCanceledException)
            {
                //10 saniyelik süre dolduysa
                lblDurum.Text = "Zaman Aşımı.";
                MessageBox.Show(
                    "İstek Zaman Aşımına Uğradı.",
                    "Zaman Aşımı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
            }
            catch(Exception ex)
            {
                lblDurum.Text = "Bir Hata Oluştu.";
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                //Butonu tekrardan aktif et
                btnCevir.Enabled = true;
            }
        }
    }
}
