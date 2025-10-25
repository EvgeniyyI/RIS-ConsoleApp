namespace ConsoleApp.Domain
{
    public partial class Flat : ListingBase
    {
        public int Rooms { get; set; }
        public decimal Area { get; set; }
        public int Views { get; set; }
    }
}
