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
    public partial class ClientCard2 : Window
    {
        public ClientCard2()
        {
            InitializeComponent();
            printDoc = new System.Drawing.Printing.PrintDocument();
        }

        public Guid ClientID;
        public string restrictions;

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
                    TB_Restriction.Text = "Ограничения: " + (restrictions == "" ? res.ObjName : restrictions);
                else
                    TB_Restriction.Text = "";
            }
            catch (System.ServiceModel.CommunicationException)
            {
                NMS.Tools.Messenger.WindowMessage.Show("i");
                TB_Restriction.Text = "";
            }
        }

        private void PepoCard2_Loaded(object sender, RoutedEventArgs e)
        {
            if (G.CountryID == 98)
            {

            }

            LoadClientSimp();
            LoadRestriction();
        }

        private void HB_Page1_Click(object sender, RoutedEventArgs e)
        {
            Reports.ClientCard Page1 = new ClientCard();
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
            pd.PrintVisual(NewGR, "Карта клиента (стр 2)");
        }

    }
}
