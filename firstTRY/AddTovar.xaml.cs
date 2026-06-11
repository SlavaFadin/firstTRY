using System;
using System.Linq;
using System.Windows;

namespace firstTRY
{
    public partial class AddTovar : Window
    {
        private Tovar _tovar; // null = добавление, not null = редактирование
        private firstTryDEMOEntities _db;

        public AddTovar(Tovar tovar, firstTryDEMOEntities db)
        {
            InitializeComponent();
            _tovar = tovar;
            _db = db;

            // Загружаем выпадающие списки
            CmbCat.ItemsSource = _db.CategoryTovar.ToList();
            CmbPost.ItemsSource = _db.Tovar
                .Where(t => t.postavshik != null)
                .Select(t => t.postavshik)
                .Distinct().ToList();

            if (_tovar == null)
            {
                // Режим добавления — ID не показываем
                Title = "Добавление товара";
                PanelId.Visibility = Visibility.Collapsed;
            }
            else
            {
                // Режим редактирования — заполняем все поля
                Title = "Редактирование товара";
                PanelId.Visibility = Visibility.Visible;
                BtnDel.Visibility = Visibility.Visible;

                TxtId.Text = _tovar.id_tovar.ToString();
                TxtName.Text = _tovar.name_tovar;
                TxtDesc.Text = _tovar.desc;
                TxtProizv.Text = _tovar.proisvods;
                CmbPost.Text = _tovar.postavshik;
                TxtPrice.Text = _tovar.price?.ToString("F2");
                TxtEd.Text = _tovar.ed_size;
                TxtCount.Text = _tovar.cont_in_warehouse?.ToString();
                TxtSale.Text = _tovar.sale?.ToString();
                CmbCat.SelectedValue = _tovar.id_category;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(TxtName.Text))
            {
                MessageBox.Show("Введите наименование товара.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!Int32.TryParse(TxtPrice.Text, out var price) || price < 0)
            {
                MessageBox.Show("Цена должна быть числом и не может быть отрицательной.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(TxtCount.Text, out var count) || count < 0)
            {
                MessageBox.Show("Количество должно быть целым числом и не может быть отрицательным.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Int32.TryParse(TxtSale.Text, out var sale);

            if (_tovar == null)
            {
                // Добавление нового товара
                _tovar = new Tovar();
                _tovar.photo = "./image/picture.png"; // всегда заглушка
                _db.Tovar.Add(_tovar);
            }

            // Записываем поля
            _tovar.name_tovar = TxtName.Text.Trim();
            _tovar.desc = TxtDesc.Text.Trim();
            _tovar.proisvods = TxtProizv.Text.Trim();
            _tovar.postavshik = CmbPost.Text.Trim();
            _tovar.price = price;
            _tovar.ed_size = TxtEd.Text.Trim();
            _tovar.cont_in_warehouse = count;
            _tovar.sale = sale;
            _tovar.id_category = (int?)CmbCat.SelectedValue;

            _db.SaveChanges();

            MessageBox.Show("Товар успешно сохранён.", "Готово",
                MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }

        private void BtnDel_Click(object sender, RoutedEventArgs e)
        {
            if (_tovar == null) return;

            // Нельзя удалить товар, который есть в заказах
            if (_db.DataOrders.Any(d => d.id_tovar == _tovar.id_tovar))
            {
                MessageBox.Show("Невозможно удалить товар: он присутствует в одном или нескольких заказах.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить товар «{_tovar.name_tovar}»? Это действие необратимо.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            _db.Tovar.Remove(_tovar);
            _db.SaveChanges();

            MessageBox.Show("Товар удалён.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }
    }
}