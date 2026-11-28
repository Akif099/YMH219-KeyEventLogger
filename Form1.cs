namespace KeyEventLogger
{
    public partial class Form1 : Form
    {
        // Uygulamanın "hafızası": kayıt şu an açık mı, kapalı mı?
        // bool: sadece iki değer alabilir -> true (açık) / false (kapalı)
        private bool kayitAcik = false;

        public Form1()
        {
            InitializeComponent();

            // Olaylara abone oluyoruz (+=):
            // "Şu olay olunca, şu metodu çalıştır."
            this.KeyDown += Form1_KeyDown;
            btnBaslat.Click += btnBaslat_Click;
            btnDurdur.Click += btnDurdur_Click;
            btnTemizle.Click += btnTemizle_Click;
            

            // Uygulama açılınca gösterge doğru durumda başlasın (KAPALI, kırmızı)
            DurumuGuncelle();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lblDurum_Click(object sender, EventArgs e)
        {

        }

        // Pencere aktifken bir tuşa basıldığında çalışır.
        // KeyPreview = true olduğu için TextBox'a yazarken de önce buraya gelir.
        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            // Kayıt kapalıysa hiçbir şey yapma, metottan çık
            if (!kayitAcik)
                return;

            string zaman = DateTime.Now.ToString("HH:mm:ss");
            lstKayitlar.Items.Add($"{zaman}  →  {e.KeyCode}");

            // Liste dolunca en son eklenen kayıt görünsün diye en alta kaydır
            lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1;
        }

        private void btnBaslat_Click(object? sender, EventArgs e)
        {
            kayitAcik = true;
            DurumuGuncelle();

            // Kullanıcı hemen yazmaya başlayabilsin diye odağı test alanına ver
            txtYazi.Focus();
        }

        private void btnDurdur_Click(object? sender, EventArgs e)
        {
            kayitAcik = false;
            DurumuGuncelle();
        }

        // Göstergeyi ve butonları kayitAcik değişkenine göre ayarlar.
        // Hem Başlat hem Durdur kullandığı için tek bir metotta topladık.
        private void DurumuGuncelle()
        {
            if (kayitAcik)
            {
                lblDurum.Text = "● KAYIT AÇIK";
                lblDurum.ForeColor = Color.Green;
            }
            else
            {
                lblDurum.Text = "● KAYIT KAPALI";
                lblDurum.ForeColor = Color.Red;
            }

            // Kayıt açıkken tekrar Başlat'a, kapalıyken Durdur'a basılamasın
            btnBaslat.Enabled = !kayitAcik;
            btnDurdur.Enabled = kayitAcik;
        }
        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            lstKayitlar.Items.Clear();
        }
        private void txtYazi_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
