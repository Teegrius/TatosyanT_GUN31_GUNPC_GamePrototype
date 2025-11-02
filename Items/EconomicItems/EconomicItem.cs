using System;

namespace GamePrototype.Items.EconomicItems
{
    public abstract class EconomicItem
    {
        public string Name { get; private set; }
        public int Quantity { get; set; }

        protected EconomicItem(string name, int quantity = 1)
        {
            Name = name;
            Quantity = quantity;
        }

        public override string ToString()
        {
            return $"{Name} x{Quantity}";
        }
    }
}
