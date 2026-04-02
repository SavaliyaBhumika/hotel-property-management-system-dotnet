/*
USE `locl_company`;
*/


/*Create the table*/ 

CREATE TABLE `mst_company` (
  `CompanyID` char(38) NOT NULL,
  `CompanyName` varchar(160) DEFAULT NULL,
  `DisplayName` varchar(160) DEFAULT NULL,
  `CompanyCode` varchar(10) DEFAULT NULL,
  `OrganizationType_Term` varchar(61) DEFAULT 'Propritor, Partnership, Limited Liability, Private Limited',
  `BusinessDomain_Term` varchar(61) DEFAULT 'Hospitality, IT, Healthcare, Realestate',
  `PrimaryContactID` char(38) DEFAULT NULL,
  `DateOfRegistration` datetime DEFAULT NULL,
  `CompanyRegistrationNo` varchar(45) DEFAULT NULL,
  `Status_Term` varchar(37) DEFAULT 'Activated, Pending, Rejected',
  `TANNo` varchar(45) DEFAULT NULL,
  `PANNo` varchar(45) DEFAULT NULL,
  `GSTNo` varchar(45) DEFAULT NULL,
  `LUTCode` varchar(37) DEFAULT NULL,
  `HSNCode` varchar(37) DEFAULT NULL,
  `CompanyLogo` varchar(320) DEFAULT NULL,
  `Thumbnail` varchar(320) DEFAULT NULL,
  `Phone1` varchar(13) DEFAULT NULL,
  `Phone2` varchar(13) DEFAULT NULL,
  `MobileNo` varchar(13) DEFAULT NULL,
  `EMail` varchar(91) DEFAULT NULL,
  `WebURL` varchar(161) DEFAULT NULL,
  `CreatedOn` datetime DEFAULT NULL,
  `CreatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT NULL,
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `OrderNo` int DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `RegisteredAddressID` char(38) DEFAULT NULL,
  `OfficeAddressID` char(38) DEFAULT NULL,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `DBName` varchar(45) DEFAULT NULL,
  `DBConnectionID` char(38) DEFAULT NULL,
  PRIMARY KEY (`CompanyID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
