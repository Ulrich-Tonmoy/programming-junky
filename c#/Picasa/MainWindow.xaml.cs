using Microsoft.Win32;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Picasa
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string[] imageTypes = [".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tif", ".tiff", ".webp", ".ico", ".heic", ".heif", ".svg"];
        string explorerFilters = "Image Files|*.jpg;*.jpeg;*.jpe;*.png;*.bmp;*.gif;*.tif;*.tiff;*.webp;*.ico;*.heic;*.heif;*.svg";

        string[]? imageFiles;
        int currentImage = 0;

        public MainWindow()
        {
            InitializeComponent();

            string[] args = Environment.GetCommandLineArgs();
            if (args.Length > 1)
            {
                LoadFromStart(args);
            }
        }

        private void LoadFromStart(string[] args)
        {
            string path = args[1];
            if (File.Exists(path))
            {
                string? dirPath = Path.GetDirectoryName(path);
                if (dirPath != null)
                {
                    DirectoryInfo dir = new DirectoryInfo(dirPath);
                    LoadImages(dir, path);
                }
            }
            else if (Directory.Exists(path))
            {
                DirectoryInfo dir = new DirectoryInfo(path);
                LoadImages(dir, null);
            }
        }

        private void LoadImages(DirectoryInfo dir, string? selectedFile = null)
        {
            imageFiles = (from files in dir.GetFiles() where imageTypes.Contains(files.Extension.ToLower()) select files.FullName).ToArray();

            if (imageFiles.Length > 0)
            {
                if (selectedFile != null)
                {
                    currentImage = Array.IndexOf(imageFiles, selectedFile);
                    if (currentImage == -1) currentImage = 0;
                }
                else
                {
                    currentImage = 0;
                }
                imageViewer.Source = new BitmapImage(new Uri(imageFiles[currentImage], UriKind.Absolute));
            }
        }

        private void MoveImage(Boolean isNext)
        {
            if (imageFiles?.Length > 0)
            {
                if (isNext)
                {

                    if (currentImage >= imageFiles.Length - 1)
                        currentImage = 0;
                    else
                        currentImage++;
                }
                else
                {
                    if (currentImage <= 0)
                        currentImage = imageFiles.Length - 1;
                    else
                        currentImage--;
                }
                imageViewer.Source = new BitmapImage(new Uri(imageFiles[currentImage], UriKind.Absolute));
            }
        }

        private void MenuItem_LoadDirectory_Click(object sender, RoutedEventArgs e)
        {
            OpenFolderDialog dialog = new();

            bool? result = dialog.ShowDialog();
            if (result == true)
            {
                string? folderPath = dialog.FolderName;
                if (folderPath is null) return;
                DirectoryInfo dir = new(folderPath);
                LoadImages(dir);
            }
        }

        private void MenuItem_LoadFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new();
            dialog.Filter = explorerFilters;

            bool? result = dialog.ShowDialog();
            if (result == true)
            {
                string? folderPath = Path.GetDirectoryName(dialog.FileName);
                if (folderPath is null) return;
                DirectoryInfo dir = new(folderPath);
                LoadImages(dir, dialog.FileName);
            }
        }

        private void MenuItem_Quit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Left:
                    MoveImage(false);
                    break;
                case Key.Right:
                    MoveImage(true);
                    break;
                case Key.Escape:
                    if (WindowState == WindowState.Maximized)
                        WindowState = WindowState.Normal;
                    else
                        Close();
                    break;
                default:
                    break;
            }
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                DragMove();
            }
        }

        private void Window_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (WindowState == WindowState.Maximized)
            {
                WindowState = WindowState.Normal;
            }
            else
            {
                WindowState = WindowState.Maximized;
            }
        }

        private void MenuItem_CopyImage_Click(object sender, RoutedEventArgs e)
        {

            if (imageFiles != null && currentImage >= 0 && currentImage < imageFiles.Length)
            {
                if (imageViewer.Source is BitmapSource bitmap)
                {
                    Clipboard.SetImage(bitmap);
                }
            }
        }

        private void MenuItem_OpenExplorer_Click(object sender, RoutedEventArgs e)
        {
            if (imageFiles != null && currentImage >= 0 && currentImage < imageFiles.Length)
            {
                string fullPath = imageFiles[currentImage];

                if (File.Exists(fullPath))
                {
                    string arguments = $"/select,\"{fullPath}\"";
                    Process.Start("explorer.exe", arguments);
                }
            }
        }
    }
}