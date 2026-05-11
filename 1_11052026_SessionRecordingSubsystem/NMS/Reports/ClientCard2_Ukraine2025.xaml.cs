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
    public partial class ClientCard2_Ukraine2025 : Window
    {
        public ClientCard2_Ukraine2025()
        {
            InitializeComponent();
            printDoc = new System.Drawing.Printing.PrintDocument();
        }

        public Guid ClientID;

        enum JOURNAL_OF_HEALTH_PAGES_NUMBER
        {
            ONE = 1,
            TWO = 2
        };
        private const JOURNAL_OF_HEALTH_PAGES_NUMBER JOURNAL_OF_HEALTH_PAGES_NUMBER_DEFAULT = JOURNAL_OF_HEALTH_PAGES_NUMBER.ONE;

        private const int DAYS_IN_JOURNAL_OF_HEALTH_ON_ONE_PAGE = 12;
        private const int DAYS_IN_JOURNAL_OF_HEALTH_ON_TWO_PAGES = 25;
        private readonly Dictionary<JOURNAL_OF_HEALTH_PAGES_NUMBER, int> DAYS_IN_JOURNAL_OF_HEALTH = new Dictionary<JOURNAL_OF_HEALTH_PAGES_NUMBER, int>
            {
                { JOURNAL_OF_HEALTH_PAGES_NUMBER.ONE, DAYS_IN_JOURNAL_OF_HEALTH_ON_ONE_PAGE },
                { JOURNAL_OF_HEALTH_PAGES_NUMBER.TWO, DAYS_IN_JOURNAL_OF_HEALTH_ON_TWO_PAGES }
            };

        private JOURNAL_OF_HEALTH_PAGES_NUMBER CurrentJournalOfHealtPagesNumber;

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

        private void SetCurrentJournalOfHealthPagesNumber()
        {
            if (G.UserID.ToString() != "ccd5e3f5-e335-4122-97be-0df27c4f50d5"
                && G.ParentUserID.ToString() != "ccd5e3f5-e335-4122-97be-0df27c4f50d5")
            {
                CurrentJournalOfHealtPagesNumber = JOURNAL_OF_HEALTH_PAGES_NUMBER.ONE;
            } else
            {
                CurrentJournalOfHealtPagesNumber = JOURNAL_OF_HEALTH_PAGES_NUMBER.TWO;
            }
        }

        private void RepoCard2_Loaded(object sender, RoutedEventArgs e)
        {
            if (G.CountryID == 98) {}

            SetCurrentJournalOfHealthPagesNumber();

            LoadClientSimp();
            LoadRestriction();
            int days = GetNumberDays();
            LoadTableJournal(days);
            LoadRightCardPart(days);
        }

        private int GetNumberDays()
        {
            int defaultDays = DAYS_IN_JOURNAL_OF_HEALTH[CurrentJournalOfHealtPagesNumber];

            //Guid dirID = G.UserID;
            //try
            //{
            //    if (G.UserRoleID > 4)
            //        dirID = (Guid)(new NMSServiceClient().MapAddress_ByUser(G.UserID)).UserID;
            //    int countDays = (new NMSServiceClient().User_Row1(dirID)).CountDaysCard; // исчезло поле из серверной функции (
            //    if (countDays == 0)
            //        return defaultDays;
            //    else
            //        return countDays;
            //}
            //catch (Exception)
            //{
            //    return defaultDays;
            //}

            return defaultDays;
        }

        private void LoadTableJournal(int days)
        {
            int countRowsLeftTable = days / (int)CurrentJournalOfHealtPagesNumber;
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

        private void LoadRightCardPart(int days)
        {
            if (CurrentJournalOfHealtPagesNumber == JOURNAL_OF_HEALTH_PAGES_NUMBER.TWO) return;

            int startRow = 2;
            int rowsNumber = 15;

            Style textStyle = mainGrid.Resources["TBoxCur"] as Style;

            TextBlock scheme = new TextBlock
            {
                Text = "СХЕМА ОЗДОРОВЛЕННЯ",
                FontSize = 14,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0,17,0,0),
                Style = textStyle,
            };

            Grid.SetColumn(scheme, 0);
            Grid.SetColumnSpan(scheme, 2);
            Grid.SetRow(scheme, startRow);

            RowDefinition rowDefinitionForScheme = new RowDefinition
            {
                Height = new GridLength(1, GridUnitType.Auto),
            };

            Grid_RightTable.RowDefinitions.Add(rowDefinitionForScheme);
            Grid_RightTable.Children.Add(scheme);

            for (int row = startRow + 1; row < rowsNumber; row++)
            {
                var styleResource = mainGrid.Resources["BottomBorderLocal"] as Style;

                var border = new Border
                {
                    Style = styleResource,
                };

                if (row == rowsNumber - 1)
                {
                    border = new Border
                    {
                        BorderThickness = new Thickness(0, 0, 0, 0),
                    };
                }

                Grid.SetColumn(border, 0);
                Grid.SetColumnSpan(border, 2);
                Grid.SetRow(border, row);

                var rowDefinition = new RowDefinition
                {
                    Height = new GridLength(1, GridUnitType.Star)
                };

                Grid_RightTable.RowDefinitions.Add(rowDefinition);
                Grid_RightTable.Children.Add(border);
            }

            Style styleForSlogan = mainGrid.Resources["TBSlogan"] as Style;

            TextBlock slogan = new TextBlock
            {
                Text = "Система 5/95 - Ваш вибiр бути здоровим!",
                FontSize = 14,
                TextAlignment = TextAlignment.Center,
                Style = styleForSlogan,
            };

            Grid.SetColumn(slogan, 0);
            Grid.SetColumnSpan(slogan, 2);
            Grid.SetRow(slogan, rowsNumber);

            RowDefinition rowDefinitionForSlogan = new RowDefinition
            {
                Height = new GridLength(1, GridUnitType.Auto),
            };

            Grid_RightTable.RowDefinitions.Add(rowDefinitionForSlogan);
            Grid_RightTable.Children.Add(slogan);
        }

        private void HB_Page1_Click(object sender, RoutedEventArgs e)
        {
            ClientCard_Ukraine2025 Page1 = new ClientCard_Ukraine2025();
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
