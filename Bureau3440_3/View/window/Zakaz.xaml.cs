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
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using Microsoft.Win32;

namespace Bureau3440_3.View.window
{
	/// <summary>
	/// Логика взаимодействия для Zakaz.xaml
	/// </summary>
	public partial class Zakaz : Window
	{
		private string selectedModelFilePath = string.Empty;
		public Zakaz()
		{
			InitializeComponent();
			LoadClients();
			LoadMaterials();

			// Устанавливаем минимальную дату (сегодня)
			ProductionDatePicker.DisplayDateStart = DateTime.Today;

			// Добавляем обработчики для валидации
			PriceTextBox.LostFocus += PriceTextBox_LostFocus;
		}
		private void LoadClients()
		{
			try
			{
				var clients = ClientStorage.GetAllClients();
				ClientComboBox.ItemsSource = clients;

				if (clients.Count == 0)
				{
					ClientComboBox.Tag = "Нет доступных клиентов";
				}
			}
			catch (Exception ex)
			{
				ShowError($"Ошибка загрузки клиентов: {ex.Message}");
			}
		}

		private void LoadMaterials()
		{
			try
			{
				var materials = MaterialStorage.GetAllMaterials();
				MaterialComboBox.ItemsSource = materials;

				if (materials.Count == 0)
				{
					MaterialComboBox.Tag = "Нет доступных материалов";
				}
			}
			catch (Exception ex)
			{
				ShowError($"Ошибка загрузки материалов: {ex.Message}");
			}
		}

		private void SaveButton_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				ClearMessages();

				if (!ValidateForm())
					return;

				// Получаем выбранного клиента
				var selectedClient = ClientComboBox.SelectedItem as Client;
				var selectedMaterial = MaterialComboBox.SelectedItem as Material;

				// Создание объекта заказа
				var order = new OrderZakaz
				{
					ClientId = selectedClient.Id,
					ClientName = selectedClient.FullName,
					MaterialId = selectedMaterial.Id,
					MaterialName = selectedMaterial.Name,
					ModelName = ModelNameTextBox.Text.Trim(),
					ModelFilePath = selectedModelFilePath,
					ProductionDate = ProductionDatePicker.SelectedDate ?? DateTime.Today,
					Price = decimal.Parse(PriceTextBox.Text.Trim()),
					OrderNumber = GenerateOrderNumber(),
					Status = "Новый",
					DateCreated = DateTime.Now
				};

				// Сохранение заказа
				bool saved = SaveOrderToDatabase(order);

				if (saved)
				{
					ShowSuccess($"Заказ №{order.OrderNumber} успешно создан!");
					ClearForm();
					OnOrderAdded(order);
				}
				else
				{
					ShowError("Произошла ошибка при сохранении заказа. Попробуйте еще раз.");
				}
			}
			catch (Exception ex)
			{
				ShowError($"Ошибка: {ex.Message}");
			}
		}

		private bool ValidateForm()
		{
			// Проверка выбора клиента
			if (ClientComboBox.SelectedItem == null)
			{
				ShowError("Пожалуйста, выберите клиента");
				ClientComboBox.Focus();
				HighlightError(ClientComboBox, true);
				return false;
			}
			HighlightError(ClientComboBox, false);

			// Проверка выбора материала
			if (MaterialComboBox.SelectedItem == null)
			{
				ShowError("Пожалуйста, выберите материал");
				MaterialComboBox.Focus();
				HighlightError(MaterialComboBox, true);
				return false;
			}
			HighlightError(MaterialComboBox, false);

			// Проверка названия модели
			if (string.IsNullOrWhiteSpace(ModelNameTextBox.Text))
			{
				ShowError("Пожалуйста, введите название 3D модели");
				ModelNameTextBox.Focus();
				HighlightError(ModelNameTextBox, true);
				return false;
			}

			if (ModelNameTextBox.Text.Trim().Length < 3)
			{
				ShowError("Название модели должно содержать минимум 3 символа");
				ModelNameTextBox.Focus();
				HighlightError(ModelNameTextBox, true);
				return false;
			}
			HighlightError(ModelNameTextBox, false);

			// Проверка даты изготовления
			if (ProductionDatePicker.SelectedDate == null)
			{
				ShowError("Пожалуйста, выберите дату изготовления");
				ProductionDatePicker.Focus();
				HighlightError(ProductionDatePicker, true);
				return false;
			}

			if (ProductionDatePicker.SelectedDate < DateTime.Today)
			{
				ShowError("Дата изготовления не может быть раньше сегодняшнего дня");
				ProductionDatePicker.Focus();
				HighlightError(ProductionDatePicker, true);
				return false;
			}
			HighlightError(ProductionDatePicker, false);

			// Проверка цены
			if (string.IsNullOrWhiteSpace(PriceTextBox.Text))
			{
				ShowError("Пожалуйста, введите цену заказа");
				PriceTextBox.Focus();
				HighlightError(PriceTextBox, true);
				return false;
			}

			if (!decimal.TryParse(PriceTextBox.Text, out decimal price) || price <= 0)
			{
				ShowError("Введите корректную цену (положительное число)");
				PriceTextBox.Focus();
				HighlightError(PriceTextBox, true);
				return false;
			}

			if (price > 10000000)
			{
				ShowError("Цена не может превышать 10 000 000 ₽");
				PriceTextBox.Focus();
				HighlightError(PriceTextBox, true);
				return false;
			}
			HighlightError(PriceTextBox, false);

			return true;
		}

		private bool SaveOrderToDatabase(OrderZakaz order)
		{
			try
			{
				OrderStorage.AddOrder(order);
				return true;
			}
			catch
			{
				return false;
			}
		}

		private string GenerateOrderNumber()
		{
			// Генерируем номер заказа: ZAK-ГГГГММДД-XXX
			string datePart = DateTime.Now.ToString("yyyyMMdd");
			int nextNumber = OrderStorage.GetAllOrders().Count + 1;
			return $"ZAK-{datePart}-{nextNumber:D3}";
		}

		private void SelectFileButton_Click(object sender, RoutedEventArgs e)
		{
			var openFileDialog = new OpenFileDialog
			{
				Title = "Выберите файл 3D модели",
				Filter = "STL файлы (*.stl)|*.stl|OBJ файлы (*.obj)|*.obj|3MF файлы (*.3mf)|*.3mf|Все файлы (*.*)|*.*",
				Multiselect = false
			};

			if (openFileDialog.ShowDialog() == true)
			{
				selectedModelFilePath = openFileDialog.FileName;
				string fileName = System.IO.Path.GetFileName(selectedModelFilePath);

				// Показываем имя файла в поле модели, если поле пустое
				if (string.IsNullOrWhiteSpace(ModelNameTextBox.Text))
				{
					ModelNameTextBox.Text = System.IO.Path.GetFileNameWithoutExtension(fileName);
				}

				// Визуальное подтверждение выбора файла
				SelectFileButton.Background = (SolidColorBrush)FindResource("SuccessBrush");
				SelectFileButton.Content = "✓";

				// Возвращаем исходный вид через 1 секунду
				var timer = new System.Windows.Threading.DispatcherTimer
				{
					Interval = TimeSpan.FromSeconds(1)
				};
				timer.Tick += (s, ev) =>
				{
					SelectFileButton.Background = (SolidColorBrush)FindResource("AccentBrush");
					SelectFileButton.Content = "📁";
					timer.Stop();
				};
				timer.Start();
			}
		}

		private void PriceTextBox_LostFocus(object sender, RoutedEventArgs e)
		{
			if (decimal.TryParse(PriceTextBox.Text, out decimal price) && price > 0)
			{
				// Форматируем цену
				PriceTextBox.Text = price.ToString("N0");
			}
		}

		private void NumericTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
		{
			// Разрешаем только цифры и точку
			Regex regex = new Regex(@"^[0-9.,]+$");
			e.Handled = !regex.IsMatch(e.Text);
		}

		private void HighlightError(Control control, bool isError)
		{
			if (control is ComboBox comboBox)
			{
				if (isError)
				{
					comboBox.BorderBrush = (SolidColorBrush)FindResource("ErrorBrush");
					comboBox.BorderThickness = new Thickness(2);
				}
				else
				{
					comboBox.BorderBrush = (SolidColorBrush)FindResource("AccentBrush");
					comboBox.BorderThickness = new Thickness(1);
				}
			}
			else if (control is TextBox textBox)
			{
				if (isError)
				{
					textBox.BorderBrush = (SolidColorBrush)FindResource("ErrorBrush");
					textBox.BorderThickness = new Thickness(2);
				}
				else
				{
					textBox.BorderBrush = (SolidColorBrush)FindResource("AccentBrush");
					textBox.BorderThickness = new Thickness(1);
				}
			}
			else if (control is DatePicker datePicker)
			{
				if (isError)
				{
					datePicker.BorderBrush = (SolidColorBrush)FindResource("ErrorBrush");
					datePicker.BorderThickness = new Thickness(2);
				}
				else
				{
					datePicker.BorderBrush = (SolidColorBrush)FindResource("AccentBrush");
					datePicker.BorderThickness = new Thickness(1);
				}
			}
		}

		private void ClearFormButton_Click(object sender, RoutedEventArgs e)
		{
			ClearForm();
		}

		private void ClearForm()
		{
			ClientComboBox.SelectedIndex = -1;
			MaterialComboBox.SelectedIndex = -1;
			ModelNameTextBox.Clear();
			selectedModelFilePath = string.Empty;
			ProductionDatePicker.SelectedDate = DateTime.Today;
			PriceTextBox.Clear();

			ClearMessages();

			// Сбрасываем подсветку ошибок
			HighlightError(ClientComboBox, false);
			HighlightError(MaterialComboBox, false);
			HighlightError(ModelNameTextBox, false);
			HighlightError(ProductionDatePicker, false);
			HighlightError(PriceTextBox, false);

			// Сбрасываем кнопку выбора файла
			SelectFileButton.Background = (SolidColorBrush)FindResource("AccentBrush");
			SelectFileButton.Content = "📁";

			ClientComboBox.Focus();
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

		// Событие добавления заказа
		public event EventHandler<OrderAddedEventArgs> OrderAdded;

		protected virtual void OnOrderAdded(OrderZakaz order)
		{
			OrderAdded?.Invoke(this, new OrderAddedEventArgs(order));
		}
	}

	// Класс заказа
	public class OrderZakaz
	{
		public int Id { get; set; }
		public string OrderNumber { get; set; }
		public int ClientId { get; set; }
		public string ClientName { get; set; }
		public int MaterialId { get; set; }
		public string MaterialName { get; set; }
		public string ModelName { get; set; }
		public string ModelFilePath { get; set; }
		public DateTime ProductionDate { get; set; }
		public decimal Price { get; set; }
		public string Status { get; set; }
		public DateTime DateCreated { get; set; }
	}

	// Аргументы события добавления заказа
	public class OrderAddedEventArgs : EventArgs
	{
		public OrderZakaz Order { get; set; }

		public OrderAddedEventArgs(OrderZakaz order)
		{
			Order = order;
		}
	}

	// Временное хранилище заказов
	public static class OrderStorage
	{
		private static List<OrderZakaz> _orders = new List<OrderZakaz>();

		static OrderStorage()
		{
			// Добавляем тестовые заказы
			_orders.Add(new OrderZakaz
			{
				Id = 1,
				OrderNumber = "ZAK-20250327-001",
				ClientId = 1,
				ClientName = "Иванов Иван Иванович",
				MaterialId = 1,
				MaterialName = "PLA пластик",
				ModelName = "Фигурка дракона",
				ProductionDate = DateTime.Now.AddDays(7),
				Price = 25000,
				Status = "В обработке",
				DateCreated = DateTime.Now.AddDays(-2)
			});

			_orders.Add(new OrderZakaz
			{
				Id = 2,
				OrderNumber = "ZAK-20250327-002",
				ClientId = 2,
				ClientName = "Петрова Анна Сергеевна",
				MaterialId = 2,
				MaterialName = "Смола ABS-like",
				ModelName = "Кулон с сердцем",
				ProductionDate = DateTime.Now.AddDays(3),
				Price = 8900,
				Status = "Новый",
				DateCreated = DateTime.Now.AddDays(-1)
			});
		}

		public static void AddOrder(OrderZakaz order)
		{
			order.Id = _orders.Count + 1;
			_orders.Add(order);
		}

		public static List<OrderZakaz> GetAllOrders()
		{
			return new List<OrderZakaz>(_orders);
		}

		public static OrderZakaz GetOrderById(int id)
		{
			return _orders.Find(o => o.Id == id);
		}

		public static List<OrderZakaz> GetOrdersByClientId(int clientId)
		{
			return _orders.Where(o => o.ClientId == clientId).ToList();
		}

		public static void UpdateOrderStatus(int id, string status)
		{
			var order = GetOrderById(id);
			if (order != null)
			{
				order.Status = status;
			}
		}
	}
}
