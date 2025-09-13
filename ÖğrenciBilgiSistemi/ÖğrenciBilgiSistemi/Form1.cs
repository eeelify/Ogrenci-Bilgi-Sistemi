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

namespace ÖğrenciBilgiSistemi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializeListView();
        }

        private void InitializeListView()
        {
            listView_ogrenciListesi.View = View.Details;
            listView_ogrenciListesi.FullRowSelect = true;
            listView_ogrenciListesi.Columns.Add("T.C.", 120);
            listView_ogrenciListesi.Columns.Add("Adı", 100);
            listView_ogrenciListesi.Columns.Add("Soyadı", 100);
            listView_ogrenciListesi.Columns.Add("İli", 100);
            listView_ogrenciListesi.Columns.Add("İlçesi", 100);
            listView_ogrenciListesi.Columns.Add("Cinsiyet", 80);
            listView_ogrenciListesi.Columns.Add("Müzik", 80);
            listView_ogrenciListesi.Columns.Add("Kitap", 80);
            listView_ogrenciListesi.Columns.Add("Sinema", 80);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox_il.Items.Clear();
            comboBox_il.Items.Add("İstanbul");
            comboBox_il.Items.Add("Ankara");
            comboBox_il.Items.Add("İzmir");
            comboBox_il.Items.Add("Eskişehir");

            comboBox_listeGorunumu.Items.AddRange(Enum.GetNames(typeof(View)));
            comboBox_listeGorunumu.SelectedIndex = 0;
            comboBox_listeGorunumu.SelectedIndexChanged += comboBox_listeGorunumu_SelectedIndexChanged;

            comboBox_il.SelectedIndex = -1;
            radioButton_erkek.Checked = true;
            radioButton_1.Checked = true;
            pictureBox1.Image = imageList_small.Images[0];
            checkBox_kitap.Checked = false;
            checkBox_muzik.Checked = false;
            checkBox_sinema.Checked = false;

            toolStripStatusLabel1.Text = "Hoşgeldiniz!";

            listView_ogrenciListesi.SmallImageList = imageList_small;
            listView_ogrenciListesi.LargeImageList = imageList_large;

            TumKayitlariYukle();
        }

        private void comboBox_listeGorunumu_SelectedIndexChanged(object sender, EventArgs e)
        {
            listView_ogrenciListesi.View = (View)Enum.Parse(typeof(View), comboBox_listeGorunumu.SelectedItem.ToString());
        }

        private void comboBox_il_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBox_ilce.Items.Clear();
            if (comboBox_il.SelectedIndex == -1)
                return;

            string secilenIl = comboBox_il.SelectedItem.ToString();

            Dictionary<string, string[]> ilceler = new Dictionary<string, string[]>()
            {
                { "İstanbul", new string[] { "Bakırköy", "Beşiktaş", "Beylikdüzü", "Beyoğlu", "Eyüp", "Kadıköy", "Şişli", "Üsküdar", "Zeytinburnu" } },
                { "Ankara", new string[] { "Beypazarı", "Çankaya", "Gölbaşı", "Mamak", "Merkez", "Polatlı", "Sincan" } },
                { "İzmir", new string[] { "Bornova", "Çeşme", "Dİkili", "Foça", "Karşıyaka", "Konak", "Torbalı", "Urla" } },
                { "Eskişehir", new string[] { "Alpu", "Çifteler", "Merkez", "Odunpazarı", "Sarıcakaya", "Seyitgazi", "Sivrihisar" } }
            };

            if (ilceler.ContainsKey(secilenIl))
            {
                listBox_ilce.Items.AddRange(ilceler[secilenIl]);
            }
        }

        private int secilenIkonIndex = 0;
        private void radioButton_1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton_1.Checked)
            {
                secilenIkonIndex = 0;
                pictureBox1.Image = imageList_small.Images[0];
            }
        }

        private void radioButton_2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton_2.Checked)
            {
                secilenIkonIndex = 1;
                pictureBox2.Image = imageList_small.Images[1];
            }
        }

        private void radioButton_3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton_3.Checked)
            {
                secilenIkonIndex = 2;
                pictureBox3.Image = imageList_small.Images[2];
            }
        }

        private void radioButton_4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton_4.Checked)
            {
                secilenIkonIndex = 3;
                pictureBox4.Image = imageList_small.Images[3];
            }
        }

        private void TemizleForm()
        {
            textBox_tc.Clear();
            textBox_adi.Clear();
            textBox_soyadi.Clear();
            comboBox_il.SelectedIndex = -1;
            listBox_ilce.Items.Clear();
            radioButton_erkek.Checked = true;
            radioButton_1.Checked = true;
            secilenIkonIndex = 0;
            checkBox_kitap.Checked = false;
            checkBox_muzik.Checked = false;
            checkBox_sinema.Checked = false;
            pictureBox1.Image = imageList_small.Images[0];
            textBox_tc.ReadOnly = false;
        }

        private void bilgileriTemizleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox_tc.Clear();
            textBox_adi.Clear();
            textBox_soyadi.Clear();

            comboBox_il.SelectedIndex = -1;
            listBox_ilce.Items.Clear();

            radioButton_erkek.Checked = true;
            radioButton_1.Checked = true;
            secilenIkonIndex = 0;
            pictureBox1.Image = imageList_small.Images[0];

            checkBox_kitap.Checked = false;
            checkBox_muzik.Checked = false;
            checkBox_sinema.Checked = false;
        }

        private void listeyiTemizleCtrlLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            listView_ogrenciListesi.Items.Clear();

        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void hakkindaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutForm aboutForm = new AboutForm();
            aboutForm.ShowDialog();
        }

        private void toolStripButton_ogrenciBilgileriniTemizle_Click(object sender, EventArgs e)
        {
            TemizleForm();
        }

        private void toolStripButton_listeyiTemizle_Click(object sender, EventArgs e)
        {
            listView_ogrenciListesi.Items.Clear();
        }

        private void toolStripButton_hakkinda_Click(object sender, EventArgs e)
        {
            AboutForm aboutForm = new AboutForm();
            aboutForm.ShowDialog();
        }

        private void button_listeyeEkle_Click(object sender, EventArgs e)
        {
            // Zorunlu alanlar dolu mu kontrolü
            if (string.IsNullOrWhiteSpace(textBox_tc.Text) ||
                string.IsNullOrWhiteSpace(textBox_adi.Text) ||
                string.IsNullOrWhiteSpace(textBox_soyadi.Text) ||
                comboBox_il.SelectedIndex == -1 ||
                listBox_ilce.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen tüm alanları eksiksiz doldurun.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tc = textBox_tc.Text.Trim();
            string ad = textBox_adi.Text.Trim();
            string soyad = textBox_soyadi.Text.Trim();
            string il = comboBox_il.SelectedItem.ToString();
            string ilce = listBox_ilce.SelectedItem.ToString();
            string cinsiyet = radioButton_erkek.Checked ? "Erkek" : "Kadın";
            int ikon = secilenIkonIndex;
            bool muzik = checkBox_muzik.Checked;
            bool kitap = checkBox_kitap.Checked;
            bool sinema = checkBox_sinema.Checked;

            string ConnectionString = "Data Source=LAPTOP-8544F3D0\\MSSQLSERVER2022;Initial Catalog=VT_OGRENCİLER;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection con = new SqlConnection(ConnectionString);

            try
            {
                con.Open();

                string sorgu = "INSERT INTO ogrenci (tc, adi, soyadi, ili, ilcesi, cinsiyet, ikon, muzik, kitap, sinema) " +
                               "VALUES (@tc, @adi, @soyadi, @ili, @ilcesi, @cinsiyet, @ikon, @muzik, @kitap, @sinema)";

                SqlCommand cmd = new SqlCommand(sorgu, con);

                cmd.Parameters.AddWithValue("@tc", tc);
                cmd.Parameters.AddWithValue("@adi", ad);
                cmd.Parameters.AddWithValue("@soyadi", soyad);
                cmd.Parameters.AddWithValue("@ili", il);
                cmd.Parameters.AddWithValue("@ilcesi", ilce);
                cmd.Parameters.AddWithValue("@cinsiyet", cinsiyet);
                cmd.Parameters.AddWithValue("@ikon", ikon+1);
                cmd.Parameters.AddWithValue("@muzik", muzik);
                cmd.Parameters.AddWithValue("@kitap", kitap);
                cmd.Parameters.AddWithValue("@sinema", sinema);

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Veri başarıyla kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception aciklama)
            {
                MessageBox.Show(aciklama.Message, "Veritabanı İşlemleri", MessageBoxButtons.OK, MessageBoxIcon.Error);
                con.Close();
            }

            // ListView'e ekle
            ListViewItem item = new ListViewItem(tc, ikon);
            item.SubItems.Add(ad);
            item.SubItems.Add(soyad);
            item.SubItems.Add(il);
            item.SubItems.Add(ilce);
            item.SubItems.Add(cinsiyet);
            item.SubItems.Add(muzik ? "Evet" : "Hayır");
            item.SubItems.Add(kitap ? "Evet" : "Hayır");
            item.SubItems.Add(sinema ? "Evet" : "Hayır");

            listView_ogrenciListesi.Items.Add(item);

            // Formu temizle
            TemizleForm();
        }

        private void listView_ogrenciListesi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView_ogrenciListesi.SelectedItems.Count == 0)
                return;

            ListViewItem secili = listView_ogrenciListesi.SelectedItems[0];

            // Sütun sıraları:
            // 0: TC, 1: Adı, 2: Soyadı, 3: İli, 4: İlçesi, 5: Cinsiyet, 6-8: Hobiler

            textBox_tc.Text = secili.SubItems[0].Text;
            textBox_tc.ReadOnly = true;
            textBox_adi.Text = secili.SubItems[1].Text;
            textBox_soyadi.Text = secili.SubItems[2].Text;

            comboBox_il.SelectedItem = secili.SubItems[3].Text;

            comboBox_il_SelectedIndexChanged(null, null);
            listBox_ilce.SelectedItem = secili.SubItems[4].Text;

            string cinsiyet = secili.SubItems[5].Text;
            if (cinsiyet == "Erkek")
                radioButton_erkek.Checked = true;
            else
                radioButton_kadin.Checked = true;

            checkBox_muzik.Checked = secili.SubItems[6].Text == "Evet";
            checkBox_kitap.Checked = secili.SubItems[7].Text == "Evet";
            checkBox_sinema.Checked = secili.SubItems[8].Text == "Evet";

            secilenIkonIndex = secili.ImageIndex;
            switch (secilenIkonIndex)
            {
                case 0: radioButton_1.Checked = true; break;
                case 1: radioButton_2.Checked = true; break;
                case 2: radioButton_3.Checked = true; break;
                case 3: radioButton_4.Checked = true; break;
            }
        }


        private void button_sil_Click(object sender, EventArgs e)
        {
            if (listView_ogrenciListesi.SelectedItems.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz öğrenciyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tc = listView_ogrenciListesi.SelectedItems[0].SubItems[0].Text;

            DialogResult sonuc = MessageBox.Show("Seçilen öğrenci kaydını silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (sonuc == DialogResult.Yes)
            {
                string connStr = "Data Source=LAPTOP-8544F3D0\\MSSQLSERVER2022;Initial Catalog=VT_OGRENCİLER;Integrated Security=True;TrustServerCertificate=True";

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    try
                    {
                        con.Open();
                        string sql = "DELETE FROM ogrenci WHERE tc = @tc";

                        using (SqlCommand cmd = new SqlCommand(sql, con))
                        {
                            cmd.Parameters.AddWithValue("@tc", tc);
                            int etkilenenSatir = cmd.ExecuteNonQuery();

                            if (etkilenenSatir > 0)
                            {
                                listView_ogrenciListesi.Items.Remove(listView_ogrenciListesi.SelectedItems[0]);
                                MessageBox.Show("Kayıt başarıyla silindi.");
                            }
                            else
                            {
                                MessageBox.Show("Kayıt veritabanında bulunamadı!");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            TemizleForm();
        }

        private void button_guncelle_Click(object sender, EventArgs e)
        {
            if (listView_ogrenciListesi.SelectedItems.Count == 0)
            {
                MessageBox.Show("Lütfen güncellenecek kaydı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox_tc.Text) ||
                string.IsNullOrWhiteSpace(textBox_adi.Text) ||
                string.IsNullOrWhiteSpace(textBox_soyadi.Text) ||
                comboBox_il.SelectedIndex == -1 ||
                listBox_ilce.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Güncellenecek bilgiler
            string tc = textBox_tc.Text.Trim();
            string ad = textBox_adi.Text.Trim();
            string soyad = textBox_soyadi.Text.Trim();
            string il = comboBox_il.SelectedItem.ToString();
            string ilce = listBox_ilce.SelectedItem.ToString();
            string cinsiyet = radioButton_erkek.Checked ? "Erkek" : "Kadın";
            int ikon = secilenIkonIndex;
            bool muzik = checkBox_muzik.Checked;
            bool kitap = checkBox_kitap.Checked;
            bool sinema = checkBox_sinema.Checked;

            string connStr = "Data Source=LAPTOP-8544F3D0\\MSSQLSERVER2022;Initial Catalog=VT_OGRENCİLER;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(connStr))
            {
                try
                {
                    con.Open();

                    string sql = "UPDATE ogrenci SET adi=@adi, soyadi=@soyadi, ili=@ili, ilcesi=@ilcesi, " +
                                 "cinsiyet=@cinsiyet, ikon=@ikon, muzik=@muzik, kitap=@kitap, sinema=@sinema " +
                                 "WHERE tc = @tc";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@tc", tc);
                        cmd.Parameters.AddWithValue("@adi", ad);
                        cmd.Parameters.AddWithValue("@soyadi", soyad);
                        cmd.Parameters.AddWithValue("@ili", il);
                        cmd.Parameters.AddWithValue("@ilcesi", ilce);
                        cmd.Parameters.AddWithValue("@cinsiyet", cinsiyet);
                        cmd.Parameters.AddWithValue("@ikon", ikon+1);
                        cmd.Parameters.AddWithValue("@muzik", muzik);
                        cmd.Parameters.AddWithValue("@kitap", kitap);
                        cmd.Parameters.AddWithValue("@sinema", sinema);

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Kayıt başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // ListView’da güncelle
                            ListViewItem item = listView_ogrenciListesi.SelectedItems[0];
                            item.Text = tc;
                            item.ImageIndex = ikon;
                            item.SubItems[1].Text = ad;
                            item.SubItems[2].Text = soyad;
                            item.SubItems[3].Text = il;
                            item.SubItems[4].Text = ilce;
                            item.SubItems[5].Text = cinsiyet;
                            item.SubItems[6].Text = muzik ? "Evet" : "Hayır";
                            item.SubItems[7].Text = kitap ? "Evet" : "Hayır";
                            item.SubItems[8].Text = sinema ? "Evet" : "Hayır";
                        }
                        else
                        {
                            MessageBox.Show("Güncelleme yapılacak kayıt bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            TemizleForm();
        }

        private void TumKayitlariYukle()
        {
            listView_ogrenciListesi.Items.Clear();

            string conStr = "Data Source=LAPTOP-8544F3D0\\MSSQLSERVER2022;Initial Catalog=VT_OGRENCİLER;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(conStr))
            {
                try
                {
                    con.Open();
                    string query = "SELECT * FROM ogrenci";
                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        string tc = reader["tc"].ToString();
                        string ad = reader["adi"].ToString();
                        string soyad = reader["soyadi"].ToString();
                        string il = reader["ili"].ToString();
                        string ilce = reader["ilcesi"].ToString();
                        string cinsiyet = reader["cinsiyet"].ToString();
                        int ikon = Convert.ToInt32(reader["ikon"]);
                        bool muzik = Convert.ToBoolean(reader["muzik"]);
                        bool kitap = Convert.ToBoolean(reader["kitap"]);
                        bool sinema = Convert.ToBoolean(reader["sinema"]);

                        ListViewItem item = new ListViewItem(tc, ikon-1 );
                        item.SubItems.Add(ad);
                        item.SubItems.Add(soyad);
                        item.SubItems.Add(il);
                        item.SubItems.Add(ilce);
                        item.SubItems.Add(cinsiyet);
                        item.SubItems.Add(muzik ? "Evet" : "Hayır");
                        item.SubItems.Add(kitap ? "Evet" : "Hayır");
                        item.SubItems.Add(sinema ? "Evet" : "Hayır");

                        listView_ogrenciListesi.Items.Add(item);
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }


        private void button_tumKayitlariListele_Click(object sender, EventArgs e)
        {
            TumKayitlariYukle();
        }

    }
}
