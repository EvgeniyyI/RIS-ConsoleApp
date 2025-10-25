using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using ConsoleApp.Services;
using ConsoleApp.Domain;
using ConsoleApp.Extensions;
using ConsoleApp.Utils;

namespace ConsoleApp
{
    class Program
    {
        static FlatRepository repo = new FlatRepository(Path.Combine("Data", "flats.xml"));
        static ReportService reports = new ReportService("Reports");

        // Делегат/событие для добавления в избранное
        public delegate void FavoriteAddedHandler(Flat flat);
        public static event FavoriteAddedHandler OnFavoriteAdded;

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Title = "🏠 Система аренды квартир";
            
            // Подпишем отчётчик на событие избранного
            OnFavoriteAdded += (flat) => reports.AppendFavorite(flat);

            EnsureFolders();
            repo.Load();

            // Приветственное сообщение
            ConsoleHelper.WriteHeader("🏠 Добро пожаловать в систему аренды квартир! 🏠");
            ConsoleHelper.WriteInfo("Система загружена и готова к работе");

            while (true)
            {
                ShowMainMenu();
                var key = Console.ReadLine();

                try
                {
                    switch (key)
                    {
                        case "1": 
                            ConsoleHelper.ClearScreen();
                            Show(repo.Items); 
                            ConsoleHelper.Pause();
                            ConsoleHelper.ClearScreen();
                            break;
                        case "2": 
                            ConsoleHelper.ClearScreen();
                            DoFilter(); 
                            ConsoleHelper.Pause();
                            ConsoleHelper.ClearScreen();
                            break;
                        case "3": 
                            ConsoleHelper.ClearScreen();
                            AddFlat(); 
                            ConsoleHelper.Pause();
                            ConsoleHelper.ClearScreen();
                            break;
                        case "4": 
                            ConsoleHelper.ClearScreen();
                            IncViews(); 
                            ConsoleHelper.Pause();
                            ConsoleHelper.ClearScreen();
                            break;
                        case "5": 
                            ConsoleHelper.ClearScreen();
                            AddFavorite(); 
                            ConsoleHelper.Pause();
                            ConsoleHelper.ClearScreen();
                            break;
                        case "6": 
                            ConsoleHelper.ClearScreen();
                            ExportSearch(); 
                            ConsoleHelper.Pause();
                            ConsoleHelper.ClearScreen();
                            break;
                        case "0": 
                            ConsoleHelper.WriteInfo("До свидания! 👋");
                            return;
                        default: 
                            ConsoleHelper.WriteError("Неизвестная команда. Попробуйте еще раз."); 
                            break;
                    }
                }
                catch (Exception ex)
                {
                    File.AppendAllText(Path.Combine("Reports", "errors.log"),
                        $"{DateTime.UtcNow:u} ERROR {ex.GetType().Name}: {ex.Message}{Environment.NewLine}");
                    ConsoleHelper.WriteError($"Произошла ошибка: {ex.Message}");
                    ConsoleHelper.Pause();
                    ConsoleHelper.ClearScreen();
                }
            }
        }

        static void ShowMainMenu()
        {
            ConsoleHelper.WriteMenuHeader("🏠 Главное меню");
            Console.WriteLine();
            ConsoleHelper.WriteColored("1️⃣ ", ConsoleColor.Green);
            Console.WriteLine("Показать все квартиры");
            ConsoleHelper.WriteColored("2️⃣ ", ConsoleColor.Blue);
            Console.WriteLine("Фильтр (регион/цена/комнаты/площадь≥)");
            ConsoleHelper.WriteColored("3️⃣ ", ConsoleColor.Yellow);
            Console.WriteLine("Добавить новое объявление");
            ConsoleHelper.WriteColored("4️⃣ ", ConsoleColor.Magenta);
            Console.WriteLine("Увеличить просмотры по ID");
            ConsoleHelper.WriteColored("5️⃣ ", ConsoleColor.Red);
            Console.WriteLine("Добавить в избранное по ID");
            ConsoleHelper.WriteColored("6️⃣ ", ConsoleColor.Cyan);
            Console.WriteLine("Экспорт результата поиска в CSV");
            ConsoleHelper.WriteColored("0️⃣ ", ConsoleColor.DarkGray);
            Console.WriteLine("Выход из программы");
            Console.WriteLine();
            ConsoleHelper.WriteColored("👉 Ваш выбор: ", ConsoleColor.White);
        }

        static void EnsureFolders()
        {
            Directory.CreateDirectory("Data");
            Directory.CreateDirectory("Reports");
        }

        static void Show(IEnumerable<Flat> list)
        {
            var orderedList = list.OrderBy(x => x.Id).ToList();
            
            if (orderedList.Any())
            {
                ConsoleHelper.WriteHeader($"🏠 Список квартир (всего: {orderedList.Count})");
                ConsoleHelper.WriteFlatTable(orderedList);
            }
            else
            {
                ConsoleHelper.WriteWarning("Квартиры не найдены");
            }
        }

        static void DoFilter()
        {
            ConsoleHelper.WriteHeader("🔍 Фильтр поиска квартир");
            Console.WriteLine();
            
            ConsoleHelper.WriteColored("🌍 Регион (пусто = любой): ", ConsoleColor.Blue);
            var region = Console.ReadLine();
            
            ConsoleHelper.WriteColored("💰 Цена от (пусто = нет): ", ConsoleColor.Green);
            var minS = Console.ReadLine();
            
            ConsoleHelper.WriteColored("💰 Цена до (пусто = нет): ", ConsoleColor.Green);
            var maxS = Console.ReadLine();
            
            ConsoleHelper.WriteColored("🚪 Количество комнат (пусто = любой): ", ConsoleColor.Yellow);
            var roomsS = Console.ReadLine();
            
            ConsoleHelper.WriteColored("📐 Площадь ≥ (пусто = нет): ", ConsoleColor.Magenta);
            var areaS = Console.ReadLine();

            decimal? min = TryDecimal(minS);
            decimal? max = TryDecimal(maxS);
            int? rooms = TryInt(roomsS);
            decimal? area = TryDecimal(areaS);

            var res = repo.Items.Filter(region, min, max, rooms, area);
            Show(res);
            // Сохраним последний результат для экспорта
            reports.LastSearch = res.ToList();
        }

        static void AddFlat()
        {
            ConsoleHelper.WriteHeader("➕ Добавление новой квартиры");
            Console.WriteLine();
            
            ConsoleHelper.WriteColored("🌍 Регион: ", ConsoleColor.Blue);
            var region = Console.ReadLine();
            
            ConsoleHelper.WriteColored("📍 Адрес: ", ConsoleColor.Cyan);
            var address = Console.ReadLine();
            
            ConsoleHelper.WriteColored("💰 Цена: ", ConsoleColor.Green);
            var price = decimal.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
            
            ConsoleHelper.WriteColored("🚪 Количество комнат: ", ConsoleColor.Yellow);
            var rooms = int.Parse(Console.ReadLine() ?? "0");
            
            ConsoleHelper.WriteColored("📐 Площадь (м²): ", ConsoleColor.Magenta);
            var area = decimal.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);

            var flat = new Flat
            {
                Id = repo.NextId(),
                Region = region?.Trim() ?? "",
                Address = address?.Trim() ?? "",
                Price = price,
                Rooms = rooms,
                Area = area,
                Views = 0
            };
            repo.Add(flat);
            repo.Save();
            ConsoleHelper.WriteSuccess($"Квартира успешно добавлена!");
            Console.WriteLine();
            ConsoleHelper.WriteInfo($"ID: {flat.Id} | {flat.Region} | {flat.Address} | {flat.Price:C} | {flat.Rooms}к | {flat.Area}м²");
        }

        static void IncViews()
        {
            ConsoleHelper.WriteHeader("👁 Увеличение просмотров");
            Console.WriteLine();
            
            ConsoleHelper.WriteColored("🔢 Введите ID квартиры: ", ConsoleColor.Yellow);
            var id = int.Parse(Console.ReadLine() ?? "0");
            var flat = repo.Items.FirstOrDefault(x => x.Id == id);
            if (flat == null) 
            { 
                ConsoleHelper.WriteError("Квартира с таким ID не найдена."); 
                return; 
            }
            flat.IncrementViews();
            repo.Save();
            ConsoleHelper.WriteSuccess($"Просмотры увеличены! Текущее количество: {flat.Views}");
        }

        static void AddFavorite()
        {
            ConsoleHelper.WriteHeader("❤️ Добавление в избранное");
            Console.WriteLine();
            
            ConsoleHelper.WriteColored("🔢 Введите ID квартиры: ", ConsoleColor.Red);
            var id = int.Parse(Console.ReadLine() ?? "0");
            var flat = repo.Items.FirstOrDefault(x => x.Id == id);
            if (flat == null) 
            { 
                ConsoleHelper.WriteError("Квартира с таким ID не найдена."); 
                return; 
            }
            OnFavoriteAdded?.Invoke(flat);
            ConsoleHelper.WriteSuccess($"Квартира добавлена в избранное! ❤️");
            ConsoleHelper.WriteInfo($"ID: {flat.Id} | {flat.Region} | {flat.Address} | {flat.Price:C}");
        }

        static void ExportSearch()
        {
            ConsoleHelper.WriteHeader("📊 Экспорт результатов поиска");
            Console.WriteLine();
            
            if (reports.LastSearch == null || reports.LastSearch.Count == 0)
            {
                ConsoleHelper.WriteWarning("Нет результатов для экспорта. Сначала выполните поиск.");
                return;
            }
            var path = reports.ExportLastSearchCsv();
            ConsoleHelper.WriteSuccess($"Результаты успешно экспортированы!");
            ConsoleHelper.WriteInfo($"Файл сохранен: {path}");
        }

        static int? TryInt(string s) => int.TryParse(s, out var v) ? v : (int?)null;
        static decimal? TryDecimal(string s) => decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : (decimal?)null;
    }
}
