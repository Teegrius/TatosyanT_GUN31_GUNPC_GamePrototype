namespace GamePrototype.Items.EconomicItems
{
    public class HealthPotion : EconomicItem
    {
        public int HealAmount { get; private set; }

        public HealthPotion(string name, int healAmount) : base(name)
        {
            HealAmount = healAmount;
        }
    }
}
