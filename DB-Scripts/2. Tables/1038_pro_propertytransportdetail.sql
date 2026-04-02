/*
USE `locl_company`;
*/
 
/*Create the table*/  

CREATE TABLE `pro_propertytransportdetail` (
  `TransportID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `TrasnportType_Term` varchar(27) DEFAULT 'Taxi' COMMENT 'Bus\nAir\nRailway\nTaxi\nMap\n',
  `Description` varchar(3270) DEFAULT NULL,
  `Link` varchar(230) DEFAULT NULL,
  `OrderNo` int DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `IsActive` bit(1) DEFAULT b'0',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  PRIMARY KEY (`TransportID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
