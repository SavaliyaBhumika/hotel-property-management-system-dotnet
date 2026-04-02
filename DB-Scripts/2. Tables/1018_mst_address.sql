/*
USE `locl_company`;
*/


/*Create the table*/  
 CREATE TABLE `mst_address` (
  `AddressID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `AddressType_Term` varchar(37) DEFAULT 'Primary Contact Address' COMMENT 'Primary Contact Address\nShipping Address\nBilling Address\nPermanent Address\nOffice Address\nRegistered Address',
  `AddressTitle` varchar(161) DEFAULT NULL,
  `Add1` varchar(320) DEFAULT NULL,
  `Add2` varchar(320) DEFAULT NULL,
  `LandMark` varchar(320) DEFAULT NULL,
  `City` varchar(67) DEFAULT NULL,
  `State` varchar(67) DEFAULT NULL,
  `Country` varchar(67) DEFAULT NULL,
  `ZipCode` varchar(13) DEFAULT NULL,
  `Phone1` varchar(13) DEFAULT NULL,
  `Lat` varchar(23) DEFAULT NULL,
  `Long` varchar(23) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT NULL,
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `OrderNo` int DEFAULT NULL,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `IsVarified` bit(1) DEFAULT b'0',
  `VarifiedBy` char(38) DEFAULT NULL,
  `VarifiedOn` datetime DEFAULT NULL,
  PRIMARY KEY (`AddressID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

