/*
USE `locl_company`;
*/
 
/*Create the table*/  

CREATE TABLE `pro_rateservices` (
  `RateServiceID` char(38) NOT NULL,
  `RateID` char(38) DEFAULT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `ItemID` char(38) DEFAULT NULL,
  `ItemAmt` decimal(10,2) DEFAULT NULL,
  `GSTAmt` decimal(10,2) DEFAULT NULL,
  `Qty` int DEFAULT NULL,
  `TotalAmt` decimal(10,2) DEFAULT NULL,
  `ServiceFrequencyType_Term` varchar(45) DEFAULT 'Monthly' COMMENT 'Monthly\nDaily\n',
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `OrderNo` int DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `CreatedBy` char(38) DEFAULT NULL,
  `CreatedOn` datetime DEFAULT NULL,
  `PostingFrequencyType_Term` varchar(27) DEFAULT 'Monthly' COMMENT 'Monthly\nDaily\n',
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  PRIMARY KEY (`RateServiceID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
