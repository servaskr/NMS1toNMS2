using System;
using System.Collections.Generic;
//using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Mail;
using System.Net.NetworkInformation;
using System.Net;
using System.Threading;
using System.IO;
using NMS.NMS_Service;

namespace NMS
{
    /// <summary>
    /// связь с сервисом NMS
    /// </summary>
    class db
    {
        public static NMSServiceClient NMSServer = new NMSServiceClient();

        public class LibFunc
        {
            public async Task<long> LibBookPartActionAsync(
                    long ContID,
                    long ParContID,
                    bool IsOn,
                    string ContName,
                    string Comment,
                    byte[] Content,
                    string Redaction,
                    long BookID,
                    int Sort)
            {
                long res = 0;

                try
                {
                    res = await NMSServer.LibBookPartActionAsync(ContID, ParContID, IsOn, ContName, Comment, Content, Redaction, BookID, Sort);
                }
                catch { res = 0; }

                return res;
            }

            public async Task<LibBookPartRow_Result> LibBookPartRowAsync(long ContID)
            {
                LibBookPartRow_Result res;
                try
                {
                    res = await NMSServer.LibBookPartRowAsync(ContID);
                }
                catch { res = new LibBookPartRow_Result(); }

                return res;
            }

            public async Task<List<LibBooksPartsByID_Result>> LibBooksPartByIDAsync(long BookID)
            {
                List<LibBooksPartsByID_Result> res;

                try
                {
                    LibBooksPartsByID_Result[] tmp = await NMSServer.LibBooksPartByIDAsync(BookID);
                    res = tmp.OrderBy(x => x.Sort).ToList();
                    return res;
                }
                catch { res = new List<LibBooksPartsByID_Result>(); }

                return res;
            }

            public async Task<List<LibBooksList_Result>> LibBookListAsync(Guid UserID, int TargetLevel)
            {
                List<LibBooksList_Result> res;
                try
                {
                    LibBooksList_Result[] tmp = await NMSServer.LibBookListAsync(UserID, TargetLevel);
                    res = tmp.ToList();
                }
                catch { res = new List<LibBooksList_Result>(); }

                return res;
            }

            public async Task<LibBookRow_Result> LibBookRowAsync(long BookID)
            {
                LibBookRow_Result res;
                try
                {
                    res = await NMSServer.LibBookRowAsync(BookID);
                }
                catch { res = new LibBookRow_Result(); }

                return res;
            }

            public async Task<long> LibBooksActionAsync(long BookID, string BookName, bool IsOn, string Redaction, string Comment, int TargetLevels)
            {
                long res = 0;
                try
                {
                    res = await NMSServer.LibBooksActionAsync(BookID, BookName, IsOn, Redaction, Comment, TargetLevels);
                }
                catch { res = 0; }

                return res;
            }

        }

        public class DicsFunc
        {
            public async Task<List<UsLevels_Result>> UsLevelsAsync()
            {
                List<UsLevels_Result> res;
                try
                {
                    res = await Task.Run(() =>
                    {
                        return NMSServer.UsLevelsAsync().Result.ToList();
                    });
                }
                catch { res = new List<UsLevels_Result>(); }

                return res;
            }

            public async Task<List<Countryes_Result>> CountryesAsync()
            {
                return
                    await Task.Run(() =>
                    {
                        return NMSServer.Countryes().OrderBy(x => x.CountryName).ToList();
                    });
            }

            public async Task<List<UsLevels_Result>> UsLevels()
            {
                return
                    await Task.Run(() =>
                    {
                        return NMSServer.UsLevels().ToList();
                    });
            }

            public async Task<Dictionary<short, string>> DicLevAccessAsync()
            {
                return await Task.Run(() =>
                {
                    return NMSServer.DicLevAccess();
                });
            }

            public async Task<Dictionary<short, string>> DicUMKTypesAsync()
            {
                return
                    await Task.Run(() =>
                    {
                        IEnumerable<ListUMKTypes_Result> rows = NMSServer.UMK_ListTypes();

                        Dictionary<short, string> res = new Dictionary<short, string>();
                        foreach (ListUMKTypes_Result row in rows)
                            res.Add(row.TypeID, row.TypeName);

                        return res;
                    });
            }

            public async Task<List<SysChartsList_Result>> Sys_ChartsListAsync()
            {
                return
                    await Task.Run(() =>
                    {
                        return NMSServer.Sys_ChartsList().ToList();
                    });
            }

            public async Task<IEnumerable<LangsList_Result>> Langs_ListAsync()
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Langs_List();
                });
            }

            public async Task<List<DicKnowList1_Result>> Dic_KnowListAsync()
            {
                return await Task.Run(() =>
                {
                    try
                    {
                        return NMSServer.Dic_KnowList().ToList();
                    }
                    catch (System.ServiceModel.CommunicationException)
                    {
                        return new List<DicKnowList1_Result>();
                    }
                });
            }
        }

        public class UserFunc
        {
            public async Task<int> User_GenActionAsync(Guid UserID, string FIO, Guid ParentUserID, string Login, string Pass, string eMail, string Tel, string WDays, string Accesses = "")
            {
                return await Task.Run(() =>
                {
                    int res = NMSServer.User_GenAction(UserID, FIO, ParentUserID, Login, Pass, eMail, Tel, WDays, Accesses);

                    if (res == -100)
                    {
                        //SendMail("ox10m.atservers.net", "system@novumedicalsystem.com", "admin@novumedical.ru", "-NMS-0000!", "medexplorer@mail.ru", "mrnoproblems.gmail.com", "title", "тестовое сообщение");
                    }

                    return res;
                });
            }

            public async Task<int> User_GeoInfoAsync(Guid UserID, int CountryID, string City, int TZoneHour, int TZoneMinuts, int CountSeans, string StartDayHour, string StartDayMinuts, bool LTurn, short Points, short DurationSeans, string TelOrg, string AdressOrg, string WebAdress)
            {
                int res = await Task.Run(() =>
                {
                    return NMSServer.User_GeoInfo(
                        UserID,
                        CountryID,
                        City,
                        TZoneHour, TZoneMinuts,
                        CountSeans,
                        StartDayHour,
                        StartDayMinuts,
                        LTurn,
                        Points,
                        DurationSeans,
                        TelOrg,
                        AdressOrg,
                        WebAdress);
                });

                return res;
            }

            public async Task<int> User_GeoInfo1Async(Guid UserID, string FilialName, int CountryID, string City, int TZoneHour, int TZoneMinuts, int CountSeans, string StartDayHour, string StartDayMinuts, bool LTurn, short Points, short DurationSeans, string TelOrg, string AdressOrg, string WebAdress)
            {
                int res = await Task.Run(() =>
                {
                    return NMSServer.User_GeoInfo1(
                        UserID,
                        FilialName,
                        CountryID,
                        City,
                        TZoneHour, TZoneMinuts,
                        CountSeans,
                        StartDayHour,
                        StartDayMinuts,
                        LTurn,
                        Points,
                        DurationSeans,
                        TelOrg,
                        AdressOrg,
                        WebAdress);
                });

                return res;
            }

            public async Task<int> User_AccessAsync(Guid UserID, short Planing, short Clients, short Store, short Cash, short Analis, short Events, short Params, int Role)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_Access(UserID, Planing, Clients, Cash, Store, Analis, Events, Params, Role);
                });
            }

            //public async Task<UserEnter2_Result> User_EnterAsync(string Login, string Pass)
            //{
            //    return await Task.Run(() =>
            //    {
            //        return NMSServer.User_Enter(Login, Pass);
            //    });
            //}

            public async Task<List<GraficOrg_Result>> Grafic_OrgAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    try
                    {
                        return NMSServer.Grafic_Org(UserID).ToList();
                    }
                    catch (System.ServiceModel.CommunicationException)
                    {
                        return new List<GraficOrg_Result>();
                    }
                });
            }

            public async Task<Guid> User_HActionAsync(bool IsOn, Guid UserID, string Login, string Pass, string Mail, string Tel, int CountryID, string City, int LevelAccess, Guid ParentUser, short Planing, short Clients, short Cash, short Store, short Analis, short Events, short Params, string FIO)
            {
                return await Task.Run(() =>
                {
                    return
                        NMSServer.User_HAction(IsOn, UserID, Login, Pass, Mail, Tel, CountryID, City, LevelAccess, ParentUser, Planing, Clients, Cash, Store, Analis, Events, Params, FIO);
                });

            }

            public async Task<UserHRow_Result> UserH_RowAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.UserH_Row(UserID);
                });
            }

            public async Task<List<ListChildSubj_Result>> List_ChildSubjAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.List_ChildSubj(UserID).ToList();
                });
            }

            public async Task<List<UsersTree1_Result>> Users_TreeAsync()
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Users_Tree().ToList();
                });
            }

            public async Task<UserShortInfo_Result> User_ShortInfoAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_ShortInfo(UserID);
                });
            }

            public async Task<int> Set_ParentUserAsync(Guid UserID, Guid ParUserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Set_ParentUser(UserID, ParUserID);
                });
            }

            public async Task<List<UsersListShort_Result>> Users_ListShortAsync()
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Users_ListShort().ToList();
                });
            }

            public async Task<int> User_SubjActionAsync(Guid UserID, long? INN, long? SertNumber, DateTime SertDate, string SubjName, string BankName, string BankKS, string BankBIK, string BankAccNumber)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_SubjAction(UserID, INN, SertNumber, SertDate, SubjName, BankName, BankKS, BankBIK, BankAccNumber);
                });
            }

            public async Task<UserSubjInfo_Result> User_SubjInfoAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_SubjInfo(UserID);
                });
            }

            public async Task User_EventAddAsync(Guid UserID, DateTime EventDT, int EventID, Guid? RowID)
            {
                await Task.Run(() =>
                {
                    NMSServer.User_EventAdd(UserID, EventDT, EventID, RowID);
                });
            }

            public void User_EventAdd2(Guid UserID, DateTime EventDT, int EventID, Guid? RowID, string Comment)
            {
                NMSServer.User_EventAdd2(UserID, EventDT, EventID, RowID, Comment);
            }

            public async Task User_EventAdd2Async(Guid UserID, DateTime EventDT, int EventID, Guid? RowID, string Comment)
            {
                await Task.Run(() =>
                {
                    NMSServer.User_EventAdd2(UserID, EventDT, EventID, RowID, Comment);
                });
            }

            public async Task<List<UsersEventsPer_Result>> User_EventsPerAsync(Guid UserID, DateTime dts, DateTime dtpo)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_EventsPer(UserID, dts, dtpo).ToList();
                });
            }

            public async Task<string[]> User_EventChartsAsync()
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_EventCharts();
                });
            }

            public async Task<Dictionary<string, string>> User_PrmAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_Prm(UserID);
                });
            }

            public async Task<List<UsersExternByUser_Result>> User_ExternByUserAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_ExternByUser(UserID).ToList();
                });
            }

            public async Task<UserExternRow_Result> User_ExternRowAsync(Guid UserExtID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_ExternRow(UserExtID);
                });
            }

            public async Task<int> User_ExternActionAsync(Guid UserExtID, Guid UserID, bool IsOn, string FIO, string Tel)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_ExternAction(UserExtID, UserID, IsOn, FIO, Tel);
                });
            }

            public async Task<List<UsersExtClientsByExt_Result>> User_ExtClientsByExtAsync(Guid UserExtID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_ExtClientsByExt(UserExtID).ToList();
                });
            }

            public async Task<int> User_ExtAddClientAsync(Guid UserID, Guid UserExtID, string ClientFIO)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_ExtAddClient(UserID, UserExtID, ClientFIO);
                });
            }

            public async Task<List<UsersGroupNamesList_Result>> User_GroupNamesListAsync()
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_GroupNamesList().ToList();
                });
            }

            public async Task<UsersGroupNamesRow_Result> User_GroupNamesRowAsync(long GroupID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_GroupNamesRow(GroupID);
                });
            }

            public async Task<int> User_GroupNamesActionAsync(long GroupID, string GroupName, string Comment, bool IsPublic)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_GroupNamesAction(GroupID, GroupName, Comment, IsPublic);
                });
            }

            public async Task<int> User_GroupProtectActionAsync(Guid ProtectID, bool IsOn, DateTime DTS, DateTime DTPO, bool IsRead, bool IsEdit, bool IsDel, bool IsDownload, bool IsUpload, bool IsPrint, long GroupID, int ChartID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_GroupProtectAction(ProtectID, IsOn, DTS, DTPO, IsRead, IsEdit, IsDel, IsDownload, IsUpload, IsPrint, GroupID, ChartID);
                });
            }

            public async Task<List<UsersProtectByGr_Result>> User_ProtectByGrAsync(long GroupID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_ProtectByGr(GroupID).ToList();
                });
            }

            public async Task<UsersProtectRow_Result> User_ProtectRowAsync(Guid ProtectID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_ProtectRow(ProtectID);
                });
            }

            public async Task<List<UsersInGroupsEx_Result>> Users_InGroupExAsync(long GroupID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Users_InGroupEx(GroupID).ToList();
                });
            }

            public async Task<int> User_inGroupChangeAsync(Guid UserID, long GroupID, bool IsInGroup)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_inGroupChange(UserID, GroupID, IsInGroup);
                });
            }

            public async Task<List<UsersProtectTarContent_Result>> User_ProtectTarContectAsync(int ChartID, long GroupID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_ProtectTarContect(ChartID, GroupID).ToList();
                });
            }

            public async Task<int> User_ProtectTargetChangeAsync(Guid ProtectID, Guid TargetID, bool IsOn)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_ProtectTargetChange(ProtectID, TargetID, IsOn);
                });
            }

            public async Task<List<UsersProtectContentList_Result>> User_ProtectContentListAsync(Guid UserID, int ChartID, DateTime Date)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_ProtectContentList(UserID, ChartID, Date).ToList();
                });
            }

            public async Task<List<UserInGroup_Result>> User_InGroupAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_InGroup(UserID).ToList();
                });
            }

            public async Task User_PresentsActionAsync(long PrezID, Guid UserID, DateTime DT, int DirMinutes, string Tema, string Comment)
            {
                await Task.Run(() =>
                {
                    NMSServer.User_PresentsAction(PrezID, UserID, DT, DirMinutes, Tema, Comment);
                });
            }

            public async Task<List<AcPaysInfoByUser_Result>> User_PaysInfoAsync(DateTime DTS, DateTime DTPO, Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_PaysInfo(DTS, DTPO, UserID).ToList();
                });
            }

            public async Task<List<UsersPresentsPer_Result>> User_PresentPerAsync(DateTime DTS, DateTime DTPO, Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_PresentPer(DTS, DTPO, UserID).ToList();
                });
            }

            public async Task<UsersPresentRow_Result> User_PresentRowAsync(long PrezID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_PresentRow(PrezID);
                });
            }

            public async Task<List<UserAddedClients_Result>> User_AddedclientsAsync(Guid UserID, DateTime DTS, DateTime DTPO)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_Addedclients(UserID, DTS, DTPO).ToList();
                });
            }

            public async Task<UserRow1_Result> User_Row1Async(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_Row1(UserID);
                });
            }

            public UserRow1_Result User_Row1(Guid UserID)
            {
                return NMSServer.User_Row1(UserID);
            }

            public async Task<List<UsersInfoList_Result>> User_InfoListAsync(Guid UserID, int GroupID, int LangID, int CountryID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_InfoList(UserID, GroupID, LangID, CountryID).ToList();
                });
            }

            public async Task<Guid> User_InfoActionAsync(Guid InfoID, Guid UserID, bool IsOn, int PrmID, string Val, int LangID, int CountryID, int Sort)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_InfoAction(InfoID, UserID, IsOn, PrmID, Val, LangID, CountryID, Sort);
                });
            }

            public void UserOffByLogin(string Login)
            {
                NMSServer.User_OffByLoginAsync(Login);
            }

            public void UserOffByID(Guid UserID)
            {
                NMSServer.User_OffByIDAsync(UserID);
            }

            public async Task<IEnumerable<UsersGrafList_Result>> Users_GrafListAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Users_GrafList(UserID);
                });
            }

            public async Task Users_GrafAddAsync(Guid UserID)
            {
                await Task.Run(() =>
                {
                    NMSServer.Users_GrafAdd(UserID);
                });
            }

            public async Task Users_GrafDel(Guid GrafID)
            {
                await Task.Run(() =>
                {
                    NMSServer.Users_GrafDel(GrafID);
                });
            }
        }

        public class LinkFunc
        {
            public async Task<List<UsersLinkNamesDic_Result>> Users_linkNamesDicAsync()
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Users_linkNamesDic().ToList();
                });
            }

            public async Task<List<UsersLinkStats_Result>> Users_LinkStatsAsync()
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Users_LinkStats().ToList();
                });
            }

            public async Task<List<UsersLinkByUser_Result>> Users_LinkByUserAsync(Guid ByUserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Users_LinkByUser(ByUserID).ToList();
                });
            }

            public async Task<int> Users_LinkActionAsync(Guid UserID, Guid ToUserID, long LinkNameID, Guid? TargetID, bool IsOn)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Users_LinkAction(UserID, ToUserID, LinkNameID, TargetID, IsOn);
                });
            }

            public async Task<UsersLinkSender_Result> UsersLinkSenderAsync(Guid UserID)
            {
                UsersLinkSender_Result res = await Task.Run(() =>
                {
                    return NMSServer.UsersLinkSender(UserID);
                });

                return res;
            }

        }

        public class UsersFunc
        {
            public async Task<List<ChildsUsers_Result>> Childs_UsersAsync(Guid DirUserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Childs_Users(DirUserID).ToList();
                });
            }

            public async Task<UserRow_Result> User_RowAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.User_Row(UserID);
                });
            }

            public async Task<List<UserGroupLogs1_Result>> UserGroupLoginsAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.UserGroupLogins(UserID).ToList();
                });
            }
        }

        public class ClientsFunc
        {
            public async Task<int> Client_ActionAsync(Guid ClientID, string ClientName, bool SexMan, string TelMob, string TelHome,
                string City, string District, string Street, string Home, string Kv, string Know,
                string Invite, string InviteName, DateTime? DTBirht, DateTime Created, Guid UserAdded, string Worked, string Email, Guid? InviteUserID)
            {
                return await Task.Run(() =>
                {
                    return
                        NMSServer.Client_Action(
                            ClientID,
                            ClientName,
                            SexMan,
                            TelMob,
                            TelHome,
                            City,
                            District,
                            Street,
                            Home,
                            Kv,
                            Know,
                            Invite,
                            InviteName,
                            DTBirht,
                            Created,
                            UserAdded,
                            Worked,
                            Email,
                            InviteUserID);
                });
            }

            public int Client_Action(Guid ClientID, string ClientName, bool SexMan, string TelMob, string TelHome,
                string City, string District, string Street, string Home, string Kv, string Know,
                string Invite, string InviteName, DateTime? DTBirht, DateTime Created, Guid UserAdded, string Worked, string Email, Guid? InviteUserID)
            {
                return NMSServer.Client_Action(
                        ClientID,
                        ClientName,
                        SexMan,
                        TelMob,
                        TelHome,
                        City,
                        District,
                        Street,
                        Home,
                        Kv,
                        Know,
                        Invite,
                        InviteName,
                        DTBirht,
                        Created,
                        UserAdded,
                        Worked,
                        Email,
                        InviteUserID);
            }

            public async Task<List<ListClients_Result>> List_clientsAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.List_clients(UserID).ToList();
                });
            }

            public async Task<ClientRow2_Result> Client_rowAsync(Guid ClientID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Client_Row(ClientID);
                });
            }

            public async Task<List<SCalendar_Result>> S_CalendarAsync(DateTime date, Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.S_Calendar(date, UserID).ToList();
                });
            }

            public async Task<List<FindClientByName_Result>> FindClient_ByNameAsync(Guid UserID, string ClientName)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.FindClient_ByName(UserID, ClientName).ToList();
                });
            }

            public async Task<ClientCard1v2_Result> Client_Card1v2Async(Guid ClientID, Guid UserID)
            {
                return await Task.Run(() =>
                {
                    try
                    {
                        return NMSServer.Clients_Card1v2(ClientID, UserID);
                    }
                    catch (System.ServiceModel.CommunicationException)
                    {
                        return new ClientCard1v2_Result();
                    }
                });
            }

            public async Task<List<ClientSimp_Result>> Client_SimpAsync(Guid ClientID)
            {
                return await Task.Run(() =>
                {
                    try
                    {
                        return NMSServer.Client_Simp(ClientID).OrderBy(x => x.DateEvent).ToList();

                    }
                    catch (System.ServiceModel.CommunicationException)
                    {
                        return new List<ClientSimp_Result>();
                    }
                    catch (TimeoutException)
                    {
                        return new List<ClientSimp_Result>();
                    }
                });
            }

            public async Task<List<ClientEmprov_Result>> Client_EmprovAsync(Guid ClientID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Client_Emprov(ClientID).OrderBy(x => x.DateEvent).ToList();
                });
            }

            public async Task<List<ClientSimpInfo_Result>> Client_SimpInfoAsync(Guid ClientID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Client_SimpInfo(ClientID).OrderBy(x => x.DateEvent).ToList();
                });
            }

            public async Task<ClientsAbout> ClientAboutByIDAsync(Guid ClientID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.ClientAboutByID(ClientID);
                });
            }

            public async Task<List<SimpVariants_Result>> Simp_VarsAsync(bool IsDef, bool IsOld, Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Simp_Vars(IsDef, IsOld, UserID).ToList();
                });
            }

            public async Task<int> ClientInfo_ActionAsync(Guid InfoID, Guid ClientID, Guid UserID, DateTime DT, int TypeID, string Text)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.ClientInfo_Action(InfoID, ClientID, UserID, DT, TypeID, Text);
                });
            }

            public async Task<ClientInfoRow_Result> ClientInfo_rowAsync(Guid InfoID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.ClientInfo_row(InfoID);
                });
            }

            public async Task<int> DefText_ActionAsync(Guid DefID, Guid UserID, int Sort, int TypeID, string DefText)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.DefText_Action(DefID, UserID, Sort, TypeID, DefText);
                });
            }

            public async Task<int> DefText_DelAsync(Guid DefID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.DefText_Del(DefID);
                });
            }

            public async Task<int> Remove_ClientAsync(Guid UserID, Guid ClientID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Remove_Client(UserID, ClientID);
                });
            }

            public async Task<List<ClientsBirth_Result>> Clients_BirthAsync(Guid UserID, DateTime date)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Clients_Birth(UserID, date).ToList();
                });
            }

            public async Task<int> Del_ClientInfoAsync(Guid InfoID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Del_ClientInfo(InfoID);
                });
            }

            public async Task<List<PlanHystory_Result>> Plan_HystAsync(Guid ClientID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Plan_Hyst(ClientID).OrderBy(x => x.DTFact).ToList();
                });
            }

            public async Task<Dictionary<Guid, string>> Dic_ClientsAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Dic_Clients(UserID);
                });
            }

            public async Task<bool> Client_ExistDayAsync(Guid ClientID, DateTime DT, bool IsPlan)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Client_ExistDay(ClientID, DT, IsPlan);
                });
            }

            public async Task<List<ClientInfoDic_Result>> Client_InfoDicAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Client_InfoDic(UserID).ToList();
                });
            }

            public async Task<List<ClientsInvited_Result>> Clients_InvitedAsync(Guid ClientID)
            {
                return await Task.Factory.StartNew(() =>
                {
                    return NMSServer.Clients_Invited(ClientID).ToList();
                });
            }

            public async Task<List<ClientPays1_Result>> Client_PaysAsync(Guid ClientID, Guid UserID)
            {
                return await Task.Run(() =>
                {
                    NMSServer.InnerChannel.OperationTimeout = TimeSpan.FromMinutes(20);
                    return NMSServer.Client_Pays(ClientID, UserID).ToList();
                });
            }

            public async Task<List<ClientsCallStatusDic_Result>> Clients_CallStatusDicAsync()
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Clients_CallStatusDic().ToList();
                });
            }

            public async Task<ClientsCallsRow1_Result> Client_CallsRowAsync(Guid Call_id)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Client_CallsRow(Call_id);
                });
            }

            public async Task<int> Client_CallActionAsync(Guid Call_ID, Guid ClientID, Guid UserID, DateTime CallDT, int CallStatus, string Comment, Guid ProdID, DateTime? DTNextCall)
            {
                return await Task.Run(() =>
                {
                    return  NMSServer.Client_CallAction(Call_ID, ClientID, UserID, CallDT, CallStatus, Comment, ProdID, DTNextCall);
                });
            }

            public async Task<string[]> Client_CallOldCommentsAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Client_CallOldComments(UserID).ToArray();
                });
            }

            public async Task<List<ClientCallsHystory_Result>> Client_CallsHystoryAsync(Guid ClientID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Client_CallsHystory(ClientID).OrderBy(x => x.CallDT).ToList();
                });
            }

            public async Task<List<ClientsMarafonsByClient_Result>> Clients_MarafonByClientAsync(Guid ClientID)
            {
                return await Task.Factory.StartNew(() =>
                {
                    return NMSServer.Clients_MarafonByClient(ClientID: ClientID).ToList();
                });
            }

            public async Task<List<ClientsMarafonsDic>> Clients_MarafonsDicAsync()
            {
                return await Task.Factory.StartNew(() =>
                {
                    return NMSServer.Clients_MarafonsDic().ToList();
                });
            }

            public async Task<Tuple<bool, long>> Clients_MarafonDicActionAsync(long marathonID, int month, int year)
            {
                return await Task.Factory.StartNew(() =>
                {
                    return NMSServer.Clients_MarafonDicAction(MarafonID: marathonID, Month: month, year: year);
                });
            }

            public async Task<Tuple<bool, string, long>> Clients_MarafonAddClientAsync(Guid userID, Guid clientID, long marathonID)
            {
                return await Task.Factory.StartNew(() =>
                {
                    return NMSServer.Clients_MarafonAddClient(UserID: userID, ClientID: clientID, MarafonID: marathonID);
                });
            }

            public async Task<List<ClientsMarafonStat_Result>> Clients_MarafonStatAsync(Guid userID, long marathonID)
            {
                return await Task.Factory.StartNew(() =>
                {
                    return NMSServer.Clients_MarafonStat(userID, (int)marathonID).ToList();
                });
            }

            public async Task<List<ClientsCallsStats_Result>> Clients_CallsStatsAsync(Guid UserID, DateTime DTS, DateTime DTPO)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Clients_CallsStats(UserID, DTS, DTPO).ToList();
                });
            }

            public List<ListClientsShort_Result> Clients_ListShort(Guid UserID)
            {    
                return NMSServer.Clients_ListShort(UserID).ToList();
            }

            public async Task<List<ListClientsShort_Result>> Clients_ListShortAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Clients_ListShort(UserID).ToList();
                });
            }

            public List<ListClientsDC_Result> ListClients_DC(Guid UserID)
            {
                return NMSServer.ListClients_DC(UserID).ToList();
            }

            public async Task<List<ListClientsDC_Result>> ListClients_DCAsync(Guid UserID)
            {
                return await Task.Factory.StartNew(() =>
                {
                    return NMSServer.ListClients_DC(UserID).ToList();
                });
            }

            public async Task<List<ClientsQuestGrList_Result>> Clients_QuestGrListAsync()
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Clients_QuestGrList().ToList();
                });
            }

            public async Task<List<ClientsQuestsPrmByGr_Result>> Clients_QuestPrmByGrAsync(int GrID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Clients_QuestPrmByGr(GrID).ToList();
                });
            }

            public async Task<int> Clients_QuestGrActionAsync(int GrID, bool IsOn, string GroupName, int Sort, string Comment, string ObjVariants)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Clients_QuestGrAction(GrID, IsOn, GroupName, Sort, Comment, ObjVariants);
                });
            }

            public async Task<long> Clients_QuestPrmActionAsync(long PrmID, int GrID, bool IsOn, int Sort, string Quests, bool IsQuests, int Rate, bool IsRate, string Text, bool IsText, string Comment, int DayInt, bool OnTop)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Clients_QuestPrmAction(PrmID, GrID, IsOn, Sort, Quests, IsQuests, Rate, IsRate, Text, IsText, Comment, DayInt, OnTop);
                });
            }

            public async Task<List<ClientsCallsActive1_Result>> Clients_CallsActiveAsync(DateTime DTS, DateTime DTPO, Guid UserID)
            {
                List<ClientsCallsActive1_Result> res = new List<ClientsCallsActive1_Result>();
                if (G.UserLogin != "root")//для root слишком долго считает, выходит тайм аут
                    res = await Task.Run(() =>
                    {
                        return NMSServer.Clients_CallsActive(DTS, DTPO, UserID).ToList();
                    });
                return res;
            }

            public ClientAboutRow_Result Client_AboutRow(Guid ClientID)
            {
                return NMSServer.Client_AboutRow(ClientID);
            }

            public async Task<ClientAboutRow_Result> Client_AboutRowAsync(Guid ClientID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Client_AboutRow(ClientID);
                });
            }

        }

        public class DistFunc
        {
            public async Task<IEnumerable<string>> DIST_CLIENT_NAMEAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.DIST_CLIENT_NAME(UserID);
                });
            }

            public async Task<IEnumerable<string>> DIST_CITYAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.DIST_CITY(UserID);
                });
            }

            public async Task<IEnumerable<string>> DIST_DISTRICTAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.DIST_DISTRICT(UserID);
                });
            }

            public async Task<IEnumerable<string>> DIST_STREETAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.DIST_STREET(UserID).ToArray();
                });
            }

        }

        public class PlanFunc
        {
            public async Task<int> Plan_actionAsync(Guid PlanID, Guid ClientID, Guid UserID, DateTime DTPlan, DateTime DTFact, short Point, DateTime Created)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Plan_action(PlanID, ClientID, UserID, DTPlan, DTFact, Point, Created);
                });
            }

            public async Task<PlanRow_Result> Plan_RowAsync(Guid PlanID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Plan_Row(PlanID);
                });
            }

            public async Task<List<DCalendar_Result>> DayCalendarAsync(Guid UserID, DateTime DTPlan)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.DayCalendar(UserID, DTPlan).ToList();
                });
            }

            public async Task<int> RegisterPlanAsync(Guid UserID, long ClientNum, DateTime DTPlan, DateTime Created)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.RegisterPlan(UserID, ClientNum, DTPlan, Created);
                });
            }

            public async Task<List<SCalendarPF_Result>> SCalendar_PFAsync(DateTime Date, Guid UserID, bool IsPlan)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.SCalendar_PF(Date, UserID, IsPlan).ToList();
                });
            }

            public async Task<int> AutoReg_ClientAsync(Guid UserID, string ClientInfo, DateTime DTReg, DateTime Created)
            {
                int res = 0;
                try
                {
                    await Task.Run(() =>
                    {
                        res = NMSServer.AutoReg_Client(UserID, ClientInfo, DTReg, Created);
                    });
                }
                catch { }

                return res;
            }

            public async Task<List<PlaningPF_Result>> Planing_PFAsync(Guid UserID, DateTime DTSeans)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Planing_PF(UserID, DTSeans).ToList();
                });
            }

            public async Task<IEnumerable<DCalendarPF1_Result>> DCalendarPF1Async(Guid UserID, DateTime DTReg, bool IsPlan)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.DCalendarPF1(UserID, DTReg, IsPlan);
                });
            }

            public async Task<IEnumerable<TimeSpan?>> List_SeansesAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.List_Seanses(UserID).ToArray();
                });
            }

            public async Task<int> Set_DT_PFAsync(Guid PlanID, DateTime DTPlan, DateTime DTFact)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Set_DT_PF(PlanID, DTPlan, DTFact);
                });
            }

            public async Task<int> Change_RegisterAsync(Guid PlanID, Guid UserID, Guid ClientID, bool IsPlan, DateTime DTReg, short Point)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Change_Register(PlanID, UserID, ClientID, IsPlan, DTReg, Point);
                });
            }

            public async Task<int> Set_RegNullAsync(Guid PlanID, bool IsPlan)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Set_RegNull(PlanID, IsPlan);
                });
            }

            public async Task<int> Double_PlanAsync(Guid DPlanID, DateTime DT, bool IsPlan, short Point)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Double_Plan(DPlanID, DT, IsPlan, Point);
                });
            }

        }

        public class AccountFunc
        {

            public async Task<List<AcUnitsFunc_Result>> Ac_UnitsAsync()
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_Units().ToList();
                });
            }

            public async Task<List<AcListSubKA_Result>> Ac_ListSubKAAsync(Guid KAID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_ListSubKA(KAID).ToList();
                });
            }

            public async Task<GetProdRow_Result> Get_ProdRowAsync(Guid ProdID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Get_ProdRow(ProdID);
                });
            }

            public async Task<List<ListProducts_Result>> _del_List_ProductsAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.List_Products(UserID).ToList();
                });
            }

            public async Task<List<ProdRates_Result>> Prod_RatesAsync(Guid UserID, DateTime AnDate)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Prod_Rates(UserID, AnDate).ToList();
                });
            }

            public List<StatRates3_Result> Stat_Rates3(Guid UserID, DateTime DateStart, DateTime DateEnd)
            {
                return NMSServer.Stat_Rates3(UserID: UserID, DateStart: DateStart, DateEnd: DateEnd).ToList();
            }

            public async Task<List<StatRates3_Result>> Stat_Rates3Async(Guid UserID, DateTime DateStart, DateTime DateEnd)
            {
                return await Task.Factory.StartNew(() =>
                {
                    return NMSServer.Stat_Rates3(UserID: UserID, DateStart: DateStart, DateEnd: DateEnd).ToList();
                });
            }

            public async Task<Guid> Ac_NewOperAsync(Guid OperID, Guid? ParentOperID, Guid UserID, DateTime DocDate, Guid? DtKA, Guid? DtSubKA, bool DtToCash, Guid? KtKa, Guid? KtSubKA, bool KtToCash, Guid? ProdID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_NewOper(OperID, ParentOperID, UserID, DocDate, DtKA, DtSubKA, DtToCash, KtKa, KtSubKA, KtToCash, ProdID);
                });
            }

            public AcOperRow2_Result Ac_OperRow(Guid OperID, Guid ReqUserID)
            {    
                return NMSServer.AcOperRow2(OperID, ReqUserID).FirstOrDefault();
            }

            public async Task<AcOperRow2_Result> Ac_OperRowAsync(Guid OperID, Guid ReqUserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.AcOperRow2(OperID, ReqUserID).FirstOrDefault();
                });
            }

            public async Task<Guid> Ac_AddProdAsync(Guid ProdID, Guid OperID, DateTime DT)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_AddProd(ProdID, OperID, DT);
                });
            }

            public List<AcOperDetailsRowsF_Result> Ac_OperDetailsRowsF(Guid OperID)
            {
                return NMSServer.Ac_OperDetailsRowsF(OperID).ToList();
            }

            public async Task<List<AcOperDetailsRowsF_Result>> Ac_OperDetailsRowsFAsync(Guid OperID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_OperDetailsRowsF(OperID).ToList();
                });
            }

            public async Task<List<AcOperDetailsRowsF1_Result>> Ac_OperDetailsRowsF1Async(Guid OperID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_OperDetailsRowsF1(OperID).ToList();
                });
            }

            public void Ac_OperRowSave(Guid OperID, Guid? ParentOperID, string DocNumber, DateTime DocDate,
                    Guid? DtKA, Guid? DtSubKA, decimal DtAmount, DateTime? DtConfirm, bool DtToCash, DateTime? DtPlan,
                    Guid? KtKA, Guid? KtSubKA, decimal KtAmount, DateTime? KtConfirm, bool KtToCash, DateTime? KtPlan,
                    long? FuncID, string OperComment, Guid CreateUserID, Guid? AdvisorID)
            {
                NMSServer.Ac_OperRowSave(
                    OperID,
                    ParentOperID,
                    DocNumber,
                    DocDate,
                    DtKA,
                    DtSubKA,
                    DtAmount,
                    DtConfirm,
                    DtToCash,
                    DtPlan,
                    KtKA,
                    KtSubKA,
                    KtAmount,
                    KtConfirm,
                    KtToCash,
                    KtPlan,
                    FuncID,
                    OperComment,
                    CreateUserID,
                    AdvisorID);
            }

            public async Task Ac_OperRowSaveAsync(Guid OperID, Guid? ParentOperID, string DocNumber, DateTime DocDate,
                    Guid? DtKA, Guid? DtSubKA, decimal DtAmount, DateTime? DtConfirm, bool DtToCash, DateTime? DtPlan,
                    Guid? KtKA, Guid? KtSubKA, decimal KtAmount, DateTime? KtConfirm, bool KtToCash, DateTime? KtPlan,
                    long? FuncID, string OperComment, Guid CreateUserID, Guid? AdvisorID)
            {
                await Task.Run(() =>
                {
                    NMSServer.Ac_OperRowSave(
                        OperID,
                        ParentOperID,
                        DocNumber,
                        DocDate,
                        DtKA,
                        DtSubKA,
                        DtAmount,
                        DtConfirm,
                        DtToCash,
                        DtPlan,
                        KtKA,
                        KtSubKA,
                        KtAmount,
                        KtConfirm,
                        KtToCash,
                        KtPlan,
                        FuncID,
                        OperComment,
                        CreateUserID,
                        AdvisorID);
                });
            }

            public async Task Ac_OperDetialRowSaveAsync(Guid NID, Guid OperID, Guid? ProdID, decimal Price, decimal Count, decimal Amount, decimal NDS, decimal NDSAmount, decimal PriceSale, decimal AmountSale, bool DtToCash, bool KtToCash)
            {
                await Task.Run(() =>
                {
                    NMSServer.Ac_OperDetialRowSave(NID, OperID, ProdID, Price, Count, Amount, NDS, NDSAmount, PriceSale, AmountSale, DtToCash, KtToCash);
                });
            }

            public async Task<List<AcKATypes_Result>> Ac_KATypesAsync()
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_KATypes().ToList();
                });
            }

            public async Task<List<AcAllKAForUser_Result>> Ac_AllKAForUserAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_AllKAForUser(UserID).ToList();
                });
            }

            public async Task<AcKARow_Result> Ac_KARowAsync(Guid KAID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_KARow(KAID);
                });
            }

            public async Task<List<AcFuncList_Result>> Ac_FuncListAsync()
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_FuncList().ToList();
                });
            }

            public async Task<AcFuncRow_Result> Ac_FuncRowAsync(long FuncID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_FuncRow(FuncID);
                });
            }

            public async Task<string> Ac_OperDelAsync(Guid OperID, Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_OperDel(OperID, UserID);
                });
            }

            public async Task<List<AcOpersRSaldoProd_Result>> Ac_OpersRProdAsync(DateTime AnDate, Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_OpersRProd(AnDate, UserID).ToList();
                });
            }

            public List<AcOpersRSaldoProd_Result> Ac_OpersRProd(DateTime AnDate, Guid UserID)
            {
                return NMSServer.Ac_OpersRProd(AnDate, UserID).ToList();
            }

            public async Task<string> Ac_ChengeOperStatusAsync(Guid UserID, Guid OperID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_ChengeOperStatus(UserID, OperID);
                });
            }

            public async Task<List<AcOrderStatusDic_Result>> Ac_OrderStausDicAsync()
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_OrderStausDic().ToList();
                });
            }

            public async Task<int> Ac_OrderActionAsync(Guid OrderID, Guid UserID, DateTime CreateDT, DateTime AnDate, Guid? ProdID, string OrderContent, decimal Count, DateTime? ExecDT, Guid ExecUserID, int StatusID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_OrderAction(OrderID, UserID, CreateDT, AnDate, ProdID, OrderContent, Count, ExecDT, ExecUserID, StatusID);
                });
            }

            public async Task<string> Ac_OrderDelAsync(Guid OrderID, Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_OrderDel(OrderID, UserID);
                });
            }

            public async Task<List<AcOpersRSaldoCash_Result>> Ac_OpersRSaldoCashAsync(DateTime AnDate, Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_OpersRSaldoCash(AnDate, UserID).ToList();
                });
            }

            public async Task<int> Ac_OperDetailDelAsync(Guid NID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_OperDetailDel(NID);
                });
            }

            public async Task<List<AcProdSales_Result>> Ac_ProdSalesAsync(Guid UserID, DateTime DTS, DateTime DTPO)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_ProdSales(UserID, DTS, DTPO).ToList();
                });
            }

            public async Task<List<AcFuncTotalsPer_Result>> Ac_FuncTotalsPerAsync(Guid UserID, DateTime DTS, DateTime DTPO)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_FuncTotalsPer(UserID, DTS, DTPO).ToList();
                });
            }

            public async Task<List<AcFinRes_Result>> Ac_FinResAsync(Guid UserID, DateTime DTS, DateTime DTPO)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_FinRes(UserID, DTS, DTPO).ToList();
                });
            }

            public async Task<List<AcCalcWithOffice_Result>> Ac_CalcWithOfficeAsync(Guid UserID, DateTime AnDate)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_CalcWithOffice(UserID, AnDate).ToList();
                });
            }

            public async Task Ac_OpersPayActionAsync(Guid PayID, Guid NID, DateTime DTPlan, decimal AmountPlan, DateTime? DTFact, decimal? AmountFact, Guid UserAdded)
            {
                await Task.Run(() =>
                {
                    NMSServer.Ac_OpersPayAction1(PayID, NID, DTPlan, AmountPlan, DTFact, AmountFact, UserAdded);
                });
            }

            public void Ac_OpersPayAction1(Guid PayID, Guid NID, DateTime? DTPlan, decimal? AmountPlan, DateTime? DTFact, decimal? AmountFact, Guid UserAdded)
            {
                NMSServer.Ac_OpersPayAction1(PayID, NID, DTPlan, AmountPlan, DTFact, AmountFact, UserAdded);
            }

            public async Task Ac_OpersPayAction1Async(Guid PayID, Guid NID, DateTime? DTPlan, decimal? AmountPlan, DateTime? DTFact, decimal? AmountFact, Guid UserAdded)
            {
                await Task.Run(() =>
                {
                    NMSServer.Ac_OpersPayAction1(PayID, NID, DTPlan, AmountPlan, DTFact, AmountFact, UserAdded);
                });
            }

            public List<AcOpersPaysList_Result> Ac_OpersPaysList(Guid NID)
            {
                return NMSServer.Ac_OpersPaysList(NID).OrderBy(x => x.DTPayPlan).ToList();
            }

            public async Task<List<AcOpersPaysList_Result>> Ac_OpersPaysListAsync(Guid NID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_OpersPaysList(NID).OrderBy(x => x.DTPayPlan).ToList();
                });
            }

            public async Task<List<AcOpersRateNID_Result>> Ac_OpersRateNIDAsync(Guid OperID, Guid NID, Guid CurUserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Aс_OpersRateNID(OperID, NID, CurUserID).ToList();
                });
            }

            public List<AcOpersRateNID_Result> Ac_OpersRateNID(Guid OperID, Guid NID, Guid CurUserID)
            {
                    return NMSServer.Aс_OpersRateNID(OperID, NID, CurUserID).ToList();
            }

            public async Task Ac_OpersPayDelAsync(Guid PayID)
            {
                await Task.Run(() =>
                {
                    NMSServer.Ac_OpersPayDel(PayID);
                });
            }

            public async Task<List<AcOrderStatusChangeList_Result>> Ac_OrderStatusChangeListAsync(Guid OrderID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_OrderStatusChangeList(OrderID).ToList();
                });
            }

            public async Task<List<scControlActs1_Result>> sc_ControlActsAsync(DateTime dts, DateTime dtpo)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.sc_ControlActs(dts, dtpo).ToList();
                });
            }

            public async Task<IEnumerable<AcControlOrders_Result>> Ac_ControlOrdersAsync(DateTime DTS, DateTime DTPO)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_ControlOrders(DTS, DTPO);
                });
            }

            public async Task<IEnumerable<AcControlOrders1_Result>> Ac_ControlOrders1Async(DateTime DTS, DateTime DTPO, Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_ControlOrders1(DTS, DTPO, UserID);
                });
            }

            public async Task<IEnumerable<AcSalesInfoShort_Result>> Ac_SalesInfoShortAsync(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_SalesInfoShort(UserID);
                });
            }

            public async Task<AcOperDetailsRow1_Result> Ac_OperDetailsRowAsync(Guid NID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_OperDetailsRow(NID);
                });
            }

            public async Task<Guid> Ac_OpersDetailsRowActionAsync(Guid NID, Guid OperID, Guid ProdID, decimal Price, decimal Count, decimal Amount, string SN)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_OpersDetailsRowAction(NID, OperID, ProdID, Price, Count, Amount, SN);
                });
            }

            public List<AcOpersHistoryAdvanced_Result> Ac_OpersHistoryAdvanced(Guid UserID, DateTime DTS, DateTime DTPO)
            {
                NMSServer.InnerChannel.OperationTimeout = TimeSpan.FromMinutes(20);
                return NMSServer.Ac_OpersHistoryAdvanced(UserID, DTS, DTPO).ToList();
            }

            public List<AcOpersHistoryShort4_Result> Ac_OpersHistoryShort(Guid UserID, DateTime DTS, DateTime DTPO)
            {
                return NMSServer.Ac_OpersHistoryShort3(UserID, DTS, DTPO).ToList();
            }

            public async Task<List<AcOpersHistoryShort4_Result>> Ac_OpersHistoryShortAsync(Guid UserID, DateTime DTS, DateTime DTPO)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_OpersHistoryShort3(UserID, DTS, DTPO).ToList();
                });
            }

            public async Task Ac_NewOperByOrderAsync(Guid OperID, Guid UserID, DateTime DocDate, Guid DtKA, bool DtToCash, decimal DtAmount, Guid KtKA, bool KtToCash, decimal KtAmount, Guid OrderID)
            {
                await Task.Run(() =>
                {
                    NMSServer.Ac_NewOperByOrder(OperID, UserID, DocDate, DtKA, DtToCash, DtAmount, KtKA, KtToCash, KtAmount, OrderID);
                });
            }

            public async Task<List<AcAllSalesNM2_Result>> AcAllSalesNMAsync(DateTime DTS, DateTime DTPO, Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.AcAllSalesNM(DTS, DTPO, UserID).ToList();
                });
            }

            public async Task<List<AcSNInfo_Result>> AcSNInfoAsync(string SN)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.AcSNInfo(SN).ToList();
                });
            }

            public async Task<List<AcRatesAnDate_Result>> AcRatesAnDateAsync(DateTime date)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.AcRatesAnDate(date).ToList();
                });
            }

            public async Task<string[]> DIST_CLIENT_NAMEAsync(Guid UserID)
            {
                return await Task.Factory.StartNew(() =>
                {
                    return NMSServer.DIST_CLIENT_NAME(UserID);
                });
            }

            public async Task<List<AcAllKAForUser1_Result>> AcAllKAForUser1Async(Guid UserID, int TypeID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.AcAllKAForUser1(UserID, TypeID).ToList();
                });
            }

            public async Task<List<AcDeptList_Result>> AcDeptList(Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_DeptList(UserID).ToList();
                });
            }

            public async Task<List<AcSaldoFromGlBuh_Result>> Ac_SaldoFromGlBuhAsync(DateTime AnDate, Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_SaldoFromGlBuh(AnDate, UserID).ToList();
                });
            }

            public IEnumerable<AcCashOpers1a_Result> Ac_CashOpers1a(DateTime DTS, DateTime DTPO, Guid UserID)
            {
                return NMSServer.Ac_CashOpers1a(DTS, DTPO, UserID).ToList();
            }

            public async Task<List<AcCashOpers1a_Result>> Ac_CashOpers1aAsync(DateTime DTS, DateTime DTPO, Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_CashOpers1a(DTS, DTPO, UserID).ToList();
                });
            }

            public Task<string> Ac_PaidAuto(Guid NID, Guid UserID, DateTime DT, decimal Amount)
            {
                return NMSServer.Ac_PaidAutoAsync(NID, UserID, DT, Amount);
            }

            public async Task<List<AcOpersRateView_Result>> Ac_OpersRateViewAsync(Guid OperID, Guid UserID)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_OpersRateView(UserID, OperID).ToList();
                });
            }

            public async Task Ac_OpersRateClearAsync(Guid OperID)
            {
                await Task.Run(() =>
                {
                    NMSServer.Ac_OpersRateClear(OperID);
                });
            }

            public async Task Ac_OpersRateAddAsync(IEnumerable<AcOpersRateView_Result> list, Guid OperID)
            {
                await Task.Run(() =>
                {
                    foreach (AcOpersRateView_Result row in list.Where(x=>x.Rate != null && x.Rate > 0))
                    {
                        NMSServer.Ac_OpersRateAdd(Guid.NewGuid(), OperID, row.Child ?? Guid.Empty, row.Rate ?? 0);
                    }
                });
            }

            public async Task<IEnumerable<AcCheckSN_Result>> Ac_CheckSN(string SN, string ClientName)
            {
                return await Task.Run(() =>
                {
                    return NMSServer.Ac_CheckSN(SN, ClientName);
                });
            }

            public async Task Ac_ChangeSNInSale(Guid OperID, Guid ProdID, Guid ClientID, string SN, string NewSN)
            {
                await Task.Run(() =>
                {
                    NMSServer.Ac_ChangeSNInSale(OperID, ProdID, ClientID, SN, NewSN);
                });
            }

            public async Task<IEnumerable<ListProductsAll_Result>> ListProductsAllAsync()
            {
                return await Task.Run(() =>
                {
                    return NMSServer.ListProducts_All();
                });
            }

            public IEnumerable<ListProductsAll_Result> ListProductsAll()
            {
                return NMSServer.ListProducts_All();
            }
        }

        #region UMK

        public async Task<UMKRow_Result> UMK_RowAsync(Guid id)
        {
            return await Task.Run(() =>
            {
                return NMSServer.UMK_Row(id);
            });
        }

        public async Task<Guid> UMK_RowActionAsync(Guid id, bool IsOn, DateTime DT, Guid AddedUserID, string Name, string Theme, string ShortDesc, string Desc, Guid ProdID, bool InMainPage, string Ds, int Sort)
        {
            return await Task.Run(() =>
            {
                return NMSServer.UMK_RowAction(id, IsOn, DT, AddedUserID, Name, Theme, ShortDesc, Desc, ProdID, InMainPage, Ds, Sort);
            });
        }

        public async Task<IEnumerable<UMKMedia_Result>> UMK_MediaAsync(Guid umkID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.UMK_Media(umkID).OrderBy(x => x.Sort);
            });
        }

        public async Task<List<UMKMedia1_Result>> UMK_Media1Async(Guid umkID)
        {
            List<UMKMedia1_Result> res;
            try
            {
                res = await Task.Run(() =>
                {
                    return NMSServer.UMK_Media1(umkID).OrderBy(x => x.Sort).ToList();
                });
            }
            catch { res = new List<UMKMedia1_Result>(); }

            return res;
        }

        public async Task<Guid> UMK_FileActionAsync(Guid FileID, Guid umkID, short TypeID, string FilePath, string Name, bool IsUserLoad, int Sort)
        {
            return await Task.Run(() =>
            {
                return NMSServer.UMK_FileAction(FileID, umkID, TypeID, FilePath, Name, IsUserLoad, Sort);
            });
        }

        public async Task<IEnumerable<string>> UMK_ExDsAsync()
        {
            return await Task.Run(() =>
            {
                return NMSServer.UMK_ExDs().ToArray();
            });
        }

        public async Task<IEnumerable<string>> UMK_ExThemesAsync()
        {
            return await Task.Run(() =>
            {
                return NMSServer.UMK_ExThemes().ToArray();
            });
        }

        public async Task<IEnumerable<string>> UMK_ExNamesAsync()
        {
            return await Task.Run(() =>
            {
                return NMSServer.UMK_ExNames().ToArray();
            });
        }

        public async Task<IEnumerable<UMKWhere_Result>> UMK_WhereAsync(string Name, string Theme, Guid ProdID, string DS, string Key, string fileTypes, Guid UserID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.UMK_Where(Name, Theme, ProdID, DS, Key, fileTypes, UserID);
            });
        }

        public async Task<int> Del_UMKFileAsync(Guid FileID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Del_UMKFile(FileID);
            });
        }

        public async Task UMK_AddRateAsync(Guid umkID)
        {
            await Task.Run(() =>
            {
                NMSServer.UMK_AddRate(umkID);
            });
        }

        public async Task<IEnumerable<UMKLinks_Result>> UMK_LinksAsync(Guid umkID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.UMK_Links(umkID);
            });
        }

        public async Task<IEnumerable<UMKDicsAll_Result>> UMK_DicsAllAsync()
        {
            return await Task.Run(() =>
            {
                return NMSServer.UMK_DicsAll();
            });
        }

        public async Task<IEnumerable<UMKListContent_Result>> UMK_ListContentAsync()
        {
            return await Task.Run(() =>
            {
                return NMSServer.UMK_ListContent();
            });
        }

        public async Task<UMKFilesRow_Result> UMK_FilesRowAsync(Guid FileID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.UMK_FilesRow(FileID);
            });
        }

        public async Task<IEnumerable<ListUMKTypes_Result>> UMK_ListTypesAsync()
        {
            return await Task.Run(() =>
            {
                return NMSServer.UMK_ListTypes();
            });
        }

        public async Task<List<UMKFileList_Result>> UMK_FileList(Guid UMKID)
        {
            List<UMKFileList_Result> res;
            try
            {
                res = await Task.Run(() =>
                {
                    return NMSServer.UMK_FileList(UMKID).OrderBy(x => x.Sort).ToList();
                });
            }
            catch { res = new List<UMKFileList_Result>(); }

            return res;
        }

        #endregion UMK

        #region SYSTEM
        public void SendMail(string smtpServ, string SenderMail, string SenderLogin, string SenderPass, string RecMail1, string RecMail2, string Title, string Text)
        {
            //ox10m.atservers.net

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(SenderMail); //адрес отправителя
            mail.To.Add(new MailAddress(RecMail1)); //адрес получателя
            mail.To.Add(new MailAddress(RecMail2)); //адрес получателя
            mail.Subject = Title;
            mail.Body = Text;

            SmtpClient client = new SmtpClient();
            client.Host = smtpServ;
            client.Credentials = new NetworkCredential(SenderLogin, SenderPass);
            client.DeliveryMethod = SmtpDeliveryMethod.Network;

            try { client.Send(mail); client.Dispose(); }
            catch { }

        }

        public async Task<IEnumerable<SysPrmAll_Result>> Sys_PrmAllAsync()
        {
            return await Task.Run(() =>
            {
                return NMSServer.Sys_PrmAll();
            });
        }

        public long GetNetInfo()
        {
            long res = 0;
            long kb = 0;
            if (NetworkInterface.GetIsNetworkAvailable())
            {
                for (int xx = 1; xx <= 3; xx++)
                {
                    kb = 0;
                    NetworkInterface[] interfaces = NetworkInterface.GetAllNetworkInterfaces();
                    foreach (NetworkInterface ni in interfaces)
                    {
                        kb = ni.GetIPv4Statistics().BytesReceived / 1024;
                        kb += ni.GetIPv4Statistics().BytesSent / 1024;
                    }
                    if (res == 0) res = kb; else res = kb - res;
                    Thread.Sleep(TimeSpan.FromSeconds(0.33));
                }
            }
            return res;
        }

        public async Task<int> SoftActionAsync(int FileID, string FileName, byte[] FileContent, string Version, bool IsOn)
        {
            return await Task.Run(() =>
            {
                return NMSServer.SoftAction(FileID, FileName, FileContent, Version, IsOn);
            });
        }

        public async Task<List<SoftShort_Result>> SoftShortAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    return NMSServer.SoftShort().ToList();
                }
                catch (System.ServiceModel.CommunicationException)
                {
                    return new List<SoftShort_Result>();
                }
            });
        }

        public async Task<SoftRow_Result> SoftRowAsync(int FileID)
        {
            return await Task.Run(() =>
            {
                try
                {
                    return NMSServer.SoftRow(FileID);
                }
                catch (System.ServiceModel.CommunicationException)
                {
                    return new SoftRow_Result();
                }
            });
        }

        public async Task SendMsgErr(string msg)
        {
            await Task.Run(() =>
            {
                try
                {
                    NMSServer.Sys_LogAdd(DateTime.Now, G.UserID, msg);
                }
                catch (System.ServiceModel.CommunicationException) {}
            });
        }
        #endregion SYSTEM

        #region REPORTS

        public async Task<IEnumerable<ReportsByGroup_Result>> Repo_ByGroupAsync(int Group)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Repo_ByGroup(Group);
            });
        }

        public async Task<IEnumerable<AcProdMove_Result>> Repo_ProdMoveAsync(DateTime DTS, DateTime DTPO, Guid UserID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Repo_ProdMove(DTS, DTPO, UserID);
            });
        }

        public async Task<IEnumerable<AcProdRate_Result>> Repo_ProdRateAsync(DateTime AnDate, Guid UserID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Repo_ProdRate(AnDate, UserID);
            });
        }

        public async Task<IEnumerable<AcProdDtDetails_Result>> Repo_ProdDtDetailsAsync(DateTime DTS, DateTime DTPO, Guid UserID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Repo_ProdDtDetails(DTS, DTPO, UserID);
            });
        }

        public async Task<IEnumerable<AcProdDt_Result>> Repo_ProdDtDetailsWithSNAsync(DateTime DTS, DateTime DTPO, Guid UserID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Ac_ProdDt(UserID: UserID, DateStart: DTS, DateEnd: DTPO);
            });
        }

        public async Task<IEnumerable<AcProdKtDetails_Result>> Repo_ProdKtDetailsAsync(DateTime DTS, DateTime DTPO, Guid UserID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Repo_ProdKtDetails(DTS, DTPO, UserID);
            });
        }

        public async Task<IEnumerable<AcProdKt_Result>> Repo_ProdKtDetailsWithSNAsync(DateTime DTS, DateTime DTPO, Guid UserID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Ac_ProdKt(UserID: UserID, DateStart: DTS, DateEnd: DTPO);
            });
        }

        public async Task<IEnumerable<AcCalcWithClients_Result>> Repo_AcCalcWithClientsAsync(Guid UserID, DateTime DTS, DateTime DTPO)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Repo_AcCalcWithClients(UserID, DTS, DTPO);
            });
        }

        public async Task<IEnumerable<StatInvited_Result>> Repo_AcInviteeStatisticsAsync(Guid UserID, DateTime DTS, DateTime DTPO)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Stat_Invited(UserID, DTS, DTPO);
            });
        }

        public async Task<IEnumerable<AcCalcWithUsers_Result>> Repo_AcCalcWithUsersAsync(Guid UserID, DateTime DTS, DateTime DTPO)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Repo_AcCalcWithUsers(UserID, DTS, DTPO);
            });
        }

        public async Task<IEnumerable<AcCashOpers1_Result>> Repo_AcCashOpersAsync(Guid UserID, DateTime DTS, DateTime DTPO)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Repo_AcCashOpers(UserID, DTS, DTPO);
            });
        }

        public IEnumerable<AcProdInventory_Result> Ac_ProdInventory(Guid UserID, DateTime AnDate)
        {
            return NMSServer.Ac_ProdInventory(UserID: UserID, AnDate: AnDate);
        }

        public async Task<IEnumerable<AcProdInventory_Result>> Ac_ProdInventoryAsync(Guid UserID, DateTime AnDate)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Ac_ProdInventory(UserID: UserID, AnDate: AnDate);
            });
        }

        public IEnumerable<ChildsUsers_Result> Childs_Users(Guid DirUserID)
        {
            return NMSServer.Childs_Users(DirUserID: DirUserID);
        }

        public async Task<IEnumerable<ChildsUsers_Result>> Childs_UsersAsync(Guid DirUserID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Childs_Users(DirUserID: DirUserID);
            });
        }

        public IEnumerable<UsersChildsDC_Result> Users_ChildsDC(Guid UserID)
        {
            return NMSServer.Users_ChildsDC(UserID: UserID);
        }

        public async Task<IEnumerable<UsersChildsDC_Result>> Users_ChildsDCAsync(Guid UserID)
        {
            return await Task.Factory.StartNew(() => {
                return Users_ChildsDC(UserID: UserID);
            });
        }

        #endregion REPORTS

        #region ORDERS

        public async Task<IEnumerable<AcOrdersByPer1_Result>> Ac_OrdersByPerAsync(Guid UserID, DateTime DTS, DateTime DTPO)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Ac_OrdersByPer(UserID, DTS, DTPO);
            });
        }

        public async Task<AcOrderInfo_Result> Ac_OrderInfoAsync(Guid OrderID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Ac_OrderInfo(OrderID);
            });
        }

        #endregion ORDERS

        #region CICLES

        public async Task<CiclesRow_Result> Cicles_RowAsync(long CicleID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Cicles_Row(CicleID);
            });
        }

        public async Task<long> Cicles_ActionAsync(long CicleID, bool IsOn, Guid ProdID, DateTime DTS, DateTime DTPO, int Etape)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Cicles_Action(CicleID, IsOn, ProdID, DTS, DTPO, Etape);
            });
        }

        public async Task<IEnumerable<CiclesContentPreview_Result>> Cicles_ContentPreviewAsync(long CicleID, DateTime DT, Guid UserID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Cicles_ContentPreview(CicleID, DT, UserID);
            });
        }

        public async Task<CiclesContentRow_Result> Cicles_ContentRowAsync(Guid CCID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Cicles_ContentRow(CCID);
            });
        }

        public async Task<Guid> Cicles_ContentActionAsync(Guid CCID, long CicleID, bool IsOn, DateTime DT, string Comment, string TextForDay, string TextForPresent, string TextForRows, string TextForReception)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Cicles_ContentAction(CCID, CicleID, IsOn, DT, Comment, TextForDay, TextForPresent, TextForRows, TextForReception);
            });
        }

        public async Task<CiclesFilesRow_Result> Cicles_FileRowAsync(Guid FileID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Cicles_FileRow(FileID);
            });
        }

        public async Task<Guid> Cicles_FileActionAsync(Guid FileID, short TypeID, int Sort, string FilePath, string Name, bool IsUserLoad, Guid CCID, string Comment, int Zone)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Cicles_FileAction(FileID, TypeID, Sort, FilePath, Name, IsUserLoad, CCID, Comment, Zone);
            });
        }

        public async Task Cicles_DelFileAsync(Guid FileID)
        {
            await Task.Run(() =>
            {
                NMSServer.Cicles_DelFile(FileID);
            });
        }

        public async Task<IEnumerable<CiclesPeriods_Result>> Cicles_PeriodsAsync()
        {
            return await Task.Run(() =>
            {
                return NMSServer.Cicles_Periods();
            });
        }

        public async Task<IEnumerable<CiclesContentByCicle_Result>> Cicles_ContentByCicleAsync(Guid ProdID, DateTime DTS, DateTime DTPO)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Cicles_ContentByCicle(ProdID, DTS, DTPO).OrderBy(x => x.DT);
            });
        }

        public async Task Cicles_EtapCopyAsync(long CicleID, DateTime DateStart)
        {
            await Task.Run(() =>
            {
                NMSServer.Cicles_EtapCopy(CicleID, DateStart);
            });
        }

        public async Task Cicles_DelCicleAsync(long CicleID)
        {
            await Task.Run(() =>
            {
                NMSServer.Cicles_DelCicle(CicleID);
            });
        }

        #endregion CICLES

        #region TESTS

        public async Task<IEnumerable<QAnkByUser_Result>> Q_AnkByUserAsync(Guid UserID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Q_AnkByUser(UserID);
            });
        }

        public async Task<IEnumerable<QAnketsList_Result>> Q_AnketsListAsync()
        {
            return await Task.Run(() =>
            {
                return NMSServer.Q_AnketsList();
            });
        }

        public async Task<QAnketRow_Result> Q_AnketRowAsync(int AnkID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Q_AnketRow(AnkID);
            });
        }

        public async Task<int> Q_AnketActionAsync(int AnkID, string Ver, string Name, string Comment, Guid ProdID, bool IsActual)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Q_AnketAction(AnkID, Ver, Name, Comment, ProdID, IsActual);
            });
        }

        public async Task<IEnumerable<QQuestsList_Result>> Q_QuestListAsync(int AnkID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Q_QuestList(AnkID);
            });
        }

        public async Task<IEnumerable<QAnketsByUser_Result>> Q_AnketsByUserAsync(Guid UserID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Q_AnketsByUser(UserID);
            });
        }

        public async Task<QQuestRow_Result> Q_QuestRowAsync(long QuestID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Q_QuestRow(QuestID);
            });
        }

        public async Task<long> Q_QuestActionAsync(long QuestID, int AnkID, string Quest, string Ret, int Rate, string Comment, bool IsOn, string NPP,
            string Var1, string Var2, string Var3, string Var4, string Var5,
            string Var6, string Var7, string Var8, string Var9, string Var10,
            int? VarRes)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Q_QuestAction(QuestID, AnkID, Quest, Ret, Rate, Comment, IsOn, NPP,
                    Var1, Var2, Var3, Var4, Var5, Var6, Var7, Var8, Var9, Var10, VarRes);
            });
        }

        public async Task<string> Q_AnketAddAsync(int AnkID, Guid UserID, Guid ToUserID, string TargetFIO)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Q_AnketAdd(AnkID, UserID, ToUserID, TargetFIO);
            });
        }

        public async Task<IEnumerable<FindTestsForuser_Result>> FindTestsForUserAsync(Guid UserID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.FindTestsForUser(UserID);
            });
        }

        public async Task Q_ResultActionAsync(long RetID, string Ret, int Rate, string Comment, DateTime DTStart, DateTime? DTEnd, int? VarResInt, string VarResText)
        {
            await Task.Run(() =>
            {
                NMSServer.Q_ResultAction(RetID, Ret, Rate, Comment, DTStart, DTEnd, VarResInt, VarResText);
            });
        }

        public async Task<string> Q_DelAnketAsync(int AnkID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Q_DelAnket(AnkID);
            });
        }

        public async Task Q_SetRateAsync(long RetID, int Rate)
        {
            await Task.Run(() =>
            {
                NMSServer.Q_SetRate(RetID, Rate);
            });
        }

        public async Task<IEnumerable<QAnketsAll_Result>> Q_AnketsAllAsync()
        {
            return await Task.Run(() =>
            {
                return NMSServer.Q_AnketsAll();
            });
        }

        public async Task<int> Q_AnketCopyAsync(int AnkID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Q_AnketCopy(AnkID);
            });
        }

        public async Task<string> Q_QuestDelAsync(long QuestID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Q_QuestDel(QuestID);
            });
        }

        public async Task<int> Q_AnketsCountByPerAsync(DateTime dts, DateTime dtpo)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Q_AnketsCountByPer(dts, dtpo);
            });
        }

        public async Task<IEnumerable<QAnkUserByPer_Result>> Q_AnkUserByPerAsync(Guid UserID, DateTime dts, DateTime dtpo)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Q_AnkUserByPer(UserID, dts, dtpo);
            });
        }

        public async Task<IEnumerable<QUserRange_Result>> Q_UserRangeAsync(Guid UserID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Q_UserRange(UserID);
            });
        }

        public async Task Q_AnketAddGroupAsync(int AnkID, Guid UserID, int CountryID, int LevelAccess, bool IsNotExist)
        {
            await Task.Run(() =>
            {
                NMSServer.Q_AnketAddGroup(AnkID, UserID, CountryID, LevelAccess, IsNotExist);
            });
        }

        public async Task<IEnumerable<QResultsList1_Result>> QResultsList1Async(int AnkID, Guid UserID, DateTime DTAdded)
        {
            return await Task.Run(() =>
            {
                return NMSServer.QResultsList1(AnkID, UserID, DTAdded);
            });
        }

        public async Task<string> QAnketDelAsync(int AnkID, Guid UserID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.QAnketDel(AnkID, UserID);
            });
        }

        #endregion TESTS

        #region SERVICE_CENTER

        public async Task<IEnumerable<scActDefectList_Result>> sc_ActDefectListAsync(long ActID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.sc_ActDefectList(ActID);
            });
        }

        public async Task<long> sc_ActActionAsync(long ActID, Guid ClientID, Guid ProdID, string SN, string Complete, Guid UserAdded, string Comment)
        {
            return await Task.Run(() =>
            {
                return NMSServer.sc_ActAction(ActID, ClientID, ProdID, SN, Complete, UserAdded, Comment);
            });
        }

        public async Task<Tuple<long, bool, string>> sc_ActAction3Async(long ActID, Guid ClientID, Guid ProdID, string SN, string Complete, Guid UserAdded, string Comment, bool IsNew, string Problems)
        {
            return await Task.Factory.StartNew(() =>
            {
                return NMSServer.sc_ActAction3(ActID, ClientID, ProdID, SN, Complete, UserAdded, Comment, IsNew, Problems);
            });
        }

        public scActRow_Result sc_ActRow(long ActID, bool IsSCAdded)
        {
            return NMSServer.sc_ActRow(ActID, IsSCAdded);
        }

        public async Task<scActRow_Result> sc_ActRowAsync(long ActID, bool IsSCAdded)
        {
            return await Task.Run(() =>
            {
                return NMSServer.sc_ActRow(ActID, IsSCAdded);
            });
        }

        public async Task<IEnumerable<scStatusList_Result>> sc_StatusListAsync()
        {
            return await Task.Run(() =>
            {
                return NMSServer.sc_StatusList();
            });
        }

        public async Task sc_DefectActionAsync(long ActID, Guid? UserID, IEnumerable<scActDefectList_Result> defects, bool IsSCAdded)
        {
            await Task.Run(() =>
            {
                NMSServer.sc_DefectAction(ActID, UserID, defects.ToArray<scActDefectList_Result>(), IsSCAdded);
            });
        }

        public async Task sc_AddStatusAsync(long ActID, int StatusID)
        {
            await Task.Run(() =>
            {
                NMSServer.sc_AddStatus(ActID, StatusID);
            });
        }

        public async Task<IEnumerable<scActListDC1_Result>> sc_ActListDCAsync(Guid UserID, DateTime DTS, DateTime DTPO)
        {
            return await Task.Run(() =>
            {
                NMSServer.InnerChannel.OperationTimeout = TimeSpan.FromMinutes(20);
                return NMSServer.sc_ActListDC(UserID, DTS, DTPO);
            });
        }

        //public async Task<IEnumerable<ScActsDCPub_Result>> sc_ActsDCPubAsync(Guid UserID)
        //{
        //    return await Task.Run(() =>
        //    {
        //        return NMSServer.sc_ActsDCPub(UserID);
        //    });
        //}

        public async Task<IEnumerable<scActsByStatus_Result>> sc_ActsByStatusAsync(Guid UserID, DateTime DTS, DateTime DTPO, int StatusID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.sc_ActsByStatus(UserID, DTS, DTPO, StatusID);
            });
        }

        public async Task<IEnumerable<scCompleteList_Result>> sc_CompleteListAsync(Guid ProdID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.sc_CompleteList(ProdID);
            });
        }

        public async Task<IEnumerable<scDefectDicList_Result>> sc_DefectDicListAsync(Guid ProdID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.sc_DefectDicList(ProdID);
            });
        }

        public async Task<IEnumerable<scActStatusChange_Result>> sc_ActStatusChangeAsync(long ActID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.sc_ActStatusChange(ActID);
            });
        }

        public async Task sc_ActDel(long ActID)
        {
            await Task.Run(() =>
            {
                NMSServer.sc_ActDel(ActID);
            });
        }

        public async Task<IEnumerable<scActActuals_Result>> sc_ActActuals(Guid UserID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.sc_ActActuals(UserID).OrderBy(x => x.ActID);
            });
        }

        #endregion SERVICE_CENTER

        #region AZURE

        //public async Task<IEnumerable<AzMsgGroupList1_Result>> Az_MsgGroupListAsync(Guid UserID)
        //{
        //    return await Task.Run(() =>
        //    {
        //        return NMSServer.az_MsgGroupList(UserID);
        //    });
        //}

        public async Task<IEnumerable<AzMsgComList1_Result>> Az_MsgComListAsync(long MsgID, Guid UserID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.az_MsgComList(MsgID, UserID);
            });
        }

        public async Task Az_MsgComActionAsync(Guid CommentID, Guid ParCommentID, bool IsOn, long MsgID, Guid UserID, Guid ToUserID, string Comment)
        {
            await Task.Run(() =>
            {
                NMSServer.az_MsgComAction(CommentID, ParCommentID, IsOn, MsgID, UserID, ToUserID, Comment);
            });
        }

        public async Task<AzMsgGroupRow_Result> Az_MsgGroupRowAsync(long GrID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.az_MsgGroupRow(GrID);
            });
        }

        public async Task Az_MsgGroupActionAsync(long GrID, string GrName, string Comment, int? TargetLevelID, string BackColor, string FontColor, int BlockSize)
        {
            await Task.Run(() =>
            {
                NMSServer.az_MsgGroupAction(GrID, GrName, Comment, TargetLevelID, BackColor, FontColor, BlockSize);
            });
        }

        public async Task Az_MsgCommentReadAdded(long GrID, Guid CommentID, Guid UserID)
        {
            await Task.Run(() =>
            {
                NMSServer.az_MsgCommentReadAdded(GrID, CommentID, UserID);
            });
        }

        #endregion AZURE

        #region FILES

        public bool UploadFile(byte[] File, string Path)
        {
            bool res = false;
            try
            {
                using (FileStream stream = new FileStream("file.mp4", FileMode.Create))
                    stream.Write(File, 0, (int)File.Length);
            }
            catch { res = false; }

            return res;
        }

        public byte[] DownloadFile(string Path)
        {
            byte[] res = null;
            try
            {
                using (FileStream stream = new FileStream(Path, FileMode.Open))
                    stream.Read(res, 0, (int)stream.Length);
            }
            catch { }

            return res;
        }

        public string UploadFileFtp(byte[] FileContent, string FileAddress, string Login, string Pass)
        {
            string res = "";
            try
            {
                FtpWebRequest ftp;
                ftp = (FtpWebRequest)FtpWebRequest.Create(new Uri(FileAddress));
                ftp.Credentials = new NetworkCredential(Login, Pass);
                ftp.KeepAlive = false;
                ftp.UseBinary = true;
                ftp.Method = WebRequestMethods.Ftp.UploadFile;
                ftp.ContentLength = FileContent.Length;
                Stream stream = ftp.GetRequestStream();
                stream.Write(FileContent, 0, (int)FileContent.Length);
                stream.Close();
            }
            catch (Exception ex) { res = ex.Message; }

            return res + " -- " + FileContent.Length.ToString();
        }

        public byte[] DowloadFileFtp(string Ftp, string FileName, string FtpLogin, string FtpPass)
        {
            byte[] res;

            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(Ftp);
            request.Method = WebRequestMethods.Ftp.DownloadFile;
            request.Credentials = new NetworkCredential(FtpLogin, FtpPass);

            FtpWebResponse response = (FtpWebResponse)request.GetResponse();

            Stream reader = response.GetResponseStream();
            res = new byte[reader.Length];
            reader.Read(res, 0, res.Length);
            reader.Close();

            return res;
        }

        #endregion FILES

        #region STAT

        public List<StatClientQuests_Result> Stat_ClientQuests(DateTime DTS, DateTime DTPO, Guid UserID)
        {
            return NMSServer.Stat_ClientQuests(DTS, DTPO, UserID).ToList();
        }

        public async Task<List<StatClientQuests_Result>> Stat_ClientQuestsAsync(DateTime DTS, DateTime DTPO, Guid UserID)
        {
            return await Task.Factory.StartNew(() =>
            {
                return Stat_ClientQuests(DTS, DTPO, UserID).ToList();
            });
        }

        public List<StatBySubject21_Result> Stat_BySubject(DateTime DTS, DateTime DTPO, Guid UserID, int K)
        {
                return NMSServer.Stat_BySubject(DTS, DTPO, UserID, K).ToList();
        }

        public async Task<List<StatBySubject21_Result>> Stat_BySubjectAsync(DateTime DTS, DateTime DTPO, Guid UserID, int K)
        {
            return await Task.Run(() =>
            {
                NMSServiceClient server = new NMSServiceClient();
                server.InnerChannel.OperationTimeout = TimeSpan.FromMinutes(10);
                return server.Stat_BySubject(DTS, DTPO, UserID, K).ToList();
            });
        }

        public List<StatRates3_Result> Stat_Rates3(Guid UserID, DateTime DTS, DateTime DTPO)
        {
            return NMSServer.Stat_Rates3(UserID, DTS, DTPO).ToList();
        }

        public async Task<List<StatRates3_Result>> Stat_Rates3Async(Guid UserID, DateTime DTS, DateTime DTPO)
        {
            return await Task.Run(() =>
            {
                NMSServiceClient server = new NMSServiceClient();
                server.InnerChannel.OperationTimeout = TimeSpan.FromMinutes(100);
                return server.Stat_Rates3(UserID, DTS, DTPO).ToList();
            });
        }

        public async Task<List<StatRates2_Result>> Stat_RatesAsync(DateTime DTS, DateTime DTPO, Guid UserID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Stat_Rates2(DTS, DTPO, UserID).ToList();
            });
        }

        public async Task<List<QRateResults1_Result>> Q_RateResultsAsync(DateTime DTS, DateTime DTPO, Guid UserID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Q_RateResults1(UserID, DTS, DTPO).ToList();
            });
        }

        public async Task<List<StatCallsDC_Result>> Stat_CallsDC(DateTime DTS, DateTime DTPO, Guid UserID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Stat_CallsDC(DTS, DTPO, UserID).ToList();
            });
        }

        public async Task<List<StatKnow1_Result>> Stat_Know(DateTime DTS, DateTime DTPO, Guid UserID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Stat_Know1(DTS, DTPO, UserID).ToList();
            });
        }

        public async Task<List<StatKnowAdvancedPublic_Result>> Stat_KnowAdvancedPublicAsync(DateTime ClientAddStart, DateTime ClientAddEnd,
            int ClientVisitsStart, DateTime ClientBuyStart, DateTime ClientBuyEnd, Guid UserID)
        {
            return await Task.Factory.StartNew(() =>
            {
                return NMSServer.Stat_KnowAdvancedPublic(
                    ClientAddStart: ClientAddStart,
                    ClientAddEnd: ClientAddEnd,
                    ClientVisitsStart: ClientVisitsStart,
                    ClientBuyStart: ClientBuyStart,
                    ClientBuyEnd: ClientBuyEnd,
                    UserID: UserID).ToList();
            });
        }

        public List<StatKnowAdvancedPublic_Result> Stat_KnowAdvancedPublic(DateTime ClientAddStart, DateTime ClientAddEnd,
            int ClientVisitsStart, DateTime ClientBuyStart, DateTime ClientBuyEnd, Guid UserID)
        {
                return NMSServer.Stat_KnowAdvancedPublic(
                    ClientAddStart: ClientAddStart,
                    ClientAddEnd: ClientAddEnd,
                    ClientVisitsStart: ClientVisitsStart,
                    ClientBuyStart: ClientBuyStart,
                    ClientBuyEnd: ClientBuyEnd,
                    UserID: UserID).ToList();
        }

        public async Task<List<StatCallsUsers_Result>> Stat_CallsUsers(DateTime DTS, DateTime DTPO, Guid UserID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Stat_CallsUsers(DTS, DTPO, UserID).ToList();
            });
        }

        public async Task<List<StatByDC1_Result>> Stat_ByDC(DateTime DTS, DateTime DTPO, Guid DirID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Stat_ByDC(DTS, DTPO, DirID).ToList();
            });
        }

        public async Task<List<StatAddedByDC_Result>> Stat_AddedByDC(DateTime DTS, DateTime DTPO, Guid DirID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Stat_AddedByDC(DTS, DTPO, DirID).ToList();
            });
        }

        public async Task<List<StatRates1_Result>> Stat_Rates1Async(DateTime DTS, DateTime DTPO, Guid UserID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Stat_Rates1(DTS, DTPO, UserID).ToList();
            });
        }

        public async Task<IEnumerable<StatUserVisits_Result>> Stat_UserVisits(Guid UserID, DateTime DTS, DateTime DTPO)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Stat_UserVisits(UserID, DTS, DTPO);
            });
        }

        public async Task<IEnumerable<UsersGrafByUser_Result>> Users_GrafByUser(Guid UserID, DateTime DTS, DateTime DTPO)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Users_GrafByUser(UserID, DTS, DTPO);
            });
        }

        public async Task<IEnumerable<StatLostClients2_Result>> Stat_LostClients(DateTime DTS, DateTime DTPO, Guid UserID)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Stat_LostClients(DTS, DTPO, UserID);
            });
        }

        public async Task<IEnumerable<ProdToDemoByUser_Result>> Prod_ToDemoByUserAsync(Guid UserID, DateTime DTS, DateTime DTPO)
        {
            return await Task.Run(() =>
            {
                return NMSServer.Prod_ToDemoByUser(UserID, DTS, DTPO);
            });
        }
        #endregion STAT

    }
}
