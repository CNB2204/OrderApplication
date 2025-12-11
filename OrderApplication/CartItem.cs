namespace OrderApplication
{
    public class CartItem
    {
        public string GTIN { get; set; }
        public int Quantity { get; set; }

        public CartItem(string gtin)
        {
            GTIN = gtin;
            Quantity = 1;
        }

        public void Increment() => Quantity++;

        public override string ToString() => $"{GTIN} x {Quantity}";
    }
}
