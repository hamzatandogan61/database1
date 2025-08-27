using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Data;

namespace hastane
{
    public partial class kayıt : Form
    {
        public kayıt()
        {
            InitializeComponent();
        }
         sqlbaglanti bgl =new sqlbaglanti();
        private void button1_Click(object sender, EventArgs e)
        {
            if (kuladi.Text  !="" && sifre.Text  !="")
            {

                SqlCommand kayit =new SqlCommand("KayıtOl",bgl.baglan());
                kayit.CommandType = CommandType.StoredProcedure;
                kayit.Parameters.AddWithValue("KulAdi", kuladi.Text);
                kayit.Parameters.AddWithValue("sifre",sifre.Text);
                kayit.ExecuteNonQuery();

                MessageBox.Show("KAYIT BAŞARIYLA OLUNDU!","KAYIT BAŞARILI", MessageBoxButtons.OK,MessageBoxIcon.Information);



            }
            else
            {
                MessageBox.Show("LÜTFEN TÜM ALANLARI DOLDURUNUZ", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }
    }
}
