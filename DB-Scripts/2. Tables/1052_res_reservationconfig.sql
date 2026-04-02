
/*
USE `locl_company`;
*/
 
/*Create the table*/  

CREATE TABLE `res_reservationconfig` (
  `ResConfigID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `IsAllowedOverBooking` bit(1) DEFAULT b'1',
  `IsAllowedMoveRoom` bit(1) DEFAULT b'1',
  `IsAutoPostFirstChargeAtCheckIn` bit(1) DEFAULT b'1',
  `DefaultRateID` char(38) DEFAULT NULL,
  `DefaultRoomTypeID` char(38) DEFAULT NULL,
  `DefaultMOP_Term` varchar(17) DEFAULT 'Card' COMMENT 'Cash\nCard\nBank\nPaytm\nGPay',
  `CheckInTime` time DEFAULT NULL,
  `CheckOutTime` time DEFAULT NULL,
  `AutoRemindProvisionalBooking` int DEFAULT NULL,
  `AutoRemindUnConfirmedReservation` int DEFAULT NULL,
  `AutoRemindWaitingReservationOnRoomAvailable` int DEFAULT NULL,
  `IsAllowToAssignRoomToUnConfirmedReservation` bit(1) DEFAULT b'0',
  `IsGuestBankInformationRequired` bit(1) DEFAULT b'1',
  `IsAssignRoomOnReservation` bit(1) DEFAULT b'0',
  `IsShowDepositCompulsoryOnCheckIn` bit(1) DEFAULT b'1',
  `IsGuestIdentityCompulsoryOnCheckIn` bit(1) DEFAULT b'1',
  `IsWarnOnOverBooking` bit(1) DEFAULT b'1',
  `IsLatePaymentChargeApply` bit(1) DEFAULT b'1',
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  PRIMARY KEY (`ResConfigID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
