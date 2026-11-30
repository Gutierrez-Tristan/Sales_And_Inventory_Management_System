namespace SAIMS.Model
{
    // One way to sell a product: Piece, Box, Pack, ...
    public class ProductUnitModel
    {
        public int UnitID { get; set; }
        public int ProductID { get; set; }
        public string UnitName { get; set; } = "";
        public int PiecesPerUnit { get; set; } = 1;
        public decimal Price { get; set; }

        public override string ToString() => UnitName;   // the ComboBox shows this
    }
}

/* ------------------------------------------------------------------
   ALSO add these 3 lines inside your existing SaleItemModel class:

       public string UnitName { get; set; } = "Piece";
       public int PiecesPerUnit { get; set; } = 1;
       public int PiecesSold => Quantity * PiecesPerUnit;   // used to subtract stock
   ------------------------------------------------------------------ */