using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using NMS.NMS_Service;

namespace NMS.Reports
{
    public partial class WebViewer : Window
    {
        public WebViewer()
        {
            
            InitializeComponent();

            Height = App.Current.MainWindow.ActualHeight;
            Width = App.Current.MainWindow.ActualWidth;

        }

        public UIHelpRow_Result _helpRow = null;

        void LoadPage(string link)
        {
            WebBros.Navigate(link);
        }

        private void WinWebViewer_Loaded(object sender, RoutedEventArgs e)
        {
            //W1.Address = "https://localhost:44377/Reports/Account/ProductSaldo?UserID=c4d72d3d-ad86-4465-8ac4-65a59498642a";

            if (_helpRow != null && !string.IsNullOrWhiteSpace(_helpRow.HttpLink))
            {
                LoadPage(_helpRow.HttpLink);
                Title = _helpRow.Title;
            }
            else
                WebBros.NavigateToString("Информация отсутствует :(");
            
        }


    }
}
