namespace Millio.Models
{
    public class Transaksi
    {
        public int IdTransaksi { get; set; }
        public int OperatorId { get; set; }
        public string NamaOperator { get; set; }
        public int PelangganId { get; set; }
        public string NamaPelanggan { get; set; }
        public int KomoditasId { get; set; }
        public string NamaKomoditas { get; set; }
        public int MesinId { get; set; }
        public string NamaMesin { get; set; }
        public decimal BeratKg { get; set; }
        public decimal TotalBiaya { get; set; }
        public System.DateTime TanggalTransaksi { get; set; }
        public string Keterangan { get; set; }
    }
}
