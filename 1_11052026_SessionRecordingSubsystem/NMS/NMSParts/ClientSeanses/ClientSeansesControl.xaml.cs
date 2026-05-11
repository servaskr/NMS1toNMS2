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
using System.Windows.Navigation;
using System.Windows.Shapes;
using NMS.NMS_Service;

namespace NMS.NMSParts.ClientSeanses
{
    /// <summary>
    /// Логика взаимодействия для ClientSeansesControl.xaml
    /// </summary>
    public partial class ClientSeansesControl : UserControl
    {
        public ClientSeansesControl()
        {
            InitializeComponent();
        }

        DateTime _date;
        MapAddressByUser_Result _param = null;
        string[] _ClientNames = null;
        public static List<ClientRecord> TotalListClientRecords = new List<ClientRecord>();

        async Task LoadClientNames()
        {
            bool noConnect = false;
            _ClientNames = await Task.Run(() =>
            {
                try
                {
                    return new NMSServiceClient().DIST_CLIENT_NAME(G.UserID);
                }
                catch (System.ServiceModel.CommunicationException)
                {
                    noConnect = true;
                    return new string[0];
                }
            });
            if (noConnect) NMS.Tools.Messenger.WindowMessage.Show("i");
        }

        async Task LoadParam()
        {
            if (DP_Date.SelectedDate == null)
            {
                DP_Date.SelectedDate = DateTime.Today;
                _date = DP_Date.SelectedDate ?? DateTime.Today;
            }

            TB_Status.Text = "Получение графика работы ...";

            bool noConnect = false;
            _param = await Task.Run(() =>
            {
                try
                {
                    return new NMSServiceClient().MapAddress_ByUser(G.UserID);
                }
                catch (System.ServiceModel.CommunicationException)
                {
                    noConnect = true;
                    return null;
                }
            });
            if (noConnect) NMS.Tools.Messenger.WindowMessage.Show("i");

            TB_Status.Text = "";
        }

        async void LoadSeanses()
        {
            TotalListClientRecords = new List<ClientRecord>();

            if (_param == null)
                await LoadParam();

            if (_ClientNames == null)
                await LoadClientNames();

            if (_param == null)
                return;

            DateTime start = DateTime.Parse(_date.ToShortDateString() + " " + _param.StartDayHour + ":" + _param.StartDayMinuts);
            PanelSeanses.Children.Clear();

            Controls.SearchTools._ClientFIO = _ClientNames;

            for (int i = 1; i <= _param.SeansCount; i++)
            {
                TB_Status.Text = "Сеанс " + i.ToString() + " на " + start.ToString("HH:mm") + " ...";
                
                Controls.CurSeansAction curSeans = new Controls.CurSeansAction
                {
                    _SeansDateTime = start,
                    _points = _param.Points ?? 0,
                    //_ClientFIO = _ClientNames,
                    MaxWidth = 230, Margin = new Thickness(2)
                };
                
                PanelSeanses.Children.Add(curSeans);
                await curSeans._Load();

                start = start.AddMinutes(double.Parse(_param.DurationSeans.ToString()));
            }
            TB_Status.Text = "";
        }

        private void UserControl_Initialized(object sender, EventArgs e)
        {
            LoadSeanses();
        }

        private void DP_Date_CalendarClosed(object sender, RoutedEventArgs e)
        {
            _date = DP_Date.SelectedDate ?? DateTime.Today;
            LoadSeanses();
        }

        private void DP_Date_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                _date = DP_Date.SelectedDate ?? DateTime.Today;
                LoadSeanses();
            }
        }

        private async void BT_Help_Click_old(object sender, RoutedEventArgs e)
        {
            Button bt = sender as Button;
            if (bt.Tag == null)
                return;
            UIHelpRow_Result row = null;
            try
            {
                row = await new NMSServiceClient().UIHelp_RowAsync(int.Parse(bt.Tag.ToString()));
            }
            catch (System.ServiceModel.CommunicationException) { NMS.Tools.Messenger.WindowMessage.Show("i"); }
            if (row != null)
            {
                Reports.WebViewer webViewer = new Reports.WebViewer { _helpRow = row };
                webViewer.Show();
            }
        }

        private void BT_Help_Click(object sender, RoutedEventArgs e)
        {
            NMS.Reports.HelpViewer.GetHelpViewer(this, new List<long> { 90, 91 });
        }
    }
}

public class ClientRecord
{
    public Guid PlanID { get; set; }
    public Guid ClientID { get; set; }
    public string ClientName { get; set; }
    public long ClientNum { get; set; }
}