/*
USE `locl_company`;
*/
 
/*Create the table*/  

CREATE TABLE `pro_rooms` (
  `RoomID` char(38) NOT NULL,
  `RoomTypeID` char(38) DEFAULT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  `RoomNo` varchar(7) DEFAULT NULL,
  `RefRoomID` char(38) DEFAULT NULL,
  `WingID` char(38) DEFAULT NULL,
  `FloorID` char(38) DEFAULT NULL,
  `BedType_Term` varchar(27) DEFAULT 'Single Bed' COMMENT 'Single Bed\nDouble Bed\nKingsize Bed\n',
  `SBArea` int DEFAULT NULL,
  `CarpetArea` int DEFAULT NULL,
  `LocationDetail` varchar(327) DEFAULT NULL,
  `Thumbnail` varchar(261) DEFAULT NULL,
  `CurrentStatus_Term` varchar(37) DEFAULT 'Vacant' COMMENT 'Vacant\nOccupied\nBlock\n',
  `Status_Term` varchar(37) DEFAULT 'Active' COMMENT 'Active\nBlock\n',
  `OrderNo` int DEFAULT NULL,
  `KeyNo` varchar(67) DEFAULT NULL,
  `ExtensionNo` varchar(56) DEFAULT NULL,
  `MaxAdults` int DEFAULT '1',
  `MaxChilds` int DEFAULT '0',
  `HKPSectionID` char(38) DEFAULT NULL,
  `MinimalHKPDays_Term` varchar(45) DEFAULT NULL,
  `FullHKPDays_Term` varchar(45) DEFAULT NULL,
  `DataLog1` varchar(45) DEFAULT NULL,
  `DataLog2` varchar(45) DEFAULT NULL,
  `InvestorID` char(38) DEFAULT NULL,
  `IsSynch` bit(1) DEFAULT b'1',
  `SynchOn` datetime DEFAULT NULL,
  `PropertyRegistrationID` char(38) DEFAULT NULL,
  `RegistrationNo` varchar(45) DEFAULT NULL,
  `IsAvailableOnIRS` bit(1) DEFAULT b'1',
  `IsActive` bit(1) DEFAULT b'1',
  `UpdateLog` timestamp(6) NULL DEFAULT NULL,
  `CreatedBy` int DEFAULT NULL,
  `CreatedOn` datetime DEFAULT NULL,
  `UpdatedBy` int DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  PRIMARY KEY (`RoomID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

