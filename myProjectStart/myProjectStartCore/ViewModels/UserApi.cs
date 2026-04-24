namespace myProjectStartCore.ViewModels
{
    public class UserApi
    {
        public string UserID { get; set; } = string.Empty;
        public string UserCompleteName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string UserSurname { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string UserPhone { get; set; } = string.Empty;
        public string UserMobile { get; set; } = string.Empty;
        public string EmployeeJobDescription { get; set; } = string.Empty;
        public string UserGenreID { get; set; } = string.Empty;
        public string UserCDC { get; set; } = string.Empty;
        public string CompanyID { get; set; } = string.Empty;
        public string CompanyDescr { get; set; } = string.Empty;
        public string DepartmentID { get; set; } = string.Empty;
        public string LocationDescr { get; set; } = string.Empty;
        public string DepartmentDescr { get; set; } = string.Empty;
        public string LanguageID { get; set; } = string.Empty;
        public int UserTypeID { get; set; }
        public string ManagerID { get; set; } = string.Empty;
        public string UserNotes { get; set; } = string.Empty;
        public string InforLNUser { get; set; } = string.Empty;
        public string Office365ID { get; set; } = string.Empty;
        public DateTime? UserHiringDate { get; set; }
        public DateTime? UserDueDate { get; set; }
        public string SupplierInforCode { get; set; } = string.Empty;
        public string Inserted { get; set; } = string.Empty;
        public string InsertedBy { get; set; } = string.Empty;
        public string Modified { get; set; } = string.Empty;
        public string ModifiedBy { get; set; } = string.Empty;
        public string DateFormat { get; set; } = string.Empty;
        public bool TimeAMPM { get; set; }
        public string NumberDecimalSeparator { get; set; } = string.Empty;
        public string NumberGroupSeparator { get; set; } = string.Empty;
    }
}
