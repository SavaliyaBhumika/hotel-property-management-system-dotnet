/*
USE `locl_company`;
*/


/*Create the table*/  

CREATE TABLE `mst_discounts` (
  `DiscountID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `DiscountTitle` varchar(121) DEFAULT NULL,
  `Discount` decimal(10,2) DEFAULT NULL,
  `IsFlat` bit(1) DEFAULT b'0',
  `DiscountAppliedOn_Term` varchar(27) DEFAULT 'Accommodation' COMMENT 'Accommodation\nService Charge\n',
  `WhenToApplySOP` varchar(3270) DEFAULT NULL,
  `DiscountType_Term` varchar(57) DEFAULT 'First Night Charge' COMMENT 'First Night Charge,\nAll Night Charge,\nTotal Bill',
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `OrderNo` int DEFAULT NULL,
  PRIMARY KEY (`DiscountID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
