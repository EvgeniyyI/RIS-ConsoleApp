using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using ConsoleApp.Domain;

namespace ConsoleApp.Services
{
    public class ReportService
    {
        private readonly string _folder;
        public List<Flat>? LastSearch { get; set; }

        public ReportService(string folder)
        {
            _folder = folder;
            Directory.CreateDirectory(_folder);
        }

        public ReportService()
        {
        }

        public void AppendFavorite(Flat f)
        {
            var path = Path.Combine(_folder, "favorites.txt");
            File.AppendAllText(path, $"{DateTime.Now:yyyy-MM-dd HH:mm}\t{f.Id}\t{f.Region}\t{f.Address}\t{f.Price}\t{f.Rooms}\t{f.Area}{Environment.NewLine}");
        }

        public string ExportLastSearchCsv()
        {
            var path = Path.Combine(_folder, "search_export.csv");
            using var sw = new StreamWriter(path, false, System.Text.Encoding.UTF8);
            sw.WriteLine("Id;Region;Address;Price;Rooms;Area;Views");
            foreach (var f in LastSearch ?? Enumerable.Empty<Flat>())
                sw.WriteLine($"{f.Id};{Escape(f.Region)};{Escape(f.Address)};{f.Price.ToString(CultureInfo.InvariantCulture)};{f.Rooms};{f.Area.ToString(CultureInfo.InvariantCulture)};{f.Views}");
            return path;
        }

        private string Escape(string s) => s.Replace(";", "\\;");
    }
}
