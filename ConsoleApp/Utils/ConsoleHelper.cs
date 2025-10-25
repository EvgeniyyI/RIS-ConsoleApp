using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp.Utils
{
    public static class ConsoleHelper
    {
        public static void WriteColored(string text, ConsoleColor color)
        {
            var originalColor = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.Write(text);
            Console.ForegroundColor = originalColor;
        }

        public static void WriteLineColored(string text, ConsoleColor color)
        {
            WriteColored(text, color);
            Console.WriteLine();
        }

        public static void WriteHeader(string title)
        {
            Console.WriteLine();
            WriteLineColored("╔" + new string('═', title.Length + 2) + "╗", ConsoleColor.Cyan);
            WriteLineColored($"║ {title} ║", ConsoleColor.Cyan);
            WriteLineColored("╚" + new string('═', title.Length + 2) + "╝", ConsoleColor.Cyan);
            Console.WriteLine();
        }

        public static void WriteMenuHeader(string title)
        {
            Console.WriteLine();
            WriteLineColored($"🔹 {title}", ConsoleColor.Yellow);
            WriteLineColored(new string('─', title.Length + 4), ConsoleColor.Yellow);
        }

        public static void WriteSuccess(string message)
        {
            WriteLineColored($"✅ {message}", ConsoleColor.Green);
        }

        public static void WriteError(string message)
        {
            WriteLineColored($"❌ {message}", ConsoleColor.Red);
        }

        public static void WriteInfo(string message)
        {
            WriteLineColored($"ℹ️  {message}", ConsoleColor.Blue);
        }

        public static void WriteWarning(string message)
        {
            WriteLineColored($"⚠️  {message}", ConsoleColor.Yellow);
        }

        public static void WriteTable<T>(IEnumerable<T> items, params (string Header, Func<T, object> ValueSelector, int Width)[] columns)
        {
            if (!items.Any())
            {
                WriteInfo("Нет данных для отображения");
                return;
            }

            // Создаем заголовок
            var headerLine = "┌";
            var separatorLine = "├";
            var footerLine = "└";

            foreach (var column in columns)
            {
                headerLine += new string('─', column.Width + 2) + "┬";
                separatorLine += new string('─', column.Width + 2) + "┼";
                footerLine += new string('─', column.Width + 2) + "┴";
            }

            headerLine = headerLine.TrimEnd('┬') + "┐";
            separatorLine = separatorLine.TrimEnd('┼') + "┤";
            footerLine = footerLine.TrimEnd('┴') + "┘";

            // Выводим заголовок
            WriteColored(headerLine, ConsoleColor.Cyan);
            Console.WriteLine();

            // Заголовки колонок
            WriteColored("│", ConsoleColor.Cyan);
            foreach (var column in columns)
            {
                var header = column.Header.PadRight(column.Width);
                Console.Write($" {header} │");
            }
            Console.WriteLine();

            // Разделитель
            WriteColored(separatorLine, ConsoleColor.Cyan);
            Console.WriteLine();

            // Данные
            foreach (var item in items)
            {
                WriteColored("│", ConsoleColor.Cyan);
                foreach (var column in columns)
                {
                    var value = column.ValueSelector(item)?.ToString() ?? "";
                    if (value.Length > column.Width)
                        value = value.Substring(0, column.Width - 3) + "...";
                    var paddedValue = value.PadRight(column.Width);
                    Console.Write($" {paddedValue} │");
                }
                Console.WriteLine();
            }

            // Подвал
            WriteColored(footerLine, ConsoleColor.Cyan);
            Console.WriteLine();
        }

        public static void WriteFlatTable(IEnumerable<Domain.Flat> flats)
        {
            WriteTable(flats,
                ("ID", f => f.Id, 4),
                ("🏠 Регион", f => f.Region, 15),
                ("📍 Адрес", f => f.Address, 25),
                ("💰 Цена", f => $"{f.Price:C}", 12),
                ("🚪 Комнат", f => f.Rooms, 8),
                ("📐 Площадь", f => $"{f.Area} м²", 10),
                ("👁 Просмотры", f => f.Views, 10)
            );
        }

        public static void WriteSeparator()
        {
            WriteLineColored(new string('═', 80), ConsoleColor.DarkGray);
        }

        public static void WriteCentered(string text, ConsoleColor color = ConsoleColor.White)
        {
            var width = Console.WindowWidth;
            var padding = (width - text.Length) / 2;
            if (padding < 0) padding = 0;
            
            WriteColored(new string(' ', padding) + text, color);
            Console.WriteLine();
        }

        public static void ClearScreen()
        {
            Console.Clear();
        }

        public static void Pause()
        {
            WriteInfo("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
}
