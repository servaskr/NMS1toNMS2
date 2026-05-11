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
    public partial class ClientCard : Window
    {
        public ClientCard()
        {
            InitializeComponent();
            printDoc = new System.Drawing.Printing.PrintDocument();
            ///printDoc.PrintPage += new EventHandler<PrintPageEventArgs>(printDoc_PrintPage);
        }

        public Guid ClientID;
        private string _restrictions;

        async void LoadCard()
        {
            switch (G.CountryID)
            {
                case 98:
                    TB_CardTitle.Text = "SYSTEM 5/95";
                    TB_B1.Text = "Школа здоровья и долголетия SYSTEM 5/95";
                    TB_B2.Text = "Демонстрационный центр SYSTEM 5/95 дарит Вам 25 посещений на оздоравливающем оборудовании";
                    GridCheckin.Visibility = Visibility.Collapsed;
                    break;
                case 22:
                    GridCheckin.Visibility = Visibility.Visible;
                    break;
                default:
                    GridCheckin.Visibility = Visibility.Collapsed;
                    break;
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
            while (day < 25)
            {
                if (date.DayOfWeek != DayOfWeek.Sunday && date.DayOfWeek != DayOfWeek.Saturday)
                    day++;

                date = date.AddDays(1);
            }
            this.TB_Period.Text = "сроком с " + res.DateReg.Value.ToLongDateString() + " по " + date.ToLongDateString();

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

            this.Barcode.Source = NMS.SpecialTools.Barcode.GererateBarcode.getBarcodeImageSource(code, 220, 60, withNumbers: false);
            this.QRCode.Source = NMS.SpecialTools.Barcode.GererateBarcode.getQRCodeImageSource(code, 85);

            if (res.DayStart != null)
            {
                string[] dStart = res.DayStart.Value.ToString().Split(':');
                TB_DayStart.Text = dStart[0] + ":" + dStart[1];
            }
            if (res.DayEnd != null)
            {
                string[] dEnd = res.DayEnd.Value.ToString().Split(':');
                TB_DayEnd.Text = dEnd[0] + ":" + dEnd[1];
            }

            if (string.IsNullOrWhiteSpace(res.Constr) == false)
            {
                _restrictions = res.Constr.Replace("|", ";");
                TB_Constraint.Text = "Ограничения: " + _restrictions;
            }
        }

        async void LoadGrafic()
        {
            IEnumerable<GraficOrg_Result> graf = await new db.UserFunc().Grafic_OrgAsync(G.UserID);

            if (G.CountryID == 22)//для казахстана только 0 сеансов, т.к. для них снизу таблица 
                ListGrafic.ItemsSource = graf.Take(10);
            else
                ListGrafic.ItemsSource = graf;
        }

        private void RepoClientCard_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCard();
            LoadGrafic();
        }

        private void HB_Page2_Click(object sender, RoutedEventArgs e)
        {
            Reports.ClientCard2 Page2 = new ClientCard2();
            Page2.ClientID = ClientID;
            Page2.restrictions = _restrictions ?? "";
            Page2.Show();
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
