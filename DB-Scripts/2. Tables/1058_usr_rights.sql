
/*
USE `locl_company`;
*/
 
/*Create the table*/  

CREATE TABLE `usr_rights` (
  `RightID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `ModuleName_Term` varchar(48) DEFAULT NULL,
  `SubModuleName` varchar(68) DEFAULT NULL,
  `FormName` varchar(67) DEFAULT NULL,
  `URL` varchar(167) DEFAULT NULL,
  `MenuName` varchar(47) DEFAULT NULL,
  `MenuDetail` varchar(2370) DEFAULT NULL,
  `HelpID` char(38) DEFAULT NULL,
  `ParentRightID` char(38) DEFAULT NULL,
  `IsMenuOption` bit(1) DEFAULT b'1',
  `IsMainMenu` bit(1) DEFAULT b'0',
  `ChildOrderNo` int DEFAULT NULL,
  `LevelNo` int DEFAULT NULL,
  `MenuIcon` varchar(121) DEFAULT NULL,
  `IsPopUp` bit(1) DEFAULT b'0',
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  PRIMARY KEY (`RightID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
