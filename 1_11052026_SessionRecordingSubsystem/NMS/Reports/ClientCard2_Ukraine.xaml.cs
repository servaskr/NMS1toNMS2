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
    public partial class ClientCard2_Ukraine : Window
    {
        public ClientCard2_Ukraine()
        {
            InitializeComponent();
            printDoc = new System.Drawing.Printing.PrintDocument();
        }

        public Guid ClientID;
        private const int DEFAULT_DAYS = 25;

        async void LoadClientSimp()
        {
            IEnumerable<ClientSimp_Result> simp = await new db.ClientsFunc().Client_SimpAsync(ClientID);
            List<ClientSimp_Result> res = simp.ToList();

            int rows = res.Count();
            while (rows < 5)
            {
                res.Add(new ClientSimp_Result());
                rows += 1;
            }

            this.ListSimptom.ItemsSource = simp;
        }

        async void LoadRestriction()
        {
            try
            {
                ClientRestriction_Result res = await new NMSServiceClient().Client_RestrictionAsync(ClientID);

                if (res != null && string.IsNullOrWhiteSpace(res.ObjName) == false)
                    TB_Restriction.Text = "Обмеження: " + res.ObjName;
                else
                    TB_Restriction.Text = "";
            }
            catch (System.ServiceModel.CommunicationException)
            {
                NMS.Tools.Messenger.WindowMessage.Show("i");
                TB_Restriction.Text = "";
            }
        }

        private void RepoCard2_Loaded(object sender, RoutedEventArgs e)
        {
            if (G.CountryID == 98) {}
            LoadClientSimp();
            LoadRestriction();
            LoadTableJournal(GetNumberDays());
        }

        private int GetNumberDays()
        {
            //Guid dirID = G.UserID;
            //try
            //{
            //    if (G.UserRoleID > 4)
            //        dirID = (Guid)(new NMSServiceClient().MapAddress_ByUser(G.UserID)).UserID;
            //    int countDays = (new NMSServiceClient().User_Row1(dirID)).CountDaysCard; // исчезло поле из серверной функции (
            //    if (countDays == 0)
            //        return DEFAULT_DAYS;
            //    else
            //        return countDays;
            //}
            //catch (Exception)
            //{
            //    return DEFAULT_DAYS;
            //}

            return DEFAULT_DAYS;
        }

        private void LoadTableJournal(int days)
        {
            int countRowsLeftTable = days / 2;
            int delta = 3;
            for (int row = 1; row <= days; row++)
            {
                if (row > countRowsLeftTable)
                    delta = 1 - countRowsLeftTable;

                var tb = new TextBlock
                {
                    Text = row.ToString(),
                    Style = mainGrid.Resources["TBoxCur"] as Style,
                    HorizontalAlignment = HorizontalAlignment.Center
                };

                var styleResource = mainGrid.Resources["BorderLocal"] as Style;

                var brd_1 = new Border
                {
                    Style = styleResource,
                    Child = tb
                };
                Grid.SetColumn(brd_1, 0);
                Grid.SetRow(brd_1, row + delta);

                var brd_2 = new Border
                {
                    Style = styleResource
                };
                Grid.SetColumn(brd_2, 1);
                Grid.SetRow(brd_2, row + delta);

                var rd = new RowDefinition
                {
                    Height = new GridLength(1, GridUnitType.Star)
                };
                if (row < countRowsLeftTable + 1)
                {
                    Grid_LeftTable.RowDefinitions.Add(rd);
                    Grid_LeftTable.Children.Add(brd_1);
                    Grid_LeftTable.Children.Add(brd_2);
                }
                else if (row < 26)
                {
                    Grid_RightTable.RowDefinitions.Add(rd);
                    Grid_RightTable.Children.Add(brd_1);
                    Grid_RightTable.Children.Add(brd_2);
                }
            }
        }

        private void HB_Page1_Click(object sender, RoutedEventArgs e)
        {
            Reports.ClientCard_Ukraine Page1 = new ClientCard_Ukraine();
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
