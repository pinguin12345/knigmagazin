using System;
using System.Collections.Generic;
using System.Linq;

namespace Shoes
{
    public class OrderLine
    {
        public int ProductId;
        public string Sku;
        public string Name;
        public long Quantity;
        public decimal Price;
        public int Discount;
    }

    public class OrderRecord
    {
        public DateTime Date;
        public List<OrderLine> Lines = new List<OrderLine>();
    }

    public class RatingItem
    {
        public string Sku;
        public string Name;
        public long Quantity;
        public decimal Revenue;
    }

    public static class RatingCalculator
    {
        public static List<RatingItem> Calculate(List<OrderRecord> orders, DateTime from, DateTime to, int top)
        {
            Dictionary<int, RatingItem> totals = new Dictionary<int, RatingItem>();
            DateTime start = from.Date;
            DateTime end = to.Date.AddDays(1);

            foreach (OrderRecord order in orders)
            {
                if (order.Date < start || order.Date >= end) continue;

                foreach (OrderLine line in order.Lines)
                {
                    RatingItem item;
                    if (!totals.TryGetValue(line.ProductId, out item))
                    {
                        item = new RatingItem();
                        item.Sku = line.Sku;
                        item.Name = line.Name;
                        totals.Add(line.ProductId, item);
                    }

                    item.Quantity += line.Quantity;
                    item.Revenue += line.Quantity * line.Price * (100 - line.Discount) / 100m;
                }
            }

            List<RatingItem> list = new List<RatingItem>(totals.Values);
            Sort(list, 0, list.Count - 1);

            if (top < 0) top = 0;
            if (list.Count > top)
            {
                list.RemoveRange(top, list.Count - top);
            }
            return list;
        }

        private static void Sort(List<RatingItem> items, int left, int right)
        {
            while (left < right)
            {
                if (right - left < 12)
                {
                    InsertionSort(items, left, right);
                    return;
                }

                RatingItem pivot = items[left + (right - left) / 2];
                int less = left;
                int index = left;
                int greater = right;

                while (index <= greater)
                {
                    int compare = Compare(items[index], pivot);
                    if (compare < 0)
                    {
                        Swap(items, less, index);
                        less++;
                        index++;
                    }
                    else if (compare > 0)
                    {
                        Swap(items, index, greater);
                        greater--;
                    }
                    else
                    {
                        index++;
                    }
                }

                if (less - left < right - greater)
                {
                    Sort(items, left, less - 1);
                    left = greater + 1;
                }
                else
                {
                    Sort(items, greater + 1, right);
                    right = less - 1;
                }
            }
        }

        private static void InsertionSort(List<RatingItem> items, int left, int right)
        {
            for (int i = left + 1; i <= right; i++)
            {
                RatingItem current = items[i];
                int j = i - 1;
                while (j >= left && Compare(items[j], current) > 0)
                {
                    items[j + 1] = items[j];
                    j--;
                }
                items[j + 1] = current;
            }
        }

        private static int Compare(RatingItem a, RatingItem b)
        {
            if (a.Quantity != b.Quantity)
            {
                return a.Quantity > b.Quantity ? -1 : 1;
            }
            if (a.Revenue != b.Revenue)
            {
                return a.Revenue > b.Revenue ? -1 : 1;
            }
            return string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase);
        }

        private static void Swap(List<RatingItem> items, int first, int second)
        {
            RatingItem temp = items[first];
            items[first] = items[second];
            items[second] = temp;
        }
    }

    public static class TestDataGenerator
    {
        public static List<OrderRecord> Generate(int orderCount, int productCount, int seed)
        {
            Random random = new Random(seed);
            List<OrderRecord> orders = new List<OrderRecord>();

            for (int i = 0; i < orderCount; i++)
            {
                OrderRecord order = new OrderRecord();
                order.Date = DateTime.Today.AddDays(-random.Next(365));
                int lines = 1 + random.Next(10);

                for (int j = 0; j < lines; j++)
                {
                    int productId = 1 + random.Next(productCount);
                    OrderLine line = new OrderLine();
                    line.ProductId = productId;
                    line.Sku = "SKU" + productId;
                    line.Name = "Позиция " + productId;
                    line.Quantity = 1 + random.Next(5);
                    line.Price = 100 + productId % 1900;
                    line.Discount = productId % 31;
                    order.Lines.Add(line);
                }

                orders.Add(order);
            }

            return orders;
        }
    }

    public static class RatingTests
    {
        public static List<string> Run()
        {
            List<string> results = new List<string>();
            Check(results, "Пустые данные", TestEmpty);
            Check(results, "Одна позиция", TestSingle);
            Check(results, "Несколько позиций", TestSeveral);
            Check(results, "Объединение по заказам", TestMerge);
            Check(results, "Равенство количества по выручке", TestTieByRevenue);
            Check(results, "Равенство по наименованию", TestTieByName);
            Check(results, "N меньше числа позиций", TestTopSmaller);
            Check(results, "N больше числа позиций", TestTopBigger);
            Check(results, "N равно нулю", TestTopZero);
            Check(results, "Граница начала периода", TestFromInclusive);
            Check(results, "Граница конца периода", TestToInclusive);
            Check(results, "Дата до периода", TestBeforePeriod);
            Check(results, "Дата после периода", TestAfterPeriod);
            Check(results, "Скидка 0 процентов", TestNoDiscount);
            Check(results, "Скидка 50 процентов", TestHalfDiscount);
            Check(results, "Скидка 100 процентов", TestFullDiscount);
            Check(results, "Повтор в одном заказе", TestSameOrderTwice);
            Check(results, "Одинаковые имена разных позиций", TestSameNames);
            Check(results, "Сто одинаковых значений", TestManyEqual);
            Check(results, "N равен единице", TestTopOne);
            Check(results, "Большое количество", TestLargeQuantity);
            Check(results, "Большая выручка", TestLargeRevenue);
            Check(results, "Сверка с LINQ", TestAgainstLinq);
            Check(results, "Генератор воспроизводим", TestGeneratorSeed);
            Check(results, "Разные начальные значения", TestGeneratorDifferent);
            Check(results, "Размер набора генератора", TestGeneratorSize);
            Check(results, "Порядок по количеству", TestOrdering);
            Check(results, "Порядок по выручке при равенстве", TestOrderingRevenue);
            return results;
        }

        private static void Check(List<string> results, string name, Action test)
        {
            try
            {
                test();
                results.Add("OK   " + name);
            }
            catch (Exception ex)
            {
                results.Add("FAIL " + name + ": " + ex.Message);
            }
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition) throw new Exception(message);
        }

        private static OrderLine Line(int id, long quantity, decimal price, int discount)
        {
            OrderLine line = new OrderLine();
            line.ProductId = id;
            line.Sku = "SKU" + id;
            line.Name = "Товар " + id;
            line.Quantity = quantity;
            line.Price = price;
            line.Discount = discount;
            return line;
        }

        private static OrderRecord Order(string date, params OrderLine[] lines)
        {
            OrderRecord order = new OrderRecord();
            order.Date = DateTime.Parse(date);
            order.Lines.AddRange(lines);
            return order;
        }

        private static DateTime From()
        {
            return new DateTime(2024, 1, 1);
        }

        private static DateTime To()
        {
            return new DateTime(2024, 12, 31);
        }

        private static void TestEmpty()
        {
            List<RatingItem> result = RatingCalculator.Calculate(new List<OrderRecord>(), From(), To(), 10);
            Assert(result.Count == 0, "результат должен быть пустым");
        }

        private static void TestSingle()
        {
            List<OrderRecord> orders = new List<OrderRecord>();
            orders.Add(Order("2024-05-10", Line(1, 3, 100, 0)));
            List<RatingItem> result = RatingCalculator.Calculate(orders, From(), To(), 10);
            Assert(result.Count == 1, "должна быть одна позиция");
            Assert(result[0].Quantity == 3, "количество не совпадает");
            Assert(result[0].Revenue == 300m, "выручка не совпадает");
        }

        private static void TestSeveral()
        {
            List<OrderRecord> orders = new List<OrderRecord>();
            orders.Add(Order("2024-05-10", Line(1, 2, 100, 0), Line(2, 5, 100, 0)));
            List<RatingItem> result = RatingCalculator.Calculate(orders, From(), To(), 10);
            Assert(result[0].Sku == "SKU2", "первая позиция определена неверно");
            Assert(result[1].Sku == "SKU1", "вторая позиция определена неверно");
        }

        private static void TestMerge()
        {
            List<OrderRecord> orders = new List<OrderRecord>();
            orders.Add(Order("2024-05-10", Line(1, 2, 100, 0)));
            orders.Add(Order("2024-05-11", Line(1, 3, 100, 0)));
            List<RatingItem> result = RatingCalculator.Calculate(orders, From(), To(), 10);
            Assert(result.Count == 1, "позиции должны объединяться");
            Assert(result[0].Quantity == 5, "количество не суммируется");
        }

        private static void TestTieByRevenue()
        {
            List<OrderRecord> orders = new List<OrderRecord>();
            orders.Add(Order("2024-05-10", Line(1, 2, 100, 0), Line(2, 2, 500, 0)));
            List<RatingItem> result = RatingCalculator.Calculate(orders, From(), To(), 10);
            Assert(result[0].Sku == "SKU2", "при равенстве количества решает выручка");
        }

        private static void TestTieByName()
        {
            List<OrderRecord> orders = new List<OrderRecord>();
            orders.Add(Order("2024-05-10", Line(2, 1, 100, 0), Line(1, 1, 100, 0)));
            List<RatingItem> result = RatingCalculator.Calculate(orders, From(), To(), 10);
            Assert(result[0].Name == "Товар 1", "при полном равенстве решает наименование");
        }

        private static void TestTopSmaller()
        {
            List<OrderRecord> orders = new List<OrderRecord>();
            orders.Add(Order("2024-05-10", Line(1, 5, 100, 0), Line(2, 4, 100, 0), Line(3, 3, 100, 0)));
            List<RatingItem> result = RatingCalculator.Calculate(orders, From(), To(), 2);
            Assert(result.Count == 2, "должно вернуться N позиций");
        }

        private static void TestTopBigger()
        {
            List<OrderRecord> orders = new List<OrderRecord>();
            orders.Add(Order("2024-05-10", Line(1, 5, 100, 0), Line(2, 4, 100, 0)));
            List<RatingItem> result = RatingCalculator.Calculate(orders, From(), To(), 10);
            Assert(result.Count == 2, "должны вернуться все позиции");
        }

        private static void TestTopZero()
        {
            List<OrderRecord> orders = new List<OrderRecord>();
            orders.Add(Order("2024-05-10", Line(1, 5, 100, 0)));
            List<RatingItem> result = RatingCalculator.Calculate(orders, From(), To(), 0);
            Assert(result.Count == 0, "при N = 0 результат пуст");
        }

        private static void TestFromInclusive()
        {
            List<OrderRecord> orders = new List<OrderRecord>();
            orders.Add(Order("2024-01-01", Line(1, 1, 100, 0)));
            List<RatingItem> result = RatingCalculator.Calculate(orders, From(), To(), 10);
            Assert(result.Count == 1, "начальная дата включается в период");
        }

        private static void TestToInclusive()
        {
            List<OrderRecord> orders = new List<OrderRecord>();
            orders.Add(Order("2024-12-31", Line(1, 1, 100, 0)));
            List<RatingItem> result = RatingCalculator.Calculate(orders, From(), To(), 10);
            Assert(result.Count == 1, "конечная дата включается в период");
        }

        private static void TestBeforePeriod()
        {
            List<OrderRecord> orders = new List<OrderRecord>();
            orders.Add(Order("2023-12-31", Line(1, 1, 100, 0)));
            List<RatingItem> result = RatingCalculator.Calculate(orders, From(), To(), 10);
            Assert(result.Count == 0, "заказ до периода не учитывается");
        }

        private static void TestAfterPeriod()
        {
            List<OrderRecord> orders = new List<OrderRecord>();
            orders.Add(Order("2025-01-01", Line(1, 1, 100, 0)));
            List<RatingItem> result = RatingCalculator.Calculate(orders, From(), To(), 10);
            Assert(result.Count == 0, "заказ после периода не учитывается");
        }

        private static void TestNoDiscount()
        {
            List<OrderRecord> orders = new List<OrderRecord>();
            orders.Add(Order("2024-05-10", Line(1, 2, 250, 0)));
            List<RatingItem> result = RatingCalculator.Calculate(orders, From(), To(), 10);
            Assert(result[0].Revenue == 500m, "выручка без скидки неверна");
        }

        private static void TestHalfDiscount()
        {
            List<OrderRecord> orders = new List<OrderRecord>();
            orders.Add(Order("2024-05-10", Line(1, 2, 250, 50)));
            List<RatingItem> result = RatingCalculator.Calculate(orders, From(), To(), 10);
            Assert(result[0].Revenue == 250m, "выручка со скидкой 50 неверна");
        }

        private static void TestFullDiscount()
        {
            List<OrderRecord> orders = new List<OrderRecord>();
            orders.Add(Order("2024-05-10", Line(1, 2, 250, 100)));
            List<RatingItem> result = RatingCalculator.Calculate(orders, From(), To(), 10);
            Assert(result[0].Revenue == 0m, "выручка со скидкой 100 должна быть нулевой");
        }

        private static void TestSameOrderTwice()
        {
            List<OrderRecord> orders = new List<OrderRecord>();
            orders.Add(Order("2024-05-10", Line(1, 2, 100, 0), Line(1, 3, 100, 0)));
            List<RatingItem> result = RatingCalculator.Calculate(orders, From(), To(), 10);
            Assert(result[0].Quantity == 5, "строки одной позиции должны суммироваться");
        }

        private static void TestSameNames()
        {
            List<OrderRecord> orders = new List<OrderRecord>();
            OrderLine first = Line(1, 1, 100, 0);
            OrderLine second = Line(2, 1, 100, 0);
            second.Name = first.Name;
            orders.Add(Order("2024-05-10", first, second));
            List<RatingItem> result = RatingCalculator.Calculate(orders, From(), To(), 10);
            Assert(result.Count == 2, "разные позиции с одинаковым именем не сливаются");
        }

        private static void TestManyEqual()
        {
            List<OrderLine> lines = new List<OrderLine>();
            for (int i = 1; i <= 100; i++)
            {
                lines.Add(Line(i, 1, 100, 0));
            }
            List<OrderRecord> orders = new List<OrderRecord>();
            orders.Add(Order("2024-05-10", lines.ToArray()));
            List<RatingItem> result = RatingCalculator.Calculate(orders, From(), To(), 100);
            Assert(result.Count == 100, "все позиции должны сохраниться");
            Assert(result[0].Name == "Товар 1", "порядок при равенстве должен быть по имени");
        }

        private static void TestTopOne()
        {
            List<OrderRecord> orders = new List<OrderRecord>();
            orders.Add(Order("2024-05-10", Line(1, 1, 100, 0), Line(2, 9, 100, 0)));
            List<RatingItem> result = RatingCalculator.Calculate(orders, From(), To(), 1);
            Assert(result.Count == 1 && result[0].Sku == "SKU2", "должна вернуться лучшая позиция");
        }

        private static void TestLargeQuantity()
        {
            List<OrderRecord> orders = new List<OrderRecord>();
            orders.Add(Order("2024-05-10", Line(1, 3000000000L, 10, 0)));
            orders.Add(Order("2024-05-11", Line(1, 3000000000L, 10, 0)));
            List<RatingItem> result = RatingCalculator.Calculate(orders, From(), To(), 10);
            Assert(result[0].Quantity == 6000000000L, "переполнение количества");
        }

        private static void TestLargeRevenue()
        {
            List<OrderRecord> orders = new List<OrderRecord>();
            orders.Add(Order("2024-05-10", Line(1, 1000000L, 999999.99m, 13)));
            List<RatingItem> result = RatingCalculator.Calculate(orders, From(), To(), 10);
            Assert(result[0].Revenue > 800000000000m, "выручка рассчитана неверно");
        }

        private static void TestAgainstLinq()
        {
            DateTime from = DateTime.Today.AddDays(-365);
            DateTime to = DateTime.Today;
            List<OrderRecord> orders = TestDataGenerator.Generate(300, 50, 7);
            List<RatingItem> actual = RatingCalculator.Calculate(orders, from, to, 10);

            DateTime start = from.Date;
            DateTime end = to.Date.AddDays(1);
            List<RatingItem> expected = orders
                .Where(o => o.Date >= start && o.Date < end)
                .SelectMany(o => o.Lines)
                .GroupBy(l => l.ProductId)
                .Select(g => new RatingItem
                {
                    Sku = g.First().Sku,
                    Name = g.First().Name,
                    Quantity = g.Sum(x => x.Quantity),
                    Revenue = g.Sum(x => x.Quantity * x.Price * (100 - x.Discount) / 100m)
                })
                .OrderByDescending(x => x.Quantity)
                .ThenByDescending(x => x.Revenue)
                .ThenBy(x => x.Name, StringComparer.CurrentCultureIgnoreCase)
                .Take(10)
                .ToList();

            Assert(actual.Count == expected.Count, "размеры результатов не совпадают");
            for (int i = 0; i < actual.Count; i++)
            {
                Assert(actual[i].Sku == expected[i].Sku, "позиция " + (i + 1) + " не совпадает");
                Assert(actual[i].Quantity == expected[i].Quantity, "количество " + (i + 1) + " не совпадает");
                Assert(actual[i].Revenue == expected[i].Revenue, "выручка " + (i + 1) + " не совпадает");
            }
        }

        private static void TestGeneratorSeed()
        {
            List<OrderRecord> first = TestDataGenerator.Generate(100, 20, 42);
            List<OrderRecord> second = TestDataGenerator.Generate(100, 20, 42);
            Assert(first.Count == second.Count, "количество заказов различается");
            for (int i = 0; i < first.Count; i++)
            {
                Assert(first[i].Date == second[i].Date, "даты различаются");
                Assert(first[i].Lines.Count == second[i].Lines.Count, "состав различается");
                Assert(first[i].Lines[0].ProductId == second[i].Lines[0].ProductId, "позиции различаются");
            }
        }

        private static void TestGeneratorDifferent()
        {
            List<OrderRecord> first = TestDataGenerator.Generate(50, 20, 1);
            List<OrderRecord> second = TestDataGenerator.Generate(50, 20, 2);
            bool different = false;
            for (int i = 0; i < first.Count; i++)
            {
                if (first[i].Lines[0].ProductId != second[i].Lines[0].ProductId) different = true;
            }
            Assert(different, "разные начальные значения должны давать разные данные");
        }

        private static void TestGeneratorSize()
        {
            List<OrderRecord> orders = TestDataGenerator.Generate(200, 30, 5);
            Assert(orders.Count == 200, "количество заказов не совпадает");
            foreach (OrderRecord order in orders)
            {
                Assert(order.Lines.Count >= 1 && order.Lines.Count <= 10, "число строк в заказе вне диапазона");
            }
        }

        private static void TestOrdering()
        {
            List<OrderRecord> orders = TestDataGenerator.Generate(100, 20, 3);
            List<RatingItem> result = RatingCalculator.Calculate(orders, DateTime.Today.AddDays(-365), DateTime.Today, 20);
            for (int i = 1; i < result.Count; i++)
            {
                Assert(result[i - 1].Quantity >= result[i].Quantity, "нарушен порядок по количеству");
            }
        }

        private static void TestOrderingRevenue()
        {
            List<OrderRecord> orders = TestDataGenerator.Generate(100, 20, 4);
            List<RatingItem> result = RatingCalculator.Calculate(orders, DateTime.Today.AddDays(-365), DateTime.Today, 20);
            for (int i = 1; i < result.Count; i++)
            {
                if (result[i - 1].Quantity == result[i].Quantity)
                {
                    Assert(result[i - 1].Revenue >= result[i].Revenue, "нарушен порядок по выручке");
                }
            }
        }
    }
}
