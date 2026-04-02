/*
USE `locl_company`;
*/


/*Create the table*/  
 CREATE TABLE `mst_contacts` (
  `ContactID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `AssociationID` char(38) DEFAULT NULL,
  `AssociationType_Tern` varchar(37) DEFAULT NULL,
  `ContactName` varchar(121) DEFAULT NULL,
  `EMail` varchar(121) DEFAULT NULL,
  `Phone1` varchar(13) DEFAULT NULL,
  `ExtensionNo` varchar(5) DEFAULT NULL,
  `MobileNo` varchar(13) DEFAULT NULL,
  `DesignationType_Term` varchar(37) DEFAULT NULL,
  `RelationType_Term` varchar(37) DEFAULT 'Father' COMMENT 'Father\nMother\nHusband\nWife\nSon\nDaughter\nReference\n',
  `Signatory` varchar(321) DEFAULT NULL,
  `OrderNo` int DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `CreatedOn` datetime DEFAULT NULL,
  `CreatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `Status_Term` varchar(37) DEFAULT 'Verified' COMMENT 'Verified\nNot Verified\nPending\n',
  `DepartmentName` varchar(45) DEFAULT NULL,
  `ContactAddressID` char(38) DEFAULT NULL,
  `PermanentAddressID` char(38) DEFAULT NULL,
  PRIMARY KEY (`ContactID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

