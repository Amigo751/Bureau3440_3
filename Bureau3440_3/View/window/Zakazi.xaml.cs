using System;
using System.Collections.Generic;
using System.IO;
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
using Microsoft.Win32;

namespace Bureau3440_3.View.window
{
	/// <summary>
	/// Логика взаимодействия для Zakazi.xaml
	/// </summary>
	public partial class Zakazi : Window
	{
		private List<OrderZakaz> allOrders;
		private List<OrderZakaz> processingOrders;
		private List<OrderZakaz> completedOrders;
		public Zakazi()
		{
			InitializeComponent();
			LoadOrders();
			UpdateTabCounters();
		}

		private void LoadOrders()
		{
			ShowLoading(true);

			try
			{
				// Загружаем все заказы из хранилища
				allOrders = OrderStorage.GetAllOrders();

				// Разделяем заказы по статусам
				processingOrders = allOrders.Where(o => o.Status == "Новый" || o.Status == "В обработке").ToList();
				completedOrders = allOrders.Where(o => o.Status == "Выполнен").ToList();

				// Применяем фильтры
				ApplyFilters();

				// Обновляем счетчики
				UpdateTotalCount();
				UpdateTabCounters();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
							   MessageBoxButton.OK, MessageBoxImage.Error);
			}
			finally
			{
				ShowLoading(false);
			}
		}

		private void ApplyFilters()
		{
			string searchText = SearchTextBox.Text.ToLower();
			string selectedStatus = (StatusFilterComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

			// Фильтрация заказов в обработке
			var filteredProcessing = processingOrders.AsEnumerable();

			if (!string.IsNullOrWhiteSpace(searchText))
			{
				filteredProcessing = filteredProcessing.Where(o =>
					o.OrderNumber.ToLower().Contains(searchText) ||
					o.ClientName.ToLower().Contains(searchText) ||
					o.ModelName.ToLower().Contains(searchText));
			}

			if (selectedStatus != "Все статусы" && selectedStatus != null)
			{
				filteredProcessing = filteredProcessing.Where(o => o.Status == selectedStatus);
			}



			// Фильтрация выполненных заказов
			var filteredCompleted = completedOrders.AsEnumerable();

			if (!string.IsNullOrWhiteSpace(searchText))
			{
				filteredCompleted = filteredCompleted.Where(o =>
					o.OrderNumber.ToLower().Contains(searchText) ||
					o.ClientName.ToLower().Contains(searchText) ||
					o.ModelName.ToLower().Contains(searchText));
			}

			if (selectedStatus != "Все статусы" && selectedStatus != null)
			{
				filteredCompleted = filteredCompleted.Where(o => o.Status == selectedStatus);
			}


		}

		private void UpdateTotalCount()
		{
			int total = processingOrders.Count + completedOrders.Count;
			TotalCountText.Text = $"({total})";
		}

		private void UpdateTabCounters()
		{
			// Обновляем счетчик для вкладки "В обработке"
			var processingTabHeader = ProcessingTab.Header as StackPanel;
			var processingCountBadge = FindVisualChild<Border>(ProcessingTab, "CountBadge");
			var processingCountText = FindVisualChild<TextBlock>(ProcessingTab, "CountText");

			if (processingCountText != null)
			{
				processingCountText.Text = processingOrders.Count.ToString();
				var badge = processingCountText.Parent as Border;
				if (badge != null && processingOrders.Count > 0)
				{
					badge.Visibility = Visibility.Visible;
				}
			}

			// Обновляем счетчик для вкладки "Выполненные"
			var completedCountText = FindVisualChild<TextBlock>(CompletedTab, "CountText");
			if (completedCountText != null)
			{
				completedCountText.Text = completedOrders.Count.ToString();
				var badge = completedCountText.Parent as Border;
				if (badge != null && completedOrders.Count > 0)
				{
					badge.Visibility = Visibility.Visible;
				}
			}
		}

		private T FindVisualChild<T>(DependencyObject parent, string name) where T : FrameworkElement
		{
			for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
			{
				var child = VisualTreeHelper.GetChild(parent, i);
				if (child is T element && element.Name == name)
					return element;

				var result = FindVisualChild<T>(child, name);
				if (result != null)
					return result;
			}
			return null;
		}

		private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			ApplyFilters();
		}

		private void StatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			ApplyFilters();
		}

		private void RefreshButton_Click(object sender, RoutedEventArgs e)
		{
			LoadOrders();
		}

		private void ExportButton_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				var saveDialog = new SaveFileDialog
				{
					Title = "Экспорт заказов",
					Filter = "CSV файлы (*.csv)|*.csv|Текстовые файлы (*.txt)|*.txt",
					DefaultExt = "csv",
					FileName = $"Заказы_{DateTime.Now:yyyyMMdd_HHmmss}"
				};

				if (saveDialog.ShowDialog() == true)
				{
					ExportOrdersToFile(saveDialog.FileName);
					MessageBox.Show($"Данные успешно экспортированы в файл:\n{saveDialog.FileName}",
								   "Экспорт завершен", MessageBoxButton.OK, MessageBoxImage.Information);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
							   MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void ExportOrdersToFile(string filePath)
		{
			var sb = new StringBuilder();

			// Заголовки
			sb.AppendLine("№ Заказа;Клиент;Модель;Материал;Дата изготовления;Цена;Статус");

			// Данные по заказам в обработке
			sb.AppendLine("=== ЗАКАЗЫ В ОБРАБОТКЕ ===");
			foreach (var order in processingOrders)
			{
				sb.AppendLine($"{order.OrderNumber};{order.ClientName};{order.ModelName};{order.MaterialName};{order.ProductionDate:dd.MM.yyyy};{order.Price:N0} ₽;{order.Status}");
			}

			// Данные по выполненным заказам
			sb.AppendLine("=== ВЫПОЛНЕННЫЕ ЗАКАЗЫ ===");
			foreach (var order in completedOrders)
			{
				sb.AppendLine($"{order.OrderNumber};{order.ClientName};{order.ModelName};{order.MaterialName};{order.ProductionDate:dd.MM.yyyy};{order.Price:N0} ₽;{order.Status}");
			}

			// Итоги
			sb.AppendLine();
			sb.AppendLine($"ИТОГО:");
			sb.AppendLine($"Заказов в обработке: {processingOrders.Count}");
			sb.AppendLine($"Выполненных заказов: {completedOrders.Count}");
			sb.AppendLine($"Общее количество заказов: {processingOrders.Count + completedOrders.Count}");
			sb.AppendLine($"Общая сумма заказов в обработке: {processingOrders.Sum(o => o.Price):N0} ₽");
			sb.AppendLine($"Общая сумма выполненных заказов: {completedOrders.Sum(o => o.Price):N0} ₽");
			sb.AppendLine($"Общая сумма всех заказов: {(processingOrders.Sum(o => o.Price) + completedOrders.Sum(o => o.Price)):N0} ₽");

			File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
		}

		private void ViewOrderDetails_Click(object sender, RoutedEventArgs e)
		{
			var button = sender as Button;
			var order = button?.Tag as OrderZakaz;

			if (order != null)
			{
				string details = $"Заказ: {order.OrderNumber}\n" +
							   $"Клиент: {order.ClientName}\n" +
							   $"Модель: {order.ModelName}\n" +
							   $"Материал: {order.MaterialName}\n" +
							   $"Дата изготовления: {order.ProductionDate:dd.MM.yyyy}\n" +
							   $"Цена: {order.Price:N0} ₽\n" +
							   $"Статус: {order.Status}\n" +
							   $"Дата создания: {order.DateCreated:dd.MM.yyyy HH:mm}";

				if (!string.IsNullOrEmpty(order.ModelFilePath))
				{
					details += $"\n\nФайл модели: {System.IO.Path.GetFileName(order.ModelFilePath)}";
				}

				MessageBox.Show(details, "Детали заказа",
							   MessageBoxButton.OK, MessageBoxImage.Information);
			}
		}

		private void ShowLoading(bool show)
		{
			LoadingOverlay.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
		}

		private void CloseButton_Click(object sender, RoutedEventArgs e)
		{
			this.Close();
		}
	}
}
