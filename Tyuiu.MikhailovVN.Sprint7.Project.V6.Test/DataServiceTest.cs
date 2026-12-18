using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using System.Text;
using Tyuiu.MikhailovVN.Sprint7.Project.V6.Lib;

namespace Tyuiu.MikhailovVN.Sprint7.Project.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        private string[,] GetSampleMatrix()
        {
            return new string[,]
            {
                { "1", "Иванов И.И.", "12.05.1985", "Петров А.В.", "Терапевт", "ОРВИ", "Да", "7", "Нет", "Повторный прием" },
                { "2", "Смирнова А.А.", "23.11.1992", "Сидорова Е.Н.", "Хирург", "Ушиб", "Да", "14", "Нет", "Рентген" },
                { "3", "Кузнецов Д.С.", "04.02.1970", "Петров А.В.", "Терапевт", "Гипертония", "Нет", "21", "Да", "Наблюдение" }
            };
        }

        [TestMethod]
        public void ValidSaveAndLoadData()
        {
            DataService ds = new DataService();
            string[,] sample = GetSampleMatrix();
            string path = Path.GetTempFileName();

            ds.SaveDataToFile(path, sample);
            string[,] loaded = ds.LoadDataFromFile(path);

            File.Delete(path);
            CollectionAssert.AreEqual(sample, loaded);
        }

        [TestMethod]
        public void ValidStatistics()
        {
            DataService ds = new DataService();
            string[,] sample = GetSampleMatrix();

            Assert.AreEqual(3, ds.GetCount(sample));
            Assert.AreEqual(42, ds.GetSum(sample, 7));
            Assert.AreEqual(14, ds.GetAverage(sample, 7));
            Assert.AreEqual(7, ds.GetMin(sample, 7));
            Assert.AreEqual(21, ds.GetMax(sample, 7));
        }

        [TestMethod]
        public void ValidSearchAndFilter()
        {
            DataService ds = new DataService();
            string[,] sample = GetSampleMatrix();

            string[,] searched = ds.SearchData(sample, "Смирнова");
            Assert.AreEqual(1, searched.GetLength(0));
            Assert.AreEqual("Хирург", searched[0, 4]);

            string[,] filtered = ds.FilterByColumn(sample, 4, "Терапевт");
            Assert.AreEqual(2, filtered.GetLength(0));
        }

        [TestMethod]
        public void ValidSort()
        {
            DataService ds = new DataService();
            string[,] sample = GetSampleMatrix();

            string[,] sortedDesc = ds.SortByColumn(sample, 7, false);
            Assert.AreEqual("21", sortedDesc[0, 7]);
            Assert.AreEqual("7", sortedDesc[2, 7]);
        }
    }
}
