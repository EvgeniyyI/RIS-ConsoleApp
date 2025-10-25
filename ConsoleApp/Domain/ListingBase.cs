using System;

namespace ConsoleApp.Domain
{
    public abstract class ListingBase
    {
        public int Id { get; set; }
        public string Region { get; set; } = "";
        public string Address { get; set; } = "";
        public decimal Price { get; set; }

        public virtual string ToDisplayString()
        {
            return $"[{Id}] {Region} — {Address} — {Price:C}";
        }

        public virtual void Validate()
        {
            if (string.IsNullOrWhiteSpace(Region))
                throw new ArgumentException("Регион обязателен.");
            if (string.IsNullOrWhiteSpace(Address))
                throw new ArgumentException("Адрес обязателен.");
            if (Price < 0) throw new ArgumentException("Цена не может быть отрицательной.");
        }
    }
}
