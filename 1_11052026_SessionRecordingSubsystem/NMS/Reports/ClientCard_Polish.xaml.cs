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
    /// <summary>
    /// Логика взаимодействия для ClientCard_Polish.xaml
    /// </summary>
    public partial class ClientCard_Polish : Window
    {
        public ClientCard_Polish()
        {
            InitializeComponent();
            printDoc = new System.Drawing.Printing.PrintDocument();
        }

        public Guid ClientID;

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

        async void LoadCard()
        {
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

            ClientCard1v2_Result res = await new db.ClientsFunc().Client_Card1v2Async(ClientID, G.UserID);

            //this.GridClient.DataContext = res;
            CardPage1.DataContext = res;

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
            while (day < 15)
            {
                if (date.DayOfWeek != DayOfWeek.Sunday && date.DayOfWeek != DayOfWeek.Saturday)
                    day++;

                date = date.AddDays(1);
            }
            this.TB_Period.Text = "Od " + res.DateReg.Value.ToShortDateString() + " do " + date.ToShortDateString();

            string code = res.ClientNum.ToString();

            //int len = code.Length;

            //this.t0.Visibility = System.Windows.Visibility.Visible; this.t0.Text = "@";
            //if (len >= 1) { this.t1.Text = code.Substring(0, 1); this.t1.Visibility = System.Windows.Visibility.Visible; }
            //if (len >= 2) { this.t2.Text = code.Substring(1, 1); this.t2.Visibility = System.Windows.Visibility.Visible; }
            //if (len >= 3) { this.t3.Text = code.Substring(2, 1); this.t3.Visibility = System.Windows.Visibility.Visible; }
            //if (len >= 4) { this.t4.Text = code.Substring(3, 1); this.t4.Visibility = System.Windows.Visibility.Visible; }
            //if (len >= 5) { this.t5.Text = code.Substring(4, 1); this.t5.Visibility = System.Windows.Visibility.Visible; }
            //if (len >= 6) { this.t6.Text = code.Substring(5, 1); this.t6.Visibility = System.Windows.Visibility.Visible; }
            //if (len >= 7) { this.t7.Text = code.Substring(6, 1); this.t7.Visibility = System.Windows.Visibility.Visible; }
            //if (len >= 8) { this.t8.Text = code.Substring(7, 1); this.t8.Visibility = System.Windows.Visibility.Visible; }
            //if (len >= 9) { this.t9.Text = code.Substring(8, 1); this.t9.Visibility = System.Windows.Visibility.Visible; }
            //if (len >= 10) { this.t10.Text = code.Substring(9, 1); this.t10.Visibility = System.Windows.Visibility.Visible; }
            //this.t10.Visibility = System.Windows.Visibility.Visible; this.t10.Text = "@";

            this.Barcode.Source = NMS.SpecialTools.Barcode.GererateBarcode.getBarcodeImageSource(code, 220, 60, withNumbers:false);
            this.QRCode.Source = NMS.SpecialTools.Barcode.GererateBarcode.getQRCodeImageSource(code, 85);
            this.QRCode595.Source = NMS.SpecialTools.Barcode.GererateBarcode.getQRCodeImageSource("https://system595.pl", 130);
            this.QRCodeFB.Source = NMS.SpecialTools.Barcode.GererateBarcode.getQRCodeImageSource("https://www.facebook.com/System-595-102736031947147", 130);

            if (string.IsNullOrWhiteSpace(res.Constr) == false)
                TB_Constraint.Text = "Ograniczenia trybów: " + res.Constr;
        }

        async void LoadGrafic()
        {
            IEnumerable<GraficOrg_Result> graf = await new db.UserFunc().Grafic_OrgAsync(G.UserID);
        }

        private void RepoClientCard_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCard();
            LoadGrafic();
        }

        private void HB_Page2_Click(object sender, RoutedEventArgs e)
        {
            // для ДЦ Польши с 01.08.2025 будет другая страница 2
            if (DateTime.Now >= new DateTime(2025, 8, 1))
            {
                new Reports.ClientCard2_Polish2025 { ClientID = this.ClientID }.ShowDialog();
            }
            else
            {
                new Reports.ClientCard2_Polish { ClientID = this.ClientID }.ShowDialog();
            }

            Close();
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
            pd.PrintVisual(NewGR, "Карта клиента (стр 1)");

            //printDoc.Print("Карта клиента (стр. 1)");
        }
    }
}
