
namespace ElementoDetails.Shared.Models
{
    internal class WorkProgram
    {
        public string Name { get; set; }
        public int Price { get; set; }
        public float TimeNeededToComplete { get; set; }

        public WorkProgram(string name, int price, float timeNeededToComplete)
        {
            TimeNeededToComplete = timeNeededToComplete;
            Price = price;
            Name = name;
        }
    }
}
