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
	/// Логика взаимодействия для Menu.xaml
	/// </summary>
	public partial class Menu : Window
	{
		public Menu()
		{
			InitializeComponent();
		}
		private void CloseeButton_Click(object sender, RoutedEventArgs e)
		{
			Application.Current.Shutdown();
		}
		private void AuthoButton_Click(object sender, RoutedEventArgs e)
		{
			Application.Current.Shutdown();
		}
		private void MenuButton1_Click(object sender, RoutedEventArgs e)
		{
			Menu Menu = new Menu();
			Menu.Owner = this; // связываем с родителем
			Menu.ShowDialog(); // или Show(), если нужно не блокирующее
		}
		private void MenuButton2_Click(object sender, RoutedEventArgs e)
		{
			Menu Menu = new Menu();
			Menu.Owner = this; // связываем с родителем
			Menu.ShowDialog(); // или Show(), если нужно не блокирующее
		}
		private void MenuButton3_Click(object sender, RoutedEventArgs e)
		{
			Menu Menu = new Menu();
			Menu.Owner = this; // связываем с родителем
			Menu.ShowDialog(); // или Show(), если нужно не блокирующее
		}
		private void MenuButton4_Click(object sender, RoutedEventArgs e)
		{
			Menu Menu = new Menu();
			Menu.Owner = this; // связываем с родителем
			Menu.ShowDialog(); // или Show(), если нужно не блокирующее
		}
		private void ShowOrdersButton_Click(object sender, RoutedEventArgs e)
		{
			ShowOrders ShowOrders = new ShowOrders();
			ShowOrders.Owner = this; // связываем с родителем
			ShowOrders.ShowDialog(); // или Show(), если нужно не блокирующее
		}
		private void TovarButton_Click(object sender, RoutedEventArgs e)
		{
			Tovar Tovar = new Tovar();
			Tovar.Owner = this; // связываем с родителем
			Tovar.ShowDialog(); // или Show(), если нужно не блокирующее
		}
		private void KlientButton_Click(object sender, RoutedEventArgs e)
		{
			Klient Klient = new Klient();
			Klient.Owner = this; // связываем с родителем
			Klient.ShowDialog(); // или Show(), если нужно не блокирующее
		}
		private void ZakazButton_Click(object sender, RoutedEventArgs e)
		{
			Zakaz Zakaz = new Zakaz();
			Zakaz.Owner = this; // связываем с родителем
			Zakaz.ShowDialog(); // или Show(), если нужно не блокирующее
		}
		private void ZakaziButton_Click(object sender, RoutedEventArgs e)
		{
			Zakazi Zakazi = new Zakazi();
			Zakazi.Owner = this; // связываем с родителем
			Zakazi.ShowDialog(); // или Show(), если нужно не блокирующее
		}
		private void PostavkiButton_Click(object sender, RoutedEventArgs e)
		{
			Postavki Postavki = new Postavki();
			Postavki.Owner = this; // связываем с родителем
			Postavki.ShowDialog(); // или Show(), если нужно не блокирующее
		}
	}
}
