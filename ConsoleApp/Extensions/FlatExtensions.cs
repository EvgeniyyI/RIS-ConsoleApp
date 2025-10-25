using System.Collections.Generic;
using System.Linq;
using ConsoleApp.Domain;

namespace ConsoleApp.Extensions
{
    public static class FlatExtensions
    {
        public static IEnumerable<Flat> Filter(this IEnumerable<Flat> src,
            string? region, decimal? minPrice, decimal? maxPrice, int? rooms, decimal? minArea)
        {
            var q = src;

            if (!string.IsNullOrWhiteSpace(region))
                q = q.Where(f => f.Region.ToLower().Contains(region.Trim().ToLower()));

            if (minPrice.HasValue) q = q.Where(f => f.Price >= minPrice.Value);
            if (maxPrice.HasValue) q = q.Where(f => f.Price <= maxPrice.Value);
            if (rooms.HasValue) q = q.Where(f => f.Rooms == rooms.Value);
            if (minArea.HasValue) q = q.Where(f => f.Area >= minArea.Value);

            return q;
        }
    }
}
