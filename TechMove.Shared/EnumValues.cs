namespace TechMove.Shared
{
    public class EnumValues
    {
        public enum ContractStatus
        {
            Draft = 0,
            Active = 1,
            Expired = 2,
            OnHold = 3,
            Terminated = 4
        }

        public enum ServiceLevel
        {
            Standard = 0,
            Express = 1,
            Priority = 2,
            SameDay = 3
        }

        public enum RequestStatus
        {
            Pending = 0,
            Approved = 1,
            InProgress = 2,
            Completed = 3,
            Cancelled = 4
        }

        public enum UserRoles
        {
            Admin = 0,
            Client = 1
        }
    }
}
