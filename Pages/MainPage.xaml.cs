using Day6ForRub1.Models;

using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Day6ForRub1.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        private readonly Day6RubForContext _db = new Day6RubForContext();
        public ObservableCollection<Tovar> Tovars { get; set; } = new();
        public User CurrentUser { get; set; }
        public MainPage(User user)
        {
            InitializeComponent();
            CurrentUser = user;
            DataContext = this;
            GetAll();
        }

        public void GetAll()
        {
            Tovars.Clear();
            var tovars = _db.Tovars
             .Include(m => m.IdCategoryNavigation)
             .Include(m => m.IdProizvodNavigation)
              .Include(m => m.IdPostNavigation)
               .Include(m => m.IdEdIzmNavigation)
             .ToList();

            foreach (var all in tovars) {
             
                Tovars.Add(all);
                all.Fhoto = $"../Images/{all.Fhoto}";
            }
              

        }
        private void ProductsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void GoToZakazi(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ZakaziPage());
        }

        private void DeleteButton(object sender, RoutedEventArgs e)
        {
          
        }
    
        private void AddButton(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddPage());
        }

        private void BackButton(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
