
/*
USE `locl_company`;
*/
 
/*Create the table*/

CREATE TABLE `usr_role` (
  `RoleID` char(38) NOT NULL,
  `UserType_Term` varchar(27) DEFAULT 'Employee' COMMENT 'Employee\nMember\n',
  `RoleType_Term` varchar(27) DEFAULT 'Frontdesk' COMMENT 'Super Admin\nCompany Admin\nProperty Admin\nFrontdesk\nHousekeeping\nBack Office \nIT Support\n',
  `CompanyID` char(38) DEFAULT NULL,
  `IsDafault` bit(1) DEFAULT b'0',
  `RoleCode` varchar(7) DEFAULT NULL,
  `RoleName` varchar(121) DEFAULT NULL,
  `RoleDetail` varchar(3270) DEFAULT NULL,
  `CreatedOn` datetime DEFAULT NULL,
  `CreatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `OrderNo` int DEFAULT NULL,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` varchar(45) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  PRIMARY KEY (`RoleID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
