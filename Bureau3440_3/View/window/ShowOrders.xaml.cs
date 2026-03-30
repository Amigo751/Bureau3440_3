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
	/// Логика взаимодействия для ShowOrders.xaml
	/// </summary>
	public partial class ShowOrders : Window
	{
		private List<Order> allOrders;
		private List<Service> allServices;
		public ShowOrders()
		{
			InitializeComponent();
			LoadData();
		}
		private void LoadData()
		{
			// Загрузка данных (в реальном проекте - из базы данных)
			allOrders = GetOrders();
			allServices = GetServices();

			UpdateOrdersDisplay();
			UpdateServicesDisplay();
			UpdateCountText();
		}

		private void UpdateOrdersDisplay()
		{
			var filteredOrders = allOrders.AsEnumerable();

			// Фильтр по поиску
			string searchText = SearchTextBox.Text.ToLower();
			if (!string.IsNullOrWhiteSpace(searchText))
			{
				filteredOrders = filteredOrders.Where(o =>
					o.OrderNumber.ToLower().Contains(searchText) ||
					o.CustomerName.ToLower().Contains(searchText) ||
					o.ServiceName.ToLower().Contains(searchText));
			}

			// Фильтр по статусу
			var selectedStatus = (StatusFilterComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
			if (selectedStatus != "Все статусы")
			{
				filteredOrders = filteredOrders.Where(o => o.Status == selectedStatus);
			}


		}

		private void UpdateServicesDisplay()
		{
			ServicesPanel.Children.Clear();

			var filteredServices = allServices.AsEnumerable();

			// Фильтр по поиску
			string searchText = SearchTextBox.Text.ToLower();
			if (!string.IsNullOrWhiteSpace(searchText))
			{
				filteredServices = filteredServices.Where(s =>
					s.Name.ToLower().Contains(searchText) ||
					s.Description.ToLower().Contains(searchText));
			}

			foreach (var service in filteredServices)
			{
				var card = CreateServiceCard(service);
				ServicesPanel.Children.Add(card);
			}
		}

		private Border CreateServiceCard(Service service)
		{
			var border = new Border
			{
				Style = (Style)FindResource("ServiceCardStyle"),
				Margin = new Thickness(0, 0, 0, 10)
			};

			var grid = new Grid();
			grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(80) });
			grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
			grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

			// Иконка
			var iconBorder = new Border
			{
				Background = (SolidColorBrush)FindResource("AccentBrush"),
				CornerRadius = new CornerRadius(10),
				Width = 60,
				Height = 60,
				HorizontalAlignment = HorizontalAlignment.Left,
				VerticalAlignment = VerticalAlignment.Center
			};
			iconBorder.Child = new TextBlock
			{
				Text = service.Icon,
				FontSize = 30,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};
			Grid.SetColumn(iconBorder, 0);
			grid.Children.Add(iconBorder);

			// Информация
			var infoStack = new StackPanel();
			infoStack.Children.Add(new TextBlock
			{
				Text = service.Name,
				FontSize = 16,
				FontWeight = FontWeights.Bold,
				Foreground = (SolidColorBrush)FindResource("WhiteBrush"),
				Margin = new Thickness(0, 0, 0, 5)
			});
			infoStack.Children.Add(new TextBlock
			{
				Text = service.Description,
				FontSize = 12,
				Foreground = (SolidColorBrush)FindResource("GrayBrush"),
				TextWrapping = TextWrapping.Wrap,
				Margin = new Thickness(0, 0, 0, 5)
			});
			infoStack.Children.Add(new TextBlock
			{
				Text = $"⭐ {service.Rating} | Заказов: {service.OrderCount}",
				FontSize = 11,
				Foreground = (SolidColorBrush)FindResource("BlueAccentBrush")
			});
			Grid.SetColumn(infoStack, 1);
			grid.Children.Add(infoStack);

			// Цена и кнопка
			var rightPanel = new StackPanel
			{
				HorizontalAlignment = HorizontalAlignment.Right,
				VerticalAlignment = VerticalAlignment.Center
			};
			rightPanel.Children.Add(new TextBlock
			{
				Text = service.Price,
				FontSize = 20,
				FontWeight = FontWeights.Bold,
				Foreground = (SolidColorBrush)FindResource("BlueAccentBrush"),
				HorizontalAlignment = HorizontalAlignment.Right
			});
			rightPanel.Children.Add(new Button
			{
				Content = "Заказать",
				Style = (Style)FindResource("CustomButtonStyle"),
				Height = 35,
				Padding = new Thickness(20, 0, 20, 0),
				Margin = new Thickness(0, 10, 0, 0),
				Tag = service,

			});
			Grid.SetColumn(rightPanel, 2);
			grid.Children.Add(rightPanel);

			border.Child = grid;
			return border;
		}

		private void UpdateCountText()
		{
			CountText.Text = $"({(OrdersListView.ItemsSource as List<Order>)?.Count ?? 0})";
		}

		private List<Order> GetOrders()
		{
			return new List<Order>
			{
				new Order { OrderNumber = "ORD-001", CustomerName = "Иванов Иван", ServiceName = "3D печать пластиком", Date = "23.02.2026", Amount = "25,000 ₽", Status = "Выполнен", StatusColor = (SolidColorBrush)FindResource("SuccessBrush") },
				new Order { OrderNumber = "ORD-002", CustomerName = "Петрова Анна", ServiceName = "3D моделирование", Date = "24.02.2026", Amount = "12,500 ₽", Status = "В обработке", StatusColor = (SolidColorBrush)FindResource("InfoBrush") },
				new Order { OrderNumber = "ORD-003", CustomerName = "Сидоров Сергей", ServiceName = "Смоляная печать", Date = "25.02.2026", Amount = "8,900 ₽", Status = "Ожидает", StatusColor = (SolidColorBrush)FindResource("WarningBrush") },
				new Order { OrderNumber = "ORD-004", CustomerName = "Козлова Елена", ServiceName = "Пост-обработка", Date = "26.02.2026", Amount = "3,200 ₽", Status = "Выполнен", StatusColor = (SolidColorBrush)FindResource("SuccessBrush") },
				new Order { OrderNumber = "ORD-005", CustomerName = "Морозов Дмитрий", ServiceName = "3D сканирование", Date = "27.02.2026", Amount = "15,000 ₽", Status = "В обработке", StatusColor = (SolidColorBrush)FindResource("InfoBrush") },
				new Order { OrderNumber = "ORD-006", CustomerName = "Волкова Мария", ServiceName = "Прототипирование", Date = "28.02.2026", Amount = "45,000 ₽", Status = "Ожидает", StatusColor = (SolidColorBrush)FindResource("WarningBrush") },
				new Order { OrderNumber = "ORD-007", CustomerName = "Соколов Алексей", ServiceName = "3D печать пластиком", Date = "01.03.2026", Amount = "18,500 ₽", Status = "Выполнен", StatusColor = (SolidColorBrush)FindResource("SuccessBrush") },
				new Order { OrderNumber = "ORD-008", CustomerName = "Новикова Ольга", ServiceName = "3D моделирование", Date = "02.03.2026", Amount = "22,000 ₽", Status = "В обработке", StatusColor = (SolidColorBrush)FindResource("InfoBrush") },
				new Order { OrderNumber = "ORD-009", CustomerName = "Зайцев Андрей", ServiceName = "Смоляная печать", Date = "03.03.2026", Amount = "11,300 ₽", Status = "Отменен", StatusColor = (SolidColorBrush)FindResource("GrayBrush") },
				new Order { OrderNumber = "ORD-010", CustomerName = "Лебедева Татьяна", ServiceName = "Пост-обработка", Date = "04.03.2026", Amount = "4,500 ₽", Status = "Выполнен", StatusColor = (SolidColorBrush)FindResource("SuccessBrush") }
			};
		}

		private List<Service> GetServices()
		{
			return new List<Service>
			{
				new Service { Name = "3D печать пластиком", Description = "Качественная печать моделей из PLA и ABS пластика", Price = "от 500 ₽", Rating = "4.9", OrderCount = 156, Icon = "🖨️" },
				new Service { Name = "3D моделирование", Description = "Создание 3D моделей любой сложности", Price = "от 2,000 ₽", Rating = "4.8", OrderCount = 89, Icon = "🔧" },
				new Service { Name = "Смоляная печать", Description = "Высокодетализированная печать фотополимерной смолой", Price = "от 800 ₽", Rating = "4.7", OrderCount = 67, Icon = "🏺" },
				new Service { Name = "Пост-обработка", Description = "Шлифовка, покраска и финишная обработка", Price = "от 300 ₽", Rating = "4.9", OrderCount = 123, Icon = "🎨" },
				new Service { Name = "3D сканирование", Description = "Сканирование объектов для создания 3D моделей", Price = "от 1,500 ₽", Rating = "4.8", OrderCount = 45, Icon = "📐" },
				new Service { Name = "Прототипирование", Description = "Быстрое создание функциональных прототипов", Price = "от 3,000 ₽", Rating = "4.9", OrderCount = 78, Icon = "🏭" },
				new Service { Name = "Вакуумная формовка", Description = "Создание форм и матриц для серийного производства", Price = "от 5,000 ₽", Rating = "4.6", OrderCount = 34, Icon = "📦" },
				new Service { Name = "Лазерная гравировка", Description = "Нанесение изображений на различные материалы", Price = "от 200 ₽", Rating = "4.8", OrderCount = 92, Icon = "✨" }
			};
		}

		private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			UpdateOrdersDisplay();
			UpdateServicesDisplay();
			UpdateCountText();
		}

		private void StatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			UpdateOrdersDisplay();
			UpdateCountText();
		}

		private void ResetFiltersButton_Click(object sender, RoutedEventArgs e)
		{
			SearchTextBox.Text = "";
			StatusFilterComboBox.SelectedIndex = 0;
		}

		private void RefreshButton_Click(object sender, RoutedEventArgs e)
		{
			ShowLoading(true);
			LoadData();
			ShowLoading(false);
		}

		private void ViewOrderDetails_Click(object sender, RoutedEventArgs e)
		{
			var button = sender as Button;
			var order = button?.Tag as Order;

			if (order != null)
			{
				MessageBox.Show($"Заказ: {order.OrderNumber}\nКлиент: {order.CustomerName}\nУслуга: {order.ServiceName}\nСумма: {order.Amount}\nСтатус: {order.Status}\nДата: {order.Date}",
								"Детали заказа",
								MessageBoxButton.OK,
								MessageBoxImage.Information);
			}
		}

		private void OrderService_Click(object sender, RoutedEventArgs e)
		{
			var button = sender as Button;
			var service = button?.Tag as Service;

			if (service != null)
			{
				MessageBox.Show($"Вы выбрали услугу: {service.Name}\nСтоимость: {service.Price}\n\nДля оформления заказа обратитесь к менеджеру.",
								"Заказ услуги",
								MessageBoxButton.OK,
								MessageBoxImage.Information);
			}
		}

		private void CloseButton_Click(object sender, RoutedEventArgs e)
		{
			this.Close();
		}

		private void ShowLoading(bool show)
		{
			LoadingOverlay.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
		}
	}

	// Классы для данных
	public class Order
	{
		public string OrderNumber { get; set; }
		public string CustomerName { get; set; }
		public string ServiceName { get; set; }
		public string Date { get; set; }
		public string Amount { get; set; }
		public string Status { get; set; }
		public SolidColorBrush StatusColor { get; set; }
	}

	public class Service
	{
		public string Name { get; set; }
		public string Description { get; set; }
		public string Price { get; set; }
		public string Rating { get; set; }
		public int OrderCount { get; set; }
		public string Icon { get; set; }
	}
}
