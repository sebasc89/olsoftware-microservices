namespace User.Domain.Entities
{
    public class UserRole
    {
        public Guid UserId { get; set; }
        public int RoleId { get; set; }
        public DateTime AssignedAt { get; set; }
        public string AssignedBy { get; set; }

        public virtual User User { get; set; }
        public virtual Role Role { get; set; }

        public UserRole()
        {
            AssignedAt = DateTime.UtcNow;
        }
    }
}
