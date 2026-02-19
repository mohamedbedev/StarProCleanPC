using System;
using System.Collections.Generic;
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
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Globalization;



namespace StarProCleanPC
{
    /// <summary>
    /// Logique d'interaction pour FullCleanWindow.xaml
    /// </summary>
    public partial class FullCleanWindow : Window
    {
        public string winTemp;
        public string appTemp;
        public string recentpath;
        public bool existscan;
        public bool cannotscan;
        public bool canclean;

        public FullCleanWindow()
        {
            InitializeComponent();
            winTemp = @"C:\Windows\Temp";
            appTemp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            appTemp = System.IO.Path.Combine(appTemp, "\\Temp");
            recentpath = Environment.GetFolderPath(Environment.SpecialFolder.Recent);
            GetDate();
        }
        private void lbfullScan_MouseDoubleClick(object sender, MouseButtonEventArgs e)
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
                totalSize += DirSize(winTemp);
                totalSize += DirSize(appTemp);
                totalSize += DirSize(recentpath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Impossible d'analyser les dossiers ." + ex.Message);
            }


            Space.Content =  FormatFileSize(totalSize);
            Titre.Content = "Scan completed...";
            lastscan.Content = DateTime.Today;
            SaveDate();
        }
        //Calcul de la taille d'un dossier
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
                    lastscan.Content = dateanalyse;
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
        private void lbClean_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (canclean == false)
            {
                System.Windows.MessageBox.Show("Please scan before cleaning.");
                return;
            }

            long CleanFileSize = 0;
            Console.WriteLine("Cleaning in progress...");
            lbClean.Content = "CLEANING IN PROGRESS";

            try
            {
                CleanFileSize += ClearTempData(winTemp);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur de nettoyage :" + ex.Message);
            }


            try
            {
                CleanFileSize += ClearTempData(appTemp);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur de nettoyage :" + ex.Message);
            }
            try 
            {
                CleanFileSize += ClearTempData(recentpath, "*.lnk");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur de nettoyage :" + ex.Message);
            }

            lbClean.Content = "CLEANING FINISH";
            Titre.Content = "Cleaning Completed!";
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
        private long ClearTempData(string path,string type)
        {
            long totalSize = 0;
            foreach (var file in Directory.GetFiles(path,type))
            {
                try
                {
                    totalSize += new FileInfo(file).Length;
                    File.Delete(file);
                    Console.WriteLine("Shortcut Deleted "+ file);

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
