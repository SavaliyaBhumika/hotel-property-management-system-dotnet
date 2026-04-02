using Common.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class ActionLogModel
    {
        public String ActionLogID  { get; set; }
        public DateTime ActionDate  { get; set; }
        public String CompanyID  { get; set; }
        public String PropertyID  { get; set; }
        public String UserID  { get; set; }
        public String AssociationID  { get; set; }
        public String AssociationType_Term  { get; set; }
        public String OperationType_Term  { get; set; }
        public String PageURL { get; set; }
        public String EntityName { get; set; }
        public String OldJSON { get; set; }
        public String NewJSON { get; set; }
        public Int16 SeqNo { get; set; }
        public String Narration { get; set; }
        public String APIName { get; set; }
        public String MethodName { get; set; }
        public string UserName { get; set; }
        public string PropertyName { get; set; }
        public string DisplayUserName { get; set; }
    }
}