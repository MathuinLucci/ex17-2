namespace InventoryMaintenance
{
	public static class InventoryDB
	{
		private const string Path = @"..\..\..\InventoryItems.dat";

        public static List<InventoryItem> GetItems()
		{
            // create the list
            List<InventoryItem> items = new();

            // Add code here to read the binary file into the List<InventoryItem> object.

            int itemNo;
            string itemDesc;
            decimal itemPrice;

            using FileStream itemGet = new FileStream(Path, FileMode.Open, FileAccess.Read);
            using BinaryReader itemRead = new BinaryReader(itemGet); 
            
            while (itemRead.BaseStream.Position < itemRead.BaseStream.Length)
            {
                itemNo = itemRead.ReadInt32();
                itemDesc = itemRead.ReadString();
                itemPrice = itemRead.ReadDecimal();

                InventoryItem item = new InventoryItem(itemNo, itemDesc, itemPrice);
                items.Add(item);
            }
            return items;
		}

		public static void SaveItems(List<InventoryItem> items)
		{
            // Add code here to write the List<InventoryItems> object to a binary file.
            using FileStream itemSave = new FileStream(Path, FileMode.Create, FileAccess.Write);
            using BinaryWriter itemWrite = new BinaryWriter(itemSave);

            foreach (InventoryItem i in items)
            {
                itemWrite.Write(i.ItemNo);
                itemWrite.Write(i.Description);
                itemWrite.Write(i.Price);
            }

        }
    }
}