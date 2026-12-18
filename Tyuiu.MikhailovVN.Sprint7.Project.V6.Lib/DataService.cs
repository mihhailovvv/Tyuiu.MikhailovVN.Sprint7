using System;
using System.IO;
using System.Text;

namespace Tyuiu.MikhailovVN.Sprint7.Project.V6.Lib
{
    public class DataService
    {
        public string[,] LoadDataFromFile(string path)
        {
            int rows = 0;
            int cols = 0;

            using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        if (rows == 0)
                        {
                            cols = line.Split(';').Length;
                        }
                        rows++;
                    }
                }
            }

            if (rows == 0)
            {
                return new string[0, 0];
            }

            string[,] matrix = new string[rows, cols];
            int currentRow = 0;

            using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        string[] parts = line.Split(';');
                        for (int j = 0; j < cols; j++)
                        {
                            matrix[currentRow, j] = j < parts.Length ? parts[j].Trim() : "";
                        }
                        currentRow++;
                    }
                }
            }

            return matrix;
        }

        public void SaveDataToFile(string path, string[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            string[] lines = new string[rows];

            for (int i = 0; i < rows; i++)
            {
                string[] rowItems = new string[cols];
                for (int j = 0; j < cols; j++)
                {
                    rowItems[j] = matrix[i, j] ?? "";
                }
                lines[i] = string.Join(";", rowItems);
            }

            File.WriteAllLines(path, lines, Encoding.UTF8);
        }

        public int GetCount(string[,] matrix)
        {
            return matrix.GetLength(0);
        }

        public double GetSum(string[,] matrix, int columnIndex)
        {
            double sum = 0;
            int rows = matrix.GetLength(0);
            for (int i = 0; i < rows; i++)
            {
                if (double.TryParse(matrix[i, columnIndex], out double val))
                {
                    sum += val;
                }
            }
            return Math.Round(sum, 2);
        }

        public double GetAverage(string[,] matrix, int columnIndex)
        {
            int rows = matrix.GetLength(0);
            if (rows == 0) return 0;

            double sum = GetSum(matrix, columnIndex);
            return Math.Round(sum / rows, 2);
        }

        public double GetMin(string[,] matrix, int columnIndex)
        {
            int rows = matrix.GetLength(0);
            if (rows == 0) return 0;

            double min = double.MaxValue;
            bool found = false;

            for (int i = 0; i < rows; i++)
            {
                if (double.TryParse(matrix[i, columnIndex], out double val))
                {
                    if (val < min) min = val;
                    found = true;
                }
            }
            return found ? Math.Round(min, 2) : 0;
        }

        public double GetMax(string[,] matrix, int columnIndex)
        {
            int rows = matrix.GetLength(0);
            if (rows == 0) return 0;

            double max = double.MinValue;
            bool found = false;

            for (int i = 0; i < rows; i++)
            {
                if (double.TryParse(matrix[i, columnIndex], out double val))
                {
                    if (val > max) max = val;
                    found = true;
                }
            }
            return found ? Math.Round(max, 2) : 0;
        }

        public string[,] SearchData(string[,] matrix, string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return matrix;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            string lowerQuery = query.ToLower();
            int matchCount = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] != null && matrix[i, j].ToLower().Contains(lowerQuery))
                    {
                        matchCount++;
                        break;
                    }
                }
            }

            string[,] result = new string[matchCount, cols];
            int currentIndex = 0;

            for (int i = 0; i < rows; i++)
            {
                bool match = false;
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] != null && matrix[i, j].ToLower().Contains(lowerQuery))
                    {
                        match = true;
                        break;
                    }
                }

                if (match)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        result[currentIndex, j] = matrix[i, j];
                    }
                    currentIndex++;
                }
            }

            return result;
        }

        public string[,] FilterByColumn(string[,] matrix, int columnIndex, string filterValue)
        {
            if (string.IsNullOrWhiteSpace(filterValue) || filterValue == "Все") return matrix;

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int matchCount = 0;

            for (int i = 0; i < rows; i++)
            {
                if (string.Equals(matrix[i, columnIndex], filterValue, StringComparison.OrdinalIgnoreCase))
                {
                    matchCount++;
                }
            }

            string[,] result = new string[matchCount, cols];
            int currentIndex = 0;

            for (int i = 0; i < rows; i++)
            {
                if (string.Equals(matrix[i, columnIndex], filterValue, StringComparison.OrdinalIgnoreCase))
                {
                    for (int j = 0; j < cols; j++)
                    {
                        result[currentIndex, j] = matrix[i, j];
                    }
                    currentIndex++;
                }
            }

            return result;
        }

        public string[,] SortByColumn(string[,] matrix, int columnIndex, bool ascending = true)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            if (rows <= 1) return matrix;
            string[,] result = new string[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = matrix[i, j];
                }
            }

            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = 0; j < rows - i - 1; j++)
                {
                    int cmp;
                    if (double.TryParse(result[j, columnIndex], out double numA) && double.TryParse(result[j + 1, columnIndex], out double numB))
                    {
                        cmp = numA.CompareTo(numB);
                    }
                    else
                    {
                        cmp = string.Compare(result[j, columnIndex], result[j + 1, columnIndex], StringComparison.OrdinalIgnoreCase);
                    }

                    bool needSwap = ascending ? (cmp > 0) : (cmp < 0);

                    if (needSwap)
                    {
                        for (int k = 0; k < cols; k++)
                        {
                            string temp = result[j, k];
                            result[j, k] = result[j + 1, k];
                            result[j + 1, k] = temp;
                        }
                    }
                }
            }

            return result;
        }
    }
}
