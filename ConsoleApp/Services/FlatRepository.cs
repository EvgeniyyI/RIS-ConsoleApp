using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using ConsoleApp.Domain;

namespace ConsoleApp.Services
{
    public class FlatRepository
    {
        private readonly string _xmlPath;
        public List<Flat> Items { get; private set; } = new List<Flat>();

        public FlatRepository(string xmlPath) => _xmlPath = xmlPath;

        public FlatRepository()
        {
        }

        public int NextId() => (Items.Count == 0) ? 1 : Items.Max(x => x.Id) + 1;

        public void Load()
        {
            if (!File.Exists(_xmlPath))
            {
                // создать с демо-данными
                Items = new List<Flat> {
                    new Flat { Id=1, Region="Минск", Address="Независимости 1", Price=500m, Rooms=1, Area=35m, Views=10 },
                    new Flat { Id=2, Region="Минская обл.", Address="Борисов, Ленина 12", Price=420m, Rooms=2, Area=48m, Views=5 },
                    new Flat { Id=3, Region="Гомель", Address="Советская 7", Price=380m, Rooms=1, Area=30m, Views=2 },
                    new Flat { Id=4, Region="Витебск", Address="Чкалова 3", Price=450m, Rooms=2, Area=50m, Views=7 }
                };
                Save();
                return;
            }

            var doc = XDocument.Load(_xmlPath);
            Items = doc.Root!.Elements("Flat").Select(x => new Flat
            {
                Id = (int)x.Element("Id")!,
                Region = (string)x.Element("Region")!,
                Address = (string)x.Element("Address")!,
                Price = decimal.Parse(((string)x.Element("Price")!) ?? "0", CultureInfo.InvariantCulture),
                Rooms = (int)x.Element("Rooms")!,
                Area = decimal.Parse(((string)x.Element("Area")!) ?? "0", CultureInfo.InvariantCulture),
                Views = (int?)x.Element("Views") ?? 0
            }).ToList();
        }

        public void Save()
        {
            var doc = new XDocument(
                new XElement("Flats",
                    Items.Select(f =>
                        new XElement("Flat",
                            new XElement("Id", f.Id),
                            new XElement("Region", f.Region),
                            new XElement("Address", f.Address),
                            new XElement("Price", f.Price.ToString(CultureInfo.InvariantCulture)),
                            new XElement("Rooms", f.Rooms),
                            new XElement("Area", f.Area.ToString(CultureInfo.InvariantCulture)),
                            new XElement("Views", f.Views)
                        )
                    )
                )
            );
            Directory.CreateDirectory(Path.GetDirectoryName(_xmlPath)!);
            doc.Save(_xmlPath);
        }

        public void Add(Flat flat)
        {
            flat.Validate();
            if (Items.Any(i => i.Id == flat.Id))
                throw new InvalidOperationException("Объявление с таким Id уже существует.");
            Items.Add(flat);
        }
    }
}
