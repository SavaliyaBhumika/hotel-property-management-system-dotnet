/*
USE `locl_company`;
*/
 
/*Create the table*/  

CREATE TABLE `pro_roomtypes` (
  `RoomTypeID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `RoomTypeName` varchar(61) DEFAULT NULL,
  `MapRoomTypeName_Term` varchar(61) DEFAULT NULL,
  `RoomTypeDetail` varchar(3170) DEFAULT NULL,
  `Thumbnail` varchar(261) DEFAULT NULL,
  `Stats_Term` varchar(37) DEFAULT 'Active' COMMENT 'Active\nBlock\n',
  `RackRate` decimal(10,2) DEFAULT NULL,
  `CreditLimit` decimal(10,2) DEFAULT NULL,
  `NoOfBeds` int DEFAULT NULL,
  `SBArea` int DEFAULT NULL,
  `CarpetArea` int DEFAULT NULL,
  `TotalRooms` int DEFAULT NULL,
  `TotalBeds` int DEFAULT NULL,
  `IsAvailableOnIRS` bit(1) DEFAULT b'1',
  `IsOverBookingAllowed` bit(1) DEFAULT b'1',
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `CreatedOn` datetime DEFAULT NULL,
  `CreatedBy` char(38) DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `OrderNo` int DEFAULT NULL,
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `TotalDeposit` decimal(10,2) DEFAULT NULL,
  `NoOfAdults` int DEFAULT NULL,
  `BedType_Term` varchar(27) DEFAULT 'Single Bed' COMMENT 'Single Bed\nKing Size Bed\nDouble Size Bed',
  PRIMARY KEY (`RoomTypeID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
