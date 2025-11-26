namespace Inventory.Item
{
    [System.Serializable]
    public struct ItemStack {
        public ItemDetail_SO ItemDetailso;
        public int amount;
        public Quality quality;
    }
}