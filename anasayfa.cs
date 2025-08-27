using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Windows.Forms;

namespace hastane
{
    public partial class anasayfa : Form
    {
        public anasayfa()
        {
            InitializeComponent();
        }
        sqlbaglanti bgl = new sqlbaglanti();
       

        private void anasayfa_Load(object sender, EventArgs e)
        {
            listele();
            durumDoldur();
            bolumDoldur();
        }
    
       private void listele()
        {
            SqlCommand liste = new SqlCommand("listele",bgl.baglan());
            SqlDataAdapter da = new SqlDataAdapter(liste);
            DataTable dt = new DataTable();
            da.Fill(dt);
            a.DataSource = dt;

        }
        
        private void durumDoldur()
        {
            SqlCommand durum = new SqlCommand("duruDoldur", bgl.baglan());
            SqlDataAdapter da = new SqlDataAdapter(durum);
            DataTable dt = new DataTable();
            da.Fill(dt);
            txtdurum.DataSource = dt;
            txtdurum.DisplayMember = "durumAD";
            txtdurum.ValueMember = "durumID";


        }
        private void bolumDoldur()
        {
            SqlCommand durum = new SqlCommand("bolumDoldur", bgl.baglan());
            SqlDataAdapter da = new SqlDataAdapter(durum);
            DataTable dt = new DataTable();
            da.Fill(dt);
            txtbolum.DataSource = dt;
            txtbolum.DisplayMember = "bolumAd";
            txtbolum.ValueMember = "bolumID";




        }

        private void label13_Click(object sender, EventArgs e)
        {
            listele();
        }

        private void a_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen=a.SelectedCells[0].RowIndex;
            txtID.Text = a.Rows[secilen].Cells[0].Value.ToString();
            txtAd.Text = a.Rows[secilen].Cells[1].Value.ToString();
            txtSoyad.Text = a.Rows[secilen].Cells[2].Value.ToString();
            txtCins.Text = a.Rows[secilen].Cells[3].Value.ToString();
            txtsikayet.Text = a.Rows[secilen].Cells[4].Value.ToString();
            txttarıh.Text = a.Rows[secilen].Cells[5].Value.ToString();
            txtTc.Text = a.Rows[secilen].Cells[6].Value.ToString();
            txtTel.Text = a.Rows[secilen].Cells[7].Value.ToString();
            txtyas.Text = a.Rows[secilen].Cells[8].Value.ToString();
            txtdurum.SelectedValue = a.Rows[secilen].Cells[9].Value.ToString();
            txtbolum.SelectedValue = a.Rows[secilen].Cells[10].Value.ToString();
        }
        private void sil()
        {
            if (a.DataSource != null && a.DataSource is DataTable dt)
            {
                dt.Clear(); // Verileri siler
            }
          

        }

        private void label15_Click(object sender, EventArgs e)
        {
            sil();
        }

        private void label17_Click(object sender, EventArgs e)
        {
            sil();
        }

        private void label16_Click(object sender, EventArgs e)
        {
            listele();

        }

        private void label14_Click(object sender, EventArgs e)
        {
            if (txtAd.Text != "" && txtbolum.Text != "" && txtCins.Text != "" && txtdurum.Text != "" && txtsikayet.Text != "" && txtSoyad.Text != "" && txtTc.Text != "" && txtTel.Text != "" && txtyas.Text != "") 
            {
                kaydet();
            }
            else
            {
                MessageBox.Show("LÜTFEN BOŞ ALANLARI DOLDURUNUZ !!!", "KAYIT BAŞARISIZ", MessageBoxButtons.OK, MessageBoxIcon.Error); 

            }

            
        }

        private void kaydet()
        {
            SqlCommand kaydet = new SqlCommand("kaydet",bgl.baglan());
            kaydet.CommandType = CommandType.StoredProcedure;
            kaydet.Parameters.AddWithValue("ad", txtAd.Text);
            kaydet.Parameters.AddWithValue("soyad", txtSoyad.Text);
            kaydet.Parameters.AddWithValue("cins", txtCins.Text);
            kaydet.Parameters.AddWithValue("sikayet", txtsikayet.Text);
            kaydet.Parameters.AddWithValue("tc", txtTc.Text);
            kaydet.Parameters.AddWithValue("tel", txtTel.Text);
            kaydet.Parameters.AddWithValue("yas",int.Parse( txtyas.Text.ToString()));
            kaydet.Parameters.AddWithValue("tarih", DateTime.Now);
            kaydet.Parameters.AddWithValue("durum", txtdurum.SelectedValue);
            kaydet.Parameters.AddWithValue("bolum", txtbolum.SelectedValue);

            if (label12.Text == "true")
            {
                kaydet.Parameters.AddWithValue("ex", 1);


            }

            else {

                kaydet.Parameters.AddWithValue("ex", 0);
             
            }

            kaydet.ExecuteNonQuery();
            MessageBox.Show("kayıt başarılı !", "KAYIT BAŞARILI", MessageBoxButtons.OK, MessageBoxIcon.Information);



        }

       
    }
}
