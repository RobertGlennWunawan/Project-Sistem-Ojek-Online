-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Apr 29, 2025 at 04:22 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `isaerd`
--

-- --------------------------------------------------------

--
-- Table structure for table `admins`
--

CREATE TABLE `admins` (
  `username` varchar(256) NOT NULL,
  `pass` varchar(256) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

--
-- Dumping data for table `admins`
--

INSERT INTO `admins` (`username`, `pass`) VALUES
('jMokpWfoyEXInK/mWxH2XQ==', 'eShq/so2CJRKG/ThqDU+dA==');

-- --------------------------------------------------------

--
-- Table structure for table `customers`
--

CREATE TABLE `customers` (
  `email` varchar(256) NOT NULL,
  `nama` varchar(256) DEFAULT NULL,
  `alamat` varchar(256) DEFAULT NULL,
  `notelp` varchar(256) DEFAULT NULL,
  `pass` varchar(256) DEFAULT NULL,
  `saldo` varchar(256) DEFAULT NULL,
  `fotoprofil_id` int(11) NOT NULL,
  `verifikator` varchar(256) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `drivers`
--

CREATE TABLE `drivers` (
  `email` varchar(256) NOT NULL,
  `nama` varchar(256) DEFAULT NULL,
  `alamat` varchar(256) DEFAULT NULL,
  `notelp` varchar(256) DEFAULT NULL,
  `pass` varchar(256) DEFAULT NULL,
  `saldo` varchar(256) DEFAULT NULL,
  `verifikator` varchar(256) DEFAULT NULL,
  `lokasi` varchar(256) DEFAULT NULL,
  `platnomor` varchar(256) DEFAULT NULL,
  `fotoprofil_id` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `fotoprofil`
--

CREATE TABLE `fotoprofil` (
  `id` int(11) NOT NULL,
  `foto` varchar(45) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

--
-- Dumping data for table `fotoprofil`
--

INSERT INTO `fotoprofil` (`id`, `foto`) VALUES
(1, 'athlete.png'),
(2, 'author.png'),
(3, 'man.png'),
(4, 'winner.png'),
(5, 'woman.png');

-- --------------------------------------------------------

--
-- Table structure for table `pesanans`
--

CREATE TABLE `pesanans` (
  `kode_booking` varchar(256) NOT NULL,
  `users_email` varchar(256) NOT NULL,
  `drivers_email` varchar(256) DEFAULT NULL,
  `waktu_mulai` datetime DEFAULT NULL,
  `waktu_selesai` datetime DEFAULT NULL,
  `lokasi_awal` varchar(256) DEFAULT NULL,
  `lokasi_tujuan` varchar(256) DEFAULT NULL,
  `harga` varchar(256) DEFAULT NULL,
  `status` enum('menunggu driver','diterima','perjalanan','selesai','ditolak') DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

--
-- Indexes for dumped tables
--

--
-- Indexes for table `admins`
--
ALTER TABLE `admins`
  ADD PRIMARY KEY (`username`);

--
-- Indexes for table `customers`
--
ALTER TABLE `customers`
  ADD PRIMARY KEY (`email`),
  ADD KEY `fk_customers_fotoprofil1_idx` (`fotoprofil_id`),
  ADD KEY `fk_customers_admins1_idx` (`verifikator`);

--
-- Indexes for table `drivers`
--
ALTER TABLE `drivers`
  ADD PRIMARY KEY (`email`),
  ADD KEY `fk_drivers_admins1_idx` (`verifikator`),
  ADD KEY `fk_drivers_fotoprofil1_idx` (`fotoprofil_id`);

--
-- Indexes for table `fotoprofil`
--
ALTER TABLE `fotoprofil`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `pesanans`
--
ALTER TABLE `pesanans`
  ADD PRIMARY KEY (`kode_booking`),
  ADD KEY `fk_users_drivers_drivers1_idx` (`drivers_email`),
  ADD KEY `fk_users_drivers_users_idx` (`users_email`);

--
-- Constraints for dumped tables
--

--
-- Constraints for table `customers`
--
ALTER TABLE `customers`
  ADD CONSTRAINT `fk_customers_admins1` FOREIGN KEY (`verifikator`) REFERENCES `admins` (`username`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  ADD CONSTRAINT `fk_customers_fotoprofil1` FOREIGN KEY (`fotoprofil_id`) REFERENCES `fotoprofil` (`id`) ON DELETE NO ACTION ON UPDATE NO ACTION;

--
-- Constraints for table `drivers`
--
ALTER TABLE `drivers`
  ADD CONSTRAINT `fk_drivers_admins1` FOREIGN KEY (`verifikator`) REFERENCES `admins` (`username`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  ADD CONSTRAINT `fk_drivers_fotoprofil1` FOREIGN KEY (`fotoprofil_id`) REFERENCES `fotoprofil` (`id`) ON DELETE NO ACTION ON UPDATE NO ACTION;

--
-- Constraints for table `pesanans`
--
ALTER TABLE `pesanans`
  ADD CONSTRAINT `fk_users_drivers_drivers1` FOREIGN KEY (`drivers_email`) REFERENCES `drivers` (`email`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  ADD CONSTRAINT `fk_users_drivers_users` FOREIGN KEY (`users_email`) REFERENCES `customers` (`email`) ON DELETE NO ACTION ON UPDATE NO ACTION;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
