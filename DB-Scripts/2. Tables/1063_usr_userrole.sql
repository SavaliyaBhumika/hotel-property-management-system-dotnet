
/*
USE `locl_company`;
*/
 
/*Create the table*/

CREATE TABLE `usr_userrole` (
  `UserRoleID` char(38) NOT NULL,
  `UserID` char(38) DEFAULT NULL,
  `RoleID` char(38) DEFAULT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `AssignOn` datetime DEFAULT NULL,
  `AssignBy` char(38) DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `AccessRightID` char(38) DEFAULT NULL,
  PRIMARY KEY (`UserRoleID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
