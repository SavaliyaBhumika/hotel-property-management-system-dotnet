/*
USE `locl_company`;
*/
 
/*Create the table*/  

CREATE TABLE `pro_roomtypedeposit` (
  `RoomTypeID` char(38) NOT NULL,
  `DepositID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `DepositAmt` decimal(10,2) DEFAULT NULL,
  `IsDepositAmtFlat` bit(1) DEFAULT b'0',
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `OrderNo` int DEFAULT NULL,
  `IsActive` bit(1) DEFAULT b'1',
  `UpdatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  PRIMARY KEY (`RoomTypeID`,`DepositID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
