using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.IO;
using Tyuiu.ShakinVV.Sprint7.V5.Lib;

namespace Tyuiu.ShakinVV.Sprint7.V5.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void LoadSaveTest()
        {
            var ds = new DataService();
            string tmp = Path.GetTempFileName();

            var data = new List<ProductVVSh>
            {
                new ProductVVSh
                {
                    CodeVVSh = 1,
                    NameVVSh = "Товар",
                    StockVVSh = 10,
                    PriceVVSh = 100.5,
                    NoteVVSh = "ок",
                    SupplierNumVVSh = 89005030000,
                    SupplierNameVVSh = "Иванов",
                    SupplyDateVVSh = "2025-01-01",
                    SupplyQtyVVSh = 50
                }
            };

            ds.SaveToFile(tmp, data);
            var loaded = ds.LoadFromFile(tmp);

            Assert.AreEqual(1, loaded.Count);
            Assert.AreEqual("Товар", loaded[0].NameVVSh);
            Assert.AreEqual(100.5, loaded[0].PriceVVSh, 0.01);
            Assert.AreEqual(89005030000L, loaded[0].SupplierNumVVSh);
            Assert.AreEqual(1005.0, ds.GetSum(loaded), 0.01);
            Assert.AreEqual(10, ds.GetMaxStock(loaded));

            File.Delete(tmp);
        }

        [TestMethod]
        public void StatsEmptyTest()
        {
            var ds = new DataService();
            var empty = new List<ProductVVSh>();

            Assert.AreEqual(0, ds.GetCount(empty));
            Assert.AreEqual(0, ds.GetSum(empty));
            Assert.AreEqual(0, ds.GetAveragePrice(empty));
            Assert.AreEqual(0, ds.GetMinStock(empty));
            Assert.AreEqual(0, ds.GetMaxStock(empty));
        }

        [TestMethod]
        public void StatsFilledTest()  
        {
            var ds = new DataService(); 
            var data = new List<ProductVVSh>
            {
                new ProductVVSh { CodeVVSh = 1, StockVVSh = 5,  PriceVVSh = 10 },
                new ProductVVSh { CodeVVSh = 2, StockVVSh = 20, PriceVVSh = 30 }
            };

            Assert.AreEqual(2, ds.GetCount(data));
            Assert.AreEqual(5 * 10 + 20 * 30, ds.GetSum(data));
            Assert.AreEqual(20, ds.GetAveragePrice(data));
            Assert.AreEqual(5, ds.GetMinStock(data));
            Assert.AreEqual(20, ds.GetMaxStock(data));
        }
    }
}