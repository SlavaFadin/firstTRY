using System.Linq;
using System.Windows;

namespace firstTRY
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            var db = new firstTryDEMOEntities();
            var login = TxtLogin.Text.Trim();
            var pass = TxtPass.Password.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Введите логин и пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var user = db.Users.FirstOrDefault(u => u.login == login && u.pass == pass);

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            new ShowTovars(user).Show();
            this.Close();
        }

        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            new ShowTovars(null).Show();
            this.Close();
        }
    }
}