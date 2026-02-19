using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace StarProCleanPC
{
    /// <summary>
    /// Logique d'interaction pour FastCleanWindow.xaml
    /// </summary>
    public partial class FastCleanWindow : Window
    {

        public string appTemp;
        public bool existscan;
        public bool cannotscan;
        public bool canclean;

        public FastCleanWindow()
        {
            InitializeComponent();
            appTemp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            appTemp = System.IO.Path.Combine(appTemp, "\\Temp");
            GetDate();
        }

        private void lbfastscan_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            AnalyseFolders();
            canclean = true;
            existscan = true;
        }
        private void AnalyseFolders()
        {
            string dateanalyse = File.ReadAllText("date.txt");

            DateTime toDay = DateTime.Today;
            TimeSpan timeSinceLastScan = toDay - ConvertToDateTime(dateanalyse);

            if (timeSinceLastScan.TotalHours < 12)
            {
                cannotscan = true;
            }

            if (cannotscan)
            {
                System.Windows.MessageBox.Show("You have already scanned today, please clean before scanning again.");
                return;
            }


            if (existscan)
            {
                System.Windows.MessageBox.Show("Scan already exists, please clean before scanning again.");
                return;

            }

            // Code pour analyser les dossiers et afficher les résultats
            long totalSize = 0;

            try
            {
               
                totalSize += DirSize(appTemp);
               
            }
            catch (Exception ex)
            {
                Console.WriteLine("Impossible d'analyser les dossiers ." + ex.Message);
            }


            Space.Content = FormatFileSize(totalSize);
            Titre.Content = "Fast Scan completed...";
            lastfastscan.Content = DateTime.Today;
            SaveDate();
        }
        public long DirSize(string path)
        {
            return Directory.GetFiles(path).Sum(fi => fi.Length) + Directory.GetDirectories(path).Sum(path => DirSize(path));
        }
        private void SaveDate()
        {
            string date = DateTime.Today.ToShortDateString();
            File.WriteAllText("date.txt", date);

        }
        private void GetDate()
        {
            string dateanalyse = File.ReadAllText("date.txt");

            try
            {
                if (dateanalyse != string.Empty)
                {
                    lastfastscan.Content = dateanalyse;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur :" + ex.Message);
            }


        }
        public static string FormatFileSize(long bytes)
        {
            if (bytes < 1024)
                return $"{bytes} B";

            double kb = bytes / 1024.0;
            if (kb < 1024)
                return $"{kb:F2} KB";

            double mb = kb / 1024.0;
            if (mb < 1024)
                return $"{mb:F2} MB";

            double gb = mb / 1024.0;
            return $"{gb:F2} GB";
        }
        private void lbfastClean_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (canclean == false)
            {
                System.Windows.MessageBox.Show("Please scan before cleaning.");
                return;
            }

            long CleanFileSize = 0;
            Console.WriteLine("Cleaning in progress...");
            lbfastClean.Content = "CLEANING IN PROGRESS";

            try
            {
                CleanFileSize += ClearTempData(appTemp);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur de nettoyage :" + ex.Message);
            }           

            lbfastClean.Content = "CLEANING FINISH";
            Titre.Content = "Cleaning Finisheded!";
            CleanTitle.Content = "Cleaned Space :";
            Space.Content = $"{FormatFileSize(CleanFileSize)}";
            canclean = false;
        }
        private long ClearTempData(string path)
        {
            long totalSize = 0;
            foreach (var file in Directory.GetFiles(path))
            {
                try
                {
                    totalSize += new FileInfo(file).Length;
                    File.Delete(file);

                }
                catch (Exception ex)
                {
                    Console.WriteLine("Erreur :" + ex.ToString());
                    continue;
                }
            }

            foreach (var dir in Directory.GetDirectories(path))
            {
                try
                {
                    totalSize += DirSize(dir);
                    Directory.Delete(dir);


                }
                catch (Exception ex)
                {
                    Console.WriteLine("Erreur :" + ex.ToString());
                    continue;
                }
            }

            return totalSize;
        }
        private DateTime ConvertToDateTime(string dateString)
        {
            DateTime dateValue;
            bool success = DateTime.TryParseExact(dateString, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateValue);

            if (success)
            {
                return dateValue;
            }
            else
            {
                throw new FormatException("Invalid date format. Expected format: dd/MM/yyyy");
            }
        }

    }
}
