CREATE DATABASE  IF NOT EXISTS `menusdigitales` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;
USE `menusdigitales`;
-- MySQL dump 10.13  Distrib 8.0.44, for Win64 (x86_64)
--
-- Host: localhost    Database: menusdigitales
-- ------------------------------------------------------
-- Server version	8.0.44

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
-- Table structure for table `categorias`
--

DROP TABLE IF EXISTS `categorias`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `categorias` (
  `IdCategoria` int NOT NULL AUTO_INCREMENT,
  `IdMenu` int NOT NULL,
  `NombreCategoria` varchar(100) NOT NULL,
  PRIMARY KEY (`IdCategoria`),
  KEY `IdMenu` (`IdMenu`),
  CONSTRAINT `categorias_ibfk_1` FOREIGN KEY (`IdMenu`) REFERENCES `menus` (`IdMenu`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=10 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `categorias`
--

LOCK TABLES `categorias` WRITE;
/*!40000 ALTER TABLE `categorias` DISABLE KEYS */;
INSERT INTO `categorias` VALUES (1,2,'COMIDA'),(2,2,'REFRESCOS'),(3,2,'COMPLEMENTOS'),(4,3,'COMIDA'),(5,3,'REFRESCOS'),(6,3,'COMPLEMENTOS'),(7,4,'COMIDA'),(8,4,'REFRESCOS'),(9,4,'COMPLEMENTOS');
/*!40000 ALTER TABLE `categorias` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `menus`
--

DROP TABLE IF EXISTS `menus`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `menus` (
  `IdMenu` int NOT NULL AUTO_INCREMENT,
  `IdRestaurante` int NOT NULL,
  `NombreMenu` varchar(100) NOT NULL,
  `FechaCreacion` datetime DEFAULT CURRENT_TIMESTAMP,
  `Activo` tinyint(1) DEFAULT '1',
  PRIMARY KEY (`IdMenu`),
  UNIQUE KEY `IdRestaurante` (`IdRestaurante`),
  CONSTRAINT `menus_ibfk_1` FOREIGN KEY (`IdRestaurante`) REFERENCES `restaurantes` (`IdRestaurante`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `menus`
--

LOCK TABLES `menus` WRITE;
/*!40000 ALTER TABLE `menus` DISABLE KEYS */;
INSERT INTO `menus` VALUES (1,3,'Menú principal','2026-01-09 01:32:49',1),(2,4,'Menú principal','2026-01-09 01:39:13',1),(3,5,'Menú principal','2026-01-09 01:52:34',1),(4,1,'Menú principal','2026-01-09 21:02:08',1);
/*!40000 ALTER TABLE `menus` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `productos`
--

DROP TABLE IF EXISTS `productos`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `productos` (
  `IdProducto` int NOT NULL AUTO_INCREMENT,
  `IdCategoria` int NOT NULL,
  `NombreProducto` varchar(150) NOT NULL,
  `Descripcion` text,
  `Precio` decimal(10,2) NOT NULL,
  `ImagenUrl` varchar(255) DEFAULT NULL,
  PRIMARY KEY (`IdProducto`),
  KEY `IdCategoria` (`IdCategoria`),
  CONSTRAINT `productos_ibfk_1` FOREIGN KEY (`IdCategoria`) REFERENCES `categorias` (`IdCategoria`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `productos`
--

LOCK TABLES `productos` WRITE;
/*!40000 ALTER TABLE `productos` DISABLE KEYS */;
INSERT INTO `productos` VALUES (2,4,'sadas','dasd',1000.00,'https://lopezdoriga.mx/wp-content/uploads/2024/06/ilya-mashkov-qxbjur9rqi-unsplash-scaled.jpg'),(10,7,'jdjjdk','jajaj',1500.00,'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQO6e1ZwLicrrVpazrUxoDNfV4PBqt-h1aZAhMf5n4LNpvtG1ySo28GlmimxiWQfZVfkv0w4zZvCJbA9XaMSkhoHGR6T1THr3ZJEVlm-o61hw&s=10');
/*!40000 ALTER TABLE `productos` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `refresh_tokens`
--

DROP TABLE IF EXISTS `refresh_tokens`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `refresh_tokens` (
  `Id` int NOT NULL,
  `id_usuario` int NOT NULL,
  `token` varchar(500) NOT NULL,
  `expiracion` datetime NOT NULL,
  `creado` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `usado` tinyint(1) NOT NULL DEFAULT '0',
  PRIMARY KEY (`Id`),
  CONSTRAINT `idusuario` FOREIGN KEY (`Id`) REFERENCES `usuarios` (`IdUsuario`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `refresh_tokens`
--

LOCK TABLES `refresh_tokens` WRITE;
/*!40000 ALTER TABLE `refresh_tokens` DISABLE KEYS */;
/*!40000 ALTER TABLE `refresh_tokens` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `restaurantes`
--

DROP TABLE IF EXISTS `restaurantes`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `restaurantes` (
  `IdRestaurante` int NOT NULL AUTO_INCREMENT,
  `IdUsuario` int NOT NULL,
  `NombreRestaurante` varchar(150) NOT NULL,
  `Direccion` varchar(255) DEFAULT NULL,
  `Telefono` varchar(20) DEFAULT NULL,
  `UrlQR` varchar(255) DEFAULT NULL,
  PRIMARY KEY (`IdRestaurante`),
  UNIQUE KEY `UrlQR` (`UrlQR`),
  KEY `IdUsuario` (`IdUsuario`),
  CONSTRAINT `restaurantes_ibfk_1` FOREIGN KEY (`IdUsuario`) REFERENCES `usuarios` (`IdUsuario`) ON DELETE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `restaurantes`
--

LOCK TABLES `restaurantes` WRITE;
/*!40000 ALTER TABLE `restaurantes` DISABLE KEYS */;
INSERT INTO `restaurantes` VALUES (1,1,'Adrian',NULL,'9778766545','menu-uKrR81vS_MzfRCja'),(2,2,'Adrian',NULL,'8611267631','menu-U-nMaxkBdbiwk-i2'),(3,4,'Adrian',NULL,'9778766245','menu-7WYnbGERGKgCW3Ov'),(4,5,'Adrian',NULL,'8612267631','menu-AXJBP0QEfuLxGjf1'),(5,6,'Adrian',NULL,'9772766545','menu-KQgqyDz0kJQMdM4h');
/*!40000 ALTER TABLE `restaurantes` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `solicitudesregistro`
--

DROP TABLE IF EXISTS `solicitudesregistro`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `solicitudesregistro` (
  `IdSolicitud` int NOT NULL AUTO_INCREMENT,
  `NombreRestaurante` varchar(100) NOT NULL,
  `CorreoElectronico` varchar(150) NOT NULL,
  `Telefono` varchar(20) NOT NULL,
  `FechaSolicitud` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `Estado` varchar(20) NOT NULL DEFAULT 'Pendiente',
  `Observaciones` varchar(255) DEFAULT NULL,
  PRIMARY KEY (`IdSolicitud`),
  UNIQUE KEY `UQ_SolicitudesRegistro_Correo` (`CorreoElectronico`)
) ENGINE=InnoDB AUTO_INCREMENT=14 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `solicitudesregistro`
--

LOCK TABLES `solicitudesregistro` WRITE;
/*!40000 ALTER TABLE `solicitudesregistro` DISABLE KEYS */;
INSERT INTO `solicitudesregistro` VALUES (1,'Adrian','adriandzn19@gmail.com','9778766545','2026-01-06 20:34:47','Aprobada',NULL),(2,'Adrian','adriandzn99@gmail.com','8611267631','2026-01-06 21:48:14','Aprobada',NULL),(3,'Adrian','adrkjfkd@gmail.com','9873673876','2026-01-06 22:38:46','Pendiente',NULL),(4,'Fernando','adriangfx1909@gmail.com','1234567890','2026-01-06 22:48:16','Pendiente',NULL),(5,'asddsa','adriandzn11@gmail.com','1234567687','2026-01-06 22:54:03','Pendiente',NULL),(6,'dsff','adriandzn1119@gmail.com','8611267632','2026-01-06 22:56:28','Pendiente',NULL),(7,'dsfdsf','adriandzn1dsf9@gmail.com','9778766542','2026-01-06 22:57:20','Pendiente',NULL),(8,'Adrian','adriandzasdn19@gmail.com','9778766546','2026-01-06 22:58:16','Pendiente',NULL),(9,'Adrian','adriandznsdf19@gmail.com','1778766545','2026-01-07 20:10:49','Pendiente',NULL),(10,'Adrian','adriansaddzn19@gmail.com','9778726545','2026-01-07 20:23:02','Pendiente',NULL),(11,'Adrian','adriandzn191@gmail.com','9778766245','2026-01-09 01:32:15','Aprobada',NULL),(12,'Adrian','adriandzn1911@gmail.com','8612267631','2026-01-09 01:38:58','Aprobada',NULL),(13,'Adrian','adriandzn111@gmail.com','9772766545','2026-01-09 01:52:20','Aprobada',NULL);
/*!40000 ALTER TABLE `solicitudesregistro` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `usuarios`
--

DROP TABLE IF EXISTS `usuarios`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `usuarios` (
  `IdUsuario` int NOT NULL AUTO_INCREMENT,
  `Nombre` varchar(100) NOT NULL,
  `CorreoElectronico` varchar(100) NOT NULL,
  `Contraseña` varchar(255) NOT NULL,
  `Rol` enum('Administrador','Restaurante') NOT NULL,
  `FechaRegistro` datetime DEFAULT CURRENT_TIMESTAMP,
  `ImagenPerfil` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`IdUsuario`),
  UNIQUE KEY `Correo` (`CorreoElectronico`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `usuarios`
--

LOCK TABLES `usuarios` WRITE;
/*!40000 ALTER TABLE `usuarios` DISABLE KEYS */;
INSERT INTO `usuarios` VALUES (1,'aaa','adriandzn19@gmail.com','2b035ea41e0220ad3b172d65431e1d7c63b1247f3c06286399ce386d856c62a8','Restaurante','2026-01-06 21:25:39','/Images/Perfiles/1_20260111010201.png'),(2,'Adriansh','adriandzn99@gmail.com','2b035ea41e0220ad3b172d65431e1d7c63b1247f3c06286399ce386d856c62a8','Restaurante','2026-01-06 21:48:41',NULL),(3,'admin','admin@gmail.com','2b035ea41e0220ad3b172d65431e1d7c63b1247f3c06286399ce386d856c62a8','Administrador','2026-01-06 21:48:41',NULL),(4,'adriandzn19@gmail.com','adriandzn191@gmail.com','2b035ea41e0220ad3b172d65431e1d7c63b1247f3c06286399ce386d856c62a8','Restaurante','2026-01-09 01:32:49',NULL),(5,'adriannn','adriandzn1911@gmail.com','2b035ea41e0220ad3b172d65431e1d7c63b1247f3c06286399ce386d856c62a8','Restaurante','2026-01-09 01:39:13',NULL),(6,'sadsad','adriandzn111@gmail.com','2b035ea41e0220ad3b172d65431e1d7c63b1247f3c06286399ce386d856c62a8','Restaurante','2026-01-09 01:52:34',NULL);
/*!40000 ALTER TABLE `usuarios` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-01-11 15:08:08
