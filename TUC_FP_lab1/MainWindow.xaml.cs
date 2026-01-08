using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TUC_FP_lab1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
            private readonly TodoList _todoList = new();

            public MainWindow()
            {
                InitializeComponent();
                UppdateraTaskList();
            }

            private void AddButton_Click(object sender, RoutedEventArgs e)
            {
                bool ok = _todoList.LäggTillUppgift(TaskTextBox.Text);

                if (ok)
                {
                    TaskTextBox.Clear();
                    UppdateraTaskList();
                }
            }

            private void RemoveButton_Click(object sender, RoutedEventArgs e)
            {
                int index = TasksListBox.SelectedIndex;
                _todoList.TaBortUppgift(index);
                UppdateraTaskList();
            }

            private void UppdateraTaskList()
            {
                TasksListBox.ItemsSource = null;
                TasksListBox.ItemsSource = _todoList.Uppgifter;
            }
        }
    }