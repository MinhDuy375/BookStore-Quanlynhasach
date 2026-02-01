-- MySQL dump 10.13  Distrib 8.0.43, for Win64 (x86_64)
--
-- Host: 127.0.0.1    Database: quanlynhasach
-- ------------------------------------------------------
-- Server version	8.0.43

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `chitiethoadon`
--

DROP TABLE IF EXISTS `chitiethoadon`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `chitiethoadon` (
  `MaCTHD` int NOT NULL AUTO_INCREMENT,
  `MaHD` int NOT NULL,
  `MaSach` int NOT NULL,
  `SoLuong` int NOT NULL,
  `DonGia` decimal(15,0) NOT NULL,
  `ThanhTien` decimal(15,0) NOT NULL,
  PRIMARY KEY (`MaCTHD`),
  KEY `MaHD` (`MaHD`),
  KEY `MaSach` (`MaSach`),
  CONSTRAINT `chitiethoadon_ibfk_1` FOREIGN KEY (`MaHD`) REFERENCES `hoadon` (`MaHD`) ON DELETE CASCADE,
  CONSTRAINT `chitiethoadon_ibfk_2` FOREIGN KEY (`MaSach`) REFERENCES `sach` (`MaSach`),
  CONSTRAINT `chitiethoadon_chk_1` CHECK ((`SoLuong` > 0))
) ENGINE=InnoDB AUTO_INCREMENT=29 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `chitiethoadon`
--

LOCK TABLES `chitiethoadon` WRITE;
/*!40000 ALTER TABLE `chitiethoadon` DISABLE KEYS */;
INSERT INTO `chitiethoadon` VALUES (1,1,1,1,110000,110000),(2,1,4,1,160000,160000),(3,2,2,1,50000,50000),(4,3,5,2,200000,400000),(5,3,2,1,50000,50000),(6,3,1,1,110000,110000),(7,4,1,1,110000,110000),(8,5,1,1,110000,110000),(9,6,2,1,50000,50000),(10,7,2,2,50000,100000),(11,8,4,1,15000088,15000088),(12,9,4,1,15000088,15000088),(13,10,2,1,50000,50000),(14,10,4,1,15000088,15000088),(15,11,4,4,15000088,60000352),(16,12,5,2,200000,400000),(17,13,5,1,200000,200000),(18,13,4,2,15000088,30000176),(19,14,4,1,15000088,15000088),(20,15,5,1,200000,200000),(21,15,2,1,50000,50000),(22,16,5,1,200000,200000),(23,17,4,1,15000088,15000088),(24,18,4,1,15000088,15000088),(25,19,5,1,200000,200000),(26,20,5,1,200000,200000),(27,20,4,2,15000088,30000176),(28,20,11,1,2000,2000);
/*!40000 ALTER TABLE `chitiethoadon` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `chitietphieunhap`
--

DROP TABLE IF EXISTS `chitietphieunhap`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `chitietphieunhap` (
  `MaCTPN` int NOT NULL AUTO_INCREMENT,
  `MaPN` int NOT NULL,
  `MaSach` int NOT NULL,
  `SoLuong` int NOT NULL,
  `DonGiaNhap` decimal(15,0) NOT NULL,
  `ThanhTien` decimal(15,0) NOT NULL,
  PRIMARY KEY (`MaCTPN`),
  KEY `MaPN` (`MaPN`),
  KEY `MaSach` (`MaSach`),
  CONSTRAINT `chitietphieunhap_ibfk_1` FOREIGN KEY (`MaPN`) REFERENCES `phieunhap` (`MaPN`) ON DELETE CASCADE,
  CONSTRAINT `chitietphieunhap_ibfk_2` FOREIGN KEY (`MaSach`) REFERENCES `sach` (`MaSach`),
  CONSTRAINT `chitietphieunhap_chk_1` CHECK ((`SoLuong` > 0))
) ENGINE=InnoDB AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `chitietphieunhap`
--

LOCK TABLES `chitietphieunhap` WRITE;
/*!40000 ALTER TABLE `chitietphieunhap` DISABLE KEYS */;
INSERT INTO `chitietphieunhap` VALUES (1,4,2,1,1111,1111),(2,5,5,3,1111,3333),(3,5,4,1,1111,1111),(4,6,2,1,20000,20000),(5,7,4,1,10000,10000),(6,7,5,1,10000,10000),(7,8,11,1,1000,1000),(8,9,9,1,2000,2000),(9,9,12,1,3000,3000),(10,10,5,1,4,4),(11,10,13,1,2000,2000);
/*!40000 ALTER TABLE `chitietphieunhap` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `hoadon`
--

DROP TABLE IF EXISTS `hoadon`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `hoadon` (
  `MaHD` int NOT NULL AUTO_INCREMENT,
  `NgayLap` datetime DEFAULT CURRENT_TIMESTAMP,
  `MaNV` int DEFAULT NULL,
  `TongTien` decimal(15,0) DEFAULT '0',
  `GhiChu` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `MaKH` int DEFAULT NULL,
  `PhuongThucThanhToan` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT 'TienMat',
  `TrangThai` tinyint DEFAULT '1',
  PRIMARY KEY (`MaHD`),
  KEY `MaNV` (`MaNV`),
  KEY `fk_hoadon_khachhang` (`MaKH`),
  CONSTRAINT `fk_hoadon_khachhang` FOREIGN KEY (`MaKH`) REFERENCES `khachhang` (`MaKH`),
  CONSTRAINT `hoadon_ibfk_1` FOREIGN KEY (`MaNV`) REFERENCES `nhanvien` (`MaNV`)
) ENGINE=InnoDB AUTO_INCREMENT=21 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `hoadon`
--

LOCK TABLES `hoadon` WRITE;
/*!40000 ALTER TABLE `hoadon` DISABLE KEYS */;
INSERT INTO `hoadon` VALUES (1,'2026-01-08 01:10:38',2,270000,NULL,NULL,'TienMat',1),(2,'2026-01-28 23:21:31',1,50000,'TT: Thẻ tín dụng',NULL,'TienMat',1),(3,'2026-01-28 23:22:07',1,560000,'TT: Thẻ tín dụng',NULL,'TienMat',1),(4,'2026-01-28 23:27:11',2,110000,'TT: Tiền mặt',NULL,'TienMat',1),(5,'2026-01-28 23:27:18',2,110000,'TT: Tiền mặt',NULL,'TienMat',1),(6,'2026-01-28 23:27:30',2,50000,'TT: Tiền mặt',NULL,'TienMat',1),(7,'2026-01-28 23:27:36',2,100000,'TT: Tiền mặt',NULL,'TienMat',1),(8,'2026-01-28 23:37:20',2,15000088,'TT: Tiền mặt',NULL,'TienMat',1),(9,'2026-01-28 23:56:40',1,15000088,'TT: Tiền mặt',NULL,'TienMat',1),(10,'2026-01-28 23:59:18',1,15050088,'TT: Chuyển khoản',NULL,'TienMat',1),(11,'2026-01-29 00:04:18',1,60000352,'TT: Tiền mặt',NULL,'TienMat',1),(12,'2026-01-29 00:09:37',1,400000,'TT: Chuyển khoản',NULL,'TienMat',1),(13,'2026-02-01 00:57:16',1,30200176,'TT: Tiền mặt',NULL,'TienMat',1),(14,'2026-02-01 01:16:01',1,15000088,'TT: Chuyển khoản',NULL,'TienMat',1),(15,'2026-02-01 01:25:42',1,250000,'TT: Chuyển khoản',NULL,'TienMat',1),(16,'2026-02-01 01:29:39',2,200000,'TT: Tiền mặt',NULL,'TienMat',1),(17,'2026-02-01 01:29:44',2,15000088,'TT: Tiền mặt',NULL,'TienMat',1),(18,'2026-02-01 01:29:55',2,15000088,'TT: Thẻ tín dụng',NULL,'TienMat',1),(19,'2026-02-01 01:30:09',2,200000,'TT: Chuyển khoản',NULL,'TienMat',1),(20,'2026-02-01 15:27:21',1,30202176,'TT: Tiền mặt',NULL,'TienMat',1);
/*!40000 ALTER TABLE `hoadon` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `khachhang`
--

DROP TABLE IF EXISTS `khachhang`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `khachhang` (
  `MaKH` int NOT NULL AUTO_INCREMENT,
  `HoTen` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `SDT` varchar(15) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Email` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `DiemTichLuy` int DEFAULT '0',
  PRIMARY KEY (`MaKH`),
  UNIQUE KEY `SDT` (`SDT`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `khachhang`
--

LOCK TABLES `khachhang` WRITE;
/*!40000 ALTER TABLE `khachhang` DISABLE KEYS */;
/*!40000 ALTER TABLE `khachhang` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `nhanvien`
--

DROP TABLE IF EXISTS `nhanvien`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `nhanvien` (
  `MaNV` int NOT NULL AUTO_INCREMENT,
  `HoTen` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `TenDangNhap` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `MatKhau` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `QuyenAdmin` tinyint(1) DEFAULT '0',
  `TrangThai` tinyint(1) DEFAULT '1',
  PRIMARY KEY (`MaNV`),
  UNIQUE KEY `TenDangNhap` (`TenDangNhap`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `nhanvien`
--

LOCK TABLES `nhanvien` WRITE;
/*!40000 ALTER TABLE `nhanvien` DISABLE KEYS */;
INSERT INTO `nhanvien` VALUES (1,'Quản trị viên','admin','123',1,1),(2,'Nhân viên bán hàng 1','staff1','123',0,1);
/*!40000 ALTER TABLE `nhanvien` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `nhaxuatban`
--

DROP TABLE IF EXISTS `nhaxuatban`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `nhaxuatban` (
  `MaNXB` int NOT NULL AUTO_INCREMENT,
  `TenNXB` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `DiaChi` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `SDT` varchar(20) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`MaNXB`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `nhaxuatban`
--

LOCK TABLES `nhaxuatban` WRITE;
/*!40000 ALTER TABLE `nhaxuatban` DISABLE KEYS */;
INSERT INTO `nhaxuatban` VALUES (1,'NXB Trẻ','161B Lý Chính Thắng, HCM','02839316289'),(2,'NXB Kim Đồng','55 Quang Trung, Hà Nội','02439434730'),(3,'NXB Giáo Dục','81 Trần Hưng Đạo, Hà Nội','02438220801');
/*!40000 ALTER TABLE `nhaxuatban` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `phieunhap`
--

DROP TABLE IF EXISTS `phieunhap`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `phieunhap` (
  `MaPN` int NOT NULL AUTO_INCREMENT,
  `NgayNhap` datetime DEFAULT CURRENT_TIMESTAMP,
  `MaNV` int NOT NULL,
  `NhaCungCap` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `TongTien` decimal(15,0) DEFAULT '0',
  `GhiChu` text COLLATE utf8mb4_unicode_ci,
  `TrangThai` int DEFAULT '1' COMMENT '1: Hoàn thành, 0: Hủy',
  PRIMARY KEY (`MaPN`),
  KEY `MaNV` (`MaNV`),
  CONSTRAINT `phieunhap_ibfk_1` FOREIGN KEY (`MaNV`) REFERENCES `nhanvien` (`MaNV`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `phieunhap`
--

LOCK TABLES `phieunhap` WRITE;
/*!40000 ALTER TABLE `phieunhap` DISABLE KEYS */;
INSERT INTO `phieunhap` VALUES (4,'2026-02-01 13:49:04',1,'1',1111,'1',1),(5,'2026-02-01 13:49:54',1,'2334',4444,'2',1),(6,'2026-02-01 13:50:59',1,'2',20000,'2',1),(7,'2026-02-01 13:52:20',1,'2',20000,'1',1),(8,'2026-02-01 15:11:24',1,'2',1000,'2',1),(9,'2026-02-01 15:30:11',1,'4',5000,'',1),(10,'2026-02-01 15:31:17',1,'4',2004,'4',1);
/*!40000 ALTER TABLE `phieunhap` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `sach`
--

DROP TABLE IF EXISTS `sach`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `sach` (
  `MaSach` int NOT NULL AUTO_INCREMENT,
  `MaVach` varchar(20) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `TenSach` varchar(200) COLLATE utf8mb4_unicode_ci NOT NULL,
  `MaTG` int DEFAULT NULL,
  `MaNXB` int DEFAULT NULL,
  `MaTL` int DEFAULT NULL,
  `NamXB` int DEFAULT NULL,
  `SoLuongTon` int DEFAULT '0',
  `GiaNhap` decimal(15,0) DEFAULT '0',
  `GiaBan` decimal(15,0) DEFAULT '0',
  `AnhBia` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `MoTa` text COLLATE utf8mb4_unicode_ci,
  `TrangThai` tinyint(1) DEFAULT '1',
  PRIMARY KEY (`MaSach`),
  UNIQUE KEY `MaVach` (`MaVach`),
  KEY `MaTG` (`MaTG`),
  KEY `MaNXB` (`MaNXB`),
  KEY `MaTL` (`MaTL`),
  CONSTRAINT `sach_ibfk_1` FOREIGN KEY (`MaTG`) REFERENCES `tacgia` (`MaTG`) ON DELETE SET NULL,
  CONSTRAINT `sach_ibfk_2` FOREIGN KEY (`MaNXB`) REFERENCES `nhaxuatban` (`MaNXB`) ON DELETE SET NULL,
  CONSTRAINT `sach_ibfk_3` FOREIGN KEY (`MaTL`) REFERENCES `theloai` (`MaTL`) ON DELETE SET NULL,
  CONSTRAINT `sach_chk_1` CHECK ((`SoLuongTon` >= 0))
) ENGINE=InnoDB AUTO_INCREMENT=14 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `sach`
--

LOCK TABLES `sach` WRITE;
/*!40000 ALTER TABLE `sach` DISABLE KEYS */;
INSERT INTO `sach` VALUES (1,NULL,'Mắt Biếc',1,1,1,2019,44,60000,110000,NULL,NULL,0),(2,NULL,'Dế Mèn Phiêu Lưu Ký',3,2,5,2020,90,29568,50000,NULL,NULL,1),(3,NULL,'Đắc Nhân Tâm',3,1,4,2018,200,50000,86000,NULL,NULL,0),(4,NULL,'Cha Giàu Cha Nghèo',4,1,2,2021,17,81111,15000088,NULL,NULL,1),(5,NULL,'Lập trình C# căn bản',NULL,3,3,2023,4,2501,200000,NULL,NULL,1),(6,'MV2101260903','1',1,1,1,2024,0,0,1,'','',1),(7,'MV2101260906','2',1,1,2,2024,0,0,2,'','',0),(8,'MV0102260050','Lập trình C# căn bản',4,1,3,2024,0,0,200000,'','',1),(9,'MV0102260051','333',1,1,5,2024,1,2000,333,'','',1),(10,'MV0102260143','2',2,1,2,2024,0,0,2,'','',1),(11,'MV48480249','[MỚI] 2',5,NULL,1,2026,0,1000,2000,NULL,NULL,1),(12,'MV17867213','[MỚI] 444',6,NULL,1,2026,1,3000,0,NULL,NULL,1),(13,'MV70890845','666',1,NULL,1,2026,1,2000,0,NULL,NULL,1);
/*!40000 ALTER TABLE `sach` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `tacgia`
--

DROP TABLE IF EXISTS `tacgia`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `tacgia` (
  `MaTG` int NOT NULL AUTO_INCREMENT,
  `TenTG` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `NamSinh` int DEFAULT NULL,
  `QueQuan` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`MaTG`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tacgia`
--

LOCK TABLES `tacgia` WRITE;
/*!40000 ALTER TABLE `tacgia` DISABLE KEYS */;
INSERT INTO `tacgia` VALUES (1,'Nguyễn Nhật Ánh',1955,NULL),(2,'Tô Hoài',1920,NULL),(3,'Dale Carnegie',1888,NULL),(4,'Robert Kiyosaki',1947,NULL),(5,'2',NULL,NULL),(6,'ttt',NULL,NULL);
/*!40000 ALTER TABLE `tacgia` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `theloai`
--

DROP TABLE IF EXISTS `theloai`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `theloai` (
  `MaTL` int NOT NULL AUTO_INCREMENT,
  `TenTL` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`MaTL`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `theloai`
--

LOCK TABLES `theloai` WRITE;
/*!40000 ALTER TABLE `theloai` DISABLE KEYS */;
INSERT INTO `theloai` VALUES (1,'Tiểu thuyết'),(2,'Kinh tế'),(3,'Công nghệ thông tin'),(4,'Kỹ năng sống'),(5,'Truyện tranh');
/*!40000 ALTER TABLE `theloai` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-02-01 17:23:29
