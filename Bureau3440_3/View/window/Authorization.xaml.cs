using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Bureau3440_3.View.window
{
	/// <summary>
	/// Логика взаимодействия для Authorization.xaml
	/// </summary>
	public partial class Authorization : Window
	{
		public Authorization()
		{
			InitializeComponent();
		}
		private void CloseButton_Click(object sender, RoutedEventArgs e)
		{
			Application.Current.Shutdown();
		}

		private void LoginButton_Click(object sender, RoutedEventArgs e)
		{
			string login = LoginTextBox.Text.Trim();
			string password = PasswordBox.Password;

			// Проверка на пустые поля
			if (string.IsNullOrWhiteSpace(login))
			{
				ShowError("Введите логин");
				return;
			}

			if (string.IsNullOrWhiteSpace(password))
			{
				ShowError("Введите пароль");
				return;
			}

			// Проверка пользователя
			var user = UserManager.Authenticate(login, password);

			if (user != null)
			{
				// Открываем главное окно
				Menu Menu = new Menu();
				Menu.Show();

				// Закрываем окно авторизации
				this.Close();
			}
			else
			{
				ShowError("Неверный логин или пароль");
				PasswordBox.Clear();
			}
		}

		private void RegisterButton_Click(object sender, RoutedEventArgs e)
		{
			Registration Registration = new Registration();
			Registration.Show();
			this.Hide();
		}

		private void ShowError(string message)
		{
			ErrorMessage.Text = message;
			ErrorMessage.Visibility = Visibility.Visible;

			// Скрываем сообщение через 3 секунды
			var timer = new System.Windows.Threading.DispatcherTimer
			{
				Interval = TimeSpan.FromSeconds(3)
			};
			timer.Tick += (s, ev) =>
			{
				ErrorMessage.Visibility = Visibility.Collapsed;
				timer.Stop();
			};
			timer.Start();
		}
	}
}
