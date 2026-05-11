using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Office.Interop.Excel;
using NMS.NMS_Service;
using NMS.NMSParts.ClientSeanses;

namespace NMS.Controls
{
    /// <summary>
    /// Логика взаимодействия для CurSeansAction.xaml
    /// </summary>
    public partial class CurSeansAction : UserControl
    {
        Timer timer;

        public CurSeansAction()
        {
            InitializeComponent();
        }

        List<ClientsSeansByDate_Result> _SeansList;
        public DateTime _SeansDateTime;
        public int _points;
        public string[] _ClientFIO;

        bool AddedInTotalList = false;
        List<Guid> _tempListClientsID = new List<Guid>();
        readonly Guid _emptyGuid = new Guid("00000000-0000-0000-0000-000000000000");

        public async Task _Load(bool checkRepeats = true)
        {
            GridSeans.IsEnabled = false;
            Tog_SeansTime.Content = _SeansDateTime.ToString("HH:mm");

            _SeansList = await Task.Run(() =>
            {
                return new NMSServiceClient().Clients_SeansByDate(G.UserID, _SeansDateTime).ToList();
            });

            if (_SeansList != null && _SeansList.Count() > 0)
                foreach (var item in _SeansList)
                {
                    IEnumerable<PlanHystory_Result> res = await new db.ClientsFunc().Plan_HystAsync(item.ClientID);
                    item.VisitsCount = res.Count();
                    if (res.Count() <= 10)
                        item.ColorVisits = "Yellow";
                }

            int p = _SeansList == null ? 0 : _SeansList.Select(x => x.Point).Max() ?? 0;
            if (_SeansList != null && p < _points)
            {
                while(p < _points)
                {
                    p++;
                    _SeansList.Add(new ClientsSeansByDate_Result { Point = short.Parse(p.ToString()) });
                }
            }

            // выделяем добавленный элемент, проверяем на повторное добавление и фиксируем в общем списке (или удаляем вновь добавленного из данного сеанса)
            bool enabledAddingClient = true;
            if (checkRepeats && AddedInTotalList && _SeansList.Where(item => item.PlanID != _emptyGuid).Count() - _tempListClientsID.Count() == 1)
            {
                ClientsSeansByDate_Result elementSeans = _SeansList.Where(item => item.PlanID !=_emptyGuid && !_tempListClientsID.Contains(item.ClientID)).FirstOrDefault();
                if (ClientSeansesControl.TotalListClientRecords.Where(item => item.ClientID == elementSeans.ClientID).Count() > 0)
                {
                    enabledAddingClient = false;
                    Message_ClientWasRecorded();
                    // удаляем
                    _SeansList.RemoveAll(item => item.PlanID == elementSeans.PlanID);
                    await Task.Run(() =>
                    {
                        new NMSServiceClient().Set_RegNull(elementSeans.PlanID, false);
                    });
                } else
                {
                    ClientSeansesControl.TotalListClientRecords.Add(
                        new ClientRecord
                        {
                            PlanID = elementSeans.PlanID,
                            ClientID = elementSeans.ClientID,
                            ClientName = elementSeans.ClientName,
                            ClientNum = elementSeans.ClientNum,
                        });
                }
            }

            if (enabledAddingClient)
            {
                DG_Clients.ItemsSource = _SeansList.OrderBy(x => x.Point);
            }

            GridSeans.IsEnabled = true;

            //CB_ClientFind.ItemsSource = _ClientFIO;
            CB_ClientFind.ItemsSource = SearchTools._ClientFIO;

            if (!AddedInTotalList)
            {
                foreach (var rowSeans in _SeansList)
                {
                    if (rowSeans.PlanID == _emptyGuid) continue;
                    ClientSeansesControl.TotalListClientRecords.Add(
                        new ClientRecord
                        {
                            PlanID = rowSeans.PlanID,
                            ClientID = rowSeans.ClientID,
                            ClientName = rowSeans.ClientName,
                            ClientNum = rowSeans.ClientNum,
                        });
                }
                AddedInTotalList = true;
            }
        }

        void Message_ClientWasRecorded()
        {
            MessageBox.Show("Этот клиент уже был записан на один\nиз сеансов выбранного дня.",
                "Отказ !", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        bool IsTimeOut()
        {
            if (_SeansDateTime.AddMinutes(60) >= DateTime.Now)
                return false;
            else
                return true;
        }

        async Task RegisterClient(bool inHand, string info = "")
        {
            if (string.IsNullOrEmpty(CB_ClientFind.Text) && inHand) return;

            GridSeans.IsEnabled = false;

            string ClientInfo = inHand ? CB_ClientFind.Text : info;
            CB_ClientFind.Text = "";
            CB_ClientFind.SelectedIndex = -1;
            //ClientInfo = ((await Clients.ClientsChecklist.GetClientsChecklistAsync()).Where(x => x.ClientName == ClientInfo || x.ClientNum.ToString() == ClientInfo).Select(c => c.ClientNum).FirstOrDefault()).ToString();

            int res = 0;

            //if (inHand && int.TryParse(ClientInfo, out _) == false)
            //    goto stepNext;

            // сразу же отработаем случай, когда можно явно установить повторение
            bool enabledAddingClient = true;
            _tempListClientsID = _SeansList.Where(x => x.PlanID != _emptyGuid).Select(item => item.ClientID).ToList();
            if (ClientInfo.Trim().All(char.IsDigit))
            {
                long clientNum = long.Parse(ClientInfo.Trim());
                if (ClientSeansesControl.TotalListClientRecords
                    .Where(item => item.ClientNum == clientNum).Count() > 0)
                {
                    Message_ClientWasRecorded();
                    enabledAddingClient = false;
                }
            }

            // разрешено добавление клиента на сеанс в двух случаях:
            // 1) когда по номеру карты чётко установлено, что это не повторение!
            // 2) когда ещё не удалось провести анализ возможного повторения (будет проведено позже в момент перезагрузки данных _Load)
            if (enabledAddingClient)
            {
                res = await Task.Run(() =>
                {
                    return new NMSServiceClient().AutoReg_Client1(G.UserID, ClientInfo, _SeansDateTime, DateTime.Now);
                });
            } else
            {
                res = 0;
            }

            //stepNext:
            GridSeans.IsEnabled = true;
            CB_ClientFind.Text = "";

            if (res != 0)
                await _Load();

            CB_ClientFind.Focus();
        }

        async Task DeleteRegister(Guid PlanID)
        {
            await Task.Run(() =>
            {
                new NMSServiceClient().Set_RegNull(PlanID, false);
            });
            ClientSeansesControl.TotalListClientRecords.RemoveAll(item => item.PlanID == PlanID);
        }

        async Task UpdateClientsFIO()
        {
            GridSeans.IsEnabled = false;

            //_ClientFIO = await Task.Run(() =>
            SearchTools._ClientFIO = await Task.Run(() =>
            {
                return new NMSServiceClient().DIST_CLIENT_NAME(G.UserID);
            });

            GridSeans.IsEnabled = true;
        }

        private void DG_Clients_LostFocus(object sender, RoutedEventArgs e)
        {
            DG_Clients.SelectedIndex = -1;
        }

        private void GridSeans_LostFocus(object sender, RoutedEventArgs e)
        {
            Tog_SeansTime.IsChecked = false;
            DG_Clients.SelectedIndex = -1;
        }

        private void Tog_SeansTime_Click(object sender, RoutedEventArgs e)
        {
            if (IsTimeOut() == false)
            {
                CB_ClientFind.IsEnabled = true;
                CB_ClientFind.Focus();
            }
            else
            {
                Tog_SeansTime.IsChecked = false;
                CB_ClientFind.IsEnabled = false;
                MessageBox.Show("Время регистрации на этот сеанс окончено.");
                return;
            }
        }

        private void CurSeansActionCont_Initialized(object sender, EventArgs e)
        {
            timer = new Timer { Interval = 3000 };
            timer.Elapsed += Timer_Elapsed;
            timer.Start();
        }

        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (IsTimeOut() == true)
            {
                Dispatcher.InvokeAsync(() =>
                {
                    Tog_SeansTime.IsChecked = false;
                    CB_ClientFind.IsEditable = false;
                });
            }
        }

        private async void CB_ClientFind_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                await RegisterClient(inHand: true);
        }

        private async void CB_ClientFind_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CB_ClientFind.Text) == false)
                await RegisterClient(inHand: true);
        }

        private async void DG_Clients_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Delete)
            {
                if (MessageBox.Show("Удалить регистрацию на сеанс?", "Удаление регистрации", MessageBoxButton.OKCancel) == MessageBoxResult.Cancel)
                    return;
                else
                {
                    ClientsSeansByDate_Result item = (ClientsSeansByDate_Result) DG_Clients.SelectedItem;
                    await DeleteRegister(item.PlanID);
                    await _Load();
                }
            }
        }

        private void BT_NewClient_Click(object sender, RoutedEventArgs e)
        {
            if (IsTimeOut() == true)
            {
                Tog_SeansTime.IsChecked = false;
                CB_ClientFind.IsEnabled = false;
                MessageBox.Show("Время регистрации на этот сеанс окончено.");
                return;
            }
            Clients.ClientAction WinNewClient = new Clients.ClientAction();
            WinNewClient.IsPlanAction = false;
            WinNewClient.ClientID = Guid.Empty;
            WinNewClient.Closed += WinNewClient_Closed;
            WinNewClient.ShowDialog();
        }

        private async void WinNewClient_Closed(object sender, EventArgs e)
        {
            Clients.ClientAction clientAction = (Clients.ClientAction)sender;
            Guid curClientID = clientAction.ClientID;
            if (curClientID == Guid.Empty) return;
            string curClientName = clientAction.TB_ClientName.Text;
            string valInfo = "";
            try
            {
                ClientCard1v2_Result res = await new db.ClientsFunc().Client_Card1v2Async(curClientID, G.UserID);
                valInfo = res.ClientNum.ToString();
            }
            catch (Exception) { }
            string msg = "Зарегистрировать на сеанс " + _SeansDateTime.ToString("HH:mm") + " " + curClientName + " ?";
            if (MessageBox.Show(msg, "", MessageBoxButton.YesNo) == MessageBoxResult.No)
            {
                UpdateFind();
                return;
            }
            if (string.IsNullOrEmpty(valInfo)) valInfo = curClientName;
            await RegisterClient(inHand: false, info: valInfo);
            UpdateFind();
        }

        private async void UpdateFind()
        {
            await UpdateClientsFIO();
            //CB_ClientFind.ItemsSource = _ClientFIO;
            CB_ClientFind.ItemsSource = SearchTools._ClientFIO;
        }

        private async void WinNewClient_Closed_Old(object sender, EventArgs e)
        {
            Clients.ClientAction clientAction = (Clients.ClientAction)sender;
            ClientRow2_Result client = await new NMSServiceClient().Client_RowAsync(clientAction.ClientID);
            if (client == null || client.ClientID == Guid.Empty)
                return;
            else
            {
                string msg = "Зарегистрировать на сеанс " + _SeansDateTime.ToString("HH:mm") + " " + client.ClientName + " ?";
                if (MessageBox.Show(msg, "", MessageBoxButton.YesNo) == MessageBoxResult.No)
                    return;

                //Clients.ClientsChecklist.ClearClientsCheckList();
                await UpdateClientsFIO();

                //CB_ClientFind.Text = client.ClientName;
                string valForFind = "";
                try
                {
                    ClientCard1v2_Result res = await new db.ClientsFunc().Client_Card1v2Async(client.ClientID, G.UserID);
                    valForFind = res.ClientNum.ToString();
                }
                catch (Exception) { }
                if (valForFind == "") valForFind = client.ClientName;
                CB_ClientFind.Text = valForFind;

                await RegisterClient(inHand: false);
            }
        }

        private void CurSeansActionCont_GotFocus(object sender, RoutedEventArgs e)
        {
            BorderAccent.BorderThickness = new Thickness(3);
        }

        private void CurSeansActionCont_LostFocus(object sender, RoutedEventArgs e)
        {
            BorderAccent.BorderThickness = new Thickness(0);
        }

        private void BT_ClientCard_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Controls.Button bt = (System.Windows.Controls.Button)sender;
            if (bt.Tag == null) return;

            Guid _clientID = Guid.Parse(bt.Tag.ToString());
            if (_clientID == Guid.Empty) return;
            Clients.ClientAction clientAction = new Clients.ClientAction { ClientID = _clientID };
            clientAction.Closed += ClientAction_Closed;
            clientAction.ShowDialog();
        }

        private async void ClientAction_Closed(object sender, EventArgs e)
        {
            // была открыта карточка уже зарегистрированного клиента,
            // поэтому на повторения не проверяем!
            await _Load(checkRepeats: false);
            UpdateFind();
        }

        private void CB_ClientFind_DropDownOpened(object sender, EventArgs e)
        {
            // всегда должен быть актуальный список
            CB_ClientFind.ItemsSource = SearchTools._ClientFIO;
        }
    }
}
