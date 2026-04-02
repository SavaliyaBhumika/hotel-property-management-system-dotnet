
/*
USE `locl_company`;
*/
 
/*Create the table*/  

CREATE TABLE `usr_user` (
  `UserID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `AssociationID` char(38) DEFAULT NULL,
  `AssociationType_Term` varchar(45) DEFAULT 'Employee' COMMENT 'Employee\nMember\n',
  `UserType_Term` varchar(45) DEFAULT 'Company Admin' COMMENT 'Company Admin\nProperty Admin\nFrontdesk\nHousekeeping\nBackOffice\nSales Admin\nMember\nIT Support\n',
  `EMail` varchar(61) DEFAULT NULL,
  `UserName` varchar(37) DEFAULT NULL,
  `Password` varchar(67) DEFAULT NULL,
  `MobileNo` varchar(13) DEFAULT NULL,
  `IsDefault` bit(1) DEFAULT b'0',
  `LastLoginDate` datetime DEFAULT NULL,
  `NextPasswordExpiredOn` datetime DEFAULT NULL,
  `DisplayUserName` varchar(61) DEFAULT NULL,
  `ProfileImage` varchar(321) DEFAULT NULL,
  `DefaultPropertyID` char(38) DEFAULT NULL,
  `CreatedOn` datetime DEFAULT NULL,
  `CreatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `Status_Term` varchar(27) DEFAULT 'Active' COMMENT 'Active\nBlock\n',
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  PRIMARY KEY (`UserID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
 