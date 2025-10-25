using System;

namespace ConsoleApp.Domain
{
    public partial class Flat
    {
        public static readonly decimal MinArea = 8m;

        public override string ToDisplayString()
        {
            return $"[{Id}] {Region} — {Address} — {Rooms}к — {Area}м² — {Price:C} — просмотров: {Views}";
        }

        public override void Validate()
        {
            base.Validate();
            if (Rooms <= 0) throw new ArgumentException("Комнат должно быть > 0.");
            if (Area < MinArea) throw new ArgumentException($"Площадь должна быть ≥ {MinArea} м².");
        }

        public void IncrementViews() => Views++;
    }
}
