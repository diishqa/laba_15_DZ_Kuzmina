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
using System.Windows.Threading;

namespace laba_15_DZ_Kuzmina
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer = new DispatcherTimer();
        private int minutes;
        private int seconds;
        private bool isRunning = false;
        public MainWindow()
        {
            InitializeComponent();
            InitializeTimer();
            ResetTimer();

        }
        private void InitializeTimer()
        {
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            if (minutes == 0 && seconds == 0)
            {
                timer.Stop();
                isRunning = false;
                StartButton.Content = "Старт";
                MessageBox.Show("Время вышло!");
                return;
            }
            if (seconds == 0)
            {
                minutes--;
                seconds = 59;
            }
            else
            {
                seconds--;
            }
            UpdateTimeDisplay();
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (!isRunning)
            {
                timer.Start();
                isRunning = true;
                StartButton.Content = "Стоп";
            }
            else
            {
                timer.Stop();
                isRunning = false;
                StartButton.Content = "Старт";
            }
        }
        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            timer.Stop();
            isRunning = false;
            StartButton.Content = "Старт";
            ResetTimer();
        }
        private void ResetTimer()
        {
            minutes = int.Parse(((ComboBoxItem)ComboBox.SelectedItem).Content.ToString());
            seconds = 0;
            UpdateTimeDisplay();
        }
        private void UpdateTimeDisplay()
        {
            timeTextBlock.Text = $"{minutes}:{seconds}";
        }
    }
}