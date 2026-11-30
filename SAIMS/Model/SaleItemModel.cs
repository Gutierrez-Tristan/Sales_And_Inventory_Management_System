namespace SAIMS.Model
{
    public class SaleItemModel
    {
        public int ProductID { get; set; }
        public string ItemName { get; set; } = "";
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public string UnitName { get; set; } = "Piece";
        public int PiecesPerUnit { get; set; } = 1;
        public int PiecesSold => Quantity * PiecesPerUnit;

        public decimal LineTotal => UnitPrice * Quantity;
    }
}