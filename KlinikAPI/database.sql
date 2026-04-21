    -- Tabel dokter
CREATE TABLE dokter (
    id SERIAL PRIMARY KEY,
    nama VARCHAR(100) NOT NULL,
    spesialisasi VARCHAR(100) NOT NULL,
    no_telepon VARCHAR(20),
    email VARCHAR(100),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
select * from dokter

-- Tabel pasien
CREATE TABLE pasien (
    id SERIAL PRIMARY KEY,
    nama VARCHAR(100) NOT NULL,
    tanggal_lahir DATE NOT NULL,
    jenis_kelamin VARCHAR(10) NOT NULL,
    alamat VARCHAR(200),
    no_telepon VARCHAR(20),
    email VARCHAR(100),
    username VARCHAR(100) UNIQUE,
    password VARCHAR(100),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

select * from pasien

-- Tabel jadwal (relasi dokter dan pasien)
CREATE TABLE jadwal (
    id SERIAL PRIMARY KEY,
    id_dokter INTEGER REFERENCES dokter(id),
    id_pasien INTEGER REFERENCES pasien(id),
    tanggal DATE NOT NULL,
    jam TIME NOT NULL,
    keluhan TEXT,
    status VARCHAR(20) DEFAULT 'menunggu',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
select * from jadwal
-- Index untuk filter yang sering dipakai
CREATE INDEX idx_jadwal_tanggal ON jadwal(tanggal);
CREATE INDEX idx_jadwal_id_dokter ON jadwal(id_dokter);
CREATE INDEX idx_jadwal_id_pasien ON jadwal(id_pasien);

-- Sample data dokter
INSERT INTO dokter (nama, spesialisasi, no_telepon, email) VALUES
('dr. Budi Santoso', 'Umum', '081234567890', 'budi@klinik.com'),
('dr. Sari Dewi', 'Gigi', '081234567891', 'sari@klinik.com'),
('dr. Ahmad Fauzi', 'Anak', '081234567892', 'ahmad@klinik.com'),
('dr. Rina Kartika', 'Kulit', '081234567893', 'rina@klinik.com'),
('dr. Hendra Wijaya', 'Jantung', '081234567894', 'hendra@klinik.com');

--Data pasien
INSERT INTO pasien (nama, tanggal_lahir, jenis_kelamin, alamat, no_telepon, email, username, password) VALUES
		('Novelia', '2000-01-15', 'Perempuan', 'Jember', '085111111111', 'novelia@gmail.com', 'novelia', 'N111'),
		('Adinata', '1999-05-20', 'Laki-laki', 'Surabaya', '085222222222', 'adinata@gmail.com', 'adinata', 'A22'),
		('Sava', '2001-03-10', 'Perempuan', 'Malang', '085333333333', 'sava@gmail.com', 'sava', 'S333'),
		('Firda', '2000-07-25', 'Perempuan', 'Jember', '085444444444', 'firda@gmail.com', 'firda', 'F444'),
		('Irene', '1998-11-30', 'Perempuan', 'Bali', '085555555555', 'irene@gmail.com', 'irene', 'I555');

-- Sample data jadwal
INSERT INTO jadwal (id_dokter, id_pasien, tanggal, jam, keluhan, status) VALUES
(1, 1, '2025-04-25', '08:00', 'Demam dan batuk', 'menunggu'),
(2, 2, '2025-04-25', '09:00', 'Sakit gigi', 'selesai'),
(3, 3, '2025-04-26', '10:00', 'Periksa anak', 'menunggu'),
(1, 4, '2025-04-26', '11:00', 'Flu', 'menunggu'),
(4, 5, '2025-04-27', '13:00', 'Alergi kulit', 'selesai');
 