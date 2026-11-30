namespace GymManagementSystem.Entities
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CraetedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
