using Domain;
using Services;
using System.Windows;

namespace HashApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            using var db = new HashAppContext();
            
            db.Database.EnsureCreated();
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow registerWindow = new RegisterWindow();
            this.Close();
            registerWindow.Show();
        }

        private void btnAuth_Click(object sender, RoutedEventArgs e)
        {
            if (!IsFullData())
            {
                MessageBox.Show("Не все данные заполнены", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            using var db = new HashAppContext();

            var user = db.Users.FirstOrDefault(x => x.Login == tbLogin.Text);

            if(user is null)
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if(!HashService.TryVefify(tbPassword.Text, user.Password))
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBox.Show("Успешная авторизация", "Ecgt[", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private bool IsFullData()
        {
            if (string.IsNullOrWhiteSpace(tbLogin.Text) || string.IsNullOrWhiteSpace(tbPassword.Text))
                return false;
            return true;
        }
    }
}