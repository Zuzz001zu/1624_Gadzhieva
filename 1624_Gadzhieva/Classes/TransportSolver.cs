using System;
using System.Collections.Generic;
using System.Linq;

namespace _1624_Gadzhieva.Classes
{
    /// <summary>Опорный план транспортной задачи.</summary>
    public class TransportSolver
    {
        /// <summary>Запасы.</summary>
        public int[] Supply { get; }

        /// <summary>Потребности.</summary>
        public int[] Demand { get; }

        /// <summary>Тарифы.</summary>
        public int[,] Cost { get; }

        /// <summary>Конструктор.</summary>
        public TransportSolver(int[] supply, int[] demand, int[,] cost)
        {
            if (cost.GetLength(0) != supply.Length || cost.GetLength(1) != demand.Length)
                throw new ArgumentException("Размер матрицы тарифов не соответствует числу поставщиков и потребителей.");
            if (supply.Sum() != demand.Sum())
                throw new ArgumentException($"Задача открытая: сумма запасов ({supply.Sum()}) не равна сумме потребностей ({demand.Sum()}).");
            Supply = supply;
            Demand = demand;
            Cost = cost;
        }

        /// <summary>Северо-западный угол.</summary>
        public int?[,] NorthWestCorner()
        {
            int m = Supply.Length, n = Demand.Length;
            int[] a = (int[])Supply.Clone();
            int[] b = (int[])Demand.Clone();
            var plan = new int?[m, n];
            int i = 0, j = 0;
            while (i < m && j < n)
            {
                int q = Math.Min(a[i], b[j]);
                plan[i, j] = q;
                a[i] -= q;
                b[j] -= q;
                if (a[i] == 0 && i < m - 1) i++;
                else j++;
            }
            return plan;
        }

        /// <summary>Минимальный элемент.</summary>
        public int?[,] MinimalElement()
        {
            int m = Supply.Length, n = Demand.Length;
            int[] a = (int[])Supply.Clone();
            int[] b = (int[])Demand.Clone();
            var plan = new int?[m, n];
            bool[] rowClosed = new bool[m];
            bool[] colClosed = new bool[n];

            var cells = new List<Tuple<int, int>>();
            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++)
                    cells.Add(Tuple.Create(i, j));
            cells = cells.OrderBy(c => Cost[c.Item1, c.Item2]).ToList();

            foreach (var c in cells)
            {
                int i = c.Item1, j = c.Item2;
                if (rowClosed[i] || colClosed[j]) continue;
                int q = Math.Min(a[i], b[j]);
                plan[i, j] = q;
                a[i] -= q;
                b[j] -= q;
                if (a[i] == 0) rowClosed[i] = true;
                if (b[j] == 0) colClosed[j] = true;
            }
            return plan;
        }

        /// <summary>Затраты F.</summary>
        public int TotalCost(int?[,] plan)
        {
            int sum = 0;
            for (int i = 0; i < plan.GetLength(0); i++)
                for (int j = 0; j < plan.GetLength(1); j++)
                    if (plan[i, j].HasValue)
                        sum += plan[i, j].Value * Cost[i, j];
            return sum;
        }

        /// <summary>Число заполненных клеток.</summary>
        public static int FilledCells(int?[,] plan)
        {
            int count = 0;
            foreach (var x in plan)
                if (x.HasValue) count++;
            return count;
        }
    }
}
