/*
USE `locl_company`;
*/
 
/*Create the table*/  

CREATE TABLE `pro_ratecarddetail` (
  `RateDetailID` char(38) NOT NULL,
  `RateID` char(38) DEFAULT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `AssociationID` char(38) DEFAULT NULL,
  `AssociationType_Term` varchar(27) DEFAULT 'Room Type' COMMENT 'Room Type\nRoom\nBed',
  `RackRate` decimal(10,2) DEFAULT NULL,
  `DepositAmt` decimal(10,2) DEFAULT NULL,
  `ExtraServiceAmt` decimal(10,2) DEFAULT NULL,
  `FoodAmt` decimal(10,2) DEFAULT NULL,
  `TotalAmt` decimal(10,2) DEFAULT NULL,
  `RackRateGST` decimal(10,2) DEFAULT NULL,
  `ExtraServiceGST` decimal(10,2) DEFAULT NULL,
  `FoodChargeGST` decimal(10,2) DEFAULT NULL,
  `OrderNo` int DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  PRIMARY KEY (`RateDetailID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
