using System;

namespace DBconnection.Model.ViewModel
{
    public class ActionLogVM : PaginationModel
    {
        public string ActionLogID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string UserID { get; set; }
        public string AssociationID { get; set; }
        public string AssociationType_Term { get; set; }
        public string OperationType_Term { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string APIName { get; set; }
        public string MethodName { get; set; }

        public string PageURL { get; set; }
        public string EntityName { get; set; }
        public string OldJSON { get; set; }
        public string NewJSON { get; set; }
        public int SeqNo { get; set; }
        public string Narration { get; set; }


    }
}