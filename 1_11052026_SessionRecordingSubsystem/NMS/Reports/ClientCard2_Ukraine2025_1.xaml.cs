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
using System.Windows.Shapes;
using NMS.NMS_Service;

namespace NMS.Reports
{
    public partial class ClientCard2_Ukraine2025_1 : Window
    {
        public ClientCard2_Ukraine2025_1()
        {
            InitializeComponent();
            printDoc = new System.Drawing.Printing.PrintDocument();
        }

        public Guid ClientID;

        private void RepoCard2_Loaded(object sender, RoutedEventArgs e)
        { }

        private void HB_Page1_Click(object sender, RoutedEventArgs e)
        {
            dynamic Page1 = new ClientCard_Ukraine2026();
            if (DateTime.Now < new DateTime(2026, 2, 1))
            {
                Page1 = new ClientCard_Ukraine2025();
            }
            Page1.ClientID = ClientID;
            Page1.Show();
            Close();
        }


        System.Drawing.Printing.PrintDocument printDoc;
        void printDoc_PrintPage(object sender)
        {
            Grid NewGR = new Grid();
            NewGR = (Grid)this.CardPage2;
        }

        private void HB_Print_Click(object sender, RoutedEventArgs e)
        {
            Grid NewGR = new Grid();
            NewGR = (Grid)this.CardPage2;

            PrintDialog pd = new PrintDialog();
            pd.PrintVisual(NewGR, "Карта клієнта (стор 2)");
        }

    }
}
