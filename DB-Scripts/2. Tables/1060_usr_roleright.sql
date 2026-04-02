
/*
USE `locl_company`;
*/
 
/*Create the table*/

CREATE TABLE `usr_roleright` (
  `RoleRightID` char(38) NOT NULL,
  `RoleID` char(38) DEFAULT NULL,
  `RightID` char(38) DEFAULT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `IsView` bit(1) DEFAULT b'1',
  `IsCreate` bit(1) DEFAULT b'1',
  `IsUpdate` bit(1) DEFAULT b'1',
  `IsDelete` bit(1) DEFAULT b'1',
  `IsExport` bit(1) DEFAULT b'1',
  `UpdatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  PRIMARY KEY (`RoleRightID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;



