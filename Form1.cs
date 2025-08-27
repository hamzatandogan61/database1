using System;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace hastane
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        sqlbaglanti bgl=new sqlbaglanti();
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void kayıt_Click(object sender, EventArgs e)
        {
            kayıt fr = new kayıt();
            fr.Show();
        }

        private void grs_Click(object sender, EventArgs e)
        {

            if (kullad.Text !="" && ssifre.Text !="")
            {

                SqlCommand giris = new SqlCommand("girisYap",bgl.baglan());
                giris.CommandType=CommandType.StoredProcedure;
                giris.Parameters.AddWithValue("KulAdi",kullad.Text);
                giris.Parameters.AddWithValue("sifre",ssifre.Text);
                SqlDataReader dr = giris.ExecuteReader();
                if (dr.Read()) {

                    MessageBox.Show("BAŞARILI BİR ŞEKİLDE GİRİŞ YAPILDI ", "BAŞARILI", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    anasayfa fr = new anasayfa();
                    this.Hide();
                    fr.Show();
                    

                }
                else
                {

                    MessageBox.Show("GİRİŞ BAŞARISIZ  ", "BAŞARISIZ", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

              


            }

            else {



                MessageBox.Show("LÜTFEN BOŞLUKLARI DOLDURUNUZ","HATALI GİRİŞ",MessageBoxButtons.OK,MessageBoxIcon.Error);

            }





        }
    }
}
