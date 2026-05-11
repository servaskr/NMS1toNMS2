using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using NMS.NMS_Service;
using System.Linq;

namespace NMS.Reports
{
    public partial class ClientCard_Ukraine2026 : Window
    {
        public ClientCard_Ukraine2026()
        {
            InitializeComponent();
            printDoc = new System.Drawing.Printing.PrintDocument();
            ///printDoc.PrintPage += new EventHandler<PrintPageEventArgs>(printDoc_PrintPage);
        }

        public Guid ClientID;

        private const string WebSite = "";
        private List<string> SocialMediaLinksList = new List<string>();

        private void SetEquipmentVisibility(List<Guid> prodsID)
        {
            List<string> prodShortNameList = new List<string>();
            foreach (Guid id in prodsID)
            {
                prodShortNameList.Add(Data.Products.GetShortName(id));
            }

            if (prodShortNameList.Contains("НА") || prodShortNameList.Contains("НА+ЧЗ"))
            {
                Im_have_novu_eye.Visibility = Visibility.Visible;
            }
            if (prodShortNameList.Contains("НХ"))
            {
                Im_have_novu_heat.Visibility = Visibility.Visible;
            }
            if (prodShortNameList.Contains("ТР") || prodShortNameList.Contains("ТР+ЧЗ") || prodShortNameList.Contains("ТР+подарок"))
            {
                Im_have_top_relax.Visibility = Visibility.Visible;
            }
            if (prodShortNameList.Contains("БХ"))
            {
                Im_have_body_health.Visibility = Visibility.Visible;
            }
            if (prodShortNameList.Contains("Мокси") || prodShortNameList.Contains("Мокси+КЗ"))
            {
                Im_have_moxi.Visibility = Visibility.Visible;
            }
            if (prodShortNameList.Contains("WS"))
            {
                Im_have_water_system.Visibility = Visibility.Visible;
            }
        }

        private void SetSocialMediaLinks(string str)
        {
            if (string.IsNullOrEmpty(str)) return;

        }

        async void LoadCard()
        {
            switch (G.CountryID)
            {
                case 98:
                    TB_CardTitle.Text = "NovuMedical 5/95";
                    TB_B1.Text = "Школа здоров'я та довголіття NovuMedical 5/95";
                    break;
                case 22:
                    break;
                case 15: // Ukraine
                    // обладание оборудованием
                    List<ClientPays1_Result> buys = new List<ClientPays1_Result>();
                    try
                    {
                        buys = await new db.ClientsFunc().Client_PaysAsync(ClientID, G.UserID);
                    }
                    catch (System.ServiceModel.CommunicationException)
                    {
                        NMS.Tools.Messenger.WindowMessage.Show("не вдалося отримати данi по покупках клiєнта");
                    }
                    if (buys.Count > 0)
                    {
                        List<Guid> clientBuysList = buys.Where(x => x.ProdID != null).Select(u => (Guid)u.ProdID).Distinct().ToList();
                        SetEquipmentVisibility(clientBuysList);
                    }
                    break;
                default:
                    break;
            }

            ClientCard1v2_Result res = await new db.ClientsFunc().Client_Card1v2Async(ClientID, G.UserID);

            //this.GridClient.DataContext = res;
            CardPage1.DataContext = res;

            if (res.ClientName == null)
            {
                Tools.Messenger.WindowMessage.Show("i");
                return;
            }



            int s = res.ClientName.IndexOf(' ');
            if (s == -1)
            {
                res.ClientName += "  ";
                s = res.ClientName.IndexOf(' ');
            }
            this.TB_ClientFam.Text = res.ClientName.Substring(0, s);
            this.TB_ClientName.Text = res.ClientName.Substring(s + 1, res.ClientName.Length - (s + 1));

            int day = 1;
            DateTime date = res.DateReg.Value;
            while (day < 25)
            {
                if (date.DayOfWeek != DayOfWeek.Sunday && date.DayOfWeek != DayOfWeek.Saturday)
                    day++;

                date = date.AddDays(1);
            }

            string code = res.ClientNum.ToString();

            this.Barcode.Source = NMS.SpecialTools.Barcode.GererateBarcode.getBarcodeImageSource(code, 220, 60, withNumbers: false);
            this.QRCode.Source = NMS.SpecialTools.Barcode.GererateBarcode.getQRCodeImageSource(code, 85);
            //this.QRCodeNMSORG.Source = NMS.SpecialTools.Barcode.GererateBarcode.getQRCodeImageSource("https://novumedical.org/", 110);

            if (res.DayStart != null)
            {
                string[] dStart = res.DayStart.Value.ToString().Split(':');
            }
            if (res.DayEnd != null)
            {
                string[] dEnd = res.DayEnd.Value.ToString().Split(':');
            }

            if (string.IsNullOrWhiteSpace(res.Constr) == false)
                TB_Constraint.Text = "Обмеження: " + res.Constr;
        }

        private void RepoClientCard_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCard();
        }

        private void Page2_1()
        {
            ClientCard2_Ukraine2025 Page2 = new ClientCard2_Ukraine2025();
            Page2.ClientID = ClientID;
            Page2.Show();
            Close();
        }

        private void Page2_2()
        {
            ClientCard2_Ukraine2025_1 Page2 = new ClientCard2_Ukraine2025_1();
            Page2.ClientID = ClientID;
            Page2.Show();
            Close();
        }

        private void HB_Page2_Click(object sender, RoutedEventArgs e)
        {
            ClientCard2_Ukraine2025 Page2 = new ClientCard2_Ukraine2025();

            // для ДЦ Украины с 01.08.2025 будет другая страница 2
            if (DateTime.Now >= new DateTime(2025, 8, 1))
            {
                Page2_2();
            }
            else
            {
                Page2_1();
            }
        }

        System.Drawing.Printing.PrintDocument printDoc;
        void printDoc_PrintPage(object sender)
        {
            Grid NewGR = new Grid();
            NewGR = (Grid)this.CardPage1;

            ///e.PageVisual = NewGR;
            ///e.HasMorePages = false;
        }

        private void HB_Print_Click(object sender, RoutedEventArgs e)
        {
            Grid NewGR = new Grid();
            NewGR = (Grid)this.CardPage1;

            PrintDialog pd = new PrintDialog();
            pd.PrintVisual(NewGR, "Карта клієнта (стор 1)");

            //printDoc.Print("Карта клиента (стр. 1)");
        }

        private void SetImageSize()
        {
            const double maxiSize = 120;
            const double semiSize = 100;
            const double miniSize = 80;
            double currentSize;

            if (TB_Phones.Visibility == Visibility.Visible)
            {
                if (TB_DTBirth.Visibility == Visibility.Visible)
                {
                    currentSize = maxiSize;
                }
                else
                {
                    currentSize = semiSize;
                }
            }
            else
            {
                if (TB_DTBirth.Visibility == Visibility.Visible)
                {
                    currentSize = semiSize;
                }
                else
                {
                    currentSize = miniSize;
                }
            }

            double rightMargin, bottomMargin;
            switch (currentSize)
            {
                case semiSize:
                    rightMargin = 12;
                    bottomMargin = 112;
                    break;
                case miniSize:
                    rightMargin = 20;
                    bottomMargin = 118;
                    break;
                default:
                    rightMargin = 5;
                    bottomMargin = 105;
                    break;
            }

            Image_MagicBox.Margin = new Thickness(0, 0, rightMargin, bottomMargin);
            Image_MagicBox.Height = currentSize;
            Image_MagicBox.Width = currentSize;
        }

        private void ChB_Phones_Checked(object sender, RoutedEventArgs e)
        {
            if (TB_Phones == null) return;
            TB_Phones.Visibility = Visibility.Visible;
            SetImageSize();
        }

        private void ChB_Phones_Unchecked(object sender, RoutedEventArgs e)
        {
            if (TB_Phones == null) return;
            TB_Phones.Visibility = Visibility.Collapsed;
            SetImageSize();
        }

        private void ChB_DTBirth_Checked(object sender, RoutedEventArgs e)
        {
            if (TB_DTBirth == null) return;
            TB_DTBirth.Visibility = Visibility.Visible;
            TB_Age.Visibility = Visibility.Visible;
            SetImageSize();
        }

        private void ChB_DTBirth_Unchecked(object sender, RoutedEventArgs e)
        {
            if (TB_DTBirth == null) return;
            TB_DTBirth.Visibility = Visibility.Collapsed;
            TB_Age.Visibility = Visibility.Collapsed;
            SetImageSize();
        }
    }
}
