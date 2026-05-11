using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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

namespace NMS.Clients
{
    public partial class ClientAction : Window
    {
        public ClientAction()
        {
            InitializeComponent();
        }

        public Guid ClientID;
        IEnumerable<ListClientsShort_Result> ListClients;
        IEnumerable<ListClientsDC_Result> ListClientsDC;

        public bool IsPlanAction;
        public DateTime DTPlan;
        public Guid PlanID;
        public Guid PlanUserID;
        public short PlanPoint;

        bool IsAddSimp;
        bool IsOpenRepo = false;
        bool find = true; //разрешение на поиск клиента (для предотвращения циклического события поиска)

        HELPs.Dics dics = new HELPs.Dics();

        IEnumerable<UserGroupLogs1_Result> listConsults;

        HELPs.uColors col = new HELPs.uColors();

        bool CheckForm()
        {
            bool Res = true;

            TB_ClientName.Text = TB_ClientName.Text.Trim();
            TB_ClientName.Text = Regex.Replace(TB_ClientName.Text, @"\s+", " ");
            if (string.IsNullOrWhiteSpace(TB_ClientName.Text) || TB_ClientName.Text.Length < 2 || !TB_ClientName.Text.All(ch => Char.IsLetter(ch) || ch == ' ' || ch == '-' || ch == '\''))
            {
                TB_ClientName.BorderBrush = col.RED;
                Res = false;
            }
            else
            {
                TB_ClientName.BorderBrush = col.LGRAY;
            }

            if (TB_TelMob.Text.Length < 11)
            {
                TB_TelMob.BorderBrush = col.RED;
                Res = false;
            }
            
            if (this.RB_SexMen.IsChecked == false && this.RB_SexWomen.IsChecked == false)
            {
                this.RB_SexMen.BorderBrush = col.RED;
                this.RB_SexWomen.BorderBrush = col.RED;
                Res = false;
            }
            else
            {
                this.RB_SexMen.BorderBrush = col.LGRAY;
                this.RB_SexWomen.BorderBrush = col.LGRAY;
            }

            if (TB_DBirth.DateValue.Year >= DateTime.Today.Year - 3)
            {
                Res = false;
                TB_DBirth.BorderBrush = col.RED;
            }
            else
            {
                TB_DBirth.BorderBrush = col.LGRAY;
            }

            if (CB_Know.SelectedIndex == -1)
                Res = false;
            else
            {
                if (
                    (CB_Know.SelectedValue.ToString() == "Наставник здоровья" && CB_InviteName.Text.Length == 0) //старое значение
                    || 
                    (CB_Know.SelectedValue.ToString() == "Пригласил посетитель" && CB_InviteName.Text.Length == 0)
                    || 
                    (CB_Know.SelectedValue.ToString() == "Специалист пригласил на улице" && CB_ListInviteUsers.SelectedIndex == -1) //старое значение
                    ||
                    (CB_Know.SelectedValue.ToString() == "Пригласил спец на улице" && CB_ListInviteUsers.SelectedIndex == -1)
                    )
                    Res = false;
            }

            if (Res == false)
            {
                TB_Status.Text = "Заполнены не все обязательные поля, помеченные желтым фоном, или заполнены некорректно";
                return Res;
            }
            else
                TB_Status.Text = "";

            if (ListClients != null && ListClientsDC != null)
            {
                var resByClientFIO = ListClientsDC.Where(
                    x => x.ClientID != null && x.ClientName.Trim() != "" &&
                    x.ClientName.ToLower().Trim() == TB_ClientName.Text.ToLower().Trim()).FirstOrDefault();
                if (resByClientFIO != null && MessageBox.Show(
                    "В справочнике клиентов найдено совпадение по Ф.И.О.\nПродолжить создание новой карточки клиента?",
                    "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.No)
                {
                    Close();
                    return false;
                }
                List<Guid> checkListClientsID = ListClientsDC.Where(y => y.ClientID != null).Select(x => (Guid)x.ClientID).ToList();
                ListClientsShort_Result resByPhoneNumber = ListClients.Where(
                    x => (x.ClientID != null) && (checkListClientsID.Contains(x.ClientID)) &&
                    (x.TelMob != null && x.TelMob.Trim() != "" && x.TelMob.Trim() == TB_TelMob.Text.Trim()) ||
                    (x.TelHome != null && x.TelHome.Trim() != "" && x.TelHome.Trim() == TB_TelHome.Text.Trim())).FirstOrDefault();

                if (resByPhoneNumber != null && DateTime.Today.Year - TB_DBirth.DateValue.Year > 15) // у ребёнка может совпадать номер телефона с номером родителей
                {
                    MessageBox.Show("В справочнике клиентов найдено совпадение по номеру телефона! Клиент: " +
                        resByPhoneNumber.ClientName.Trim(), "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                    Res = false;
                }
            }

            return Res;
        }

        async void CAction()
        {
            if (CheckForm() == false) return;

            Guid clientID; if (ClientID == Guid.Empty) clientID = Guid.NewGuid(); else clientID = ClientID;

            string name = TB_ClientName.Text == null ? "" : TB_ClientName.Text;

            string telMob = this.TB_TelMob.Text;
            string telHome = this.TB_TelHome.Text ?? "";
            bool sexMan = this.RB_SexMen.IsChecked == true ? true : false;
            string city = CB_City.Text ?? "";
            string street = CB_Street.Text ?? "";
            string home = this.TB_Home.Text;
            string kv = this.TB_Kv.Text;
            string InviteName = CB_InviteName.SelectedIndex == -1 ? "" : this.CB_InviteName.SelectedValue.ToString();
            DateTime created = DateTime.Now;
            string worked = this.TB_Worked.Text ?? "";
            string email = TB_eMail.Text ?? "";
            string know = CB_Know.SelectedValue == null ? "Не указано" : CB_Know.SelectedValue.ToString();

            Guid? inviteUserID = null;
            if (CB_ListInviteUsers.SelectedIndex != -1)
                inviteUserID = Guid.Parse(CB_ListInviteUsers.SelectedValue.ToString());

            _ = await new db.ClientsFunc().Client_ActionAsync(
                clientID,
                name,
                sexMan,
                telMob,
                telHome,
                city,
                "",
                street,
                home,
                kv,
                know,
                "",
                InviteName,
                TB_DBirth.DateValue,
                created,
                G.UserID,
                worked,
                email,
                inviteUserID);

            ClientID = clientID;

            if (IsPlanAction)
            {
                PlanAction();
                Close();
            }
            else
            {
                if (IsAddSimp)
                {
                    Clients.InfoDinamic WinID = new InfoDinamic();
                    WinID.ClientID = ClientID;
                    WinID.Show();
                }
                if (IsOpenRepo)
                {
                    if (G.CountryID == 108) //polish
                    {
                        Close();
                        //new Reports.ClientCard_Polish { ClientID = this.ClientID }.ShowDialog();
                        new Reports.ClientCard_Polish2026 { ClientID = this.ClientID }.ShowDialog();
                    }
                    else if (G.CountryID == 15)
                    {
                        Close();
                        //new Reports.ClientCard_Ukraine { ClientID = this.ClientID }.ShowDialog();
                        //new Reports.ClientCard_Ukraine2025 { ClientID = this.ClientID }.ShowDialog();
                        new Reports.ClientCard_Ukraine2026 { ClientID = this.ClientID }.ShowDialog();
                    }
                    else
                    {
                        HB_SavePrintCard.Focus();
                        ContextMenu contextMenu = new ContextMenu();

                        MenuItem menuItem_ClientCard2025 = new MenuItem()
                        {
                            Header = "Карта клиента 2025",
                            Tag = this.ClientID,
                        };
                        menuItem_ClientCard2025.Click += MenuItem_ClientCard2025_Click;
                        _ = contextMenu.Items.Add(menuItem_ClientCard2025);

                        MenuItem menuItem_ClientCard2020 = new MenuItem()
                        {
                            Header = "Карта клиента 2020",
                            Tag = this.ClientID,
                        };
                        menuItem_ClientCard2020.Click += MenuItem_ClientCard2020_Click;
                        _ = contextMenu.Items.Add(menuItem_ClientCard2020);

                        contextMenu.IsOpen = true;

                        //new Reports.ClientCard { ClientID = this.ClientID }.ShowDialog();
                        //new Reports.ClientCard_2025 { ClientID = this.ClientID }.ShowDialog();
                    }
                } else { Close(); }
            }

            //Close();
        }

        private void MenuItem_ClientCard2025_Click(object sender, RoutedEventArgs e)
        {
            Guid CID = (Guid)((MenuItem)sender).Tag;
            Close();
            _ = new Reports.ClientCard_2025 { ClientID = CID }.ShowDialog();
        }

        private void MenuItem_ClientCard2020_Click(object sender, RoutedEventArgs e)
        {
            Guid CID = (Guid)((MenuItem)sender).Tag;
            Close();
            _ = new Reports.ClientCard { ClientID = CID }.ShowDialog();
        }

        //async void LoadDistNames()
        //{
        //    IEnumerable<string> res = await new db.DistFunc().DIST_CLIENT_NAMEAsync(G.UserID);
        //    string[] names = res.ToArray<string>();
        //    CB_ClientName.ItemsSource = names;
        //}

        async void LoadListClients()
        {
            ListClients = await new db.ClientsFunc().Clients_ListShortAsync(G.UserID);
        }

        async void LoadListClientsDC()
        {
            ListClientsDC = await new db.ClientsFunc().ListClients_DCAsync(G.UserID);
        }

        async void LoadDistCity()
        {
            IEnumerable<string> res = await new db.DistFunc().DIST_CITYAsync(G.UserID);
            string[] city = res.ToArray<string>();
            CB_City.ItemsSource = city;
        }

        async void LoadDistStreet()
        {
            IEnumerable<string> res = await new db.DistFunc().DIST_STREETAsync(G.UserID);
            string[] street = res.ToArray<string>();
            CB_Street.ItemsSource = street;
        }

        async void LoadInviteNames()
        {
            CB_InviteName.IsEnabled = false;

            IEnumerable<string> res = await new db.DistFunc().DIST_CLIENT_NAMEAsync(G.UserID);
            CB_InviteName.ItemsSource = res.ToArray<string>();

            ClientRow2_Result row = (ClientRow2_Result)GridClient.DataContext;
            if (row != null && row.InviteClientID != null)
                CB_InviteName.Text = await Task.Run(() =>
                {
                    ClientRow2_Result InviteClient = new db.ClientsFunc().Client_rowAsync(row.InviteClientID ?? Guid.Empty).Result;
                    return InviteClient.ClientName;
                });

            CB_InviteName.IsEnabled = true;
        }

        async void LoadClientRow()
        {
            TB_InviteUser_Cap.Visibility = Visibility.Collapsed;
            CB_ListInviteUsers.Visibility = Visibility.Collapsed;

            CapInviteName.Visibility = Visibility.Collapsed;
            CB_InviteName.Visibility = Visibility.Collapsed;

            ClientRow2_Result res = await new db.ClientsFunc().Client_rowAsync(ClientID);
            GridClient.DataContext = res;

            if (res.SexMan == true) this.RB_SexMen.IsChecked = true; else this.RB_SexWomen.IsChecked = true;
            TB_DBirth.DateValue = res.DTBirth ?? DateTime.Today;

            switch (res.Know)
            {
                case "Специалист пригласил на улице": // старое значение
                case "Пригласил спец на улице":
                    TB_InviteUser_Cap.Visibility = Visibility.Visible;
                    CB_ListInviteUsers.Visibility = Visibility;
                    CB_Know.SelectedItem = "Пригласил спец на улице";
                    CB_Know.SelectedValue = "Пригласил спец на улице";
                    if (res.Know != "Пригласил спец на улице")
                        CB_Know.ToolTip = "Старое значение: " + res.Know;
                    break;
                case "Наставник здоровья": //старое значение
                case "Пригласил посетитель":
                    CapInviteName.Visibility = Visibility.Visible;
                    CB_InviteName.Visibility = Visibility.Visible;
                    //CB_Know.SelectedIndex = 4; // "Пригласил посетитель"
                    CB_Know.SelectedItem = "Пригласил посетитель";
                    CB_Know.SelectedValue = "Пригласил посетитель";
                    if (res.Know != "Пригласил посетитель")
                        CB_Know.ToolTip = "Старое значение: " + res.Know;
                    LoadInviteNames();
                    break;
                case "Рассказали знакомые":
                case "Получил(а) флаер":
                case "Получил(а) наш флаер":
                case "Получил(а) флаер посетителя":
                case "Анкета":
                case "Справочник":
                case "Получил(а) флаер или газету":
                case "Другое":
                case "Рекомендация":
                    //CB_Know.SelectedIndex = 7; // "Получил(а) флаер или газету";
                    //CB_Know.SelectedItem = "Получил(а) флаер посетителя";
                    CB_Know.SelectedItem = "Рекомендация";
                    CB_Know.SelectedValue = "Рекомендация";
                    if (res.Know != "Рекомендация")
                        CB_Know.ToolTip = "Старое значение: " + res.Know;
                    break;
                default:
                    CB_Know.ToolTip = "Старое значение: " + res.Know;
                    break;
            }
        }

        async void LoadUserGroup()
        {
            listConsults = await new db.UsersFunc().UserGroupLoginsAsync(G.UserID);
            this.CB_ListInviteUsers.ItemsSource = listConsults;
            //this.CB_ListUsers.SelectedItem = listConsults.Where(x => x.UserID == G.UserID).First();
        }

        async void PlanAction()
        {
            HELPs.uColors col = new HELPs.uColors();
            if (ClientID == Guid.Empty) return;

            if (this.CB_ListInviteUsers.SelectedIndex == -1)
                this.CB_ListInviteUsers.SelectedItem = listConsults.Where(x => x.UserID == G.UserID).First();
/*
            if (string.IsNullOrEmpty(this.TB_Point.Text))
            {
                this.TB_Point.BorderBrush = col.RED; return;
            }
            else
            {
                if (short.TryParse(this.TB_Point.Text, out PlanPoint) == false)
                {
                    this.TB_Point.BorderBrush = col.RED; return;
                }
                else
                    this.TB_Point.BorderBrush = col.LGRAY;
            }
*/

            PlanUserID = Guid.Parse(this.CB_ListInviteUsers.SelectedValue.ToString());
            if (PlanID == Guid.Empty) PlanID = Guid.NewGuid();

            await new db.PlanFunc().Plan_actionAsync(PlanID, ClientID, PlanUserID, DTPlan, DTPlan, PlanPoint, DateTime.Now);

            if (IsAddSimp)
            {
                Clients.InfoDinamic WinID = new InfoDinamic();
                WinID.ClientID = ClientID;
                WinID.Show();
            }

            if (IsOpenRepo)
            {
                ContextMenu contextMenu = new ContextMenu();

                MenuItem menuItem_ClientCard2025 = new MenuItem()
                {
                    Header = "Карта клиента 2025",
                    Tag = this.ClientID,
                };
                menuItem_ClientCard2025.Click += MenuItem_ClientCard2025_Click;
                _ = contextMenu.Items.Add(menuItem_ClientCard2025);

                MenuItem menuItem_ClientCard2020 = new MenuItem()
                {
                    Header = "Карта клиента 2020",
                    Tag = this.ClientID,
                };
                menuItem_ClientCard2020.Click += MenuItem_ClientCard2020_Click;
                _ = contextMenu.Items.Add(menuItem_ClientCard2020);

                contextMenu.IsOpen = true;

                //Reports.ClientCard ClientRepo = new Reports.ClientCard { ClientID = this.ClientID };
                //Reports.ClientCard_2025 ClientRepo = new Reports.ClientCard_2025 { ClientID = this.ClientID };
                //ClientRepo.Show();
            }

            Close();
        }

        async void FinClientByName()
        {
            TB_ClientName.Text = TB_ClientName.Text.Trim();
            TB_ClientName.Text = Regex.Replace(TB_ClientName.Text,@"\s+"," ");
            if (TB_ClientName.Text == null || TB_ClientName.Text.Length < 2 || !TB_ClientName.Text.All(ch => Char.IsLetter(ch) || ch == ' ' || ch == '-')) return;

            string ClientName = TB_ClientName.Text;
            IEnumerable<FindClientByName_Result> res = await new db.ClientsFunc().FindClient_ByNameAsync(G.UserID, ClientName);

            if (res == null) { MessageBox.Show("Клиент с указанным ФИО не найден"); return; }

            ClientID = res.Select(x => x.ClientID).FirstOrDefault() ?? Guid.Empty;
            LoadClientRow();
        }

        async void LoadPlanRow()
        {
            if (PlanID == Guid.Empty) return;

            this.GridPlanInfo.DataContext = await new db.PlanFunc().Plan_RowAsync(PlanID);
        }

        private void HB_OK_Click(object sender, RoutedEventArgs e)
        {
            CAction();
        }

        private void HB_Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void CB_Know_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (this.CB_Know.SelectedIndex == -1 || CB_Know.SelectedValue == null) return;

            string inv = this.CB_Know.SelectedValue.ToString();

            if (inv == "Пригласил посетитель")
            {
                this.CapInviteName.Visibility = System.Windows.Visibility.Visible;
                this.CB_InviteName.Visibility = System.Windows.Visibility.Visible;
                LoadInviteNames();
            }
            else
            {
                this.CapInviteName.Visibility = System.Windows.Visibility.Collapsed;
                this.CB_InviteName.Visibility = System.Windows.Visibility.Collapsed;
            }

            if (inv == "Специалист пригласил на улице" || inv == "Пригласил спец на улице")
            {
                TB_InviteUser_Cap.Visibility = Visibility.Visible;
                CB_ListInviteUsers.Visibility = Visibility.Visible;
            }
            else
            {
                TB_InviteUser_Cap.Visibility = Visibility.Collapsed;
                CB_ListInviteUsers.Visibility = Visibility.Collapsed;
            }
        }

        private async void WinClientAct_Loaded(object sender, RoutedEventArgs e)
        {
            if (ClientID == Guid.Empty)
            {
                LoadListClients();
                LoadListClientsDC();
            }

            find = false; //отключения циклического поиска клиента по ФИО

            this.CB_Know.ItemsSource = await new HELPs.Dics().DicKnow();

            if (ClientID != Guid.Empty)
            {
                //LoadDistNames();
                LoadClientRow();
            }
            LoadDistCity();
            LoadDistStreet();
            LoadUserGroup();

            if (IsPlanAction == false)
            {
                this.GridPlanInfo.Visibility = System.Windows.Visibility.Collapsed;
            }
            else
            {
                this.GridPlanInfo.Visibility = System.Windows.Visibility.Visible;
                //LoadDistNames();

                if (ClientID != Guid.Empty)
                    LoadClientRow();

                TB_DTPlan.Text = DTPlan.ToShortDateString() + " " + DTPlan.ToShortTimeString();
                
                LoadPlanRow();

                TB_Point.Text = PlanPoint.ToString();

                BT_FindClient.Visibility = Visibility.Visible;
            }
        }

        private void HB_SaveAddSimp_Click(object sender, RoutedEventArgs e)
        {
            IsAddSimp = true;
            CAction();
        }

        private void HB_SavePrintCard_Click(object sender, RoutedEventArgs e)
        {
            IsOpenRepo = true;
            CAction();
        }

        private void BT_FindClient_Click(object sender, RoutedEventArgs e)
        {
            FinClientByName();
        }

        private async void Tg_Photo_Click(object sender, RoutedEventArgs e)
        {
            if (Tg_Photo.IsChecked == true)
            {
                Tg_Photo.Content = "Фото (загружается...)";
                BitmapImage bm = await new HELPs.ftp().ClientPhotoGet(ClientID);
                if (bm == null)
                {
                    Tg_Photo.Content = "Фото (не найдено)";
                    Img_Photo.Visibility = Visibility.Collapsed;
                }
                else
                {
                    Img_Photo.Source = bm;
                    Img_Photo.Visibility = Visibility.Visible;
                    Tg_Photo.Content = "Фото";
                }
            }
        }

        private void TB_TelMob_TextChanged(object sender, TextChangedEventArgs e)
        {
            TB_TelMob.BorderBrush = col.LGRAY;
            ((TextBox)sender).Text = Regex.Replace(((TextBox)sender).Text, "[^0-9]+", "");
        }
    }
}
