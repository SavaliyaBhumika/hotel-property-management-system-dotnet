using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class ReservationTransactionModel
    {
    }

    public class ReservationTransaction_AllTransactionVoidModel
    {
        public string BookID { get; set; }
        public string VoidReason { get; set; }
        public string VoidByUserID { get; set; }
        public string VoidByCounterID { get; set; }
    }

    public class ReservationTransaction_CheckEntriesInLedger
    {
        public string CompanyID { get; set; }
        public string FYID { get; set; }
    }

    public class ReservationTransaction_DepositReceived
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string PaymentAcctID { get; set; }
        public string MOPType_Term { get; set; }
        public string DepositID { get; set; }
        public string FolioID { get; set; }
        public string MemberID { get; set; }
        public string UserID { get; set; }
        public string CounterID { get; set; }
        public decimal? Amt { get; set; } = 0;
    }

    public class ReservationTransaction_DepositRefund
    {
        public string DepositBookID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string FolioID { get; set; }
        public string MemberID { get; set; }
        public string UserID { get; set; }
        public string CounterID { get; set; }
        public decimal Amt { get; set; } = 0;
        public string PaymentAcctID { get; set; }
        public string MOP_Term { get; set; }

    }

    public class ReservationTransaction_DepositTransferred
    {
        public string DepositBookID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string FolioID { get; set; }
        public string MemberID { get; set; }
        public string UserID { get; set; }
        public string CounterID { get; set; }
        public decimal Amt { get; set; } = 0;
    }

    public class ReservationTransaction_PaymentReceived
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string PaymentAcctID { get; set; }
        public string MOP_Term { get; set; }
        public string FolioID { get; set; }
        public string MemberID { get; set; }
        public string UserID { get; set; }
        public string CounterID { get; set; }
        public decimal Amt { get; set; } = 0;
        public string Payment_Note { get; set; }
        public string UserName { get; set; }
    }

    public class ReservationTransaction_PostAccommodationCharge
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string UserID { get; set; }
        public string CounterID { get; set; }
        public string ResBlockDateRateID { get; set; }
    }

    public class ReservationTransaction_PostAmountInAccount
    {
        public string JournalID { get; set; }
        public string AcctID { get; set; }
        public string PropertyID { get; set; }
        public string CompanyID { get; set; }
        public decimal? Amt { get; set; } = 0;
        public string TransType { get; set; }
        public string ItemID { get; set; }
        public string ReservationID { get; set; }
        public string BookID { get; set; }
        public int? TaxFrom { get; set; } = 0;
        public int? Qty { get; set; } = 0;
        public string TaxIDs { get; set; }
    }

    public class ReservationTransaction_PostServiceCharge
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string UserID { get; set; }
        public string CounterID { get; set; }
        public string ResServiceID { get; set; }
        public DateTime? ServiceDate { get; set; }
    }

    public class ReservationTransaction_PostTransactionDiscount
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string BkpID { get; set; }
        public decimal? DiscountPercentage { get; set; } = 0;
        public string DiscountByUserID { get; set; }
        public string DiscountCounterID { get; set; }
        public string DiscountNarration { get; set; }
    }

    public class ReservationTransaction_QuickPostInAccount
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string FolioID { get; set; }
        public string UserID { get; set; }
        public string CounterID { get; set; }
        public string PostingAcctID { get; set; }
        public decimal? Amt { get; set; } = 0;
        public decimal? TAX { get; set; } = 0;
        public string Narration { get; set; }
        public string RefBookID { get; set; }

    }

    public class ReservationTransaction_QuickPostInService
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string FolioID { get; set; }
        public string UserID { get; set; }
        public string CounterID { get; set; }
        public string ItemID { get; set; }
        public decimal? Amt { get; set; } = 0;
        public decimal? Qty { get; set; } = 0;
        public string RefBookID { get; set; }

    }


    public class ReservationTransaction_RefundPayment
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string FolioID { get; set; }
        public string MemberID { get; set; }
        public string UserID { get; set; }
        public string CounterID { get; set; }
        public decimal? Amt { get; set; } = 0;
        public string PaymentAcctID { get; set; }
        public string MOP_Term { get; set; }
    }

    public class ReservationTransaction_TransactionOverride
    {
        public string BkpID { get; set; }
        public string OverrideReason { get; set; }
        public string OverrideByUserID { get; set; }
        public string OverrideByCounterID { get; set; }
        public decimal? OverrideAmt { get; set; } = 0;
    }

    public class ReservationTransaction_TransactionVoid
    {
        public string BkpID { get; set; }
        public string UserID { get; set; }
        public string CounterID { get; set; }
        public string VoidReason { get; set; }
    }

    public class ReservationTransaction_UpdateCurrentBalance
    {
        public string AcctID { get; set; }
        public decimal? Amt { get; set; } = 0;
        public string TransType { get; set; }
    }

    public class ReservationTransaction_CalculateCheckInPayment
    {
        public string ReservationID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string FolioID { get; set; }
        public bool IsForCheckIn { get; set; }
        public DateTime CheckInDate { get; set; }

    }

    public class ReservationTransaction_GetCancelReservationCharges
    {
        public string ReservationID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
    }
}
