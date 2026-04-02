/*
USE `locl_company`;
*/


/*Create the table*/ 
CREATE TABLE `mst_companyconfig` (
  `CompanyID` char(38) NOT NULL,
  `DateFormat_Tern` varchar(45) DEFAULT 'DD-MM-YY',
  `TimeFormat_Term` varchar(37) DEFAULT '%h %i %p',
  `Currency_Term` varchar(7) DEFAULT '₹',
  `CompanyEMailID` char(38) DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `UpdateOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `mst_CompanyConfigcol` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`CompanyID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
