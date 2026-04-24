namespace myProjectStartCore.Data
{
    public interface IDataUpdated
    {
        string InsertedBy { get; set; }
        string ModifiedBy { get; set; }
        DateTime Inserted { get; set; }
        DateTime Modified { get; set; }
    }
}
