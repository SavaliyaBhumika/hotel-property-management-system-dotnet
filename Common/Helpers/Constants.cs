using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Helpers
{
    public static class Constants
    {
        public const int TOKEN_EXPIRES_IN = 86400; // token expires in 1 day (values given in seconds) 

        public const string EncryptionKey = "Locl@UserPassword";
        // public const string SecretKey = "LoclPMSPortal@SecretKey";

        public const string defaultImage = "/media/svg/avatars/user.svg";
        public const string DbDateTimeFormat = "yyyy-MM-dd HH:mm:ss";
        public const string TokenRefereshSuccess = "Token Refresh successfully done.";
        public static class ErrorMessage
        {
            public static string UserDetailNotExist = "User detail not exists";
            public static string UserEmailNotExist = "Email does not exist in the system";
            public static string UserObjectSentClientIsNull = "object sent from client is null";
            public static string InvalidUserObjectSentClient = "Invalid user object sent from client";
            public static string InvalidUserObject = "Invalid User Object";
            public static string InvalidUserNameOrPassword = "Invalid username or password";
            public static string EmailIsNotVerified = "Your email is not verified. Please contact to administrator.";
            public static string AccountIsNotActivated = "Your account is not activated. Please contact to administrator.";
            public static string UserEmailNotGiven = "Please enter email";
            public static string UserIDNotGiven = "UserID not found";
            public static string PropertyIDRequired = "PropertyID is not found";


        }
        public static class CommonErrorMessage
        {
            public static string SomethingWentWrongInsideAction = "Something went wrong inside {0} action : {1}";
            public static string InternalServerError = "Internal Server Error";
            public static string NoRecordsFound = "No records found";
            public static string RecordDeleteSuccess = "Record deleted successfully.";
            public static string UserDetailNotFound = "User detail not found";
            public static string InvalidRequest = "Invalid client request";
            public const string RecordMessage = "Record Found.";
            public const string RecordSave = "Record Save Successfully Done.";
            public const string RecordDelete = "Record Delete Successfully Done.";
            public const string RecordUpdate = "Record Update Successfully Done.";
            public const string ConfirmPasswordNotMatch = "ConfirmPassword does not match.";
            public const string CopyRoom = "Room Copied Successfully Done.";
            public const string RoleCheckUnAuthorize = "You are not authorized to access this page.";
            public const string NoShowMessage = "Record No Show Successfully Done.";
            public const string NonArrivalMessage = "Record Non Arrival Successfully Done.";
        }
        public static class CompanyMessage
        {
            public static string CompanyUpdateSuccess = "Company Updated Successfully Done.";

        }
        public static class AttributeMessage
        {
            public static string AttributeUpdateSuccess = "Attribute Detail Updated Successfully Done.";
            public static string AttributeInsertSuccess = "Attribute Save Successfully Done.";
            public static string AttributeDeleteSuccess = "Attribute Delete Successfully Done.";
        }
        public static class CancellationPolicyMessage
        {
            public static string CancellationPolicyUpdateSuccess = "CancellationPolicy Detail Updated Successfully Done.";
            public static string CancellationPolicyInsertSuccess = "CancellationPolicy Save Successfully Done.";
            public static string CancellationPolicyDeleteSuccess = "CancellationPolicy Delete Successfully Done.";
        }
        public static class CategoryMessage
        {
            public static string CategoryUpdateSuccess = "Category Detail Updated Successfully Done.";
            public static string CategoryInsertSuccess = "Category Save Successfully Done.";
            public static string CategoryDeleteSuccess = "Category Delete Successfully Done.";
        }
        public static class EmployeeMessage
        {
            public static string EmployeeUpdateSuccess = "Employee Detail Updated Successfully Done.";
            public static string EmployeeInsertSuccess = "Employee Save Successfully Done.";
            public static string EmployeeDeleteSuccess = "Employee Delete Successfully Done.";
        }
        public static class RateCardMessage
        {
            public static string RateCardUpdateSuccess = "Rate Card Updated Successfully Done.";
            public static string RateCardInsertSuccess = "Rate Card Save Successfully Done.";
            public static string RateCardDeleteSuccess = "Rate Card Delete Successfully Done.";
        }

        public static class UserMessage
        {
            public static string UserUpdateSuccess = "User Detail Updated Successfully Done.";
            public static string UserInsertSuccess = "User Save Successfully Done.";
            public static string UserDeleteSuccess = "User Delete Successfully Done.";
            public static string UserBlockedSuccess = "User Blocked Successfully Done.";
            public static string UserActiveSuccess = "User Active Successfully Done.";

        }

        public static class UserRoleMessage
        {
            public static string UserRoleUpdateSuccess = "User Role Detail Updated Successfully Done.";
            public static string UserRoleInsertSuccess = "User Role Save Successfully Done.";
            public static string UserRoleDeleteSuccess = "User Role Delete Successfully Done.";
            public static string UserRoleBlockedSuccess = "User Role Blocked Successfully Done.";
            public static string UserRoleActiveSuccess = "User Role Active Successfully Done.";
        }

        public static class RoleMessage
        {
            public static string RoleIDRequired = "RoleID is required.";
            public static string RoleUpdateSuccess = "Role Detail Updated Successfully Done.";
            public static string RoleInsertSuccess = "Role Detail Save Successfully Done.";
            public static string RoleDeleteSuccess = "Role Delete Successfully Done.";
            public static string RoleBlockedSuccess = "Role Blocked Successfully Done.";
            public static string RoleActiveSuccess = "Role Active Successfully Done.";
        }

        public static class ItemMessage
        {
            public static string ItemIDRequired = "ItemID is required.";
            public static string ItemUpdateSuccess = "Item Detail Updated Successfully Done.";
            public static string ItemInsertSuccess = "Item Detail Save Successfully Done.";
            public static string ItemDeleteSuccess = "Item Delete Successfully Done.";
            public static string ItemBlockedSuccess = "Item Blocked Successfully Done.";
            public static string ItemActiveSuccess = "Item Active Successfully Done.";
        }


        public static class GeneralDataList
        {
            public static List<string> Gender { get; set; } = new List<string> { "Male", "Female" };
            public static List<string> BloodGroup { get; set; } = new List<string> { "A+", "B+", "AB+", "O+", "A-", "B-", "AB-", "O-" };
            public static List<string> MaritalStatus { get; set; } = new List<string> { "Single", "Married" };
            public static List<string> RomanNumber { get; set; } = new List<string> { "I", "II", "III", "IV", "V", "VI", "VII", "VIII","IX","X","XI","XII","XIII" };
            public static List<string> FrequencyTypeList { get; set; } = new List<string> { "Daily", "Monthly" };
        }
        public static class PropertyMessage
        {
            public static string PropertyUpdateSuccess = "Property Updated Successfully Done.";
            public static string PropertyInsertSuccess = "Property Save Successfully Done.";
            public static string PropertyDeleteSuccess = "Property  Delete Successfully Done.";
            public static string PropertyNotFound = "Property  Not Found.";
        }

        public static class CompanyConfigurationMessage
        {
            public static string CompanyConfigurationUpdateSuccess = "Company Configuration Updated Successfully Done.";
            public static string CompanyConfigurationInsertSuccess = "Company Configuration Save Successfully Done.";
            public static string CompanyConfigurationDeleteSuccess = "Company Configuration Delete Successfully Done.";
            public static string CompanyConfigurationNotFound = "Company Configuration Not Found.";
            public static string CompanyConfigurationDataFetch = "Company Configuration Fetch Successfully.";
        }
        public static class RoomType
        {
            public static string RoomTypeUpdateSuccess = "Room Type Updated Successfully Done.";
            public static string RoomTypeInsertSuccess = "Room Type Save Successfully Done.";
            public static string RoomTypeDeleteSuccess = "Room Type Delete Successfully Done.";
            public static string RoomTypeNotFound = "Room Type Not Found.";
            public static string RoomTypeDataFetch = "Room Type Fetch Successfully.";
        }
        public static class Document
        {
            public static string DocumentUpdateSuccess = "Document Updated Successfully Done.";
            public static string ImageUpdateSuccess = "Image Uploade Successfully Done.";
            public static string DocumentInsertSuccess = "Document Save Successfully Done.";
            public static string DocumentDeleteSuccess = "Document Delete Successfully Done.";
            public static string DocumentNotFound = "Document Not Found.";
            public static string DocumentDataFetch = "Document Fetch Successfully.";
        }

        public static class MenuName
        {
            public const string Company = "Company";
            public const string CompanyConfig = "Company Config";
            public const string PropertySetUp = "Property SetUp";
            public const string InfillSetUp = "Infill SetUp";
            public const string EMailConfig = "EMail Config";
            public const string EMailTemplate = "EMail Template SetUp";
            public const string DepartmentSetUp = "Department SetUp";
            public const string EmployeeSetUp = "Employee SetUp";
            public const string RoleSetUp = "Role SetUp";
            public const string UserSetUp = "User SetUp";
            public const string SOPSetUp = "SOP SetUp";
            public const string ScriptSetUp = "Script SetUp";
            public const string PolicySetUp = "Policy SetUp";
            public const string MemberManagement = "Member Management";
            public const string FloorSetUp = "Block / Floor SetUp";
            public const string ReservationConfig = "Reservation Config";
            public const string LatePaymentPolicy = "Late Payment Policy";
            public const string CancellationPolicy = "Cancellation Policy";
            public const string Dashboard = "Dashboard";
            public const string Reservation = "Reservation";
            public const string CloseCounter = "Close Counter";
            public const string DayEnd = "Day End";
            public const string AminitiesSetUp = "Aminities SetUp";
            public const string RoomTypeSetUp = "RoomType SetUp";
            public const string RoomSetUp = "Room SetUp";
            public const string ControlNumberSetUp = "Control Number SetUp";
            public const string DiscountSetUp = "Discount SetUp";
            public const string DepositSetUp = "Deposit SetUp";
            public const string ServiceSetUp = "Service SetUp";
            public const string Statestics = "Statestics";
            public const string Enquiry = "Enquiry";
            public const string NewReservation = "New Reservation";
            public const string AssignRoom = "Assign Room";
            public const string AmendReservation = "Amend Reservation";
            public const string CaneclReservation = "Cancel Reservation";
            public const string ReservationList = "Reservation List";
            public const string PackageSetUp = "Package SetUp";
            public const string ServicePackageSetUp = "Service Package SetUp";
            public const string MemberList = "Member List";
            public const string Folio = "Folio";
            public const string ExtendStay = "Extend Stay";
            public const string ChangeRoom = "Change Room";
            public const string CheckOutRequest = "CheckOut Request";
            public const string RentReceipt = "Rent Receipt";
            public const string PaymentReceipt = "Payment Receipt";
            public const string LocationSetUp = "Location SetUp";
            public const string ItemCategorySetUp = "Item Category SetUp";
            public const string ItemSetUp = "Item SetUp";
            public const string CheckIn = "Check-In";
            public const string RateSetUp = "Rate SetUp";
            public const string CheckOut = "Check-Out";
            public const string RoomRentRevenue = "Room Rent Revenue";
            public const string VacantRoomList = "Vacant Room List";
            public const string CancellationReport = "Cancellation Report";
            public const string DailyCollectionReport = "Daily Collection Report";
            public const string AdjustmentReport = "Adjustment Report";
            public const string ReservationSetUp = "Reservation SetUp";
            public const string ArrivalList = "Arrival List";
            public const string Deposit = "Deposit";
            public const string WalkIn = "WalkIn";
            public const string GRCForm = "GRC Form";
            public const string DepartureList = "Departure List";
            public const string SetUp = "SetUp";
            public const string RateCardSetUp = "Rate Card SetUp";
            public const string Frontdesk = "Frontdesk";
            public const string MoveRoom = "Move Room";
            public const string ExtendReservation = "Extend Reservation";
            public const string CanelReservation = "Canel Reservation";
            public const string VoidTransaction = "Void Transaction";
            public const string OverrideTransaction = "Override Transaction";
            public const string DiscountTransaction = "Discount Transaction";
            public const string OpenCounter = "Open Counter";
            public const string DepositTransaction = "Deposit Transaction";
            //Housekeeping
            public const string CollectLaundry = "Collect Laundry";
            public const string DashboardHousekeeping = "Dashboard";
            public const string Expense = "Expense";
            public const string GuestLaundry = "Guest Laundry";
            public const string HKPTeam = "HKP Team";
            public const string Housekeeper = "Housekeeper";
            public const string Inventory = "Inventory";
            public const string LostFound= "Lost & Found";
            public const string MaintenanceComplain = "Maintenance Complain";
            public const string PurchaseRequestNote = "Purchase Request Note";
            public const string Reports = "Reports";
            public const string RoomLaundry = "Room Laundry";
            public const string Schedule = "Schedule";
            public const string ServiceSupport = "Service & Support";
            public const string Vendor = "Vendor(s)";
           // end  //Housekeeping
        }
        public static class ModuleName
        {
            public const string Frontdesk = "Frontdesk";
            public const string PropertyAdmin = "Property Admin";
            public const string InvestorRelation = "Investor Relation";
            public const string CompanyAdmin = "Company Admin";
            public const string Backoffice = "Backoffice";
            public const string Housekeeping = "Housekeeping";
            public const string Sales = "Sales";
            public const string MIS = "MIS";
            public const string UserAccessRight = "User Access Right";
        }
        public static class ActionType
        {
            public const string Create = "CREATE";
            public const string View = "VIEW";
            public const string Delete = "DELETE";
            public const string Update = "UPDATE";
            public const string Export = "EXPORT";
            public const string CreateUpdate = "CREATE/UPDATE";
        }

        public static string[] DocumentExtension = new string[] { ".pdf", ".jpg", ".jpeg", ".png", ".gif", ".tiff" };

        public static string[] MemberDocumentTitle = new string[] { "Aadhar Card", "Driving License", "Employment Card" };

        public static string[] StatisticReportList = new string[] { "Collection Summary","Collection Detail" ,"Deposit Ledger", "Rent collection","Tax collection", "Occupancy Report", "Income Report", "Collection Report Ledger Wise" };
        //public static string[] StatisticReportList = new string[] { "Deposit Refund","Daily Collection", "Daily Income", "Deposit Ledger", "Deposit List", "Monthly Collection", "Monthly Income", "Room Monthly Chart", "Room Reservation Chart By Room" };
        public static string[] BedList = new string[] { "Vacant", "Beds", "Blocked" };

        public static string[] MemberCommentTerm = new string[] { "Doorman", "Bellman", "Frontdesk", "Housekeeping", "Food & Beverages", "Restaurant", "Hotel View", "Interior", "Room Amenities" };

        public static string[] MemberStatusTerm = new string[] { "Bad", "Average", "Good", "Outstanding" };
        public static string[] MonthList = new string[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" };

        public static class AmazonS3Message
        {
            public const string FileDoesNotExists = "File does not exists.";
            public const string FileAlreadyExists = "File already exists.";
            public const string FolderCreatedSuccess = "Folder created successfully.";
            public const string FileUploadedSuccess = "File uploaded successfully.";
            public const string FileDeletedSuccess = "File deleted successfully.";
        }
    }

}
