using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using _1624_Gadzhieva.Classes;

namespace _1624_Gadzhieva.Pages
{
    /// <summary>Транспортная задача.</summary>
    public partial class TransportPage : Page
    {
        /// <summary>Поставщики.</summary>
        private const int M = 3;
        /// <summary>Потребители.</summary>
        private const int N = 5;
        /// <summary>Границы тарифа.</summary>
        private const int MinCost = 1, MaxCost = 1000;
        /// <summary>Границы запаса.</summary>
        private const int MinVolume = 1, MaxVolume = 10000;

        /// <summary>Вариант 3.</summary>
        private static readonly int[] DefaultSupply = { 230, 250, 170 };
        private static readonly int[] DefaultDemand = { 140, 90, 160, 110, 150 };
        private static readonly int[,] DefaultCost =
        {
            { 40, 19, 25, 25, 35 },
            { 49, 26, 27, 18, 38 },
            { 46, 27, 36, 40, 45 }
        };

        private readonly TextBox[,] _costBoxes = new TextBox[M, N];
        private readonly TextBox[] _supplyBoxes = new TextBox[M];
        private readonly TextBox[] _demandBoxes = new TextBox[N];

        /// <summary>Конструктор.</summary>
        public TransportPage()
        {
            InitializeComponent();
            BuildInputGrid();
            FillDefault();
        }

        /// <summary>Таблица ввода.</summary>
        private void BuildInputGrid()
        {
            for (int c = 0; c <= N + 1; c++)
                GridInput.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(90) });
            for (int r = 0; r <= M + 1; r++)
                GridInput.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            AddLabel("Поставщик", 0, 0);
            for (int j = 0; j < N; j++) AddLabel($"B{j + 1}", 0, j + 1);
            AddLabel("Запасы", 0, N + 1);

            for (int i = 0; i < M; i++)
            {
                AddLabel($"A{i + 1}", i + 1, 0);
                for (int j = 0; j < N; j++)
                    _costBoxes[i, j] = AddBox(i + 1, j + 1, $"Тариф c{i + 1}{j + 1}: от {MinCost} до {MaxCost}");
                _supplyBoxes[i] = AddBox(i + 1, N + 1, $"Запас a{i + 1}: от {MinVolume} до {MaxVolume}");
            }

            AddLabel("Потребности", M + 1, 0);
            for (int j = 0; j < N; j++)
                _demandBoxes[j] = AddBox(M + 1, j + 1, $"Потребность b{j + 1}: от {MinVolume} до {MaxVolume}");
        }

        private void AddLabel(string text, int row, int col)
        {
            var tb = new TextBlock { Text = text, FontWeight = FontWeights.Bold, Margin = new Thickness(8, 0, 0, 0) };
            Grid.SetRow(tb, row);
            Grid.SetColumn(tb, col);
            GridInput.Children.Add(tb);
        }

        private TextBox AddBox(int row, int col, string tip)
        {
            var box = new TextBox { MaxLength = 5, ToolTip = tip, Margin = new Thickness(4) };
            box.PreviewTextInput += OnlyDigits_PreviewTextInput;
            DataObject.AddPastingHandler(box, OnPaste);
            Grid.SetRow(box, row);
            Grid.SetColumn(box, col);
            GridInput.Children.Add(box);
            return box;
        }

        /// <summary>Только цифры.</summary>
        private void OnlyDigits_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$");
        }

        /// <summary>Запрет вставки.</summary>
        private void OnPaste(object sender, DataObjectPastingEventArgs e)
        {
            string text = e.DataObject.GetData(typeof(string)) as string;
            if (text == null || !Regex.IsMatch(text, "^[0-9]+$"))
                e.CancelCommand();
        }

        /// <summary>Заполнение варианта 3.</summary>
        private void FillDefault()
        {
            for (int i = 0; i < M; i++)
            {
                for (int j = 0; j < N; j++)
                    _costBoxes[i, j].Text = DefaultCost[i, j].ToString();
                _supplyBoxes[i].Text = DefaultSupply[i].ToString();
            }
            for (int j = 0; j < N; j++)
                _demandBoxes[j].Text = DefaultDemand[j].ToString();
            DataGridPlan.ItemsSource = null;
            TextBlockMethod.Text = "";
            TextBlockResult.Text = "";
        }

        /// <summary>Чтение числа.</summary>
        private int ReadValue(TextBox box, int min, int max)
        {
            if (!int.TryParse(box.Text, out int value) || value < min || value > max)
            {
                box.Focus();
                throw new FormatException($"Значение «{box.Text}» вне допустимого диапазона [{min}; {max}].\n{box.ToolTip}");
            }
            return value;
        }

        /// <summary>Создание решателя.</summary>
        private TransportSolver CreateSolver()
        {
            int[] a = new int[M];
            int[] b = new int[N];
            int[,] c = new int[M, N];
            for (int i = 0; i < M; i++)
            {
                for (int j = 0; j < N; j++)
                    c[i, j] = ReadValue(_costBoxes[i, j], MinCost, MaxCost);
                a[i] = ReadValue(_supplyBoxes[i], MinVolume, MaxVolume);
            }
            for (int j = 0; j < N; j++)
                b[j] = ReadValue(_demandBoxes[j], MinVolume, MaxVolume);
            return new TransportSolver(a, b, c);
        }

        /// <summary>Вывод плана.</summary>
        private void ShowPlan(string method, TransportSolver solver, int?[,] plan)
        {
            var table = new DataTable();
            table.Columns.Add("Поставщик");
            for (int j = 0; j < N; j++) table.Columns.Add($"B{j + 1}");
            for (int i = 0; i < M; i++)
            {
                var row = table.NewRow();
                row[0] = $"A{i + 1}";
                for (int j = 0; j < N; j++)
                    row[j + 1] = plan[i, j].HasValue ? plan[i, j].ToString() : "";
                table.Rows.Add(row);
            }
            DataGridPlan.ItemsSource = table.DefaultView;
            TextBlockMethod.Text = $"Опорный план ({method})";

            int filled = TransportSolver.FilledCells(plan);
            string degenerate = filled < M + N - 1 ? " (план вырожденный)" : "";
            TextBlockResult.Text = $"Суммарные затраты F = {solver.TotalCost(plan)} ед.\n" +
                                   $"Заполнено клеток: {filled} из m + n - 1 = {M + N - 1}{degenerate}";
        }

        /// <summary>Северо-западный угол.</summary>
        private void ButtonNorthWest_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var solver = CreateSolver();
                ShowPlan("метод северо-западного угла", solver, solver.NorthWestCorner());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>Минимальный элемент.</summary>
        private void ButtonMinElement_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var solver = CreateSolver();
                ShowPlan("метод минимального элемента", solver, solver.MinimalElement());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>Сброс.</summary>
        private void ButtonReset_Click(object sender, RoutedEventArgs e)
        {
            FillDefault();
        }
    }
}
