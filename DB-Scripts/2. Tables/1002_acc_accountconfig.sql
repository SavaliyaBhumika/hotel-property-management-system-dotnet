/*
USE `locl_company`;
*/


/*Create the table*/ 

CREATE TABLE `acc_accountconfig` (
  `AcctConfigID` char(38) NOT NULL,
  `CompanyID` char(38) DEFAULT NULL,
  `IsBillRequiredBeforePayOut` bit(1) DEFAULT b'1',
  `IsUpdateStockOnReceiveGoods` bit(1) DEFAULT b'1',
  `IsUpdateStockOnIssue` bit(1) DEFAULT b'1',
  `IsPartialPaymentAllowed` bit(1) DEFAULT b'1',
  `IsPostingDoneAtTimeOfNightAudit` bit(1) DEFAULT b'0',
  `IsRealTimePosting` bit(1) DEFAULT b'1',
  `IsAutoGenerateAccountCode` bit(1) DEFAULT b'0',
  `IsAutoGenerateItemCode` bit(1) DEFAULT b'1',
  `IsAutoGenerateCorporateCode` bit(1) DEFAULT b'1',
  `IsAutoGenerateMemberCode` bit(1) DEFAULT b'1',
  `IsAutoGenerateVendorCode` bit(1) DEFAULT b'1',
  `FinancialYearID` char(38) DEFAULT NULL,
  `DefailtCurrency_Term` varchar(5) DEFAULT '₹' COMMENT '₹\n$',
  `IsShowTAXBreakUpOnInvoice` bit(1) DEFAULT b'1',
  `IsCounterCompulsoryOnAllBooking` bit(1) DEFAULT b'0',
  `IsCounterCompulsoryOnPayment` bit(1) DEFAULT b'1',
  `IsExclusiveTAX` bit(1) DEFAULT b'1',
  `IsSynch` bit(1) DEFAULT b'0',
  `SynchOn` datetime DEFAULT NULL,
  `UpdatedOn` datetime DEFAULT NULL,
  `UpdatedBy` char(38) DEFAULT NULL,
  `SeqNo` int NOT NULL AUTO_INCREMENT,
  PRIMARY KEY (`AcctConfigID`),
  UNIQUE KEY `SeqNo_UNIQUE` (`SeqNo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
