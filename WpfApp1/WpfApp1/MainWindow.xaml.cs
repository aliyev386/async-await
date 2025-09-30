using System.IO;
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

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadCDriveFlovers();
            LoadDDriveFlovers();
            ListBoxC.SelectionChanged += ListBoxC_SelectionChanged;

        }

        private void Button_Click_Move(object sender, RoutedEventArgs e)
        {
            if (ListBoxC.SelectedItem == null)
            {
                MessageBox.Show("C diskindən bir fayl seçin.");
                return;
            }
            string sourcePath = ListBoxC.SelectedItem.ToString();
            string destDirectory = @"D:\";
            if (!Directory.Exists(destDirectory))
            {
                MessageBox.Show("D diski mövcud deyil.");
                return;
            }
            try
            {
                string fileName = System.IO.Path.GetFileName(sourcePath);
                string destPath = System.IO.Path.Combine(destDirectory, fileName);
                File.Move(sourcePath, destPath);
                MessageBox.Show($"Fayl {fileName} D diskinə köçürüldü.");
                LoadCDriveFlovers();
                LoadDDriveFlovers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void Button_Click_Copy(object sender, RoutedEventArgs e)
        {
            if (ListBoxC.SelectedItem == null)
            {
                MessageBox.Show("C diskindən bir fayl seçin.");
                return;
            }
            string sourcePath = ListBoxC.SelectedItem.ToString();
            string destDirectory = @"D:\";
            if (!Directory.Exists(destDirectory))
            {
                MessageBox.Show("D diski mövcud deyil.");
                return;
            }
            try
            {
                string fileName = System.IO.Path.GetFileName(sourcePath);
                string destPath = System.IO.Path.Combine(destDirectory, fileName);
                File.Copy(sourcePath, destPath, overwrite: true);
                MessageBox.Show($"Fayl {fileName} D diskinə kopyalandı.");
                LoadDDriveFlovers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void LoadCDriveFlovers()
        {
            try
            {
                string[] directories = Directory.GetDirectories(@"C:\");
                ListBoxC.ItemsSource = directories;
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void ListBoxC_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(ListBoxC.SelectedItem != null)
            {
                SearchTextBox.Text = ListBoxC.SelectedItem.ToString();
            }
        }
        private void LoadDDriveFlovers()
        {
            try
            {
                if (Directory.Exists(@"D:\"))
                {
                    ListBoxD.ItemsSource = Directory.GetFiles(@"D:\");
                }
                else
                {
                    ListBoxD.ItemsSource = null;
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Error: " + ex.Message);
                throw;
            }
        }
    }
}