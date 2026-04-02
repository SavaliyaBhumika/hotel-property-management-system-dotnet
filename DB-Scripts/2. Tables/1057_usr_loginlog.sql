/*
USE `locl_company`;
*/
 
/*Create the table*/  

CREATE TABLE `usr_loginlog` (
  `LogInLogID` char(38) NOT NULL,
  `UserID` char(38) DEFAULT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `PropertyID` char(38) DEFAULT NULL,
  `CounterID` char(38) DEFAULT NULL,
  `ModuleName_Term` varchar(45) DEFAULT NULL,
  `Token` varchar(37) DEFAULT NULL,
  `CultureInfo` varchar(3270) DEFAULT NULL,
  `DeviceType_Term` varchar(45) DEFAULT 'Web' COMMENT 'Web - Chrome\nWeb - Firefox\nWeb - Edge\nMobile Web - Firefox\nMobile Web - Safari\nMobile Web - Chrome\nMobile iOS\nMobile Android\n',
  `LogInDate` datetime DEFAULT NULL,
  `LogOutTime` datetime DEFAULT NULL,
  `IsAutoLogOut` bit(1) DEFAULT b'0',
  `SeqNo` bigint NOT NULL AUTO_INCREMENT,
  `DeviceInfoID` char(38) DEFAULT NULL,
  PRIMARY KEY (`LogInLogID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
