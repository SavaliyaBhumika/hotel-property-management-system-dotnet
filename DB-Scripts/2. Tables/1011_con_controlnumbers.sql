/*
USE `locl_company`;
*/


/*Create the table*/ 

CREATE TABLE `con_controlnumbers` (
  `ControlNumberID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `IdentityName` varchar(45) DEFAULT NULL,
  `PreFix` varchar(3) DEFAULT NULL,
  `Numbers` int DEFAULT NULL,
  `PostFix` varchar(3) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `IsActive` bit(1) DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  PRIMARY KEY (`ControlNumberID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
