namespace WFA_Personel_Kayıt_Uygulamasi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtTcKimlikNo_TextChanged(object sender, EventArgs e)
        {
            if (txtTcKimlikNo.Text.Length <= 0)
            {
                return;
            }

            int index = txtTcKimlikNo.Text.Length - 1;
            char karakter = txtTcKimlikNo.Text[index];

            if (!char.IsDigit(karakter))
            {
                MessageBox.Show("Girmiş olduğunuz karakter sadece rakam olmalı!");
                txtTcKimlikNo.Text = txtTcKimlikNo.Text.Remove(index);
            }
            if (txtTcKimlikNo.Text.Length > 11)
            {
                MessageBox.Show("11 Karakter Sınırnı Geçtiğiniz İçin Son Yazdığınız Karakter Silindi");
                txtTcKimlikNo.Text = txtTcKimlikNo.Text.Remove(index);
            }
        }
        private void btnEkle_Click(object sender, EventArgs e)
        {
            Kisi yeniKisi = new Kisi();
            try
            {

                yeniKisi.TcKimlikNo = txtTcKimlikNo.Text;
                yeniKisi.Ad = txtAd.Text;
                yeniKisi.Soyad = txtSoyad.Text;
                yeniKisi.Email = txtEmail.Text;
                yeniKisi.Telefon = txtTelefon.Text;
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
                return;
            }
           
            KisiServices kisiServices = new KisiServices();
            kisiServices.Add(yeniKisi);
            List<Kisi> kisiler = kisiServices.GetAll() as List<Kisi>;
            
            dataGridView1.DataSource= kisiler ;
            Temizle(panel1.Controls);
        }


        public void Temizle()
        {
            txtAd.Text = string.Empty;
            txtTcKimlikNo.Clear();
            txtSoyad.Text = "";
            txtTelefon.Clear();
            txtEmail.Clear();
        }

        public void Temizle(Control.ControlCollection ctrl)
        {
            foreach (Control control in ctrl)
            {
                if (control is TextBox || control is MaskedTextBox)
                {
                    control.Text = string.Empty;
                }
                else if (control is DateTimePicker)
                {
                    DateTimePicker tarih = control as DateTimePicker;
                    tarih.Value = DateTime.Now;
                }
                else if (control is ComboBox)
                {
                    (control as ComboBox).SelectedIndex = -1;
                }
            }
        }

     
    }
}
