using System.ComponentModel;

namespace Common.Helpers
{
    public class Enums
    {
        public enum MethodType
        {
            [Description("POST")]
            Post,

            [Description("GET")]
            Get,
            [Description("PUT")]
            Put,
        }

        public enum ImageAssociationType
        {
            [Description("ROOM")]
            Room,

            [Description("ROOMTYPE")]
            RoomType,
        }

        public enum AccountAPIRequest
        {
            [Description("api/v1/Account/Login")]
            Login,

            [Description("api/v1/Account/ReGenerateToken")]
            ReGenerateToken,
        }

        public enum PropertAPIRequest
        {
            [Description("api/v1/Property/GetPropertyList")]
            GetPropertyList,

            [Description("api/v1/Property/GetPropertyByID")]
            GetPropertyByID,

            [Description("api/v1/Property/UpdateProperty")]
            UpdateProperty,
        }

        public enum CompanyAPIRequest
        {
            [Description("api/v1/Company/GetCompanyById?CompanyID={0}")]
            GetCompanyById,
        }

        public enum BackOfficeReportAPIRequest
        {
            [Description("api/v1/BackOfficeReport/AccountLedgerReportDDL")]
            AccountLedgerReportDDL,

            [Description("api/v1/BackOfficeReport/AccountLedgerReport")]
            AccountLedgerReport,
        }
        public enum CompanyConfigAPIRequest
        {
            [Description("api/v1/Companyconfig/GetCompanyconfigById?CompanyID={0}")]
            GetCompanyConfigById,
        }

        public enum AddressAPIRequest
        {
            [Description("api/v1/Address/GetAddressByID")]
            GetAddressByID,   // user in company and property id

            [Description("api/v1/Address/GetCompanyAddressByID")]
            GetCompanyAddressByID,   // user in company and property id


            [Description("api/v1/Address/UpdateAddress")]
            UpdateAddress

        }

        public enum DocumentAPIRequest
        {
            [Description("api/v1/Document/GetDocumentByID")]
            GetDocumentByID,   // user in company and property id

            [Description("api/v1/Document/UpdateDocument")]
            UpdateDocument,   // user in company and property id
        }
        public enum EmailTemplateAPIRequest
        {
            [Description("api/v1/EmailTemplate/GetEmailTemplateByID")]
            GetEmailTemplateByID,   // user in company and property id
        }

        public enum EmailConfigAPIRequest
        {
            [Description("api/v1/EmailConfig/GetEmailConfigList")]
            GetEmailConfigList,   // user in company and property id

            [Description("api/v1/EmailConfig/GetEmailConfigByID")]
            GetEmailConfigByID,   // user in company and property id
        }

        public enum FloorAPIRequest
        {
            [Description("api/v1/Floor/GetFloorByID")]
            GetFloorByID,   // user in company and property id

            [Description("api/v1/Floor/GetFloorList")]
            GetFloorList,   // user in company and property id
        }

        public enum WingAPIRequest
        {
            [Description("api/v1/Wing/GetWingByID")]
            GetWingByID,   // user in company and property id

        }
        public enum reservationconfigAPIRequest
        {
            [Description("api/v1/ReservationConfig/GetReservationConfig")]
            GetReservationConfig,   // user in company and property id

            [Description("api/v1/ReservationConfig/GetReservationConfigById")]
            GetReservationConfigById,   // user in company and property id

        }

        public enum RightsAPIRequest
        {
            [Description("api/v1/Rights/GetRightsList")]
            GetRightsList,

            [Description("api/v1/Rights/GetRightsByID")]
            GetRightsByID,

            [Description("api/v1/Rights/GetModuleList?CompanyID={0}")]
            GetModuleList,

            [Description("api/v1/Rights/GetMenuList?CompanyID={0}&ModuleName={1}")]
            GetMenuList,

            [Description("api/v1/Rights/GetAssignRoleRightsByID")]
            GetAssignRoleRightsByID,

            [Description("api/v1/Rights/GetPropertyrightList?UserID={0}")]
            GetPropertyrightList,

        }

        public enum CategoryAPIRequest
        {
            [Description("api/v1/Category/GetCategoryList")]
            GetCategoryList,   // user in company and property id

            [Description("api/v1/Category/GetCategoryByID")]
            GetCategoryByID,   // user in company and property id
        }
        public enum TransactionAPIRequest
        {
            [Description("api/v1/TransactionPoint/GetTransactionPointList")]
            GetTransactionList,   // user in company and property id
        }

        public enum AssociationTypeTerm
        {
            [Description("PROPERTY")]
            PROPERTY,
            [Description("COMPANY")]
            COMPANY,
            [Description("CONTACT")]
            CONTACT,
            [Description("ADDRESS")]
            ADDRESS,
            [Description("DOCUMENT")]
            DOCUMENT,
            [Description("EMPLOYEE")]
            EMPLOYEE,
            [Description("ROOMTYPE")]
            ROOMTYPE,
            [Description("ITEM")]
            ITEM,
            [Description("MEMBER")]
            MEMBER,

        }

        public enum RoomTypeAPIRequest
        {
            [Description("api/v1/RoomType/GetRoomTypeByID")]
            GetRoomTypeByID,   // user in company and property id

            [Description("api/v1/RoomType/GetRoomTypeList")]
            GetRoomTypeList,   // user in company and property id

            [Description("api/v1/RoomType/GetRoomTypeListDDL")]
            GetRoomTypeListDDL,

        }

        public enum RoomAPIRequest
        {
            [Description("api/v1/Room/GetRoomCreateAllList")]
            GetRoomCreateAllList,   // user in company and property id

            [Description("api/v1/Room/GetRoomList")]
            GetRoomList,   // user in company and property id

            [Description("api/v1/Room/GetBedList?RoomID={0}")]
            GetBedList,   // user in company and property id

            [Description("api/v1/Room/GetAllVacantRoom")]
            GetAllVacantRoom,   // user in company and property id

        }

        public enum ContactAPIRequest
        {
            [Description("api/v1/Contact/GetContactByID")]
            GetContactByID,   // user in company and property id

        }

        public enum ProjectTermAPIRrquest
        {
            [Description("api/v1/ProjectTerm/GetProjectTermList")]
            GetProjectTermList,
            [Description("api/v1/ProjectTerm/GetProjectTermDDL")]
            GetProjectTermDDL,
            [Description("api/v1/ProjectTerm/InsertProjectTerm")]
            InsertProjectTerm,
        }

        public enum TermCategory
        {
            [Description("Property Document")]
            PropertyDocument,

            [Description("Company Document")]
            CompanyDocument,
            [Description("Employee Document")]
            EmployeeDocument,

            [Description("Business Domain")]
            BusinessDomain,

            [Description("Organization Type")]
            OrganizationType,

            [Description("Address Types")]
            AddressType,

            [Description("Time Format")]
            TimeFormat,

            [Description("Currency")]
            Currency,

            [Description("Date Format")]
            DateFormat,

            [Description("Employee Designation")]
            EmployeeDesignation,

            [Description("Employement Type")]
            EmployementType,

            [Description("User Type")]
            UserType,

            [Description("Floor")]
            Floor,

            [Description("Wing")]
            Wing,

            [Description("Mapping")]
            Mapping,
            [Description("MapAttributeName_Term")]
            MapAttributeName_Term,
            [Description("MapFeatureName_Term")]
            MapFeatureName_Term,
            [Description("DiscountMapping")]
            DiscountMapping,
            [Description("Discount_Type_Term")]
            Discount_Type_Term,
            [Description("DiscountTransType_Term ")]
            DiscountTransType_Term,

            [Description("Category Type")]
            CategoryType,

            [Description("Map-RoomTypes")]
            MapRoomTypes,
            [Description("Bed Type")]
            BedType,
            [Description("Locations")]
            Locations,
            [Description("Map LocationPoint")]
            MapTransPointName,

            [Description("MapDepositName_Term")]
            MapDepositName_Term,

            [Description("DepositType_Term")]
            DepositType_Term,

            [Description("Module Name")]
            ModuleName,
            [Description("Unit of Measurement")]
            UOM,
            [Description("Item Type")]
            ItemType,

            [Description("DefaultMOP_Term")]
            DefaultMOP_Term,

            [Description("Map Rate Name")]
            MapRateName_Term,

            [Description("Stay Type")]
            StayType_Term,


            [Description("Map Item Name")]
            MapItemName,
            [Description("Member Preferences")]
            MemberPreferences,

            [Description("Lost Found Item")]
            LostFoundItem,
        }



        public enum StatusTerm
        {
            [Description("Active")]
            Active,

            [Description("Block")]
            Block,
        }


        public enum AddressTypeTerm
        {
            [Description("Registered Address")]
            RegisterAddress,

            [Description("Billing Address")]
            BillingAddress,
            [Description("Permenant Address")]
            PermenantAddress,

            [Description("Office Address")]
            OfficeAddress,

            [Description("Present Address")]
            PresentAddress,

            [Description("Shipping Address")]
            ShippingAddress,

        }

        public enum ProjectTermControllerAPIRrquest
        {
            [Description("api/v1/ProjectTerm/GetProjectTermByID")]
            GetProjectTermByID,

            [Description("api/v1/ProjectTerm/UpdateProjectTerm")]
            UpdateProjectTerm,
        }
        public enum DepartmentAPIRequest
        {
            [Description("api/v1/Department/GetDepartmentByID")]
            GetDepartmentByID,
            [Description("api/v1/Department/GetDepartmentList")]
            GetDepartmentList,
        }
        public enum CommonAPIRequest
        {
            [Description("api/v1/Common/UpdateStatusTerm")]
            UpdateStatusTerm,

            [Description("api/v1/Common/ChangePassword")]
            ChangePassword,
        }
        public enum EmployeeAPIRequest
        {
            [Description("api/v1/Employee/GetEmployeeList")]
            GetEmployeeList,

            [Description("api/v1/Employee/GetEmployeeByID")]
            GetEmployeeByID,

            [Description("api/v1/Employee/InsertEmployee")]
            InsertEmployee,

            [Description("api/v1/Employee/DeleteEmployee")]
            UpdateEmployee,

            [Description("api/v1/Employee/DeleteEmployee")]
            DeleteEmployee,
        }

        public enum RateCardAPIRequest
        {
            [Description("api/v1/RateCard/GetRateCardList")]
            GetRateCardList,

            [Description("api/v1/RateCard/GetRateCardByID")]
            GetRateCardByID,

            [Description("api/v1/RateCard/InsertRateCard")]
            InsertRateCard,

            [Description("api/v1/RateCard/UpdateRateCard")]
            UpdateRateCard,

            [Description("api/v1/RateCard/DeleteRateCard")]
            DeleteRateCard,

            [Description("api/v1/RateCard/GetRateCardListDDL")]
            GetRateCardListDDL,
        }

        public enum RateCardDetailAPIRequest
        {
            [Description("api/v1/RateCardDetail/GetRateCardDetailList")]
            GetRateCardDetailList,

            [Description("api/v1/RateCardDetail/GetRateCardDetailByID")]
            GetRateCardDetailByID,

            [Description("api/v1/RateCardDetail/InsertRateCardDetail")]
            InsertRateCardDetail,

            [Description("api/v1/RateCardDetail/UpdateRateCardDetail")]
            UpdateRateCardDetail,

            [Description("api/v1/RateCardDetail/DeleteRateCardDetail")]
            DeleteRateCardDetail,
        }

        public enum RateServiceAPIRequest
        {
            [Description("api/v1/RateService/GetRateServiceList")]
            GetRateServiceList,

            [Description("api/v1/RateService/GetRateServiceByID")]
            GetRateServiceByID,

            [Description("api/v1/RateService/InsertRateService")]
            InsertRateService,

            [Description("api/v1/RateService/UpdateRateService")]
            UpdateRateService,

            [Description("api/v1/RateService/DeleteRateService")]
            DeleteRateService,
        }

        public enum RoleAPIRequest
        {
            [Description("api/v1/Role/GetRoleList")]
            GetRoleList,
            [Description("api/v1/Role/GetRoleByID")]
            GetRoleByID
        }
        public enum UserAPIRequest
        {
            [Description("api/v1/User/GetUserList")]
            GetUserList,
            [Description("api/v1/User/InsertUser")]
            InsertUser,
            [Description("api/v1/User/UpdateUser")]
            UpdateUser,
            [Description("api/v1/User/DeleteUser")]
            DeleteUser,
            [Description("api/v1/User/GetUserByID")]
            GetUserByID,
            [Description("api/v1/User/GetUserAccessRightList")]
            GetUserAccessRightList,
            [Description("api/v1/User/GetUserListDDL")]
            GetUserListDDL,
        }
        public enum AmenitiesAPIRequest
        {
            [Description("api/v1/Attribute/GetAttributeByID")]
            GetAttributeByID,   // user in company and property id

            [Description("api/v1/Feature/GetFeatureByID")]
            GetFeatureByID,   // user in company and property id
        }

        public enum AttributeAPIRequest
        {
            [Description("api/v1/Attribute/GetAttributeList")]
            GetAttributeList,
        }

        public enum UserRoleAPIRequest
        {
            [Description("api/v1/UserRole/GetUserRoleByID")]
            GetUserRoleByID,

            [Description("api/v1/UserRole/GetUserRoleList")]
            GetUserRoleList,
        }

        public enum DiscountAPIRequest
        {
            [Description("api/v1/Discount/GetDiscountByID")]
            GetDiscountByID,   // user in company and property id

            [Description("api/v1/Discount/GetDiscountListDDL")]
            GetDiscountListDDL,
        }

        public enum AccAccountAPIRequest
        {
            [Description("api/v1/Account/GetAccountList")]
            GetAccountList,   // user in company and property id
            [Description("api/v1/Folio/GetAccountListForFolio")]
            GetAccountListForFolio,   // user in company and property id
        }
        public enum TicketAPIRequest
        {
            [Description("api/v1/Ticket/GetHKPTicketByID")]
            GetHKPTicketByID,
        }

        public enum FolioAPIRequest
        {
            [Description("api/v1/Folio/GetFolioByID")]
            GetFolioByID,
            [Description("api/v1/Folio/GetFolioBookDetail?bookID={0}")]
            GetFolioBookDetail,
            [Description("api/v1/Folio/PrintFolioStatement")]
            PrintFolioStatement,   // user in company and property id
            [Description("api/v1/Folio/GetFolioDetail")]
            GetFolioDetail,   // user in company and property id
            [Description("api/v1/Folio/FolioInvoiceList")]
            FolioInvoiceList,   // user in company and property id
        }
        public enum FrontDeskReportAPIRequest
        {
            [Description("api/v1/FrontDeskReport/DailyCollectionReport")]
            DailyCollectionReport,
            [Description("api/v1/FrontDeskReport/DetailLedgerReport")]
            DetailLedgerReport,
            [Description("api/v1/FrontDeskReport/DailyIncomeReport")]
            DailyIncomeReport,
            [Description("api/v1/FrontDeskReport/MonthlyCollectionReport")]
            MonthlyCollectionReport,
            [Description("api/v1/FrontDeskReport/MonthlyIncomeReport")]
            MonthlyIncomeReport,
            [Description("api/v1/FrontDeskReport/RoomReservetionByRoomReport")]
            RoomReservetionByRoomReport,
            [Description("api/v1/FrontDeskReport/ReservetionStatusSummaryReport")]
            ReservetionStatusSummaryReport,
            [Description("api/v1/FrontDeskReport/DepositLedgerReport")]
            DepositLedgerReport,
            [Description("api/v1/FrontDeskReport/DepositAllListReport")]
            DepositAllListReport,
            [Description("api/v1/FrontDeskReport/RoomMonthlyChartReport")]
            RoomMonthlyChartReport,
            [Description("api/v1/FrontDeskReport/ReservationChartbyRoomReport")]
            ReservationChartbyRoomReport,
            [Description("api/v1/FrontDeskReport/RentCollectionReport")]
            RentCollectionReport,
            [Description("api/v1/FrontDeskReport/TaxCollectionReport")]
            TaxCollectionReport,
            [Description("api/v1/FrontDeskReport/DepositRefundReport")]
            DepositRefundReport,
            [Description("api/v1/FrontDeskReport/OccupancyChartReport")]
            OccupancyChartReport,
            [Description("api/v1/FrontDeskReport/IncomeReport")]
            IncomeReport,
            [Description("api/v1/FrontDeskReport/MonthlyCollectionDetailReport")]
            MonthlyCollectionDetailReport,
        }
        public enum DayEndAPIRequest
        {
            [Description("api/v1/DayEnd/GetDayEndList")]
            GetDayEndList,
            [Description("api/v1/DayEnd/DayEndHistory")]
            DayEndHistory,
        }
        public enum AccountListAPIRequest
        {
            [Description("api/v1/Account/GetAccountListForAccount")]
            GetAccountListForAccount,   // Account List
        }
        public enum AccountDataByIDAPIRequest
        {
            [Description("api/v1/Account/GetAccountDataByID")]
            GetAccountDataByID,   // Account Data
        }
        public enum SubAccountDataByIDAPIRequest
        {
            [Description("api/v1/Account/GetSubAccountDataByID")]
            GetSubAccountDataByID,   // Account Data
        }
        public enum AccountTaxDataByIDAPIRequest
        {
            [Description("api/v1/Account/GetAccountTaxDataByID")]
            GetAccountTaxDataByID,   // Account Data
        }
        public enum AccountGroups
        {
            [Description("DEPOSIT")]
            DEPOSIT,

        }
        public enum Rights
        {
            [Description("ModuleName_Term")]
            ModuleName_Term,
            [Description("MenuName")]
            MenuName,

        }
        public enum DepositAPIRequest
        {
            [Description("api/v1/Deposit/GetDepositByID")]
            GetDepositByID,   // user in company and property id

            [Description("api/v1/Deposit/GetDepositListDDL")]
            GetDepositList,   // user in company and property id
        }
        public enum TransactionPointAPIRequest
        {
            [Description("api/v1/TransactionPoint/GetTransactionPointByID")]
            GetTransactionPointByID,   // user in company and property id
        }
        public enum SOPAPIRequest
        {
            [Description("api/v1/SOP/GetSOPGetById")]
            SOPByID,   // user in company and property id
        }




        public enum ItemAPIRequest
        {
            [Description("api/v1/Item/GetItemListDDL")]
            GetItemList,

            [Description("api/v1/Item/InsertItem")]
            InsertItem,

            [Description("api/v1/Item/UpdateItem")]
            UpdateItem,

            [Description("api/v1/Item/GetItemByID")]
            GetItemByID,

            [Description("api/v1/Item/DeleteItem")]
            DeleteItem,
        }
        public enum CancellationPolicyAPIRequest
        {
            [Description("api/v1/CancellationPolicy/GetCancellationPolicyByID")]
            GetCancellationPolicyByID,   // user in company and property id

        }

        public enum LatePaymentPolicyAPIRequest
        {
            [Description("api/v1/LatePaymentPolicy/GetLatePaymentPolicyByID")]
            GetLatePaymentPolicyByID,   // user in company and property id

        }
        public enum CategoryLocationAPIRequest
        {
            [Description("api/v1/CategoryLocation/GetCategoryLocationList")]
            GetCategoryLocationList,

            [Description("api/v1/CategoryLocation/InsertCategoryLocation")]
            InsertCategoryLocation,
        }
        public enum AccountPurposeTerm
        {
            [Description("ROOM SERVICE CHARGE")]
            RoomServiceCharge,

            [Description("MOP")]
            MOP,
            [Description("RECEIVABLE")]
            RECEIVABLE,
            [Description("TAX")]
            TAX,
            [Description("DEPOSIT")]
            DEPOSIT,
            [Description("PAYABLE")]
            PAYABLE,
            [Description("SOCK ASSET")]
            SockAsset,
            [Description("OENING BALANCE")]
            OriginalBalance,
            [Description("ADJUSTMENT")]
            ADJUSTMENT,
        }

        public enum ItemCategoryAPIRrquest
        {
            [Description("api/v1/ItemCategory/GetItemCategoryList")]
            GetItemCategoryList
        }

        public enum ItemTaxJoinAPIRequest
        {
            [Description("api/v1/ItemTaxJoin/ItemTaxJoin_GetList")]
            ItemTaxJoin_GetList,

            [Description("api/v1/ItemTaxJoin/InsertItemTax")]
            InsertItemTax,
            [Description("api/v1/ItemTaxJoin/UpdateItemTaxJoin")]
            UpdateItemTaxJoin,


            [Description("api/v1/Address/DeleteItemTaxJoin")]
            DeleteItemTaxJoin

        }



        public enum OperationTypeTerm
        {
            [Description("INSERT")]
            INSERT,
            [Description("UPDATE")]
            UPDATE,
            [Description("DELETE")]
            DELETE,
            [Description("SELECT")]
            SELECT,

        }

        public enum ModuleName
        {
            [Description("Frontdesk")]
            Frontdesk,
            [Description("Property Admin")]
            PropertyAdmin,
            [Description("Investor Relation")]
            InvestorRelation,
            [Description("Company Admin")]
            CompanyAdmin,
            [Description("Backoffice")]
            Backoffice,
            [Description("Housekeeping")]
            Housekeeping,
            [Description("Sales")]
            Sales,
            [Description("MIS")]
            MIS,
        }
        public enum Menuname
        {
            [Description("Company")]
            Company,
            [Description("Company Config")]
            CompanyConfig,
            [Description("Property SetUp")]
            PropertySetUp,
            [Description("Infill SetUp")]
            InfillSetUp,
            [Description("EMail Config")]
            EMailConfig,
            [Description("EMail Template SetUp")]
            EMailTemplate,
            [Description("Department SetUp")]
            DepartmentSetUp,
            [Description("Employee SetUp")]
            EmployeeSetUp,
            [Description("Role SetUp")]
            RoleSetUp,
            [Description("User SetUp")]
            UserSetUp,
            [Description("SOP SetUp")]
            SOPSetUp,
            [Description("Script SetUp")]
            ScriptSetUp,
            [Description("Policy SetUp")]
            PolicySetUp,
            [Description("Member Management")]
            MemberManagement,
            [Description("Block / Floor SetUp")]
            FloorSetUp,
            [Description("Reservation Config")]
            ReservationConfig,
            [Description("Late Payment Policy")]
            LatePaymentPolicy,
            [Description("Cancellation Policy")]
            CancellationPolicy,
            [Description("Dashboard")]
            Dashboard,
            [Description("Reservation")]
            Reservation,
            [Description("Close Counter")]
            CloseCounter,
            [Description("Day End")]
            DayEnd,
            [Description("Aminities SetUp")]
            AminitiesSetUp,
            [Description("RoomType SetUp")]
            RoomTypeSetUp,
            [Description("Room SetUp")]
            RoomSetUp,
            [Description("Control Number SetUp")]
            ControlNumberSetUp,
            [Description("Discount SetUp")]
            DiscountSetUp,
            [Description("Deposit SetUp")]
            DepositSetUp,
            [Description("Service SetUp")]
            ServiceSetUp,
            [Description("Statestics")]
            Statestics,
            [Description("Enquiry")]
            Enquiry,
            [Description("New Reservation")]
            NewReservation,
            [Description("Assign Room")]
            AssignRoom,
            [Description("Amend Reservation")]
            AmendReservation,
            [Description("Canecl Reservation")]
            CaneclReservation,
            [Description("Reservation List")]
            ReservationList,
            [Description("Package SetUp")]
            PackageSetUp,
            [Description("Service Package SetUp")]
            ServicePackageSetUp,
            [Description("Member List")]
            MemberList,
            [Description("Folio")]
            Folio,
            [Description("Extend Stay")]
            ExtendStay,
            [Description("Change Room")]
            ChangeRoom,
            [Description("CheckOut Request")]
            CheckOutRequest,
            [Description("Rent Receipt")]
            RentReceipt,
            [Description("Payment Receipt")]
            PaymentReceipt,
            [Description("Location SetUp")]
            LocationSetUp,
            [Description("Item Category SetUp")]
            ItemCategorySetUp,
            [Description("Item SetUp")]
            ItemSetUp,
            [Description("Check-In")]
            CheckIn,
            [Description("Rate SetUp")]
            RateSetUp,
            [Description("Check-Out")]
            CheckOut,
            [Description("Room Rent Revenue")]
            RoomRentRevenue,
            [Description("Vacant Room List")]
            VacantRoomList,
            [Description("Cancellation Report")]
            CancellationReport,
            [Description("Daily Collection Report")]
            DailyCollectionReport,
            [Description("Adjustment Report")]
            AdjustmentReport,
            [Description("Reservation SetUp")]
            ReservationSetUp,
            [Description("Arrival List")]
            ArrivalList,
            [Description("Deposit")]
            Deposit,
            [Description("WalkIn")]
            WalkIn,
            [Description("GRC Form")]
            GRCForm,
            [Description("Departure List")]
            DepartureList,
            [Description("SetUp")]
            SetUp,
            [Description("Rate Card SetUp")]
            RateCardSetUp,
        }

        public enum ReservationAPIRequest
        {
            [Description("api/v1/Reservation/GetReservationList")]
            GetReservationList,

            [Description("api/v1/Reservation/GetReservationAllDetailsByID")]
            GetReservationAllDetailsByID,

            [Description("api/v1/Reservation/GetReservationEnquiryAllDetailsByID")]
            GetReservationEnquiryAllDetailsByID,

            [Description("api/v1/Reservation/GetByID")]
            GetByID,

            [Description("api/v1/Reservation/GetCheckOutReservationData")]
            GetCheckOutReservationData,
        }

        public enum MemberAPIRequest
        {
            [Description("api/v1/Member/GetMemberDetailsByID")]
            GetMemberDetailsByID,

            [Description("api/v1/Member/GetByID")]
            GetByID,

            [Description("api/v1/Member/GetMemberDocumentByID")]
            GetMemberDocumentByID,

            [Description("api/v1/Member/GetReservatioNoList")]
            GetReservatioNoList,

            [Description("api/v1/Member/GetCommentByID")]
            GetCommentByID,

            [Description("api/v1/Member/MemberHistoryList")]
            MemberHistoryList,

            [Description("api/v1/Member/PrintCheckInMember?resMemberId={0}")]
            PrintCheckInMember,

            [Description("api/v1/Member/GetMemberDocumentByID")]
            GetPrintMemberDocumentByID,

            [Description("api/v1/Member/GetBlockRoomDetailsByID")]
            GetBlockRoomDetailsByID,

            [Description("api/v1/Member/GetReservationNoticeList")]
            GetReservationNoticeList,

            [Description("api/v1/Member/CheckInMemberList")]
            CheckInMemberList,

            [Description("api/v1/Member/GetNoticeDetailsByID")]
            GetNoticeDetailsByID,

        }

        public enum MemberBankDetailAPIRequest
        {
            [Description("api/v1/MemBankDetail/GetByID")]
            GetByID
        }

        public enum WidgetAPIRequest
        {
            [Description("api/v1/Widget/GetToDaysStatusList")]
            GetToDaysStatusList,   // user in company and property id
            [Description("api/v1/Widget/GetUnPostedAcomodationChargesList")]
            GetUnPostedAcomodationChargesList,   // user in company and property id
            [Description("api/v1/Widget/GetUnPostedserviceChargesList")]
            GetUnPostedserviceChargesList,   // user in company and property id
        }

        public enum CounterAPIRequest
        {
            [Description("api/v1/Counter/GetAllAvailableCounters")]
            GetAllAvailableCounters,
            [Description("api/v1/Counter/GetAllOpenCounters")]
            GetAllOpenCounters,
            [Description("api/v1/Counter/GetCloseCountersDetail")]
            GetCloseCountersDetail,
            [Description("api/v1/Counter/GetCloseCountersDetailByType")]
            GetCloseCountersDetailByType,
            [Description("api/v1/Counter/GetCloseCountersDetailReport")]
            GetCloseCountersDetailReport,
            [Description("api/v1/Counter/CloseCountersHistory")]
            CloseCountersHistory,
            [Description("api/v1/Counter/CloseCountersSummary?counterCloseId={0}")]
            CloseCountersSummary,
        }

        public enum hkpsectionsAPIRequest
        {
            [Description("api/v1/hkpsections/GethkpsectionsDropdown")]
            GethkpsectionsDropdown,

            [Description("api/v1/hkpsections/GethkpsectionsGetbyid")]
            GethkpsectionsGetbyid,

            [Description("api/v1/hkpsections/GethkpsectionroommappingDropdown")]
            GethkpsectionroommappingDropdown,
        }

        public enum hkpManageHousekeepingAPIRequest
        {
            [Description("api/v1/Wing/GetWingList")]
            GetWingList,

            [Description("api/v1/RoomType/GetRoomTypeList")]
            GetRoomTypeList,

            [Description("api/v1/Housekeeping/GetHousekeepingList")]
            GetHousekeepingList,

        }

        public enum ReservationTransactionAPIRequest
        {
            [Description("api/v1/ReservationTransaction/GetCancelReservationCharges")]
            GetCancelReservationCharges,

            [Description("api/v1/ReservationTransaction/CalculateCheckInPayment")]
            CalculateCheckInPayment,
        }

        public enum Monthscount
        {
            [Description("1A")]
            OneA = 1,
            [Description("2A")]
            TwoA = 2,
            [Description("3A")]
            ThreeA = 3,
            [Description("4A")]
            ForA = 4,
            [Description("5A")]
            FivA = 5,
            [Description("6A")]
            SixA = 6,
            [Description("7A")]
            SevanA = 7,
            [Description("8A")]
            EightA = 8,
            [Description("9A")]
            NineA = 9,
            [Description("10A")]
            TenA = 10,
            [Description("11A")]
            ElevenA = 11,
            [Description("12A")]
            TwelveA = 12,
        }

        public enum HkpWidgetAPIRequest
        {
            [Description("api/v1/HkpWidget/GetaccountVendorsList")]
            GetaccountVendorsList,

            [Description("api/v1/HkpWidget/GetByMiscExpenseBillId")]
            GetByMiscExpenseBillId,
        }

        public enum VendorAPIRequest
        {
            [Description("api/v1/Vendor/GetPayableAcctByID")]
            GetPayableAcctByID,

            [Description("api/v1/Vendor/GetVendorsDetailsByID")]
            GetVendorsDetailsByID,
        }

        public enum NoticeTypeTerm
        {
            [Description("Extension")]
            Extension,
            [Description("Checkout")]
            Checkout,
            [Description("MoveRoom")]
            MoveRoom
        }

        public enum PurchasereAPIRequest
        {
            [Description("api/v1/Purchaserenots/GetByPurchaserenotsGetById")]
            GetByPurchaserenotsGetById,
        }

        public enum LostFoundAPIRequest
        {
            [Description("api/v1/LostFound/GetLostFoundDetailsByID")]
            GetLostFoundDetailsByID,
        }
        public enum PurchaseorderAPIRequest
        {
            [Description("api/v1/Purchaseorder/GetByPurchaseorderGetById")]
            GetByPurchaseorderGetById,
            [Description("api/v1/Purchaseorder/GetPurchaseorderList")]
            GetPurchaseorderList,
        }
        public enum WarehouseAPIRequest
        {
            [Description("api/v1/Warehouse/GetWarehouseGetById")]
            GetWarehouseGetById,
            [Description("api/v1/Warehouse/GetWarehouseList")]
            GetWarehouseList,
            [Description("api/v1/Warehouse/GetlocationsGetById")]
            GetlocationsGetById,
        }


        public enum LaundryAPIRequest
        {
            [Description("api/v1/Laundry/GetLaundryItemList")]
            GetLaundryItemList
        }

        public enum FrontDeskReportApiRequest
        {
            [Description("api/v1/FrontDeskReport/GetAllListforDepositLedger?startDate={0}&endDate={1}")]
            GetAllListforDepositLedger,   // user in company and property id
        }

    }
}
