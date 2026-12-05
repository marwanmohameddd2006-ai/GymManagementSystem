namespace GymManagementSystem.ViewModels.PlanViewModel
{
    public class PlanViewModel
    {

        public int Id { get; set; }
        public string Name { get; set; } = default!;


        public string Description { get; set; } = default!;

        public int DurationDayes { get; set; }

        public decimal Price { get; set; }
        public bool IsActive { get; set; }
    }
}
