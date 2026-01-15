namespace InventoryMaintenance
{
	public static class InventoryDB
	{
		private const string Path = @".\InventoryItems.dat";

        public static List<InventoryItem> GetItems()
		{
            // create the list
            List<InventoryItem> items = new();

            // Add code here to read the binary file into the List<InventoryItem> object.

            int itemNo;
            string itemDesc;
            decimal itemPrice;

            FileStream itemGet = new FileStream(Path, FileMode.Open, FileAccess.Read);
            BinaryReader itemRead = new BinaryReader(itemGet); 
            
            while (itemRead.BaseStream.Position != itemRead.BaseStream.Length)
            {
                itemNo = itemRead.ReadInt32();
                itemDesc = itemRead.ReadString();
                itemPrice = itemRead.ReadDecimal();
            }
            return items;
		}

		public static void SaveItems(List<InventoryItem> items)
		{
            // Add code here to write the List<InventoryItems> object to a binary file.

        }
    }
}