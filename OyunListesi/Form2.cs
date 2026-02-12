using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;//SQL kütüphanesini kullanır.

namespace OyunListesi
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-EL49VF8\\ZEYNEP;Initial Catalog=Oyun;Integrated Security=True;TrustServerCertificate=True");

        private void Form2_Load(object sender, EventArgs e)
        {
            string[] sembol1 = { "a", "b", "c", "d", "e", "f", "g", "ğ", "h", "ı", "i", "j", "k", "l", "m", "n", "o","ö","p","r","s","ş","t","u","ü","v","y","z","x","w","q","ç"};
            string[] sembol2 = { "+", "-", "*", "#", "^", "%", "?", "$", "|", "/", "½", "£", "@", "&", "<", ">", "æ" };
            string[] sembol3 = { "Z", "W", "X", "Ğ", "Ü", "İ", "A", "B", "J", "C", "Ç", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "Ö", "P", "R", "S", "T", "U", "V", "Y","Ş" };
            Random r = new Random();
            int s1, s2, s3, s4;
            s1 = r.Next(0, sembol1.Length);
            s2 = r.Next(0, sembol2.Length);
            s3 = r.Next(150, 100000);//100000 dahil değil
            s4 = r.Next(0, sembol3.Length);
            label3.Text = sembol1[s1].ToString() + sembol2[s2].ToString() + s3.ToString()
           + sembol3[s4].ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("Select * from OyunKullanici where KullaniciAd=@p1 and Sifre=@p2", baglanti);
            komut.Parameters.AddWithValue("@p1", textBox1.Text);
            komut.Parameters.AddWithValue("@p2", textBox2.Text);
            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                if (label3.Text == textBox3.Text)
                {
                    Form1 sayfa = new Form1();
                    sayfa.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Captcha kodunuzu doğru giriniz.","Hatalı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            else
            {
                MessageBox.Show("Kullanici adınız veya şifreniz hatalı tekrar deneyiniz...","Hatalı", MessageBoxButtons.OK, MessageBoxIcon.Error);
               
            }
            baglanti.Close();
        }
    }
}
