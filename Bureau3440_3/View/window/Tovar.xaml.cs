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
	/// Логика взаимодействия для Tovar.xaml
	/// </summary>
	public partial class Tovar : Window
	{
		public Tovar()
		{
			InitializeComponent();
			// Устанавливаем обработчик для поля количества
			QuantityTextBox.PreviewTextInput += NumericTextBox_PreviewTextInput;

			// Устанавливаем начальный цвет превью
			ColorPreview.Background = new SolidColorBrush(Colors.White);
		}
		private void SaveButton_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				// Валидация полей
				if (string.IsNullOrWhiteSpace(NameTextBox.Text))
				{
					ShowError("Пожалуйста, введите наименование материала");
					NameTextBox.Focus();
					return;
				}

				if (MaterialTypeComboBox.SelectedItem == null)
				{
					ShowError("Пожалуйста, выберите вид материала");
					MaterialTypeComboBox.Focus();
					return;
				}

				if (string.IsNullOrWhiteSpace(ColorTextBox.Text))
				{
					ShowError("Пожалуйста, введите цвет материала");
					ColorTextBox.Focus();
					return;
				}

				if (string.IsNullOrWhiteSpace(ManufacturerTextBox.Text))
				{
					ShowError("Пожалуйста, введите производителя");
					ManufacturerTextBox.Focus();
					return;
				}

				if (string.IsNullOrWhiteSpace(QuantityTextBox.Text))
				{
					ShowError("Пожалуйста, введите количество материала");
					QuantityTextBox.Focus();
					return;
				}

				// Проверка количества (должно быть положительным числом)
				if (!double.TryParse(QuantityTextBox.Text, out double quantity) || quantity <= 0)
				{
					ShowError("Количество должно быть положительным числом");
					QuantityTextBox.Focus();
					return;
				}

				// Создание объекта материала
				var material = new Material
				{
					Name = NameTextBox.Text.Trim(),
					MaterialType = ((ComboBoxItem)MaterialTypeComboBox.SelectedItem).Content.ToString(),
					Color = ColorTextBox.Text.Trim(),
					Manufacturer = ManufacturerTextBox.Text.Trim(),
					Quantity = quantity,
					DateAdded = DateTime.Now
				};

				// Сохранение материала (здесь нужно добавить логику сохранения в базу данных)
				bool saved = SaveMaterialToDatabase(material);

				if (saved)
				{
					MessageBox.Show($"Материал \"{material.Name}\" успешно добавлен!",
								   "Успех",
								   MessageBoxButton.OK,
								   MessageBoxImage.Information);

					// Очищаем форму после успешного сохранения
					ClearForm();

					// Отправляем событие обновления списка материалов
					OnMaterialAdded(material);
				}
				else
				{
					ShowError("Произошла ошибка при сохранении материала. Попробуйте еще раз.");
				}
			}
			catch (Exception ex)
			{
				ShowError($"Ошибка: {ex.Message}");
			}
		}

		private bool SaveMaterialToDatabase(Material material)
		{
			try
			{
				// Здесь должен быть код для сохранения в базу данных
				// Для примера используем временное хранилище
				MaterialStorage.AddMaterial(material);
				return true;
			}
			catch
			{
				return false;
			}
		}

		private void ClearFormButton_Click(object sender, RoutedEventArgs e)
		{
			ClearForm();
		}

		private void ClearForm()
		{
			NameTextBox.Clear();
			MaterialTypeComboBox.SelectedIndex = -1;
			ColorTextBox.Clear();
			ManufacturerTextBox.Clear();
			QuantityTextBox.Clear();
			ColorPreview.Background = new SolidColorBrush(Colors.White);
			ErrorMessage.Visibility = Visibility.Collapsed;

			NameTextBox.Focus();
		}

		private void ColorTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			string colorText = ColorTextBox.Text.Trim();

			try
			{
				// Пытаемся преобразовать текст в цвет
				Color color = (Color)ColorConverter.ConvertFromString(colorText);
				ColorPreview.Background = new SolidColorBrush(color);
			}
			catch
			{
				// Если цвет не распознан, показываем стандартный цвет
				ColorPreview.Background = new SolidColorBrush(Colors.Gray);
			}
		}

		private void NumericTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
		{
			// Разрешаем только цифры и точку
			Regex regex = new Regex(@"^[0-9.,]+$");
			e.Handled = !regex.IsMatch(e.Text);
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

		private void CloseButton_Click(object sender, RoutedEventArgs e)
		{
			this.Close();
		}

		// Событие добавления материала
		public event EventHandler<MaterialAddedEventArgs> MaterialAdded;

		protected virtual void OnMaterialAdded(Material material)
		{
			MaterialAdded?.Invoke(this, new MaterialAddedEventArgs(material));
		}
	}

	// Класс материала
	public class Material
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public string MaterialType { get; set; }
		public string Color { get; set; }
		public string Manufacturer { get; set; }
		public double Quantity { get; set; }
		public DateTime DateAdded { get; set; }
	}

	// Аргументы события добавления материала
	public class MaterialAddedEventArgs : EventArgs
	{
		public Material Material { get; set; }

		public MaterialAddedEventArgs(Material material)
		{
			Material = material;
		}
	}

	// Временное хранилище материалов (для демонстрации)
	public static class MaterialStorage
	{
		private static System.Collections.Generic.List<Material> _materials = new System.Collections.Generic.List<Material>();

		public static void AddMaterial(Material material)
		{
			material.Id = _materials.Count + 1;
			_materials.Add(material);
		}

		public static System.Collections.Generic.List<Material> GetAllMaterials()
		{
			return new System.Collections.Generic.List<Material>(_materials);
		}
	}
}
