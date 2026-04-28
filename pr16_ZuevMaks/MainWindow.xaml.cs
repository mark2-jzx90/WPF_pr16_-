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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pr16_ZuevMaks
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Student> stud = new List<Student>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, RoutedEventArgs e) //Кнопка добавить в список
        {
            string input = txtInput.Text.Trim();
            string groupText = comboBoxGroup.Text;
            list_box.FontSize = 20;
            if (!string.IsNullOrEmpty(input) && !string.IsNullOrEmpty(groupText))
            {
                Student student = new Student("", "");
                student.Name = input;
                student.Group = groupText;

                var list = from temp in stud where temp.Name.ToLower() == input.ToLower() && temp.Group.ToLower() == groupText.ToLower() select temp;

                if (list.Count() == 0)
                {
                    list_box.Items.Add(student.ToString());
                    stud.Add(student);

                    txtInput.Clear();
                    comboBoxGroup.SelectedItem = null;
                }
                else
                {
                    MessageBox.Show("Такой студент уже есть", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Заполни поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Delete_lst(object sender, RoutedEventArgs e) //очистить список
        {
            list_box.Items.Clear();
            stud.Clear();
        }

        private void Sort_Click(object sender, RoutedEventArgs e) //сортировать список
        {
            if (comboBoxSort.SelectedIndex == 0)
            {
                var sortedList = stud.OrderBy(x => x.Name).ToList();
                list_box.Items.Clear();

                foreach (var item in sortedList)
                {
                    list_box.Items.Add(item.ToString());
                }
            }
            else if (comboBoxSort.SelectedIndex == 1)
            {
                var sortedList = stud.OrderBy(x => x.Group).ToList();
                list_box.Items.Clear();

                foreach (var item in sortedList)
                {
                    list_box.Items.Add(item.ToString());
                }
            }
        }

        private void Filter_Click(object sender, RoutedEventArgs e) // фильтрация списка
        {
            if (comboboxFilter.SelectedIndex == 0)
            {
                var list = from temp in stud where temp.Name.StartsWith("А") || temp.Name.StartsWith("а") select temp;
                list_box.Items.Clear();
                foreach (var item in list)
                {
                    list_box.Items.Add(item.ToString());
                }
            }
            else if (comboboxFilter.SelectedIndex == 1)
            {
                var list = from temp in stud where temp.Group.StartsWith("П") || temp.Group.StartsWith("п") select temp;
                list_box.Items.Clear();
                foreach (var item in list)
                {
                    list_box.Items.Add(item.ToString());
                }
            }
        }
        private void DelSelect_Click(object sender, RoutedEventArgs e) //удалить выбранный элемент
        {
            if (list_box.SelectedIndex != -1)
            {
                int index = list_box.SelectedIndex;
                stud.RemoveAt(index);
                list_box.Items.Clear();
                foreach (var item in stud)
                {
                    list_box.Items.Add(item.ToString());
                }
            }
        }
    }
}
