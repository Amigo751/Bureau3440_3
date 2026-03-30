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
	/// Логика взаимодействия для Klient.xaml
	/// </summary>
	public partial class Klient : Window
	{
		public Klient()
		{
			InitializeComponent();
			// Устанавливаем обработчики для валидации
			EmailTextBox.LostFocus += EmailTextBox_LostFocus;
			PhoneTextBox.LostFocus += PhoneTextBox_LostFocus;

			// Добавляем обработчик для проверки ввода в поле телефона
			PhoneTextBox.PreviewTextInput += PhoneTextBox_PreviewTextInput;
			PhoneTextBox.TextChanged += PhoneTextBox_TextChanged;

			// Запрещаем вставку некорректных данных в поле телефона
			DataObject.AddPastingHandler(PhoneTextBox, OnPhonePaste);
		}

		private void SaveButton_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				// Сначала сбрасываем предыдущие сообщения
				ClearMessages();

				// Валидация полей
				if (!ValidateForm())
					return;

				// Создание объекта клиента
				var client = new Client
				{
					FullName = FullNameTextBox.Text.Trim(),
					Phone = FormatPhoneNumber(PhoneTextBox.Text.Trim()),
					Email = EmailTextBox.Text.Trim(),
					Gender = MaleRadioButton.IsChecked == true ? "Мужской" : "Женский",
					DateAdded = DateTime.Now
				};

				// Сохранение клиента
				bool saved = SaveClientToDatabase(client);

				if (saved)
				{
					ShowSuccess($"Клиент \"{client.FullName}\" успешно добавлен!");

					// Очищаем форму после успешного сохранения
					ClearForm();

					// Отправляем событие обновления списка клиентов
					OnClientAdded(client);
				}
				else
				{
					ShowError("Произошла ошибка при сохранении клиента. Попробуйте еще раз.");
				}
			}
			catch (Exception ex)
			{
				ShowError($"Ошибка: {ex.Message}");
			}
		}

		private bool ValidateForm()
		{
			// Проверка ФИО
			if (string.IsNullOrWhiteSpace(FullNameTextBox.Text))
			{
				ShowError("Пожалуйста, введите ФИО клиента");
				FullNameTextBox.Focus();
				HighlightError(FullNameTextBox, true);
				return false;
			}

			string fullName = FullNameTextBox.Text.Trim();
			string[] nameParts = fullName.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

			if (nameParts.Length < 2)
			{
				ShowError("Введите полное ФИО (Фамилия и Имя)");
				FullNameTextBox.Focus();
				HighlightError(FullNameTextBox, true);
				return false;
			}

			if (nameParts.Length > 3)
			{
				ShowError("ФИО должно содержать не более 3 слов (Фамилия, Имя, Отчество)");
				FullNameTextBox.Focus();
				HighlightError(FullNameTextBox, true);
				return false;
			}

			// Проверка каждого слова на наличие только букв
			foreach (string part in nameParts)
			{
				if (!Regex.IsMatch(part, @"^[а-яА-Яa-zA-Z-]+$"))
				{
					ShowError("ФИО должно содержать только буквы и дефис");
					FullNameTextBox.Focus();
					HighlightError(FullNameTextBox, true);
					return false;
				}
			}

			HighlightError(FullNameTextBox, false);

			// Проверка телефона
			string phone = PhoneTextBox.Text.Trim();
			if (string.IsNullOrWhiteSpace(phone))
			{
				ShowError("Пожалуйста, введите номер телефона");
				PhoneTextBox.Focus();
				HighlightError(PhoneTextBox, true);
				return false;
			}

			if (!IsValidPhone(phone))
			{
				ShowError("Введите корректный номер телефона в формате +7 (XXX) XXX-XX-XX");
				PhoneTextBox.Focus();
				HighlightError(PhoneTextBox, true);
				return false;
			}

			HighlightError(PhoneTextBox, false);

			// Проверка email
			string email = EmailTextBox.Text.Trim();
			if (string.IsNullOrWhiteSpace(email))
			{
				ShowError("Пожалуйста, введите email");
				EmailTextBox.Focus();
				HighlightError(EmailTextBox, true);
				return false;
			}

			if (!IsValidEmail(email))
			{
				ShowError("Введите корректный email адрес (например: name@domain.ru)");
				EmailTextBox.Focus();
				HighlightError(EmailTextBox, true);
				return false;
			}

			HighlightError(EmailTextBox, false);

			// Проверка на существующего клиента
			if (ClientExists(phone, email))
			{
				ShowError("Клиент с таким телефоном или email уже существует");
				return false;
			}

			return true;
		}

		private void HighlightError(Control control, bool isError)
		{
			if (isError)
			{
				control.BorderBrush = (SolidColorBrush)FindResource("ErrorBrush");
				control.BorderThickness = new Thickness(2);
			}
			else
			{
				control.BorderBrush = (SolidColorBrush)FindResource("AccentBrush");
				control.BorderThickness = new Thickness(1);
			}
		}

		private bool SaveClientToDatabase(Client client)
		{
			try
			{
				ClientStorage.AddClient(client);
				return true;
			}
			catch
			{
				return false;
			}
		}

		private bool IsValidPhone(string phone)
		{
			// Очищаем номер от лишних символов
			string cleanPhone = CleanPhoneNumber(phone);

			// Проверяем, что номер состоит из 11 цифр и начинается с 7 или 8
			if (cleanPhone.Length != 11)
				return false;

			Regex phoneRegex = new Regex(@"^[78]\d{10}$");
			return phoneRegex.IsMatch(cleanPhone);
		}

		private bool IsValidEmail(string email)
		{
			try
			{
				// Более строгая валидация email
				var regex = new Regex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
				return regex.IsMatch(email);
			}
			catch
			{
				return false;
			}
		}

		private bool ClientExists(string phone, string email)
		{
			// Проверка на существующего клиента
			var existingClients = ClientStorage.GetAllClients();
			string cleanPhone = CleanPhoneNumber(phone);

			foreach (var client in existingClients)
			{
				string existingCleanPhone = CleanPhoneNumber(client.Phone);
				if (existingCleanPhone == cleanPhone ||
					client.Email.Equals(email, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}

			return false;
		}

		private string CleanPhoneNumber(string phone)
		{
			if (string.IsNullOrWhiteSpace(phone))
				return string.Empty;

			// Удаляем все нецифровые символы
			return Regex.Replace(phone, @"[^\d]", "");
		}

		private string FormatPhoneNumber(string phone)
		{
			string cleanPhone = CleanPhoneNumber(phone);

			if (cleanPhone.Length == 11)
			{
				// Форматируем номер: +7 (XXX) XXX-XX-XX
				return $"+{cleanPhone[0]} ({cleanPhone.Substring(1, 3)}) {cleanPhone.Substring(4, 3)}-{cleanPhone.Substring(7, 2)}-{cleanPhone.Substring(9, 2)}";
			}
			else if (cleanPhone.Length == 10 && cleanPhone[0] == '9')
			{
				// Если номер без +7, добавляем
				return $"+7 ({cleanPhone.Substring(0, 3)}) {cleanPhone.Substring(3, 3)}-{cleanPhone.Substring(6, 2)}-{cleanPhone.Substring(8, 2)}";
			}

			return phone;
		}

		private void PhoneTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			// Автоматическое форматирование телефона
			string phone = PhoneTextBox.Text;
			string cleanPhone = CleanPhoneNumber(phone);

			if (cleanPhone.Length > 0 && cleanPhone.Length <= 11)
			{
				string formatted = "";
				int cursorPosition = PhoneTextBox.SelectionStart;
				int oldLength = phone.Length;

				if (cleanPhone.Length >= 1)
				{
					formatted = $"+{cleanPhone[0]}";
				}
				if (cleanPhone.Length >= 2)
				{
					int remaining = Math.Min(3, cleanPhone.Length - 1);
					formatted += $" ({cleanPhone.Substring(1, remaining)}";
					if (remaining == 3) formatted += ")";
				}
				if (cleanPhone.Length >= 5)
				{
					int start = 4;
					int length = Math.Min(3, cleanPhone.Length - start);
					formatted += $" {cleanPhone.Substring(start, length)}";
					if (length == 3) formatted += "-";
				}
				if (cleanPhone.Length >= 8)
				{
					int start = 7;
					int length = Math.Min(2, cleanPhone.Length - start);
					formatted += $"{cleanPhone.Substring(start, length)}";
					if (length == 2 && cleanPhone.Length >= 10) formatted += "-";
				}
				if (cleanPhone.Length >= 10)
				{
					int start = 9;
					int length = Math.Min(2, cleanPhone.Length - start);
					formatted += $"{cleanPhone.Substring(start, length)}";
				}

				if (formatted != phone && !string.IsNullOrWhiteSpace(formatted))
				{
					PhoneTextBox.Text = formatted;
					PhoneTextBox.SelectionStart = Math.Min(cursorPosition + (formatted.Length - oldLength), formatted.Length);
				}
			}
		}

		private void PhoneTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
		{
			// Разрешаем только цифры
			Regex regex = new Regex(@"^[0-9]+$");
			e.Handled = !regex.IsMatch(e.Text);
		}

		private void OnPhonePaste(object sender, DataObjectPastingEventArgs e)
		{
			if (e.DataObject.GetDataPresent(typeof(string)))
			{
				string pastedText = (string)e.DataObject.GetData(typeof(string));
				// Удаляем все нецифровые символы из вставляемого текста
				string cleaned = Regex.Replace(pastedText, @"[^\d]", "");
				if (!string.IsNullOrWhiteSpace(cleaned))
				{
					e.CancelCommand();
					PhoneTextBox.Text = cleaned;
					PhoneTextBox.SelectionStart = PhoneTextBox.Text.Length;
				}
			}
		}

		private void EmailTextBox_LostFocus(object sender, RoutedEventArgs e)
		{
			string email = EmailTextBox.Text.Trim();
			if (!string.IsNullOrWhiteSpace(email))
			{
				if (!IsValidEmail(email))
				{
					ShowError("Введите корректный email адрес");
					HighlightError(EmailTextBox, true);
				}
				else
				{
					HighlightError(EmailTextBox, false);
				}
			}
			else
			{
				HighlightError(EmailTextBox, false);
			}
		}

		private void PhoneTextBox_LostFocus(object sender, RoutedEventArgs e)
		{
			string phone = PhoneTextBox.Text.Trim();
			if (!string.IsNullOrWhiteSpace(phone))
			{
				if (!IsValidPhone(phone))
				{
					ShowError("Введите корректный номер телефона");
					HighlightError(PhoneTextBox, true);
				}
				else
				{
					// Форматируем номер при потере фокуса
					PhoneTextBox.Text = FormatPhoneNumber(phone);
					HighlightError(PhoneTextBox, false);
				}
			}
			else
			{
				HighlightError(PhoneTextBox, false);
			}
		}

		private void ClearFormButton_Click(object sender, RoutedEventArgs e)
		{
			ClearForm();
		}

		private void ClearForm()
		{
			FullNameTextBox.Clear();
			PhoneTextBox.Clear();
			EmailTextBox.Clear();
			MaleRadioButton.IsChecked = true;

			ClearMessages();

			// Сбрасываем подсветку ошибок
			HighlightError(FullNameTextBox, false);
			HighlightError(PhoneTextBox, false);
			HighlightError(EmailTextBox, false);

			FullNameTextBox.Focus();
		}

		private void ClearMessages()
		{
			ErrorMessage.Visibility = Visibility.Collapsed;
			SuccessMessage.Visibility = Visibility.Collapsed;
		}

		private void ShowError(string message)
		{
			SuccessMessage.Visibility = Visibility.Collapsed;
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

		private void ShowSuccess(string message)
		{
			ErrorMessage.Visibility = Visibility.Collapsed;
			SuccessMessage.Text = message;
			SuccessMessage.Visibility = Visibility.Visible;

			// Скрываем сообщение через 3 секунды
			var timer = new System.Windows.Threading.DispatcherTimer
			{
				Interval = TimeSpan.FromSeconds(3)
			};
			timer.Tick += (s, ev) =>
			{
				SuccessMessage.Visibility = Visibility.Collapsed;
				timer.Stop();
			};
			timer.Start();
		}

		private void CloseButton_Click(object sender, RoutedEventArgs e)
		{
			this.Close();
		}

		// Событие добавления клиента
		public event EventHandler<ClientAddedEventArgs> ClientAdded;

		protected virtual void OnClientAdded(Client client)
		{
			ClientAdded?.Invoke(this, new ClientAddedEventArgs(client));
		}
	}

	// Класс клиента
	public class Client
	{
		public int Id { get; set; }
		public string FullName { get; set; }
		public string Phone { get; set; }
		public string Email { get; set; }
		public string Gender { get; set; }
		public DateTime DateAdded { get; set; }
	}

	// Аргументы события добавления клиента
	public class ClientAddedEventArgs : EventArgs
	{
		public Client Client { get; set; }

		public ClientAddedEventArgs(Client client)
		{
			Client = client;
		}
	}

	// Временное хранилище клиентов
	public static class ClientStorage
	{
		private static System.Collections.Generic.List<Client> _clients = new System.Collections.Generic.List<Client>();

		static ClientStorage()
		{
			// Добавляем тестовых клиентов
			_clients.Add(new Client
			{
				Id = 1,
				FullName = "Иванов Иван Иванович",
				Phone = "+7 (999) 123-45-67",
				Email = "ivanov@example.com",
				Gender = "Мужской",
				DateAdded = DateTime.Now.AddDays(-30)
			});

			_clients.Add(new Client
			{
				Id = 2,
				FullName = "Петрова Анна Сергеевна",
				Phone = "+7 (999) 765-43-21",
				Email = "petrova@example.com",
				Gender = "Женский",
				DateAdded = DateTime.Now.AddDays(-15)
			});
		}

		public static void AddClient(Client client)
		{
			client.Id = _clients.Count + 1;
			_clients.Add(client);
		}

		public static System.Collections.Generic.List<Client> GetAllClients()
		{
			return new System.Collections.Generic.List<Client>(_clients);
		}

		public static Client GetClientById(int id)
		{
			return _clients.Find(c => c.Id == id);
		}

		public static void RemoveClient(int id)
		{
			var client = GetClientById(id);
			if (client != null)
			{
				_clients.Remove(client);
			}
		}
	}
}
