
/*
USE `locl_company`;
*/
 
/*Create the table*/  

CREATE TABLE `usr_accessrights` (
  `AccessRightID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `FunctionName` varchar(161) DEFAULT NULL,
  `FunctionDetail` varchar(3270) DEFAULT NULL,
  `AssociatedRightID` char(38) DEFAULT NULL,
  `OrderNo` int NOT NULL AUTO_INCREMENT,
  PRIMARY KEY (`AccessRightID`),
  UNIQUE KEY `OrderNo_UNIQUE` (`OrderNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
