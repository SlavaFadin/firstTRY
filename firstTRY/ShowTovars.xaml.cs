using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace firstTRY
{
    public partial class ShowTovars : Window
    {
        private Users _user;
        private int _role; // 0=гость, 1=админ, 2=менеджер, 3=клиент
        private firstTryDEMOEntities _db = new firstTryDEMOEntities();
        private List<TovarVM> _all = new List<TovarVM>();
        private static AddTovar _editWin;

        public ShowTovars(Users user)
        {
            InitializeComponent();

            try
            {
                _user = user;

                // id_type_user — Nullable<int>, если null — считаем гостем (0)
                _role = (user != null && user.id_type_user.HasValue)
                    ? user.id_type_user.Value
                    : 0;

                TxtUserName.Text = user != null ? user.fio : "Гость";

                SetupUI();
                LoadAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SetupUI()
        {
            try
            {
                // Фильтры — админ (1) и менеджер (2)
                if (_role == 1 || _role == 2)
                {
                    PanelFilters.Visibility = Visibility.Visible;

                    CmbDiscount.Items.Add("Все диапазоны");
                    CmbDiscount.Items.Add("0 – 11.99%");
                    CmbDiscount.Items.Add("12 – 18.99%");
                    CmbDiscount.Items.Add("19% и более");
                    CmbDiscount.SelectedIndex = 0;

                    CmbSort.Items.Add("Без сортировки");
                    CmbSort.Items.Add("Количество на складе ↑");
                    CmbSort.Items.Add("Количество на складе ↓");
                    CmbSort.Items.Add("Цена ↑");
                    CmbSort.Items.Add("Цена ↓");
                    CmbSort.Items.Add("Скидка ↑");
                    CmbSort.Items.Add("Скидка ↓");
                    CmbSort.SelectedIndex = 0;
                }

                // Кнопка добавить — только админ (1)
                if (_role == 1)
                    BtnAdd.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка настройки интерфейса: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadAll()
        {
            try
            {
                _all = _db.Tovar
                    .Include("CategoryTovar")
                    .ToList()
                    .Select(t => new TovarVM { Source = t })
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                _all = new List<TovarVM>();
            }

            Filter(null, null);
        }

        private void Filter(object sender, object e)
        {
            try
            {
                if (_all == null || _all.Count == 0)
                {
                    Lv.ItemsSource = null;
                    return;
                }

                var result = _all.AsEnumerable();

                // Поиск по всем текстовым полям
                var searchText = TxtSearch?.Text ?? "";
                if (!string.IsNullOrEmpty(searchText))
                {
                    var q = searchText.ToLower();
                    result = result.Where(t =>
                        (t.Source.name_tovar ?? "").ToLower().Contains(q) ||
                        (t.Source.desc ?? "").ToLower().Contains(q) ||
                        (t.Source.proisvods ?? "").ToLower().Contains(q) ||
                        (t.Source.postavshik ?? "").ToLower().Contains(q) ||
                        (t.Source.CategoryTovar?.category ?? "").ToLower().Contains(q) ||
                        (t.Source.ed_size ?? "").ToLower().Contains(q));
                }

                // Фильтр по диапазону скидки
                switch (CmbDiscount?.SelectedIndex ?? 0)
                {
                    case 1: result = result.Where(t => (t.Source.sale ?? 0) < 12); break;
                    case 2: result = result.Where(t => (t.Source.sale ?? 0) >= 12 && (t.Source.sale ?? 0) < 19); break;
                    case 3: result = result.Where(t => (t.Source.sale ?? 0) >= 19); break;
                }

                // Сортировка
                switch (CmbSort?.SelectedIndex ?? 0)
                {
                    case 1: result = result.OrderBy(t => t.Source.cont_in_warehouse); break;
                    case 2: result = result.OrderByDescending(t => t.Source.cont_in_warehouse); break;
                    case 3: result = result.OrderBy(t => t.Source.price); break;
                    case 4: result = result.OrderByDescending(t => t.Source.price); break;
                    case 5: result = result.OrderBy(t => t.Source.sale); break;
                    case 6: result = result.OrderByDescending(t => t.Source.sale); break;
                }

                var list = result.ToList();
                Lv.ItemsSource = list;

                Lv.Dispatcher.InvokeAsync(() => ApplyRowColors(list),
                    System.Windows.Threading.DispatcherPriority.Loaded);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyRowColors(List<TovarVM> list)
        {
            try
            {
                foreach (var vm in list)
                {
                    var row = Lv.ItemContainerGenerator.ContainerFromItem(vm) as ListViewItem;
                    if (row == null) continue;

                    if (vm.IsOutOfStock)
                        row.Background = Brushes.Gray;
                    else if (vm.IsHighDiscount)
                        row.Background = new SolidColorBrush(Color.FromRgb(0x48, 0x3D, 0x8B));
                    else
                        row.Background = Brushes.White;
                }
            }
            catch { }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_editWin != null) { _editWin.Focus(); return; }
                _editWin = new AddTovar(null, _db);
                _editWin.Closed += (s, ev) => { _editWin = null; LoadAll(); };
                _editWin.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось открыть окно добавления: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Lv_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (_role != 1) return;
                var vm = Lv.SelectedItem as TovarVM;
                if (vm == null) return;
                if (_editWin != null) { _editWin.Focus(); return; }
                _editWin = new AddTovar(vm.Source, _db);
                _editWin.Closed += (s, ev) => { _editWin = null; LoadAll(); };
                _editWin.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось открыть окно редактирования: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                new MainWindow().Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при выходе: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}