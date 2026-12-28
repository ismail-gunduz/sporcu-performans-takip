-- schema.sql sonrasında, BOŞ tablolarda tek seferde ve yalnızca bir kez çalıştırın.
-- Kurgu kayıtlar. Aynı dosyayı ikinci kez çalıştırmak yeni örnekler ekler.
SET NAMES utf8mb4;
START TRANSACTION;

INSERT INTO sporcular (ad_soyad, dogum_tarihi, brans, boy_cm, kilo_kg, durum)
VALUES ('Deniz Örnek','2003-06-12','Yüzme',176,69.5,'Aktif');
SET @sporcu = LAST_INSERT_ID();
INSERT INTO sporcular (ad_soyad, dogum_tarihi, brans, boy_cm, kilo_kg, durum)
VALUES ('Ekin Deneme','2002-09-03','Atletizm',182,75,'Sakat'),
       ('İpek Test','2004-03-15','Voleybol',179,72,'Pasif'),
       ('Arda Örnek','2002-05-11','Atletizm',178,71,'Aktif');

INSERT INTO antrenorler (ad_soyad, uzmanlik_bransi, aktif_mi)
VALUES ('Ada Örnek','Yüzme',1);
SET @antrenor = LAST_INSERT_ID();
INSERT INTO antrenorler (ad_soyad, uzmanlik_bransi, aktif_mi)
VALUES ('Emre Deneme','Kuvvet',0), ('Su Test','Atletizm',1);

INSERT INTO antrenman_programlari (program_adi, hedef, sporcu_id, antrenor_id, aktif_mi)
VALUES ('Havuz çalışması','Dayanıklılık',@sporcu,@antrenor,1);
SET @program = LAST_INSERT_ID();

INSERT INTO antrenman_oturumlari
    (sporcu_id, antrenor_id, program_id, tur, tarih, baslangic_saati, bitis_saati, durum)
VALUES (@sporcu,@antrenor,@program,'Kardiyo','2026-12-10','09:00','10:00','Tamamlandi');
SET @oturum = LAST_INSERT_ID();
INSERT INTO performans_olcumleri (oturum_id, mesafe_km, sure_dk, efor_puani, notlar)
VALUES (@oturum,1.5,30,3.00,'Örnek yüzme kaydı');

INSERT INTO antrenman_oturumlari
    (sporcu_id, antrenor_id, program_id, tur, tarih, baslangic_saati, bitis_saati, durum)
VALUES (@sporcu,@antrenor,NULL,'Kuvvet','2026-12-11','12:00','13:00','Tamamlandi'),
       (@sporcu,@antrenor,@program,'Kardiyo','2026-12-12','09:00','10:00','Tamamlandi'),
       (@sporcu,@antrenor,NULL,'Kardiyo','2027-01-08','09:00','10:00','Planlandi');
COMMIT;
