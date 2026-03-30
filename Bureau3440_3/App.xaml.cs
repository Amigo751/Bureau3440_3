using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Bureau3440_3.View.window;

namespace Bureau3440_3
{
	public class User
	{
		public string FullName { get; set; }
		public string Login { get; set; }
		public string Email { get; set; }
		public string Password { get; set; }
		public string Role { get; set; }

	}

	public static class UserManager
	{
		private static List<User> _users = new List<User>();

		static UserManager()
		{
			// Добавляем тестового администратора
			_users.Add(new User
			{
				FullName = "Администратор",
				Login = "1",
				Email = "admin@bureau3440.ru",
				Password = "1",
				Role = "Администратор"
			});

			// Добавляем тестового менеджера
			_users.Add(new User
			{
				FullName = "Степанов О.А",
				Login = "manager",
				Email = "manager@bureau3440.ru",
				Password = "manager123",
				Role = "Менеджер"
			});
		}

		public static User Authenticate(string login, string password)
		{
			return _users.FirstOrDefault(u => u.Login == login && u.Password == password);
		}

		public static bool UserExists(string login)
		{
			return _users.Any(u => u.Login == login);
		}

		public static bool EmailExists(string email)
		{
			return _users.Any(u => u.Email == email);
		}

		public static void RegisterUser(User user)
		{
			_users.Add(user);
		}

		public static List<User> GetAllUsers()
		{
			return _users.ToList();
		}
	}
	public static class OrderStorage
	{
		private static List<OrderZakaz> _orders = new List<OrderZakaz>();

		static OrderStorage()
		{
			// Создаем 15 заказов в обработке
			for (int i = 1; i <= 15; i++)
			{
				var status = i <= 10 ? "В обработке" : "Новый";
				_orders.Add(new OrderZakaz
				{
					Id = i,
					OrderNumber = $"ZAK-20250327-{i:D3}",
					ClientId = (i % 5) + 1,
					ClientName = GetClientName(i % 5 + 1),
					MaterialId = (i % 4) + 1,
					MaterialName = GetMaterialName(i % 4 + 1),
					ModelName = GetModelName(i),
					ProductionDate = DateTime.Now.AddDays(i),
					Price = 5000 + (i * 1500),
					Status = status,
					DateCreated = DateTime.Now.AddDays(-i)
				});
			}

			// Создаем 10 выполненных заказов
			for (int i = 16; i <= 25; i++)
			{
				_orders.Add(new OrderZakaz
				{
					Id = i,
					OrderNumber = $"ZAK-20250326-{i:D3}",
					ClientId = (i % 5) + 1,
					ClientName = GetClientName(i % 5 + 1),
					MaterialId = (i % 4) + 1,
					MaterialName = GetMaterialName(i % 4 + 1),
					ModelName = GetModelName(i),
					ProductionDate = DateTime.Now.AddDays(-i + 15),
					Price = 3000 + (i * 800),
					Status = "Выполнен",
					DateCreated = DateTime.Now.AddDays(-i - 10)
				});
			}
		}

		private static string GetClientName(int id)
		{
			var clients = new Dictionary<int, string>
			{
				{ 1, "Иванов Иван Иванович" },
				{ 2, "Петрова Анна Сергеевна" },
				{ 3, "Сидоров Сергей Петрович" },
				{ 4, "Козлова Елена Владимировна" },
				{ 5, "Морозов Дмитрий Алексеевич" }
			};
			return clients.ContainsKey(id) ? clients[id] : "Клиент";
		}

		private static string GetMaterialName(int id)
		{
			var materials = new Dictionary<int, string>
			{
				{ 1, "PLA пластик" },
				{ 2, "ABS пластик" },
				{ 3, "Смола стандартная" },
				{ 4, "Смола ABS-like" }
			};
			return materials.ContainsKey(id) ? materials[id] : "Материал";
		}

		private static string GetModelName(int index)
		{
			var models = new[]
			{
				"Фигурка дракона", "Кулон с сердцем", "Брелок для ключей", "Статуэтка совы",
				"Подставка для телефона", "Ручка для кружки", "Магнит на холодильник",
				"Шахматная фигура", "Модель машины", "Кольцо-трансформер", "Браслет",
				"Подвеска", "Фигурка кота", "Деталь для дрона", "Прототип детали",
				"Сувенир", "Игрушка", "Декор для дома", "Рамка для фото", "Лампа",
				"Чехол для наушников", "Органайзер", "Ключница", "Пепельница", "Ваза"
			};
			return models[(index - 1) % models.Length];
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
