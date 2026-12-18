using System; 
using System.Collections.Generic;
using System.Globalization; 
using System.IO; 
using System.Linq;
using System.Text; 

namespace Tyuiu.ShakinVV.Sprint7.V5.Lib
{
    public class DataService
    {
        private const string Header =
            "Code;Name;Stock;Price;Note;SupplierNum;SupplierName;SupplyDate;SupplyQty";

        public List<ProductVVSh> LoadFromFile(string path)
        {
            var list = new List<ProductVVSh>();
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                return list;

            var lines = File.ReadAllLines(path, Encoding.UTF8);
            if (lines.Length == 0)
                return list;

            int start = 0;
            if (lines[0].StartsWith("Code;", StringComparison.OrdinalIgnoreCase))
                start = 1;

            for (int i = start; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;

                var p = lines[i].Split(';');
                if (p.Length < 9)
                    continue;

                try
                {
                    list.Add(new ProductVVSh
                    {
                        CodeVVSh = int.Parse(p[0].Trim()),
                        NameVVSh = p[1].Trim(),
                        StockVVSh = int.Parse(p[2].Trim()),
                        PriceVVSh = double.Parse(p[3].Trim(), CultureInfo.InvariantCulture),
                        NoteVVSh = p[4].Trim(),
                        SupplierNumVVSh = int.Parse(p[5].Trim()),
                        SupplierNameVVSh = p[6].Trim(),
                        SupplyDateVVSh = p[7].Trim(),
                        SupplyQtyVVSh = int.Parse(p[8].Trim())
                    });
                }
                catch
                {
                }
            }

            return list;
        }

        public void SaveToFile(string path, List<ProductVVSh> list)
        {
            if (list == null)
                list = new List<ProductVVSh>();

            var sb = new StringBuilder();
            sb.AppendLine(Header);

            foreach (var p in list)
            {
                sb.AppendLine(string.Join(";",
                    p.CodeVVSh.ToString(CultureInfo.InvariantCulture),
                    p.NameVVSh ?? "",
                    p.StockVVSh.ToString(CultureInfo.InvariantCulture),
                    p.PriceVVSh.ToString(CultureInfo.InvariantCulture),
                    p.NoteVVSh ?? "",
                    p.SupplierNumVVSh.ToString(CultureInfo.InvariantCulture),
                    p.SupplierNameVVSh ?? "",
                    p.SupplyDateVVSh ?? "",
                    p.SupplyQtyVVSh.ToString(CultureInfo.InvariantCulture)));
            }

            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }

        public int GetCount(List<ProductVVSh> list) => list?.Count ?? 0;

        public double GetSum(List<ProductVVSh> list) =>
            list == null || list.Count == 0
                ? 0
                : list.Sum(x => x.PriceVVSh * x.StockVVSh);

        public double GetAveragePrice(List<ProductVVSh> list) =>
            list == null || list.Count == 0
                ? 0
                : list.Average(x => x.PriceVVSh);

        public int GetMinStock(List<ProductVVSh> list) =>
            list == null || list.Count == 0
                ? 0
                : list.Min(x => x.StockVVSh);

        public int GetMaxStock(List<ProductVVSh> list) =>
            list == null || list.Count == 0
                ? 0
                : list.Max(x => x.StockVVSh);
    }
}