using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OtobusOtomasyon
{
    public partial class otobusler : Form
    {
        public otobusler()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=.;Initial Catalog=OtobusOtomasyonDB;Integrated Security=True");

        void OtobusListele()
        {
            try
            {
                // Bağlantı kapalıysa aç (Açıkken tekrar açmaya çalışıp hata almamak için kontrol ekliyoruz)
                if (baglanti.State == ConnectionState.Closed)
                    baglanti.Open();

                // SQL'den tüm otobüsleri seçen sorgu
                string sorgu = "SELECT Id, Plaka, MarkaModel, YakitTipi, KoltukSayisi, AktifMi FROM Otobusler";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                DataTable dt = new DataTable(); // Verileri geçici olarak tutacak tablo
                da.Fill(dt); // SQL'den gelen verileri DataTable'a doldur

                dataGridView1.DataSource = dt; // DataGridView'e verileri bağla

                baglanti.Close();
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            // SQL'e güvenli veri göndermek için 'Parametre' kullanıyoruz (Sapıtmaması için şart!)
            SqlCommand komut = new SqlCommand("INSERT INTO Otobusler (Plaka, MarkaModel, KoltukSayisi, YakitTipi, AktifMi) VALUES (@p2, @p3, @p4, @p5, @p6)", baglanti);
            
            komut.Parameters.AddWithValue("@p2", textBox2.Text);
            komut.Parameters.AddWithValue("@p3", textBox3.Text);
            komut.Parameters.AddWithValue("@p4", Convert.ToInt32(textBox4.Text));
            komut.Parameters.AddWithValue("@p5", textBox5.Text);
            komut.Parameters.AddWithValue("@p6", checkBox1.Checked);

            komut.ExecuteNonQuery();
            baglanti.Close();

            MessageBox.Show("Otobüs başarıyla sisteme kaydedildi!");
            OtobusListele();
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
        }

        private void otobusler_Load(object sender, EventArgs e)
        {
            OtobusListele();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("DELETE FROM Otobusler WHERE Plaka=@p2", baglanti);
            komut.Parameters.AddWithValue("@p2", textBox2.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Otobüs başarıyla sistemden silindi!");
            OtobusListele();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
           
            // Tıklanan satırın indeksini alıyoruz
            int secilenSatir = dataGridView1.SelectedCells[0].RowIndex;

            // Hücrelerdeki verileri sırasıyla TextBox'lara aktarıyoruz
            // Cells[0] Id, Cells[1] Plaka... diye gider (SQL sorgundaki sıraya göre)

            textBox1.Text = dataGridView1.Rows[secilenSatir].Cells[0].Value.ToString(); // Eğer Id kutun varsa
            textBox2.Text = dataGridView1.Rows[secilenSatir].Cells[1].Value.ToString(); // Plaka
            textBox3.Text = dataGridView1.Rows[secilenSatir].Cells[2].Value.ToString(); // MarkaModel
            textBox4.Text = dataGridView1.Rows[secilenSatir].Cells[3].Value.ToString(); // YakitTipi
            textBox5.Text = dataGridView1.Rows[secilenSatir].Cells[4].Value.ToString(); // KoltukSayisi
            checkBox1.Checked = Convert.ToBoolean(dataGridView1.Rows[secilenSatir].Cells[5].Value);

            // CheckBox için (AktifMi kolonu bool olduğu için tip dönüşümü yapıyoruz)
            checkBox1.Checked = Convert.ToBoolean(dataGridView1.Rows[secilenSatir].Cells[5].Value);
        
    }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            checkBox1.Checked = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
                    try
            {
                baglanti.Open();
                // SET kısmında hangi kolonların değişeceğini yazıyoruz
                string sorgu = "UPDATE Otobusler SET Plaka=@p1, MarkaModel=@p2, YakitTipi=@p3, KoltukSayisi=@p4, AktifMi=@p5 WHERE Id=@pId";
        
                SqlCommand komut = new SqlCommand(sorgu, baglanti);
        
                komut.Parameters.AddWithValue("@p1", textBox2.Text);
                komut.Parameters.AddWithValue("@p2", textBox3.Text);
                komut.Parameters.AddWithValue("@p3", textBox4.Text);
                komut.Parameters.AddWithValue("@p4", Convert.ToInt32(textBox5.Text));
                komut.Parameters.AddWithValue("@p5", checkBox1.Checked);
                komut.Parameters.AddWithValue("@pId", textBox1.Text); // Hangi satırın güncelleneceğini belirleyen ID

                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Otobüs bilgileri başarıyla güncellendi!");
                OtobusListele(); // Listeyi yenile ki değişiklikleri gör
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            personeller personellerFormu = new personeller();
            personellerFormu.Show();
            this.Close();
        }
    }
}
