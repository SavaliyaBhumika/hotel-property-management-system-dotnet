/*
USE `locl_company`;
*/
 

/*Create the table*/ 

CREATE TABLE `acc_transactionpoints` (
  `TransactionPointID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `Location_Term` varchar(36) DEFAULT 'Frontdesk' COMMENT 'Frontdesk\nHousekeeping\nBackoffice\nService Area\nPOS',
  `TransactionPointName` varchar(45) DEFAULT NULL,
  `MapTransPointName_Term` varchar(45) DEFAULT NULL,
  `Detail` varchar(371) DEFAULT NULL,
  `Thumbnail` varchar(261) DEFAULT NULL,
  `IsRunByThirdpartyVendor` bit(1) DEFAULT b'0',
  `VendorID` char(38) DEFAULT NULL,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `CreatedOn` datetime DEFAULT NULL,
  `CreatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  PRIMARY KEY (`TransactionPointID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
