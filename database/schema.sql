-- Proje için ayrılmış BOŞ veritabanını seçtikten sonra bir kez çalıştırın.
-- Mevcut tabloları silmez. Aynı isimde tablo varsa devam etmeden önce kontrol edin.
SET NAMES utf8mb4;

CREATE TABLE sporcular (
    id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    ad_soyad VARCHAR(100) NOT NULL,
    dogum_tarihi DATE NOT NULL,
    brans VARCHAR(80) NOT NULL,
    boy_cm DECIMAL(5,2) NOT NULL,
    kilo_kg DECIMAL(5,2) NOT NULL,
    durum ENUM('Aktif','Sakat','Pasif') NOT NULL DEFAULT 'Aktif',
    CONSTRAINT ck_sporcu_boy CHECK (boy_cm > 0),
    CONSTRAINT ck_sporcu_kilo CHECK (kilo_kg > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

CREATE TABLE antrenorler (
    id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    ad_soyad VARCHAR(100) NOT NULL,
    uzmanlik_bransi VARCHAR(80) NOT NULL,
    aktif_mi TINYINT(1) NOT NULL DEFAULT 1,
    CONSTRAINT ck_antrenor_aktif CHECK (aktif_mi IN (0,1))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

CREATE TABLE antrenman_programlari (
    id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    program_adi VARCHAR(120) NOT NULL,
    hedef VARCHAR(255) NOT NULL,
    sporcu_id INT NOT NULL,
    antrenor_id INT NOT NULL,
    aktif_mi TINYINT(1) NOT NULL DEFAULT 1,
    CONSTRAINT ck_program_aktif CHECK (aktif_mi IN (0,1)),
    CONSTRAINT fk_program_sporcu FOREIGN KEY (sporcu_id) REFERENCES sporcular(id),
    CONSTRAINT fk_program_antrenor FOREIGN KEY (antrenor_id) REFERENCES antrenorler(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

CREATE TABLE antrenman_oturumlari (
    id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    sporcu_id INT NOT NULL,
    antrenor_id INT NOT NULL,
    program_id INT NULL,
    tur ENUM('Kardiyo','Kuvvet') NOT NULL,
    tarih DATE NOT NULL,
    baslangic_saati TIME NOT NULL,
    bitis_saati TIME NOT NULL,
    durum ENUM('Planlandi','Tamamlandi','Iptal') NOT NULL DEFAULT 'Planlandi',
    INDEX ix_sporcu_tarih (sporcu_id, tarih),
    INDEX ix_antrenor_tarih (antrenor_id, tarih),
    CONSTRAINT ck_oturum_saat CHECK (bitis_saati > baslangic_saati),
    CONSTRAINT fk_oturum_sporcu FOREIGN KEY (sporcu_id) REFERENCES sporcular(id),
    CONSTRAINT fk_oturum_antrenor FOREIGN KEY (antrenor_id) REFERENCES antrenorler(id),
    CONSTRAINT fk_oturum_program FOREIGN KEY (program_id) REFERENCES antrenman_programlari(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;

CREATE TABLE performans_olcumleri (
    id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    oturum_id INT NOT NULL,
    mesafe_km DECIMAL(8,3) NULL,
    sure_dk DECIMAL(8,2) NULL,
    set_sayisi INT NULL,
    tekrar_sayisi INT NULL,
    agirlik_kg DECIMAL(8,2) NULL,
    efor_puani DECIMAL(12,2) NOT NULL,
    notlar TEXT NULL,
    CONSTRAINT uq_performans_oturum UNIQUE (oturum_id),
    CONSTRAINT fk_performans_oturum FOREIGN KEY (oturum_id) REFERENCES antrenman_oturumlari(id),
    CONSTRAINT ck_olcum_tur CHECK (
        (mesafe_km IS NOT NULL AND mesafe_km > 0 AND sure_dk IS NOT NULL AND sure_dk > 0
         AND set_sayisi IS NULL AND tekrar_sayisi IS NULL AND agirlik_kg IS NULL)
        OR
        (mesafe_km IS NULL AND sure_dk IS NULL AND set_sayisi IS NOT NULL AND set_sayisi > 0
         AND tekrar_sayisi IS NOT NULL AND tekrar_sayisi > 0 AND agirlik_kg IS NOT NULL AND agirlik_kg > 0)
    )
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_turkish_ci;
