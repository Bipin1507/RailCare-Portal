namespace RailCare.Web.Models.Enums
{
    public enum ComplaintPriority
    {
        Low = 1,
        Medium = 2,
        High = 3,
        Emergency = 4
    }

    public enum ComplaintStatus
    {
        Submitted = 1,
        UnderReview = 2,
        AssignedToStaff = 3,
        InProgress = 4,
        Resolved = 5,
        Closed = 6,
        Rejected = 7
    }

    public enum Gender
    {
        Male = 1,
        Female = 2,
        Other = 3,
        PreferNotToSay = 4
    }
}
