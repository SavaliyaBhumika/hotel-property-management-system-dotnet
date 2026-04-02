/*
USE `locl_company`;
*/
 
/*Create the table*/  
  
CREATE TABLE `pro_discounts` (
  `DiscountID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `DiscountCode` varchar(3) DEFAULT NULL,
  `DiscountName` varchar(37) DEFAULT NULL,
  `MapDiscountName_Term` varchar(37) DEFAULT NULL,
  `DiscountDetail` varchar(327) DEFAULT NULL,
  `DiscountType_Term` varchar(37) DEFAULT 'Entire Stay' COMMENT 'Entire Stay\nFirst Charge\n',
  `IsAccommodationOnly` bit(1) DEFAULT b'0',
  `DiscountAmount` decimal(10,2) DEFAULT NULL,
  `IsDiscountFlat` bit(1) DEFAULT b'0',
  `CreatedOn` datetime DEFAULT NULL,
  `CreatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `OrderNo` int DEFAULT NULL,
  `DiscountTransType_Term` varchar(37) DEFAULT 'Accommodation' COMMENT 'Accommodation\nFood Charges\nService Charges\nMisc Item',
  PRIMARY KEY (`DiscountID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
