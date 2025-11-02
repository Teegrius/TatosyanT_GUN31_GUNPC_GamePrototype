namespace GamePrototype.Items.EconomicItems
{
    public class Grindstone : EconomicItem
    {
        public int RepairAmount { get; private set; }

        public Grindstone(string name, int repairAmount) : base(name)
        {
            RepairAmount = repairAmount;
        }
    }
}
