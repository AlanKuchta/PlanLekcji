using System.Collections.ObjectModel;
using System.Windows;

namespace PlanLekcji
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Lesson> _lessons =
            new ObservableCollection<Lesson>();

        public MainWindow()
        {
            InitializeComponent();
            LessonsListBox.ItemsSource = _lessons;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SubjectTextBox.Text) ||
                string.IsNullOrWhiteSpace(DayTextBox.Text) ||
                string.IsNullOrWhiteSpace(TimeTextBox.Text))
            {
                MessageBox.Show("Uzupełnij wszystkie pola.");
                return;
            }

            var lesson = new Lesson
            {
                Subject = SubjectTextBox.Text,
                Day = DayTextBox.Text,
                Time = TimeTextBox.Text
            };

            _lessons.Add(lesson);

            SubjectTextBox.Clear();
            DayTextBox.Clear();
            TimeTextBox.Clear();
        }

        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = LessonsListBox.SelectedItem as Lesson;
            if (selected != null)
            {
                _lessons.Remove(selected);
            }
            else
            {
                MessageBox.Show("Wybierz zajęcia do usunięcia.");
            }
        }
    }
}
