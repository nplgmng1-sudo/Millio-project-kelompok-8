CREATE TABLE users (
    id_users SERIAL PRIMARY KEY,
    username VARCHAR(50) UNIQUE NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    nama_lengkap VARCHAR(50) NOT NULL,
    role VARCHAR(20) NOT NULL CHECK (role IN ('Admin', 'Operator')),
    no_telp VARCHAR(15) NOT NULL
);

CREATE TABLE komoditas (
    id_komoditas SERIAL PRIMARY KEY,
    nama_komoditas VARCHAR(50) UNIQUE NOT NULL,
    satuan VARCHAR(20) DEFAULT 'kg',
    harga_per_kg NUMERIC(12,2) NOT NULL DEFAULT 0,
    biaya_giling_per_kg NUMERIC(12,2) NOT NULL DEFAULT 0,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE pelanggan (
    id_pelanggan SERIAL PRIMARY KEY,
    nama VARCHAR(50) NOT NULL,
    no_telp VARCHAR(15) UNIQUE NOT NULL,
    alamat TEXT NOT NULL,
    operator_id INT REFERENCES users(id_users)
);

CREATE TABLE mesin (
    id_mesin SERIAL PRIMARY KEY,
    operator_id INT REFERENCES users(id_users),
    nama_mesin VARCHAR(50) NOT NULL,
    kapasitas_kg INT NOT NULL,
    status VARCHAR(20)
        CHECK (status IN ('Aktif', 'Perawatan', 'Rusak'))
        DEFAULT 'Aktif'
);

CREATE TABLE transaksi (
    id_transaksi SERIAL PRIMARY KEY,

    operator_id INT NOT NULL REFERENCES users(id_users),
    pelanggan_id INT NOT NULL REFERENCES pelanggan(id_pelanggan),
    komoditas_id INT NOT NULL REFERENCES komoditas(id_komoditas),
    mesin_id INT NOT NULL REFERENCES mesin(id_mesin),

    berat_kg DECIMAL(10,2) NOT NULL,
    total_biaya NUMERIC(15,2) NOT NULL,
    tanggal_transaksi TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    keterangan TEXT
);

INSERT INTO komoditas (nama_komoditas, satuan, harga_per_kg, biaya_giling_per_kg) VALUES
('Padi', 'kg', 5500, 500),
('Jagung', 'kg', 4800, 600),
('Kopi', 'kg', 35000, 1500)
ON CONFLICT (nama_komoditas) DO NOTHING;
