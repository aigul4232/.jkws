using System.Collections.ObjectModel;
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

namespace Лаба8
{
    public partial class MainWindow : Window
    {
        private Queue<string> _queue = new Queue<string>();
        private ObservableCollection<string> _history = new ObservableCollection<string>();

        public MainWindow()
        {
            InitializeComponent();
            HistoryListBox.ItemsSource = _history;
            _history.Add("Введите команду (help — справка)");
            UpdateStateDisplay();
        }

        private void CommandTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                string input = CommandTextBox.Text.Trim();
                CommandTextBox.Clear();

                if (!string.IsNullOrEmpty(input))
                {
                    ProcessCommand(input);
                }
            }
        }

        private void ProcessCommand(string input)
        {
            string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string command = parts[0].ToLower();
            string argument = parts.Length > 1 ? parts[1] : null;

            try
            {
                switch (command)
                {
                    case "submit":
                        if (argument == null)
                            throw new Exception("Ошибка: не указано имя задачи для submit");
                        Submit(argument);
                        break;

                    case "run":
                        Run();
                        break;

                    case "head":
                        Head();
                        break;

                    case "clear":
                        ClearQueue();
                        break;

                    case "print":
                        PrintQueue();
                        break;

                    case "help":
                        ShowHelp();
                        break;


                    default:
                        throw new Exception($"Неизвестная команда: {command}");
                }
            }
            catch (Exception ex)
            {
                _history.Add($"! {ex.Message}");
            }
        }
        private void Submit(string taskName)
        {
            _queue.Enqueue(taskName);
            _history.Add($"> submit {taskName}");
            UpdateStateDisplay();
        }
        private void Run()
        {
            if (_queue.Count == 0)
                throw new Exception("Ошибка: очередь пуста, нечего выполнять");

            string task = _queue.Dequeue();
            _history.Add($"> run -> {task} (выполнена)");
            UpdateStateDisplay();
        }
        private void Head()
        {
            if (_queue.Count == 0)
                throw new Exception("Ошибка: очередь пуста");

            string task = _queue.Peek();
            _history.Add($"> head -> {task}");
        }
        private void ClearQueue()
        {
            int count = _queue.Count;
            _queue.Clear();
            _history.Add($"> clear (удалено задач: {count})");
            UpdateStateDisplay();
        }

        private void PrintQueue()
        {
            if (_queue.Count == 0)
            {
                _history.Add("> print: очередь пуста");
            }
            else
            {
                string tasks = string.Join("; ", _queue.ToArray());
                _history.Add($"> print: [ {tasks} ]");
            }
        }
        private void ShowHelp()
        {
            _history.Add("> help");
            _history.Add("  submit <task>  — добавить задачу в очередь");
            _history.Add("  run            — выполнить и удалить первую задачу");
            _history.Add("  head           — показать первую задачу (без удаления)");
            _history.Add("  clear          — очистить очередь (завершить все процессы)");
            _history.Add("  print          — вывести все задачи");
            _history.Add("  help           — показать справку");
        }

        private void UpdateStateDisplay()
        {
            var items = _queue.ToList();
            StateListBox.ItemsSource = null;
            StateListBox.ItemsSource = items;
        }
    }
}