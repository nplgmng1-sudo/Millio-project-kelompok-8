-- Fix PostgreSQL Sequence untuk semua tabel
-- Jalankan script ini di PostgreSQL untuk reset sequence

-- Reset sequence komoditas
SELECT setval('komoditas_id_komoditas_seq', COALESCE((SELECT MAX(id_komoditas) FROM komoditas), 1), true);

-- Reset sequence users
SELECT setval('users_id_users_seq', COALESCE((SELECT MAX(id_users) FROM users), 1), true);

-- Reset sequence pelanggan
SELECT setval('pelanggan_id_pelanggan_seq', COALESCE((SELECT MAX(id_pelanggan) FROM pelanggan), 1), true);

-- Reset sequence mesin
SELECT setval('mesin_id_mesin_seq', COALESCE((SELECT MAX(id_mesin) FROM mesin), 1), true);

-- Reset sequence transaksi
SELECT setval('transaksi_id_transaksi_seq', COALESCE((SELECT MAX(id_transaksi) FROM transaksi), 1), true);

-- Cek hasil
SELECT 'komoditas_seq' as table_name, last_value FROM komoditas_id_komoditas_seq
UNION ALL
SELECT 'users_seq', last_value FROM users_id_users_seq
UNION ALL
SELECT 'pelanggan_seq', last_value FROM pelanggan_id_pelanggan_seq
UNION ALL
SELECT 'mesin_seq', last_value FROM mesin_id_mesin_seq
UNION ALL
SELECT 'transaksi_seq', last_value FROM transaksi_id_transaksi_seq;
