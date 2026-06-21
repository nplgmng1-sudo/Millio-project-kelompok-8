using Npgsql;

namespace Millio.DataAccess
{
    public class DatabaseHelper
    {
        private readonly string _connectionString;

        public DatabaseHelper() { _connectionString = ConnectDatabase.ConnectionString; }
        public NpgsqlConnection GetConnection() => new NpgsqlConnection(_connectionString);

        public void InitializeDatabase()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(@"CREATE TABLE IF NOT EXISTS users (id_users SERIAL PRIMARY KEY, username VARCHAR(50) UNIQUE NOT NULL, password_hash VARCHAR(255) NOT NULL, nama_lengkap VARCHAR(50) NOT NULL, role VARCHAR(20) NOT NULL CHECK (role IN ('Admin','Operator')), no_telp VARCHAR(15) NOT NULL);CREATE TABLE IF NOT EXISTS komoditas (id_komoditas SERIAL PRIMARY KEY, nama_komoditas VARCHAR(50) UNIQUE NOT NULL, satuan VARCHAR(20) DEFAULT 'kg', harga_per_kg NUMERIC(12,2) NOT NULL DEFAULT 0, biaya_giling_per_kg NUMERIC(12,2) NOT NULL DEFAULT 0, updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP);CREATE TABLE IF NOT EXISTS pelanggan (id_pelanggan SERIAL PRIMARY KEY, nama VARCHAR(50) NOT NULL, no_telp VARCHAR(15) UNIQUE NOT NULL, alamat TEXT NOT NULL, operator_id INT REFERENCES users(id_users));CREATE TABLE IF NOT EXISTS mesin (id_mesin SERIAL PRIMARY KEY, operator_id INT REFERENCES users(id_users), nama_mesin VARCHAR(50) NOT NULL, kapasitas_kg INT NOT NULL, status VARCHAR(20) CHECK (status IN ('Aktif','Perawatan','Rusak')) DEFAULT 'Aktif');CREATE TABLE IF NOT EXISTS transaksi (id_transaksi SERIAL PRIMARY KEY, operator_id INT NOT NULL REFERENCES users(id_users), pelanggan_id INT NOT NULL REFERENCES pelanggan(id_pelanggan), komoditas_id INT NOT NULL REFERENCES komoditas(id_komoditas), mesin_id INT NOT NULL REFERENCES mesin(id_mesin), berat_kg DECIMAL(10,2) NOT NULL, total_biaya NUMERIC(15,2) NOT NULL, tanggal_transaksi TIMESTAMP DEFAULT CURRENT_TIMESTAMP, keterangan TEXT);INSERT INTO komoditas (nama_komoditas,satuan,harga_per_kg,biaya_giling_per_kg) VALUES ('Padi','kg',5500,500),('Jagung','kg',4800,600),('Kopi','kg',35000,1500) ON CONFLICT (nama_komoditas) DO NOTHING;", conn))
                    cmd.ExecuteNonQuery();
            }
        }

        public void SeedAdmin()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM users WHERE role='Admin'", conn))
                    if ((long)cmd.ExecuteScalar() == 0)
                        using (var ins = new NpgsqlCommand("INSERT INTO users (username,password_hash,nama_lengkap,role,no_telp) VALUES(@u,@p,@n,'Admin',@t)", conn))
                        {
                            ins.Parameters.AddWithValue("@u", "admin");
                            ins.Parameters.AddWithValue("@p", BCrypt.Net.BCrypt.HashPassword("admin123"));
                            ins.Parameters.AddWithValue("@n", "Administrator");
                            ins.Parameters.AddWithValue("@t", "000000000000");
                            ins.ExecuteNonQuery();
                        }
            }
        }

        public void FixSequences()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"SELECT setval('komoditas_id_komoditas_seq', COALESCE((SELECT MAX(id_komoditas) FROM komoditas), 1), true);
                    SELECT setval('users_id_users_seq', COALESCE((SELECT MAX(id_users) FROM users), 1), true);
                    SELECT setval('pelanggan_id_pelanggan_seq', COALESCE((SELECT MAX(id_pelanggan) FROM pelanggan), 1), true);
                    SELECT setval('mesin_id_mesin_seq', COALESCE((SELECT MAX(id_mesin) FROM mesin), 1), true);
                    SELECT setval('transaksi_id_transaksi_seq', COALESCE((SELECT MAX(id_transaksi) FROM transaksi), 1), true);";
                using (var cmd = new NpgsqlCommand(sql, conn)) cmd.ExecuteNonQuery();
            }
        }
    }
}
