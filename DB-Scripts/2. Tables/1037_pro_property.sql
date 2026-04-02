/*
USE `locl_company`;
*/
 
/*Create the table*/  


CREATE TABLE `pro_property` (
  `PropertyID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `PropertyCode` varchar(10) DEFAULT NULL,
  `PropertyName` varchar(67) DEFAULT NULL,
  `DisplayName` varchar(67) DEFAULT NULL,
  `AddressID` char(38) DEFAULT NULL,
  `PrimaryContactID` char(38) DEFAULT NULL,
  `PhoneNo1` varchar(13) DEFAULT NULL,
  `PhoneNo2` varchar(13) DEFAULT NULL,
  `MobileNo` varchar(13) DEFAULT NULL,
  `EMail` varchar(61) DEFAULT NULL,
  `URL` varchar(121) DEFAULT NULL,
  `PropertyPageURL` varchar(321) DEFAULT NULL,
  `CreatedOn` datetime DEFAULT NULL,
  `CreatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `Status_Term` varchar(37) DEFAULT 'Approved' COMMENT 'Approved\nRejected\nUnder Review\nDocument Under Review\nDocument Verified\n',
  `Logo` varchar(321) DEFAULT NULL,
  `IsDocumentVarified` bit(1) DEFAULT b'0',
  `VarifiedBy` char(38) DEFAULT NULL,
  `VarifiedOn` datetime DEFAULT NULL,
  `SBArea` int DEFAULT NULL,
  `CarpedArea` int DEFAULT NULL,
  `TotalRooms` int DEFAULT NULL,
  `TotalBeds` int DEFAULT NULL,
  `TotalOccupancy` int DEFAULT NULL,
  `TotalADR` decimal(10,2) DEFAULT NULL,
  `Thumbnail` varchar(321) DEFAULT NULL,
  `ActivatedOn` datetime DEFAULT NULL,
  `ActivatedBy` char(38) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `Updatelog` timestamp(6) NULL DEFAULT NULL,
  `DBConnectionID` char(38) DEFAULT NULL,
  `DBName` varchar(37) DEFAULT NULL,
  `OrderNo` int DEFAULT NULL,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  PRIMARY KEY (`PropertyID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
