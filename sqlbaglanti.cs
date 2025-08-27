
using System.Data.SqlClient;
namespace hastane
{
    internal class sqlbaglanti
    {
        string adres = @" Data Source=LAPTOP-30IKNS12\SQLEXPRESS;Initial Catalog=Hastane;Integrated Security=True;Encrypt=False";
        public SqlConnection baglan()
        {

            SqlConnection baglanti= new SqlConnection (adres);
            baglanti.Open ();
            return baglanti;
        }
    }
}
