using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
	/// Логика взаимодействия для Registration.xaml
	/// </summary>
	public partial class Registration : Window
	{
		public Registration()
		{
			InitializeComponent();
		}
		private void CloseButton_Click(object sender, RoutedEventArgs e)
		{
			Application.Current.Shutdown();
		}

		private void RegisterButton_Click(object sender, RoutedEventArgs e)
		{
			string fullName = FullNameTextBox.Text.Trim();
			string login = LoginTextBox.Text.Trim();
			string email = EmailTextBox.Text.Trim();
			string password = PasswordBox.Password;
			string confirmPassword = ConfirmPasswordBox.Password;

			// Валидация
			if (string.IsNullOrWhiteSpace(fullName))
			{
				ShowError("Введите ФИО");
				return;
			}

			if (string.IsNullOrWhiteSpace(login))
			{
				ShowError("Введите логин");
				return;
			}

			if (string.IsNullOrWhiteSpace(email))
			{
				ShowError("Введите Email");
				return;
			}

			if (!IsValidEmail(email))
			{
				ShowError("Введите корректный Email");
				return;
			}

			if (string.IsNullOrWhiteSpace(password))
			{
				ShowError("Введите пароль");
				return;
			}

			if (password.Length < 4)
			{
				ShowError("Пароль должен содержать минимум 4 символа");
				return;
			}

			if (password != confirmPassword)
			{
				ShowError("Пароли не совпадают");
				return;
			}

			// Проверка на существующего пользователя
			if (UserManager.UserExists(login))
			{
				ShowError("Пользователь с таким логином уже существует");
				return;
			}

			if (UserManager.EmailExists(email))
			{
				ShowError("Пользователь с таким Email уже существует");
				return;
			}

			// Регистрация пользователя
			var user = new User
			{
				FullName = fullName,
				Login = login,
				Email = email,
				Password = password,
				Role = "Пользователь"
			};

			UserManager.RegisterUser(user);

			MessageBox.Show("Регистрация успешно завершена!", "Успех",
				MessageBoxButton.OK, MessageBoxImage.Information);

			// Возвращаемся к окну авторизации
			Authorization Authorization = new Authorization();
			Authorization.Show();
			this.Close();
		}

		private void LoginButton_Click(object sender, RoutedEventArgs e)
		{
			Authorization Authorization = new Authorization();
			Authorization.Show();
			this.Close();
		}

		private void ShowError(string message)
		{
			ErrorMessage.Text = message;
			ErrorMessage.Visibility = Visibility.Visible;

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

		private bool IsValidEmail(string email)
		{
			try
			{
				var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
				return regex.IsMatch(email);
			}
			catch
			{
				return false;
			}
		}
	}
}
	

