/*
USE `locl_company`;
*/
 
/*Create the table*/

CREATE TABLE `sls_corporate` (
  `CorporateID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `Code` varchar(7) DEFAULT NULL,
  `CorporateName` varchar(161) DEFAULT NULL,
  `PrimaryContactID` char(38) DEFAULT NULL,
  `DirectBillAcctID` char(38) DEFAULT NULL,
  `CreditLimit` decimal(10,2) DEFAULT NULL,
  `BillingAddressID` char(38) DEFAULT NULL,
  `GSTNo` varchar(45) DEFAULT NULL,
  `CreatedOn` datetime DEFAULT NULL,
  `CreatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `TotalBookings` int DEFAULT NULL,
  `TotalBusiness` decimal(18,2) DEFAULT NULL,
  `Status_Term` varchar(37) DEFAULT 'Active' COMMENT 'Active\nBlock',
  PRIMARY KEY (`CorporateID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
