using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.DataVisualization.Charting;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using NMS.NMS_Service;

namespace NMS
{
    public partial class MainWindow : Window
    {
        public static MainWindow _main;

        System.Timers.Timer timerUpdate;
        System.Timers.Timer timerBanner;
        System.Timers.Timer timerCallBack;
        System.Timers.Timer timerActsForCheck;
        const double BANNER_TIME_INTERVAL = 30;
        const double CALLBACK_TIME_MINUTES_INTERVAL = 0.25;
        private int _counterOfActsChecksRun = 0;

        bool noInternetConnection = false;

        List<AcDeptList_Result> DeptList = new List<AcDeptList_Result>();
        List<AcDeptUnclosedList_Result> DeptUnclosedList = new List<AcDeptUnclosedList_Result>();
        private System.Timers.Timer timerOfCheckChangeOfAccessBlocking;

        private readonly DateTime START_CONTROL_DATE = new DateTime(2024, 10, 1); // стартовая дата для контроля незакрытых продаж (без SN) : алгоритм запускается только для незакрытых продаж, созданных после этой даты
        private readonly int CONTROL_DAYS_NUMBER = 30; // количество дней для контроля незакрытых продаж (без SN) : запустить алгоритм, если прошло с даты создания незакрытой продажи столько и более дней
        private readonly double SMALL_INTERVAL_OF_CHECK_CHANGE_OF_ACCESS_BLOCKING = 20; // интервал (в секундах) срабатывания таймера для отслеживания состояния отмены/запуска блокировки доступа (во время Включенного ограничения блокировки)
        private readonly double BIG_INTERVAL_OF_CHECK_CHANGE_OF_ACCESS_BLOCKING = 210; // интервал (в секундах) срабатывания таймера для отслеживания состояния отмены/запуска блокировки доступа (во время ОТключенного ограничения блокировки)
        private readonly bool MONITOR_ACTIVATION_OF_ACCESS_LOCKING_SYSTEM = true; // указывает нужно ли следить за ВКЛЮЧЕНИЕМ/отключением системы блокировки доступа после её отключения (возможно будет вынесено в настройки админпанели)

        private readonly SolidColorBrush RED = new SolidColorBrush(Colors.Red);
        private readonly SolidColorBrush LIGHTGRAY = new SolidColorBrush(Colors.LightGray);
        private UserEnter3_Result resultAuthorization;
        private string resultAuthorizationPassword;
        private List<Guid> usersReloggingList = new List<Guid>();
        private byte PassErr = 0;
        private string PreviousLogin = "";
        private bool isSecondaryAuthorization = false;

        public MainWindow()
        {
            InitializeComponent();

            _main = this;
        }

        public void AddNMSPart(string PartName, Image Img, TextBlock Title)
        {
            foreach (TabItem item in MainTab.Items)
                if (item.Tag != null && item.Tag.ToString() == PartName)
                {
                    item.Focus();
                    return;
                }

            StackPanel PanelTitle = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Top };

            Button BtItemClose = new Button
            {
                Content = " x ",
                BorderThickness = new Thickness(0),
                Margin = new Thickness(0, -2, 0, 0),
                Background = new SolidColorBrush(Colors.Transparent),
                Foreground = new SolidColorBrush(Colors.DarkRed),
                VerticalAlignment = VerticalAlignment.Top,
                Tag = PartName
            };
            BtItemClose.Click += BtItemClose_Click;

            if (Img != null) PanelTitle.Children.Add(Img);

            Title.Text = Title.Text.Replace(" ", "\n");
            Title.Foreground = new SolidColorBrush(Colors.DimGray);
            Title.FontSize = 11;
            Title.Margin = new Thickness(4, 0, 0, 0);
            Title.TextAlignment = TextAlignment.Center;
            PanelTitle.Children.Add(Title);
            PanelTitle.Children.Add(BtItemClose);

            TabItem NewItem = new TabItem { Header = PanelTitle, Tag = PartName };

            switch (PartName)
            {
                case "p1"://запись на сеанс
                    NewItem.Content = new NMSParts.ClientSeanses.ClientSeansesControl();
                    break;
                case "p2"://клиенты
                    //NewItem.Content = new NMSParts.ClientsBase.ClientsControl();
                    NewItem.Content = new NMSParts.ClientsBase.ClientsControlNMS2();
                    break;
                case "p2_1"://наставники здоровья
                    NewItem.Content = new NMSParts.ClientsBase.MentorsHealth();
                    break;
                case "p3"://заказы
                    NewItem.Content = new NMSParts.Account.OrdersControl();
                    break;
                case "p4"://учет
                    NewItem.Content = new NMSParts.Account.AccountControl();
                    break;
                case "p5"://Сервисный центр
                    NewItem.Content = new NMSParts.SC.ServiceCentreControl();
                    break;
                case "p6"://УМК
                    NewItem.Content = new NMSParts.UMK.UMKControl();
                    break;
                case "p7"://документы
                    NewItem.Content = new NMSParts.Docs.DocsControl();
                    break;
                case "p8"://настройки пользователя
                    NewItem.Content = new NMSParts.Params.UserPrmControl();
                    break;
                case "p9"://тесты
                case "p10"://чат, форум
                    MessageBox.Show("Раздел находится в стадии разработки");
                    break;
                case "p11":
                    NewItem.Content = new NMSParts.Account.Totals();
                    break;
                case "p15":
                    NewItem.Content = new NMSParts.Manual.ManualControl();
                    break;
                case "s1": //статистика посещений
                    NewItem.Content = new NMSParts.Stat.ClientVisitsControl();
                    break;
                case "s2"://статистика - посещаемость работников
                    NewItem.Content = new NMSParts.Stat.UserVisitsControl();
                    break;
                case "s3"://статистика Откуда узнали
                    NewItem.Content = new NMSParts.Stat.KnowControl();
                    break;
                case "s4"://статистика - звонки клиентам
                    NewItem.Content = new NMSParts.Stat.ClientsCallsControl();
                    break;
                case "s5"://статистика - потери клиентов
                    NewItem.Content = new NMSParts.Stat.ClientsLostControl();
                    break;
                case "s6"://статистика - рейтинг специалистов
                    NewItem.Content = new NMSParts.Stat.UsersRatesControl();
                    break;
                case "s7"://статистика - результаты тестирования
                    NewItem.Content = new NMSParts.Stat.UsersTestControl();
                    break;
                case "s8"://статистика - Работа на рядах
                    NewItem.Content = new NMSParts.Stat.ClientsQuestsControl();
                    break;
                case "s9"://статистика - сервисный центр
                    NewItem.Content = new NMSParts.Stat.ServiceReportControl();
                    break;
                case "s10"://статистика - менеджерские отчеты
                    NewItem.Content = new NMSParts.Stat.ManagerReportControl();
                    break;
            }

            MainTab.Items.Add(NewItem);
            NewItem.Focus();
        }

        private void BtItemClose_Click(object sender, RoutedEventArgs e)
        {
            Button bt = (Button)sender;
            if (bt.Tag == null) return;

            foreach (TabItem item in MainTab.Items)
                if (item.Tag != null && item.Tag.ToString() == bt.Tag.ToString())
                {
                    item.Content = null;
                    MainTab.Items.Remove(item);
                    return;
                }
        }

        void LoginSave(string login)
        {
            if (G.Params.Where(x => x.Value == login).Count() == 0)
            {
                string log = "UserLogin";

                for (int i = 0; i <= 30; i++)
                {
                    if (G.Params.Where(x => x.Key == (log + i.ToString())).Count() == 0)
                    {
                        G.Params.Add(log + i.ToString(), login);
                        break;
                    }
                }
            }

            new HELPs.PrmApp().Save();
        }

        async Task GrafToday()
        {
            IEnumerable<UsersGrafList_Result> grafList = await new db.UserFunc().Users_GrafListAsync(G.UserID);
            if (grafList != null && grafList.Count() > 1)
            {
                //если кол-во специалистов = кол-во неотмеченных специалистов
                if (grafList.Where(x => x.Lev == 1).Count() > 0 && grafList.Where(x => x.Lev == 1 && x.DTBool == false).Count() > 0 && (grafList.Where(x => x.Lev == 1).Count() == grafList.Where(x => x.Lev == 1 && x.DTBool == false).Count()))
                {
                    Users.GrafToday grafToday = new Users.GrafToday { _GrafList = grafList };
                    grafToday.ShowDialog();
                }
            }
        }

        async Task LoadActsActuals(bool IsOpenWindow, bool hasRemindTimer = false)
        {
            TB_ActualActsCount.Text = "...";

            IEnumerable<scActActuals_Result> res = await new db().sc_ActActuals(G.UserID);
            DG_ActActuals.ItemsSource = res;

            if (res != null && res.Count() > 0)
                TB_ActualActsCount.Text = res.Count().ToString();
            else
                TB_ActualActsCount.Text = "";

            if (IsOpenWindow == true)
            {
                IEnumerable<scActActuals_Result> actuals = await Task.Run(() =>
                {
                    return res.Where(x => ((x.DTStatus != null && x.DTStatus.Value.AddDays(2) <= DateTime.Today) || (x.DTStatus == null && x.StatusID == 1)));
                });
                if (actuals != null && actuals.Count() > 0)
                {
                    _counterOfActsChecksRun++;
                    NMSParts.SC.ActsForCheck winForActsCheck = new NMSParts.SC.ActsForCheck();
                    winForActsCheck.hasRemindTimer = hasRemindTimer;
                    winForActsCheck.numberOfRun = _counterOfActsChecksRun;
                    winForActsCheck.Closed += WinForCheck_Closed;
                    winForActsCheck.ShowDialog();
                }
            }
        }

        private async void WinForCheck_Closed(object sender, EventArgs e)
        {
            await LoadActsActuals(false);
        }

        private bool CheckLoginPasswordData()
        {
            bool check = true;

            if (string.IsNullOrEmpty(TB_Login.Text))
            {
                TB_Login_Border.BorderBrush = RED;
                check = false;
            }
            else
            {
                TB_Login_Border.BorderBrush = LIGHTGRAY;
            }
            if (string.IsNullOrEmpty(PB_Pass.Password))
            {
                PB_Pass_Border.BorderBrush = RED;
                check = false;
            }
            else
            {
                PB_Pass_Border.BorderBrush = LIGHTGRAY;
            }

            return check;
        }

        private (UserEnter3_Result, string) ResultEntry(string login, string password)
        {
            string resStr = "";
            bool noInternetConnection_Was = noInternetConnection;

            UserEnter3_Result res = null;
            try
            {
                res = new NMSServiceClient().User_Enter_WithParams(
                    login,
                    password,
                    new HELPs().GetNetDevicesInfo());
                noInternetConnection = false;
            }
            catch (System.ServiceModel.CommunicationException)
            {
                noInternetConnection = true;
            }
            catch { }

            if (noInternetConnection)
            {
                resStr = "i";
                return (res, resStr);
            }
            else if (noInternetConnection_Was)
            {
                AutoUpdater();
                Get_IP_Mac();
            }

            if (isSecondaryAuthorization && res != null)
            {
                if (res.UserID != null && usersReloggingList.Contains((Guid)res.UserID)) { }
                else
                {
                    res = null;
                }
            }

            if (res == null)
            {
                if (PreviousLogin == login || PreviousLogin == "")
                {
                    PassErr += 1;
                }
                else if (PreviousLogin != "" && PreviousLogin != login)
                {
                    PassErr = 0;
                }
                PreviousLogin = login;

                if (PassErr >= (isSecondaryAuthorization ? 3 : 5))
                {
                    new db.UserFunc().UserOffByLogin(login);
                    Dispatcher.Invoke(() => { Application.Current.Shutdown(); });
                }

                resStr = "Логин или пароль указан неверно";
            }

            return (res, resStr);
        }

        private void ShowMessage(string message)
        {
            if (message != "")
            {
                NMS.Tools.Messenger.WindowMessage.Show(message);
            }
        }

        private List<Guid> GetUsersReloginList(Guid userID)
        {
            List<ServiceCentre.ServiceReference.UserLinksInfo_Result> reloggingList = new List<ServiceCentre.ServiceReference.UserLinksInfo_Result>();
            try
            {
                reloggingList = new ServiceCentre.ServiceReference.ScServiceClient().sc_UsersReloginList(userID).ToList();
            } catch (Exception) { }

            List<Guid> usersReloggingIDList = new List<Guid>();

            if (reloggingList != null && reloggingList.Count > 0)
            {
                foreach (ServiceCentre.ServiceReference.UserLinksInfo_Result info in reloggingList.Where(w => w.IsOn))
                {
                    usersReloggingIDList.Add(info.ToUserID);
                }
            }

            return usersReloggingIDList;
        }

        private async Task UserEnter()
        {
            GridUserEnter.IsEnabled = false;

            if (TB_Pass.Visibility == System.Windows.Visibility.Visible)
            {
                PB_Pass.Password = TB_Pass.Text;
            }

            if (!CheckLoginPasswordData())
            {
                GridUserEnter.IsEnabled = true;
                return;
            }

            string login = TB_Login.Text;
            string password = PB_Pass.Password;

            (UserEnter3_Result, string) resTuple = await Task.Factory.StartNew(() => ResultEntry(login, password));

            ShowMessage(resTuple.Item2);

            GridUserEnter.IsEnabled = true;

            if (resTuple.Item1 == null || resTuple.Item1.UserID == null)
            {
                return;
            }

            if (!isSecondaryAuthorization)
            {
                resultAuthorization = resTuple.Item1;
                resultAuthorizationPassword = PB_Pass.Password;

                #region если_закоментить_то_не_потребуется_двойная_авторизация
                usersReloggingList = await Task.Factory.StartNew(() =>
                {
                    return GetUsersReloginList((Guid)resultAuthorization.UserID);
                });

                if (usersReloggingList.Count > 0)
                {
                    PassErr = 0;
                    PreviousLogin = "";
                    TB_Login.Text = "";
                    PB_Pass.Password = "";
                    TB_Pass.Text = "";
                    //TB_AuthorizationBoxTitle.Text = "enter your private login and password";
                    TB_AuthorizationBoxTitle.Text = ". . . введите приватные логин и пароль";
                    TB_AuthorizationBoxTitle.Foreground = Brushes.Blue;
                    isSecondaryAuthorization = true;
                    TB_Login.Focus();
                    return;
                }
                else if (resultAuthorization.RoleID == 3)
                {
                    string message;
                    if (resultAuthorization.CountryID == 15 || resultAuthorization.CountryID == 108)
                    {
                        message = "Для входу під регіональним рівнем потрібен приватний обліковий запис!";
                    }
                    else
                    {
                        message = "Для входа под региональным уровнем нужна личная учетная запись!";
                    }

                    //_ = MessageBox.Show(message, "NMS", MessageBoxButton.OK, MessageBoxImage.Warning);
                    Tools.Messenger.WindowMessage.Show(message);

                    Close();
                    return;
                }
                #endregion если_закоментить_то_не_потребуется_двойная_авторизация

            }

            try
            {
                //Assistant.Actions.UserLoginService.LogUserAsync(resultAuthorization.UserLogin, PB_Pass.Password);
                Assistant.Actions.UserLoginService.LogUserAsync(resultAuthorization.UserLogin, resultAuthorizationPassword);
            } catch (Exception) { }

            G.UserID = resultAuthorization.UserID ?? Guid.Empty;
            G.UserIDtemp = G.UserID; //пользователь может ходить от имени другого пользователя
            G.UserIDDoingTheActions = resTuple.Item1.UserID ?? G.UserID;
            G.UserLogin = resultAuthorization.UserLogin;
            G.ParentUserID = resultAuthorization.ParentUserID ?? Guid.Empty;
            G.UserRoleName = resultAuthorization.RoleName;
            G.UserRoleID = resultAuthorization.RoleID ?? 0;
            G.AccessPlaning = resultAuthorization.AcPlaning ?? 3;
            G.AccessClients = resultAuthorization.AcClients ?? 3;
            G.AccessStore = resultAuthorization.AcStore ?? 3;
            G.AccessCash = resultAuthorization.AcCash ?? 3;
            G.AccessAnalis = resultAuthorization.AcAnalis ?? 3;
            G.AccessEvents = resultAuthorization.AcEvents ?? 3;
            G.AccessParams = resultAuthorization.AcParams ?? 3;
            G.TopOffice = resultAuthorization.TopOffice ?? false;
            G.CountryID = resultAuthorization.CountryID ?? 0;
            G.IsLibBooks = resultAuthorization.IsLibDoc ?? false;
            //G.Pass = PB_Pass.Password;
            G.Pass = resultAuthorizationPassword;

            TB_Status.Text = "Загрузка данных...";

            IEnumerable<UserInGroup_Result> usInGr = await new db.UserFunc().User_InGroupAsync(G.UserID);
            G.UserInGroups = usInGr.ToList();

            await SetUnlockAccessPermission();

            Title = "NovuMedicalSystem "
                + "  [" + G.UserLogin + ": " + G.UserRoleName + "]" + (isSecondaryAuthorization ? " ... " + resTuple.Item1.UserLogin : "");

            GridUserEnter.Visibility = Visibility.Collapsed;
            GridUserFunc.Visibility = Visibility;

            LoginSave(this.TB_Login.Text);

            HELPs.Period.SetPeriod(HELPs.Period.Periods.CurrentMonth);

            //график выходов
            await GrafToday();

            if (G.AccessPlaning != 3)
                Main_Manu_Parts.SetAccess(NMS_PartNames.Seanses, true);
            else
                Main_Manu_Parts.SetAccess(NMS_PartNames.Seanses, false);

            if (G.AccessClients != 3)
                Main_Manu_Parts.SetAccess(NMS_PartNames.ClientBase, true);
            else
                Main_Manu_Parts.SetAccess(NMS_PartNames.ClientBase, false);

            if (G.AccessStore != 3)
            {
                // для Казахстана и Узбекистана в этом варианте доступа
                // Старшему специалисту закрыты разделы "Заказ" и "Учет",
                // а открыт только раздел "Сервисный центр" !
                if ((G.CountryID == 22 || G.CountryID == 107) && G.UserRoleID == 5 )
                {
                    Main_Manu_Parts.SetAccess(NMS_PartNames.Account, false);
                    Main_Manu_Parts.SetAccess(NMS_PartNames.Orders, false);
                } else
                {
                    Main_Manu_Parts.SetAccess(NMS_PartNames.Account, true);
                    Main_Manu_Parts.SetAccess(NMS_PartNames.Orders, true);
                }
                Main_Manu_Parts.SetAccess(NMS_PartNames.ServiceCentre, true);
            }
            else
            {
                Main_Manu_Parts.SetAccess(NMS_PartNames.Account, false);
                Main_Manu_Parts.SetAccess(NMS_PartNames.Orders, false);
                Main_Manu_Parts.SetAccess(NMS_PartNames.ServiceCentre, false);
            }

            if (G.AccessParams != 3 && G.UserRoleID < 5) //если открыт доступ и если это не специалист
                Main_Manu_Parts.SetAccess(NMS_PartNames.UserParams, true);
            else
                Main_Manu_Parts.SetAccess(NMS_PartNames.UserParams, false);

            if (G.AccessCash != 3)
                Main_Manu_Parts.SetAccess(NMS_PartNames.UMK, true);
            else
                Main_Manu_Parts.SetAccess(NMS_PartNames.UMK, false);

            if (G.AccessAnalis != 3)
                Main_Manu_Parts.SetAccess(NMS_PartNames.StatAbout, true);
            else
                Main_Manu_Parts.SetAccess(NMS_PartNames.StatAbout, false);

            if (G.IsLibBooks == true)
                Main_Manu_Parts.SetAccess(NMS_PartNames.Docs, true);
            else
                Main_Manu_Parts.SetAccess(NMS_PartNames.Docs, false);

            // для Казахстана и Узбекистана на старте приложения доступ
            // к функциям NMS закрыт до выяснения состояния по незакрытым продажам (без SN)
            if ((G.CountryID == 22 || G.CountryID == 107) && G.UserRoleID > 3)
            {
                Main_Manu_Parts.IsEnabled = false;
            }

            UserPanelLoad(); //информационная панель пользователя

            timerUpdate = new System.Timers.Timer();
            timerUpdate.Interval = TimeSpan.FromMinutes(10).TotalMilliseconds;
            timerUpdate.Elapsed += TimerUpdate_Elapsed;
            timerUpdate.Start();

            TB_Status.Text = "";
        }

        private async void TimerUpdate_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            // на экваторе система принудительно прекратит работу
            var dif = Math.Min(Math.Abs((DateTime.Today).Subtract(DateTime.Now).TotalMinutes),
                Math.Abs((DateTime.Today).AddDays(1).Subtract(DateTime.Now).TotalMinutes));
            if (dif < 12)
                Dispatcher.Invoke(() => { Close(); });

            if (G.SeansesInfo == null)
                try
                {
                    await new NMSServiceClient().Users_SeansesInfoAsync(G.UserID);
                }
                catch (System.ServiceModel.CommunicationException) { NMS.Tools.Messenger.WindowMessage.Show("i"); }

            if (G.SeansesInfo == null)
                return;

            DateTime DayEnd = G.SeansesInfo.StartDay ?? DateTime.Parse("09:00:00");
            for (int x = 1; x < (G.SeansesInfo.SeansCount ?? 0); x++)
                DayEnd = DayEnd.AddMinutes(G.SeansesInfo.DurationSeans ?? 0);

            if ((G.SeansesInfo.StartDay ?? DateTime.Now) < DateTime.Now
                || DayEnd > DateTime.Now)
            {
                if (await new HELPs.VersionCheck().IsActual() == false)
                {
                    SysWins.Update update = new SysWins.Update();
                    update.WindowState = WindowState.Minimized;
                    update.ShowInTaskbar = false;
                    update.ShowActivated = false;
                    update.Show();
                }
            }
        }

        #region blocking_access
        private void TimerOfCheckChangeOfAccessBlocking_Initialize()
        {
            timerOfCheckChangeOfAccessBlocking = new System.Timers.Timer
            {
                Interval = TimeSpan.FromSeconds(SMALL_INTERVAL_OF_CHECK_CHANGE_OF_ACCESS_BLOCKING).TotalMilliseconds
            };
            timerOfCheckChangeOfAccessBlocking.Elapsed += TimerOfCheckChangeOfAccessBlocking_Elapsed;
            timerOfCheckChangeOfAccessBlocking.Start();
        }

        private async void TimerOfCheckChangeOfAccessBlocking_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            bool previousValue = G.UnlockAccess;
            await SetUnlockAccessPermission();
            if (G.UnlockAccess != previousValue)
            {
                SetAccessToNMSActions();

                // По ТЗ изменение запрета блокировки отслеживается только единижды,
                // чтобы только отменить блокировку(!), для реализации этого
                // прекращаем работу таймера и утилизируем его . . .
                //
                // НО! если нужно продолжать наблюдение и беспрерывно реагировать
                // на отмену/запуск блокировки (конечно до момента предотвращения причины этой блокировки),
                // то достаточно просто задать значение константы MONITOR_ACTIVATION_OF_ACCESS_LOCKING_SYSTEM = true,
                // что отменит вызов метода прекращения работы и утилизациии таймера!
                // 
                if (!MONITOR_ACTIVATION_OF_ACCESS_LOCKING_SYSTEM)
                {
                    TimerOfCheckChangeOfAccessBlocking_Dispose();
                }
                else
                {
                    double interval = G.UnlockAccess ? BIG_INTERVAL_OF_CHECK_CHANGE_OF_ACCESS_BLOCKING : SMALL_INTERVAL_OF_CHECK_CHANGE_OF_ACCESS_BLOCKING;
                    timerOfCheckChangeOfAccessBlocking.Stop();
                    timerOfCheckChangeOfAccessBlocking.Interval = TimeSpan.FromSeconds(interval).TotalMilliseconds;
                    timerOfCheckChangeOfAccessBlocking.Start();
                }
            }
        }

        private void TimerOfCheckChangeOfAccessBlocking_Dispose()
        {
            timerOfCheckChangeOfAccessBlocking.Stop();
            timerOfCheckChangeOfAccessBlocking.Close();
            timerOfCheckChangeOfAccessBlocking.Dispose();
            timerOfCheckChangeOfAccessBlocking = null;
        }

        /// <summary>
        /// для КЗ и Узб: установка разрешения разблокировки в случае
        /// выполнения условия по незакрытым сделкам (без серийного номера)
        /// </summary>
        private async Task SetUnlockAccessPermission()
        {
            // для всех, кроме Казахстана и Узбекистана, никакой блокировки
            if (G.CountryID != 22 && G.CountryID != 107)
            {
                G.UnlockAccess = true;
                return;
            }

            Guid userID = G.UserID;
            if (G.UserRoleID > 4)
            {
                userID = G.ParentUserID;
            } else if (G.UserRoleID < 4)
            {
                G.UnlockAccess = true;
                return;
            }

            //UserRow_Result userRow;
            UserRow1_Result userRow;
            try
            {
                //userRow = await new db.UsersFunc().User_RowAsync(userID);
                userRow = await new db.UserFunc().User_Row1Async(userID);
            }
            catch (Exception)
            {
                G.UnlockAccess = false;
                G.AccessTimeToMovementBySN = 0.0;
                return;
            }

            if (userRow != null)
            {
                AccessModels.Accesses accesses = userRow.Accesses != "" ? AccessModels.JSON.FromJSON.GetAccessData(userRow.Accesses) : new AccessModels.Accesses();
                G.UnlockAccess = accesses.UnlockAccess;
                G.AccessTimeToMovementBySN = accesses.AccessTimeToMovementBySN;
            }
            else
            {
                G.UnlockAccess = false;
                G.AccessTimeToMovementBySN = 0.0;
            }
        }

        private void SetAccessToNMSActions()
        {
            if (G.UnlockAccess)
            {
                Dispatcher.Invoke(() =>
                {
                    Main_Manu_Parts.IsEnabled = true;
                    BT_UserAddProd.IsEnabled = true;
                    BT_UserAddProd2.IsEnabled = true;
                });
            }
            else
            {
                if (DeptUnclosedList == null)
                {
                    Dispatcher.Invoke(() =>
                    {
                        Main_Manu_Parts.IsEnabled = true;
                        BT_UserAddProd.IsEnabled = true;
                        BT_UserAddProd2.IsEnabled = true;
                    });
                }
                if (DeptUnclosedList.Count() == 0)
                {
                    Dispatcher.Invoke(() =>
                    {
                        Main_Manu_Parts.IsEnabled = true;
                        BT_UserAddProd.IsEnabled = true;
                        BT_UserAddProd2.IsEnabled = true;
                    });
                }

                int count = 0;
                try
                {
                    count = DeptUnclosedList.Where(x => x.IsAlarming).Count();
                }
                catch (Exception) { }

                if (count > 0)
                {
                    Dispatcher.Invoke(() =>
                    {
                        // активная только главная закладка
                        _ = ((TabItem)MainTab.Items[0]).Focus();
                        MainTab.SelectedItem = (TabItem)MainTab.Items[0];
                        // . . . остальные закладки закрыть
                        for (int i = MainTab.Items.Count - 1; i > 0; i--)
                        {
                            TabItem item = (TabItem)MainTab.Items[i];
                            if (item.Tag != null && item.Name != "TI_Main")
                            {
                                MainTab.Items.Remove(item);
                            }
                        }

                        // активное только главное окно
                        _ = _main.Focus();
                        // . . . остальные окна закрыть
                        foreach (Window win in Application.Current.Windows)
                        {
                            if (win != _main)
                            {
                                if (win.Name == "Win_OperActionSingle")
                                {
                                    ((NMS.ProdWins.OperActionSingle)win).ForceClose = true;
                                }
                                win.Close();
                            }
                        }

                        Main_Manu_Parts.IsEnabled = false;
                        ExpDeptUnclosedSales.IsExpanded = true;
                        BT_UserAddProd.IsEnabled = false;
                        BT_UserAddProd2.IsEnabled = false;
                    });

                    // инициализация таймера проверки изменения блокировки доступа
                    if (timerOfCheckChangeOfAccessBlocking == null)
                    {
                        TimerOfCheckChangeOfAccessBlocking_Initialize();
                    }
                }
                else
                {
                    Dispatcher.Invoke(() =>
                    {
                        Main_Manu_Parts.IsEnabled = true;
                        ExpDeptUnclosedSales.IsExpanded = false;
                        BT_UserAddProd.IsEnabled = true;
                        BT_UserAddProd2.IsEnabled = true;
                    });

                    // в этом случае останавливаем всякое наблюдение,
                    // конечно, если таковое было запущено (!)
                    if (timerOfCheckChangeOfAccessBlocking != null)
                    {
                        TimerOfCheckChangeOfAccessBlocking_Dispose();
                    }
                }
            }
        }
        #endregion blocking_access

        private async void UserPanelLoad()
        {
            if (G.UserRoleID <= 3) { return; } // отсекем региональный и выше уровни

            Task[] tasks = new Task[]
            {
                LoadListForCalls(), //список клиентов для обзвона
                LoadDeptList(),     //список незавершенных сделок (должники)
                LoadDeptUnclosedList(), //список незакрытых сделок (SN)
                LoadActsActuals(true, hasRemindTimer: G.UserRoleID == 4),  //актуальные акты с сервисного центра (а для директоров более жёсткая система напоминания!)
                uiLoadTests()           //тесты
            };

            await Task.WhenAll(tasks);

            InitializeBanner();
        }

        #region CallsClients

        List<ClientsCallsActive1_Result> ListForCalls = new List<ClientsCallsActive1_Result>();

        async Task LoadListForCalls()
        {
            TB_Status.Text = "Получение данных...";

            TB_CallsCount.Text = "...";

            DateTime _dts = DateTime.Today.AddYears(-1); //продажи за последний год

            ListForCalls = await new db.ClientsFunc().Clients_CallsActiveAsync(_dts, DateTime.Today, G.UserID);
            ListForCalls = ListForCalls.Where(x => x.Period != "-" && x.CallDT == null).ToList();
            
            TB_Status.Text = "";

            FILTER_FOR_CALLS();
        }

        async void FILTER_FOR_CALLS()
        {
            TB_Status.Text = "Обработка фильтров...";

            List<ClientsCallsActive1_Result> tmp = ListForCalls;

            if (CB_CallsKaNameFilter.SelectedIndex != -1)
            {
                tmp = tmp.Where(x => x.KtKaName != null && x.KtKaName == CB_CallsKaNameFilter.SelectedValue.ToString()).ToList();
                BT_CallsKaNameClear.Visibility = Visibility.Visible;
            }
            else
                BT_CallsKaNameClear.Visibility = Visibility.Hidden;

            if (CB_CallsPeriodFilter.SelectedIndex != -1)
            {
                tmp = tmp.Where(x => x.Period != null && x.Period == CB_CallsPeriodFilter.SelectedValue.ToString()).ToList();
                BT_CallsPeriodClear.Visibility = Visibility.Visible;
            }
            else
                BT_CallsPeriodClear.Visibility = Visibility.Hidden;

            DG_ForCalls.ItemsSource = tmp;

            int cnt = tmp == null ? 0 : tmp.Count();
            if (cnt > 0)
                TB_CallsCount.Text = tmp.Count().ToString();
            else
                TB_CallsCount.Text = "";

            TB_Status.Text = "";

            await ForCallsFilter();
        }

        async Task ForCallsFilter()
        {
            TB_Status.Text = "Подготовка фильтров...";

            CB_CallsKaNameFilter.IsEnabled = false;
            CB_CallsPeriodFilter.IsEnabled = false;

            CB_CallsKaNameFilter.ItemsSource = await Task.Run(() =>
            {
                return ListForCalls.Select(x => x.KtKaName).Distinct();
            });
            CB_CallsKaNameFilter.IsEnabled = true;

            CB_CallsPeriodFilter.ItemsSource = await Task.Run(() =>
            {
                return ListForCalls.Select(x => x.Period).Distinct();
            });
            CB_CallsPeriodFilter.IsEnabled = true;

            TB_Status.Text = "";
        }

        private void CB_CallsProdFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FILTER_FOR_CALLS();
        }

        private void BT_CallsKaNameClear_Click(object sender, RoutedEventArgs e)
        {
            CB_CallsKaNameFilter.SelectedIndex = -1;
            FILTER_FOR_CALLS();
        }

        private void CB_CallsKaNameFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FILTER_FOR_CALLS();
        }

        private void CB_CallsAdvisorFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FILTER_FOR_CALLS();
        }

        private void CB_CallsLastStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FILTER_FOR_CALLS();
        }

        private void BT_CallsPeriodClear_Click(object sender, RoutedEventArgs e)
        {
            CB_CallsPeriodFilter.SelectedIndex = -1;
            FILTER_FOR_CALLS();
        }

        private void CB_CallsPeriodFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FILTER_FOR_CALLS();
        }

        private void BT_ClientJournal_Click(object sender, RoutedEventArgs e)
        {
            Button bt = (Button)sender;
            if (bt.Tag == null) return;

            Guid clientID = Guid.Parse(bt.Tag.ToString());
            Clients.InfoDinamic infoDinamic = new Clients.InfoDinamic { ClientID = clientID };
            infoDinamic.Owner = this;
            infoDinamic.Closed += InfoDinamic_Closed;
            infoDinamic.Show();
        }

        private async void InfoDinamic_Closed(object sender, EventArgs e)
        {
            await LoadListForCalls();
        }

        private void DG_ForCalls_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DG_ForCalls.SelectedIndex == -1) return;

            ClientsCallsActive1_Result row = (ClientsCallsActive1_Result)DG_ForCalls.SelectedItem;
            Clients.InfoDinamic infoDinamic = new Clients.InfoDinamic { ClientID = row.ClientID ?? Guid.Empty };
            infoDinamic.Owner = this;
            infoDinamic.Closed += InfoDinamic_Closed;
            infoDinamic.Show();
        }

        #endregion CallsClients

        #region DeptList
        async Task LoadDeptList()
        {
            TB_DeptCount.Text = "...";

            DeptList = (await new db.AccountFunc().AcDeptList(G.UserID)).Where(x => (x.SaleWithoutSN == null || x.SaleWithoutSN == false) && (x.DocDate != null && ((DateTime)x.DocDate).Year > 2019)).ToList();

            DG_DeptList.ItemsSource = DeptList;

            int cnt = DeptList.Count();
            if (cnt > 0)
                TB_DeptCount.Text = cnt.ToString();
            else
                TB_DeptCount.Text = "";

            if (string.IsNullOrWhiteSpace(TB_FindDeptFIO.Text) == false)
            {
                string val = TB_FindDeptFIO.Text.ToLower();
                DG_DeptList.ItemsSource = DeptList.Where(x => x.ClientName.ToLower().Contains(val)).ToList();
            }
        }
        #endregion DeptList

        #region DeptUnclosedList
        async Task LoadDeptUnclosedList()
        {
            TB_DeptUnclosedCount.Text = "...";

            List<AcDeptList_Result> tempDeptList =
                (await new db.AccountFunc().AcDeptList(G.UserID))
                .Where(x => x.SaleWithoutSN != null && x.SaleWithoutSN == true 
                && (x.DocDate > new DateTime(2020, 12, 31) && DateTime.Now - x.DocDate > TimeSpan.FromDays(3))
                && (!x.ProdName.ToLower().Contains("water") || (x.DocDate >= new DateTime(2024, 4, 1) && x.ProdName.ToLower().Contains("water")))).ToList();
            DeptUnclosedList = ((from dept in tempDeptList
                                select new AcDeptUnclosedList_Result
                                {
                                    ExtensionData = dept.ExtensionData,
                                    ClientName = dept.ClientName,
                                    DTPlan = dept.DTPlan,
                                    Dept = dept.Dept,
                                    DocDate = dept.DocDate,
                                    DocNumber = dept.DocNumber,
                                    NID = dept.NID,
                                    OperID = dept.OperID,
                                    Paid = dept.Paid,
                                    Params = dept.Params,
                                    ProdCount = dept.ProdCount,
                                    ProdName = dept.ProdName,
                                    ProdPrice = dept.ProdPrice,
                                    SaleWithoutSN = dept.SaleWithoutSN,
                                    ToPay = dept.ToPay,
                                    DiffDaysSale = (G.CountryID == 22 || G.CountryID == 107) ? (dept.DocDate > START_CONTROL_DATE ? ((TimeSpan)(DateTime.Now - dept.DocDate)).Days : 0) : ((TimeSpan)(DateTime.Now - dept.DocDate)).Days,
                                    IsAlarming = (G.CountryID != 22 && G.CountryID != 107) ? false : (dept.DocDate > START_CONTROL_DATE ? (((TimeSpan)(DateTime.Now - dept.DocDate)).Days >= CONTROL_DAYS_NUMBER ? true : false) : false),
                                    }).OrderByDescending(x => (DateTime)x.DocDate)).OrderByDescending(o => o.DiffDaysSale).ToList();


            DG_DeptUnclosedList.ItemsSource = DeptUnclosedList;

            // после загрузки списка пересматриваем
            // и устанавливаем доступ к функциям NMS
            SetAccessToNMSActions();

            int cnt = DeptUnclosedList.Count();
            if (cnt > 0)
            {
                TB_DeptUnclosedCount.Text = cnt.ToString();
            }
            else
                TB_DeptUnclosedCount.Text = "";

            if (string.IsNullOrWhiteSpace(TB_FindDeptUnclosedFIO.Text) == false)
            {
                string val = TB_FindDeptUnclosedFIO.Text.ToLower();
                DG_DeptUnclosedList.ItemsSource = DeptUnclosedList.Where(x => x.ClientName.ToLower().Contains(val)).ToList();
            }
        }
        #endregion DeptUnclosedList

        private async void BT_UserEnter_Click(object sender, RoutedEventArgs e)
        {
             await UserEnter();
        }

        private async void PB_Pass_KeyUp(object sender, KeyEventArgs e)
        {
            PB_Pass_Border.BorderBrush = LIGHTGRAY;
            if (e.Key == Key.Enter)
            {
                await UserEnter();
                new HELPs.PrmApp().ErrorSend();
            }
        }

        private void AutoUpdater()
        {
            //автоматическое обновление или окно для новой версии
            SysWins.Update wUpdate = new SysWins.Update();
            if (File.Exists(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "//NMSUpdatedIam.txt"))
                wUpdate._IsPause = true;
            else
            {
                wUpdate.WindowState = WindowState.Minimized;
                wUpdate.ShowInTaskbar = false;
                wUpdate.ShowActivated = false;
                wUpdate._IsPause = false;
            }
            wUpdate.Show();
        }

        private async void Get_IP_Mac()
        {
            string ipInfo = await new HELPs.MyIP().GetMyIPMsg(); // IP этого компа
            string macInfo = "";
            try { macInfo = "Mac адреса устройств: " + new HELPs().GetNetDevicesAbout(); } //Mac адреса устройств
            catch { }
            TB_Status.Text = ipInfo + " " + macInfo;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Application.Current.DispatcherUnhandledException += Current_DispatcherUnhandledException;

            HELPs.PrmApp prm = new HELPs.PrmApp();
            TB_Login.ItemsSource = prm.Read().Select(x => x.Value).Distinct().ToArray<string>();

            this.Title = "NMS v" + System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString();
            TB_Login.Focus();

            AutoUpdater();
            Get_IP_Mac();
            InitializeTimerCallBack();
        }

        #region button call back
        private void InitializeTimerCallBack()
        {
            if (timerCallBack == null)
            {
                timerCallBack = new System.Timers.Timer
                {
                    Interval = TimeSpan.FromMinutes(CALLBACK_TIME_MINUTES_INTERVAL).TotalMilliseconds,
                };
                timerCallBack.Elapsed += TimerCallBack_Elapsed;
                timerCallBack.Start();
            }
        }

        private void CallBack_Letter_Animation()
        {
            int timeSpanMiliseconds = 500;
            EasingDoubleKeyFrame frame1_letter_opacity = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 0)),
                Value = 0.6
            };
            EasingDoubleKeyFrame frame2_letter_opacity = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 0, 0, timeSpanMiliseconds)),
                Value = 1
            };
            DoubleAnimationUsingKeyFrames doubleAnimationLetterOpacity = new DoubleAnimationUsingKeyFrames();
            doubleAnimationLetterOpacity.KeyFrames.Add(frame1_letter_opacity);
            doubleAnimationLetterOpacity.KeyFrames.Add(frame2_letter_opacity);
            doubleAnimationLetterOpacity.FillBehavior = FillBehavior.Stop;
            doubleAnimationLetterOpacity.AutoReverse = true;
            Storyboard.SetTargetProperty(doubleAnimationLetterOpacity, new PropertyPath("(FrameworkElement.Opacity)"));
            Storyboard.SetTarget(doubleAnimationLetterOpacity, CallBack_Letter);


            EasingDoubleKeyFrame frame1_circle_opacity = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 0)),
                Value = 1
            };
            EasingDoubleKeyFrame frame2_circle_opacity = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 0, 0, timeSpanMiliseconds)),
                Value = 0.6
            };
            DoubleAnimationUsingKeyFrames doubleAnimationCircleOpacity = new DoubleAnimationUsingKeyFrames();
            doubleAnimationCircleOpacity.KeyFrames.Add(frame1_circle_opacity);
            doubleAnimationCircleOpacity.KeyFrames.Add(frame2_circle_opacity);
            doubleAnimationCircleOpacity.FillBehavior = FillBehavior.Stop;
            doubleAnimationCircleOpacity.AutoReverse = true;
            Storyboard.SetTargetProperty(doubleAnimationCircleOpacity, new PropertyPath("(FrameworkElement.Opacity)"));
            Storyboard.SetTarget(doubleAnimationCircleOpacity, CallBack_Circle);


            EasingDoubleKeyFrame frame1_scaleX = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 0)),
                Value = 1
            };
            EasingDoubleKeyFrame frame2_scaleX = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 0, 0, timeSpanMiliseconds)),
                Value = 1.2
            };
            DoubleAnimationUsingKeyFrames doubleAnimationScaleX = new DoubleAnimationUsingKeyFrames();
            doubleAnimationScaleX.KeyFrames.Add(frame1_scaleX);
            doubleAnimationScaleX.KeyFrames.Add(frame2_scaleX);
            doubleAnimationScaleX.FillBehavior = FillBehavior.Stop;
            doubleAnimationScaleX.AutoReverse = true;
            Storyboard.SetTargetProperty(doubleAnimationScaleX, new PropertyPath("RenderTransform.ScaleX"));
            Storyboard.SetTarget(doubleAnimationScaleX, CallBack_Letter);


            EasingDoubleKeyFrame frame1_scaleY = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 0)),
                Value = 1
            };
            EasingDoubleKeyFrame frame2_scaleY = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 0, 0, timeSpanMiliseconds)),
                Value = 1.2
            };
            DoubleAnimationUsingKeyFrames doubleAnimationScaleY = new DoubleAnimationUsingKeyFrames();
            doubleAnimationScaleY.KeyFrames.Add(frame1_scaleY);
            doubleAnimationScaleY.KeyFrames.Add(frame2_scaleY);
            doubleAnimationScaleY.FillBehavior = FillBehavior.Stop;
            doubleAnimationScaleY.AutoReverse = true;
            Storyboard.SetTargetProperty(doubleAnimationScaleY, new PropertyPath("RenderTransform.ScaleY"));
            Storyboard.SetTarget(doubleAnimationScaleY, CallBack_Letter);


            Storyboard animation = new Storyboard
            {
                //AutoReverse = true,
                RepeatBehavior = new RepeatBehavior(5)
            };
            animation.Children.Add(doubleAnimationLetterOpacity);
            animation.Children.Add(doubleAnimationCircleOpacity);
            animation.Children.Add(doubleAnimationScaleX);
            animation.Children.Add(doubleAnimationScaleY);
            animation.Begin();
        }

        private void TimerCallBack_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            this.Dispatcher.BeginInvoke(DispatcherPriority.Normal,
                   (ThreadStart)delegate ()
                   {
                       CallBack_Letter_Animation();
                   }
               );
        }
        #endregion button call back

        private void Current_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            string ex = "--Message: " + e.Exception.Message ?? "";
            ex += "--Source: " + e.Exception.Source ?? "";
            //ex += "\n-InnerException: " + e.Exception.InnerException ?? "";
            //ex += "\n-StackTrace: " + e.Exception.StackTrace ?? "";

            new HELPs.PrmApp().ErrorAddMsg("[" + DateTime.Now.ToString("yyyy.MM.dd HH:mm:ss") + "] " + ex);

            //MessageBox.Show("Сервер не отвечает или отсутствует интернет", "", MessageBoxButton.OK, MessageBoxImage.Error);
            Tools.Messenger.WindowMessage.Show("Критическая ошибка. Приложение будет закрыто.");

            App.Current.Shutdown();
        }

        #region UserFunc

        int SetTestID = 0;
        DateTime SetTestTime;

        async Task uiLoadTests()
        {
            IEnumerable<QAnketsByUser_Result> tests = await new db().Q_AnketsByUserAsync(G.UserID);
            DG_Tests.ItemsSource = tests.Where(x => x.EndTime != null);

            QAnketsByUser_Result test = tests.Where(x => x.EndTime == null).FirstOrDefault();
            if (test != null)
            {
                SetTestID = test.AnkID;

                string[] prm = test.Prm.Split(';'); //0-AnkID;1-UserID,2-DTAdded
                SetTestTime = DateTime.Parse(prm[2]);

                BT_OpenTest.Content = test.AnkInfo;
            }
            else
            {
                SetTestID = 0;
                BT_OpenTest.Content = "Назначенных тестов нет";
            }
        }

        private void HB_PresEdit_Click(object sender, RoutedEventArgs e)
        {
            Button bt = (Button)sender;
            if (bt.Tag == null) return;

            long prezID = long.Parse(bt.Tag.ToString());
            Users.PresentsAction paEdit = new Users.PresentsAction();
            //paEdit.Closed += Pa_Closed;
            paEdit.PrezID = prezID;
            paEdit.Show();
        }

        private void BT_OpenTest_Click(object sender, RoutedEventArgs e)
        {
            if (SetTestID == 0) return;

            Users.UserTestProcess SetTest = new Users.UserTestProcess();
            SetTest.AnkID = SetTestID;
            SetTest.DTAdded = SetTestTime;
            SetTest.Closed += SetTest_Closed;
            SetTest.Show();
        }
        private async void SetTest_Closed(object sender, EventArgs e)
        {
            await uiLoadTests();
        }

        #endregion UserFunc

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (App.Current.Windows.Count > 1)
                foreach (Window win in App.Current.Windows)
                    if (win != this) win.Close();
        }
        #region DeptEvents
        private async void TB_FindDeptFIO_KeyUp(object sender, KeyEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TB_FindDeptFIO.Text))
            {
                BT_FindDeptFIOClear.Visibility = Visibility.Collapsed;
                await LoadDeptList();
            }
            else
            {
                BT_FindDeptFIOClear.Visibility = Visibility.Visible;

                string val = TB_FindDeptFIO.Text.ToLower();

                List<AcDeptList_Result> tmp = DeptList.Where(x => x.ClientName.ToLower().Contains(val)).ToList();
                DG_DeptList.ItemsSource = tmp;
            }
        }

        private void BT_FindDeptFIOClear_Click(object sender, RoutedEventArgs e)
        {
            TB_FindDeptFIO.Text = "";
            DG_DeptList.ItemsSource = DeptList;
            BT_FindDeptFIOClear.Visibility = Visibility.Collapsed;
        }

        private void BT_AddPayDept_Click(object sender, RoutedEventArgs e)
        {
            Button bt = (Button)sender;
            if (bt.Tag == null) return;

            Guid nid = Guid.Parse(bt.Tag.ToString());

            AcDeptList_Result item = DeptList.Where(x => x.NID == nid).FirstOrDefault();

            ProdWins.PayDeptAdd wPayDept = new ProdWins.PayDeptAdd { _ClientName = item.ClientName, _ProdName = item.ProdName, _NID = nid };
            wPayDept.Closed += WPayDept_Closed;
            wPayDept.ShowDialog();
        }

        private async void WPayDept_Closed(object sender, EventArgs e)
        {
            await LoadDeptList();
        }

        #endregion DeptEvents

        #region DeptUnclosedEvents
        private async void TB_FindDeptUnclosedFIO_KeyUp(object sender, KeyEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TB_FindDeptUnclosedFIO.Text))
            {
                BT_FindDeptUnclosedFIOClear.Visibility = Visibility.Collapsed;
                await LoadDeptUnclosedList();
            }
            else
            {
                BT_FindDeptUnclosedFIOClear.Visibility = Visibility.Visible;

                string val = TB_FindDeptUnclosedFIO.Text.ToLower();

                List<AcDeptUnclosedList_Result> tmp = DeptUnclosedList.Where(x => x.ClientName.ToLower().Contains(val)).ToList();
                DG_DeptUnclosedList.ItemsSource = tmp;
            }
        }

        private void BT_FindDeptUnclosedFIOClear_Click(object sender, RoutedEventArgs e)
        {
            TB_FindDeptUnclosedFIO.Text = "";
            DG_DeptUnclosedList.ItemsSource = DeptUnclosedList;
            BT_FindDeptUnclosedFIOClear.Visibility = Visibility.Collapsed;
        }

        private void BT_AddSNDeptUnclosed_Click(object sender, RoutedEventArgs e)
        {
            Button bt = (Button)sender;
            if (bt.Tag == null) return;

            Guid nid = Guid.Parse(bt.Tag.ToString());

            AcDeptList_Result item = DeptUnclosedList.Where(x => x.NID == nid).FirstOrDefault();

            ProdWins.SNDeptAdd wSNDeptAdd = new ProdWins.SNDeptAdd { 
                _ClientName = item.ClientName, 
                _ProdName = item.ProdName, 
                _DocDate = (DateTime)item.DocDate, 
                _DocNumber = item.DocNumber, 
                _NID = nid, 
                _OperID = (Guid)item.OperID };
            wSNDeptAdd.Owner = this;
            wSNDeptAdd.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            wSNDeptAdd.Closed += WinAddSNDeptUnclosed_Closed;
            wSNDeptAdd.ShowDialog();
        }

        private async void WinAddSNDeptUnclosed_Closed(object sender, EventArgs e)
        {
            await LoadDeptUnclosedList();
        }

        private async void BT_UserAddProd2_Click(object sender, RoutedEventArgs e)
        {
            Guid res = await new db.AccountFunc().Ac_NewOperAsync(Guid.NewGuid(), null, G.UserID, DateTime.Now, null, null, true, G.UserID, null, false, null);
            //ProdWins.OperAction KtProdAdd = new ProdWins.OperAction { MODE = ProdWins.OperAction.modes.products, OperID = res };
            ProdWins.OperActionSingle KtProdAdd = new ProdWins.OperActionSingle { MODE = ProdWins.OperActionSingle.modes.products, OperID = res };
            KtProdAdd.Owner = this;
            KtProdAdd.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            KtProdAdd.Closing += KtProdAdd2_Closing;
            KtProdAdd.Show();
        }
        async void KtProdAdd2_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            await LoadDeptUnclosedList();
        }

        #endregion DeptUnclosedEvents

        private async void BT_UserAddProd_Click(object sender, RoutedEventArgs e)
        {
            Guid res = await new db.AccountFunc().Ac_NewOperAsync(Guid.NewGuid(), null, G.UserID, DateTime.Now, null, null, true, G.UserID, null, false, null);
            //ProdWins.OperAction KtProdAdd = new ProdWins.OperAction { MODE = ProdWins.OperAction.modes.products, OperID = res };
            ProdWins.OperActionSingle KtProdAdd = new ProdWins.OperActionSingle { MODE = ProdWins.OperActionSingle.modes.products, OperID = res };
            KtProdAdd.Closing += KtProdAdd1_Closing;
            KtProdAdd.Show();
        }
        async void KtProdAdd1_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            await LoadDeptList();
        }

        private void Ex_Clients_Expanded(object sender, RoutedEventArgs e)
        {
            Expander exp = (Expander)sender;
            if(exp.IsExpanded == true)
            {
                ExpDeptSales.IsExpanded = false;
                ExpDeptUnclosedSales.IsExpanded = false;
                ExpUserTests.IsExpanded = false;
            }
        }

        private void TB_Login_KeyUp(object sender, KeyEventArgs e)
        {
            TB_Login_Border.BorderBrush = LIGHTGRAY;
            if (e.Key == Key.Enter)
            {
                _ = PB_Pass.Focus();
            }
        }

        private void MI_PanelUpdate_Click(object sender, RoutedEventArgs e)
        {
            UserPanelLoad();
        }

        void ExpandsClose(ref object expander)
        {
            Expander exp = (Expander)expander;
            if (exp.IsExpanded == false) return;
            if (exp.Tag == null) return;

            foreach(object o in PanelUserFunc.Children)
            {
                if (o is Expander)
                {
                    Expander e = (Expander)o;
                    if (e.Tag != null && e.Tag.ToString() != exp.Tag.ToString())
                        e.IsExpanded = false;
                }
            }
        }

        private void ExpClientsForCalls_Expanded(object sender, RoutedEventArgs e)
        {
            ExpandsClose(ref sender);
            HideMessageAnimation(Button_GoToCalls);
        }

        private void ExpDeptSales_Expanded(object sender, RoutedEventArgs e)
        {
            ExpandsClose(ref sender);
            HideMessageAnimation(Button_GoToSales);
        }

        private void ExpDeptUnclosedSales_Expanded(object sender, RoutedEventArgs e)
        {
            ExpandsClose(ref sender);
            HideMessageAnimation(Button_GoToUnclosedSales);
        }

        private void ExpActs_Expanded(object sender, RoutedEventArgs e)
        {
            ExpandsClose(ref sender);
            HideMessageAnimation(Button_GoToActs);
        }

        private void ExpUserTests_Expanded(object sender, RoutedEventArgs e)
        {
            ExpandsClose(ref sender);
            HideMessageAnimation(Button_GoToTests);
        }

        private async void BT_SetStatus_Click(object sender, RoutedEventArgs e)
        {
            Button bt = (Button)sender;
            if (bt.Tag == null) return;
            long _actID = long.Parse(bt.Tag.ToString());

            if (MessageBox.Show("Установить новый статус ?", "Добавление статуса", MessageBoxButton.YesNo) == MessageBoxResult.No)
                return;

            if (bt.Content.ToString() == "Отправлено из ДЦ")
            {
                try
                {
                    await new NMSServiceClient().sc_ActStatusAdd2Async(_actID, 2, G.UserID, 0, "", null);
                }
                catch (System.ServiceModel.CommunicationException) { NMS.Tools.Messenger.WindowMessage.Show("i"); }
                await LoadActsActuals(false);
            }
            else if (bt.Content.ToString() == "Получено в ДЦ")
            {
                NMSParts.SC.ActSetRate setRate = new NMSParts.SC.ActSetRate
                {
                    _ActID = _actID,
                    _Status = 6,
                    _title = "Оцените состояние оборудования"
                };
                setRate.Closed += SetRate_Closed;
                setRate.ShowDialog();
            }
            else if (bt.Content.ToString() == "Выдано клиенту")
            {
                try
                {
                    await new NMSServiceClient().sc_ActStatusAdd2Async(_actID, 7, G.UserID, 0, "", null);
                }
                catch (System.ServiceModel.CommunicationException) { NMS.Tools.Messenger.WindowMessage.Show("i"); }
                await LoadActsActuals(false);
            }
        }

        private async void SetRate_Closed(object sender, EventArgs e)
        {
            NMSParts.SC.ActSetRate rate = (NMSParts.SC.ActSetRate)sender;

            try
            {
                await new NMSServiceClient().sc_ActStatusAdd2Async(rate._ActID, rate._Status, G.UserID, rate._Rate, rate._Comment, null);
            }
            catch (System.ServiceModel.CommunicationException) { NMS.Tools.Messenger.WindowMessage.Show("i"); }

            await LoadActsActuals(false);
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Home)
                foreach(Window win in App.Current.Windows)
                    if (win.Name == "WinUpdateNMS")
                    {
                        win.Close();

                    }
        }

        #region BANNER
        #region Banner : action and animation
        private void HideMessageAnimation(object control)
        {
            var parent = (Grid)((Button)control).Parent;
            // если сообщение уже скрыто, то ничего не делаем
            if (parent.Height == 0)  return;
            EasingDoubleKeyFrame frame1 = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromPercent(0),
                Value = parent.ActualHeight
            };
            EasingDoubleKeyFrame frame2 = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromPercent(0.5),
                Value = 0
            };

            DoubleAnimationUsingKeyFrames doubleAnimation = new DoubleAnimationUsingKeyFrames();
            doubleAnimation.KeyFrames.Add(frame1);
            doubleAnimation.KeyFrames.Add(frame2);
            doubleAnimation.FillBehavior = FillBehavior.Stop;
            Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath("(FrameworkElement.Height)"));
            Storyboard.SetTarget(doubleAnimation, parent);

            Storyboard animation = new Storyboard();
            animation.Children.Add(doubleAnimation);
            animation.Completed += delegate
            {
                parent.Height = 0;
                // если сообщений не осталось баннер прячем
                double actualTotalHeight = 0;
                foreach (var item in SP_Banner.Children)
                {
                    actualTotalHeight += ((Grid)item).ActualHeight;
                }
                if (actualTotalHeight == 6)
                {
                    gridBanner.Visibility = Visibility.Collapsed;
                }
            };
            animation.Begin();
        }

        private void ShowBannerAnimation(double height)
        {
            EasingDoubleKeyFrame frame1 = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 0)),
                Value = 0
            };
            EasingDoubleKeyFrame frame2 = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 1)),
                Value = height
            };
            DoubleAnimationUsingKeyFrames doubleAnimation = new DoubleAnimationUsingKeyFrames();
            doubleAnimation.KeyFrames.Add(frame1);
            doubleAnimation.KeyFrames.Add(frame2);
            doubleAnimation.FillBehavior = FillBehavior.Stop;

            Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath("(FrameworkElement.Height)"));
            Storyboard.SetTarget(doubleAnimation, gridBanner);
            Storyboard animation = new Storyboard();
            animation.Children.Add(doubleAnimation);
            animation.Completed += AnimationBanner_Completed;
            animation.Begin();
        }

        private Window winMessageUncloseSale;
        private void AnimationBanner_Completed(object sender, EventArgs e)
        {
            int.TryParse(R_AmountSales_TB_BannerDeptUnclosedSales.Text, out int res);
            if (res != 0)
            {
                winMessageUncloseSale = CreatMessageWin();
                ShowMessageAnimation();
            }
        }

        public Window CreatMessageWin()
        {
            
            TextBlock textMes = new TextBlock()
            {
                Text = "Есть незакрытые сделки (без серийного номера) " + R_AmountSales_TB_BannerDeptUnclosedSales.Text + " шт.",
                FontSize = 15.0,
                FontStyle = (FontStyle)new FontStyleConverter().ConvertFromString("Italic"),
                FontWeight = (FontWeight)new FontWeightConverter().ConvertFromString("Bold"),
                Foreground = Brushes.Red,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };

            LinearGradientBrush gradientBrush = new LinearGradientBrush();
            gradientBrush.GradientStops.Add(new GradientStop(Colors.Yellow, 0.0));
            gradientBrush.GradientStops.Add(new GradientStop(Colors.Transparent, 0.5));
            gradientBrush.GradientStops.Add(new GradientStop(Colors.Orange, 1.0));

            Grid winGrid = new Grid()
            {
                Background = gradientBrush,
            };
            winGrid.Children.Add(textMes);

            Border borderWinMes = new Border()
            {
                BorderThickness = new Thickness(1),
                BorderBrush = Brushes.Red,
            };
            borderWinMes.Child = winGrid;
            Window mesWin = new Window()
            {
                Title = "Внимание!",
                Name = "winMsg",
                Width = 500,
                Height = 0,
                Owner = _main,
                Content = borderWinMes,
                ResizeMode = ResizeMode.NoResize,
                Topmost = true,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                WindowStyle = WindowStyle.None,
            };
            mesWin.Closed += MesWin_Closed;
            mesWin.Show();
            return mesWin;
        }

        private void MesWin_Closed(object sender, EventArgs e)
        {
            ShowButtonAnimation();
        }

        private void ShowMessageAnimation(double height = 50.0)
        {
            EasingDoubleKeyFrame frame1 = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 0)),
                Value = 0,
            };
            EasingDoubleKeyFrame frame2 = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 3)),
                Value = height,
            };
            DoubleAnimationUsingKeyFrames doubleAnimation = new DoubleAnimationUsingKeyFrames();
            doubleAnimation.KeyFrames.Add(frame1);
            doubleAnimation.KeyFrames.Add(frame2);
            doubleAnimation.FillBehavior = FillBehavior.Stop;

            Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath("(FrameworkElement.Height)"));
            Storyboard.SetTarget(doubleAnimation, winMessageUncloseSale);
            Storyboard animation = new Storyboard();
            animation.Completed += (object sender, EventArgs e) => winMessageUncloseSale.Close();
            animation.AutoReverse = true;
            animation.Children.Add(doubleAnimation);
            animation.Begin();
        }

        private void ShowButtonAnimation()
        {
            var actualHeight = Button_GoToUnclosedSales.ActualHeight;
            EasingDoubleKeyFrame frame1 = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 0)),
                Value = actualHeight,
            };
            EasingDoubleKeyFrame frame2 = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 1)),
                Value = 0,
            };
            DoubleAnimationUsingKeyFrames doubleAnimation = new DoubleAnimationUsingKeyFrames();
            doubleAnimation.KeyFrames.Add(frame1);
            doubleAnimation.KeyFrames.Add(frame2);
            doubleAnimation.FillBehavior = FillBehavior.Stop;

            Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath("(FrameworkElement.Height)"));
            Storyboard.SetTarget(doubleAnimation, Button_GoToUnclosedSales);
            Storyboard animation = new Storyboard();
            animation.AutoReverse = true;
            animation.Children.Add(doubleAnimation);
            animation.Begin();
        }

        private void Action_GoToData(object control, Expander expander)
        {
            HideMessageAnimation(control);
            MainTab.SelectedItem = TI_Main;
            expander.IsExpanded = true;
        }
        #endregion Banner : action and animation
        #region Banner : initialization
        private void SetGridBannerProperties(int count, Grid grid, System.Windows.Documents.Run run)
        {
            grid.Height = count > 0 ? 19.98 : 0;
            run.Text = count > 0 ? count.ToString() : "0";
        }

        private void InitializeBanner()
        {
            SetGridBannerProperties(DG_ForCalls.Items.Count, Grid_BannerClientsForCalls, R_AmountCalls_TB_BannerClientsForCalls);
            SetGridBannerProperties(DG_DeptList.Items.Count, Grid_BannerDeptSales, R_AmountSales_TB_BannerDeptSales);
            SetGridBannerProperties(DG_DeptUnclosedList.Items.Count, Grid_BannerDeptUnclosedSales, R_AmountSales_TB_BannerDeptUnclosedSales);
            SetGridBannerProperties(DG_ActActuals.Items.Count, Grid_BannerActs, R_AmountActs_TB_BannerActs);
            //SetGridBannerProperties(DG_Tests.Items.Count, Grid_BannerUserTests, R_AmountTests_TB_BannerUsersTests);
            SetGridBannerProperties(0, Grid_BannerUserTests, R_AmountTests_TB_BannerUsersTests); // баннер для тестов отключен (!)

            double curHeight = Grid_BannerClientsForCalls.Height + Grid_BannerDeptSales.Height + Grid_BannerDeptUnclosedSales.Height + Grid_BannerActs.Height + Grid_BannerUserTests.Height;
            if (curHeight > 0)
            {
                gridBanner.Visibility = Visibility.Visible;
                ShowBannerAnimation(curHeight);
            }
            if (timerBanner == null)
            {
                InitializeTimerBanner();
            }
        }

        private void InitializeTimerBanner()
        {
            timerBanner = new System.Timers.Timer
            {
                Interval = TimeSpan.FromMinutes(BANNER_TIME_INTERVAL).TotalMilliseconds
            };
            timerBanner.Elapsed += TimerBanner_Elapsed;
            timerBanner.Start();
        }
        #endregion Banner : initialization
        #region Banner : events
        private void TimerBanner_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            this.Dispatcher.BeginInvoke(DispatcherPriority.Normal,
                   (ThreadStart)delegate ()
                   {
                       InitializeBanner();
                   }
               );
        }

        private void Button_RemindLater_Click(object sender, RoutedEventArgs e)
        {
            HideMessageAnimation(sender);
        }

        private void Button_GoToCalls_Click(object sender, RoutedEventArgs e)
        {
            Action_GoToData(sender, ExpClientsForCalls);
        }

        private void Button_GoToSales_Click(object sender, RoutedEventArgs e)
        {
            Action_GoToData(sender, ExpDeptSales);
        }

        private void Button_GoToUnclosedSales_Click(object sender, RoutedEventArgs e)
        {
            Action_GoToData(sender, ExpDeptUnclosedSales);
        }

        private void Button_GoToActs_Click(object sender, RoutedEventArgs e)
        {
            Action_GoToData(sender, ExpActs);
        }

        private void Button_GoToTests_Click(object sender, RoutedEventArgs e)
        {
            Action_GoToData(sender, ExpUserTests);
        }
        #endregion Banner : events

        #endregion BANNER

        private async void BT_CallResult_Click(object sender, RoutedEventArgs e)
        {
            Button bt = (Button)sender;
            if (bt.Tag == null) return;
            Guid clientID = Guid.Parse(bt.Tag.ToString());

            string info = ""; Guid LastPaidProd = Guid.Empty;

            await Task.Factory.StartNew(() =>
            {
                // Клииент
                info += "Клиент: " + (new NMSServiceClient().Client_AboutRow(ClientID: clientID)).ClientName + "\n";
                // Симптомы
                IEnumerable<ClientSimp_Result> simp = new NMSServiceClient().Client_Simp(ClientID: clientID);
                if (simp.Count() > 0) info += "Симптомы: \n";
                foreach (ClientSimp_Result row in simp.OrderBy(x => x.DateEvent))
                    info += "    " + row.Text + " (" + row.DateEvent.Value.ToShortDateString() + ")\n";
                // Посещения
                IEnumerable<PlanHystory_Result> visits = new NMSServiceClient().Plan_Hyst(ClientID: clientID);
                info += "Посещений: " + visits.Count().ToString() + "\n";
                if (visits.Count() > 0) info += "    Последнее посещение:" + visits.Select(x => x.DTFact.Value.ToShortDateString()).LastOrDefault() + "\n";
                // Приглашенные
                info += "Приглашенных: " + (new NMSServiceClient().Clients_Invited(ClientID: clientID)).Count().ToString() + "\n";
                // Оплаты и покупки
                IEnumerable<ClientPays1_Result> pays = new NMSServiceClient().Client_Pays(ClientID: clientID, G.UserID);
                int count = pays.Count();
                info += "Покупок: " + pays.Count().ToString() + "\n";
                foreach (ClientPays1_Result row in pays)
                {
                    if (row.DatePay == null)
                        info += "    " + row.ProdName + " (предоплата)\n";
                    else
                        info += "    " + row.ProdName + " (" + row.DatePay.Value.ToShortDateString() + ")\n";
                }
                // Последний проданный продукт (для обзвона)
                DateTime LastDate = pays.Select(x => x.DatePay).Max() ?? DateTime.Now;
                LastPaidProd = pays.Where(x => x.DatePay == LastDate).Select(x => x.ProdID).FirstOrDefault() ?? Guid.Empty;
                // Истрия звонков
                IEnumerable<ClientCallsHystory_Result> calls = new NMSServiceClient().Client_CallsHystory(ClientID: clientID);
                info += "Звонков: " + calls.Count().ToString() + "\n";
                foreach (ClientCallsHystory_Result row in calls)
                    info += "    " + row.UserInfo + " - " + row.StatusName + " (" + row.CallDT.ToShortDateString() + ")\n";
            });

            Clients.CallAction call = new Clients.CallAction
            {
                Call_ID = Guid.Empty,
                ClientID = clientID,
                _clientInfo = info,
                LastProdID = LastPaidProd, // последний проданный продукт
            };
            call.ShowDialog();
        }

        private async void BT_JournalOpen_Click(object sender, RoutedEventArgs e)
        {
            if (((Button)sender).Tag == null) return;
            Guid operID = Guid.Parse(((Button)sender).Tag.ToString());

            // по ID продажи получим ID клиента . . .
            AcOperRow2_Result operRow = null; Guid clientID = Guid.Empty;
            try
            {
                if (G.UserIDtemp != G.UserID)
                    operRow = await new db.AccountFunc().Ac_OperRowAsync(operID, G.UserIDtemp);
                else
                    operRow = await new db.AccountFunc().Ac_OperRowAsync(operID, G.UserID);
            }
            catch (System.ServiceModel.CommunicationException)
            {
                NMS.Tools.Messenger.WindowMessage.Show("i");
            }

            if (operRow != null)
                clientID = operRow.DtKA ?? Guid.Empty;

            if (clientID == Guid.Empty) return;
            Clients.InfoDinamic infoDinamic = new Clients.InfoDinamic { ClientID = clientID };
            infoDinamic.Owner = this;
            infoDinamic.Closed += InfoDinamic_Closed;
            infoDinamic.Show();
        }

        private void BT_SaleOpen_Click(object sender, RoutedEventArgs e)
        {
            Guid operID = Guid.Parse(((Button)sender).Tag.ToString());
            ProdWins.OperActionSingle act = new ProdWins.OperActionSingle();
            act.MODE = ProdWins.OperActionSingle.modes.products;
            act.OperID = operID;
            act.Closed += act_Closed;
            act.Show();
        }

        private async void act_Closed(object sender, EventArgs e)
        {
            await LoadDeptList();
            await LoadDeptUnclosedList();
        }

        private void BT_CallBack_MouseEnter(object sender, MouseEventArgs e)
        {
            CallBack_Circle.Opacity = 1;
            CallBack_Letter.Opacity = 1;
        }

        private void BT_CallBack_MouseLeave(object sender, MouseEventArgs e)
        {
            CallBack_Circle.Opacity = 0.6;
            CallBack_Letter.Opacity = 0.6;
        }

        private void BT_CallBack_Click(object sender, RoutedEventArgs e)
        {
            CallBack_Circle.Opacity = 0.6;
            CallBack_Letter.Opacity = 0.6;
            // далее open форма для сообщения и . . .
            // инструментов (скрин, голос, файлы и т.д.)
            //NMS.Controls.CallbackForm.ShowCallBackForm();
            Controls.CallbackControl.ShowWindowOpenAnimation();
        }

        #region timer_acts_for_check
        private void TimerActsForCheckDispose()
        {
            timerActsForCheck.Stop();
            timerActsForCheck.Close();
            timerActsForCheck.Dispose();
            timerActsForCheck = null;
        }

        internal void InitializeTimerActsForCheck(double timerValue)
        {
            if (timerValue == 0)
            {
                if (timerActsForCheck != null)
                {
                    TimerActsForCheckDispose();
                }
                return;
            }

            timerActsForCheck = new System.Timers.Timer
            {
                Interval = TimeSpan.FromMinutes(timerValue).TotalMilliseconds,
            };
            timerActsForCheck.Elapsed += TimerActsForCheck_Elapsed;
            timerActsForCheck.Start();
        }

        private void TimerActsForCheck_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            TimerActsForCheckDispose();
            this.Dispatcher.BeginInvoke(DispatcherPriority.Normal,
                   (ThreadStart)async delegate ()
                   {
                       await LoadActsActuals(true, hasRemindTimer: true);
                   }
               );
        }
        #endregion timer_acts_for_check

        #region password visiblity/unvisiblity events
        private void ShowPasswordCharsCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            VisiblePassword();
        }

        private void ShowPasswordCharsCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            InvisiblePassword();
        }

        private void VisiblePassword()
        {
            TB_Pass.Text = PB_Pass.Password;
            TB_Pass.Visibility = System.Windows.Visibility.Visible;
            PB_Pass.Visibility = System.Windows.Visibility.Collapsed;
            TB_Pass.CaretIndex = TB_Pass.Text.Length;
            TB_Pass.Focus();

            Img_ShowPass.Visibility = Visibility.Collapsed;
            Img_UnShowPass.Visibility = Visibility.Visible;
        }

        private void InvisiblePassword()
        {
            PB_Pass.Password = TB_Pass.Text;
            PB_Pass.Visibility = System.Windows.Visibility.Visible;
            TB_Pass.Visibility = System.Windows.Visibility.Collapsed;
            // таким образом ставим курсор в конец строки ввода пароля
            PB_Pass.GetType().GetMethod("Select", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                                     .Invoke(PB_Pass, new object[] { PB_Pass.Password.Length, PB_Pass.Password.Length });
            PB_Pass.Focus();

            Img_ShowPass.Visibility = Visibility.Visible;
            Img_UnShowPass.Visibility = Visibility.Collapsed;
        }

        private void BT_ShowPass_Click(object sender, RoutedEventArgs e)
        {
            if (TB_Pass.Visibility == System.Windows.Visibility.Visible)
            {
                InvisiblePassword();
            } else
            {
                VisiblePassword();
            }
        }
        #endregion password visiblity/unvisiblity events
    }

    public static class ani
    {
        public static DoubleAnimation opacity(double seconds = 1)
        { 
            return new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromSeconds(seconds)
            };
        }

        public static DoubleAnimation width(double seconds = 1, double from = 0, double to = 1)
        {
            ExponentialEase e = new ExponentialEase { EasingMode = EasingMode.EaseInOut };
            return new DoubleAnimation
            {
                From = from,
                To = to,
                Duration = TimeSpan.FromSeconds(seconds),
                EasingFunction = e
            };
        }
    }

    public static class G
    {
        public static Guid UserID;
        public static string UserLogin;
        public static string UserRoleName;
        public static int UserRoleID;
        public static Guid ParentUserID;
        public static short AccessPlaning;
        public static short AccessClients;
        public static short AccessStore;
        public static short AccessCash;
        public static short AccessAnalis;
        public static short AccessEvents;
        public static short AccessParams;
        public static bool TopOffice;
        public static int CountryID;
        public static bool IsLibBooks = false;
        public static string Pass;
        public static bool UnlockAccess = false;
        public static double AccessTimeToMovementBySN = 0.0;

        public static Guid UserIDtemp;
        public static Guid UserIDDoingTheActions;

        public static Dictionary<string, string> Params = new Dictionary<string, string>();

        public static List<UserInGroup_Result> UserInGroups = new List<UserInGroup_Result>();

        public static UsersSeansesInfo_Result SeansesInfo = null;
    }

    public class AcDeptUnclosedList_Result : AcDeptList_Result
    {
        private int diffDaysSale;
        public int DiffDaysSale { get => diffDaysSale; set => diffDaysSale = value; }

        private bool isAlarming;
        public bool IsAlarming { get => isAlarming; set => isAlarming = value; }
    }
}
