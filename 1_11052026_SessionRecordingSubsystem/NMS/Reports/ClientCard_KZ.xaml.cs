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
    public partial class ClientCard_KZ : Window
    {
        public ClientCard_KZ()
        {
            InitializeComponent();
            printDoc = new System.Drawing.Printing.PrintDocument();
            ///printDoc.PrintPage += new EventHandler<PrintPageEventArgs>(printDoc_PrintPage);
        }

        public Guid ClientID;

        string getLabelAge(int? age)
        {
            if (age == null) return "";
            if (age == 0) return "";
            if (age.ToString().Length > 1)
            {
                int lastTwoDigits = int.Parse(age.ToString().Substring(age.ToString().Length - 2, 2));
                if (lastTwoDigits > 10 && lastTwoDigits < 15)
                    return " ЛЕТ";
            };
            int lastDigit = int.Parse(age.ToString().Substring(age.ToString().Length - 1, 1));
            if (lastDigit == 1) return " ГОД";
            else if (lastDigit > 1 && lastDigit < 5) return " ГОДА";
            return " ЛЕТ";
        }

        string GetConstraints(string constr)
        {
            if (string.IsNullOrEmpty(constr)) return "";
            if (constr.IndexOf('|') < 0) return constr;
            string resConstraints = "";
            List<string> constraints = constr.Split('|').ToList();
            if (constraints[constraints.Count - 1] == "") constraints.RemoveAt(constraints.Count - 1);
            for (int i = 0; i < constraints.Count; i++)
            {
                string constraint = constraints[i];
                if (constraint.ToUpper() != constraint)
                {
                    string[] words = constraint.Trim().Split(' ');
                    foreach (var word in words)
                    {
                        resConstraints += word.Trim().Substring(0, 1).ToUpper();
                    }
                }
                else
                {
                    resConstraints += constraint;
                }
                if (i != constraints.Count - 1) resConstraints += "; ";
            }
            return resConstraints;
        }

        async void LoadCard()
        {
            ClientCard1v2_Result resQuery = await new db.ClientsFunc().Client_Card1v2Async(ClientID, G.UserID);
            string[] FIO;
            string clientName = resQuery.ClientName.ToUpper();
            if (clientName.IndexOf(' ') != -1)
                FIO = clientName.Split(' ');
            else
                FIO = new string[] { clientName };
            ClientCard1v2_Result_Ext res = new ClientCard1v2_Result_Ext
            {
                AdressOrg = resQuery.AdressOrg,
                Age = resQuery.Age,
                ClientID = resQuery.ClientID,
                ClientName = resQuery.ClientName,
                ClientNum = resQuery.ClientNum,
                Constr = GetConstraints(resQuery.Constr),
                DateReg = resQuery.DateReg,
                Day1 = resQuery.Day1,
                Day2 = resQuery.Day2,
                Day3 = resQuery.Day3,
                Day4 = resQuery.Day4,
                Day5 = resQuery.Day5,
                Day6 = resQuery.Day6,
                Day7 = resQuery.Day7,
                DayEnd = resQuery.DayEnd,
                DayStart = resQuery.DayStart,
                DirID = resQuery.DirID,
                DTBirth = resQuery.DTBirth,
                ExtensionData = resQuery.ExtensionData,
                Params = resQuery.Params,
                Phones = resQuery.Phones,
                Points = resQuery.Points,
                SeansCount = resQuery.SeansCount,
                SeansDur = resQuery.SeansDur,
                SiteOrg = resQuery.SiteOrg,
                TelOrg = resQuery.TelOrg,
                FirstName = FIO.Length > 1 ? FIO[1] : "",
                FatherName = FIO.Length > 2 ? FIO[2] : "",
                LastName = FIO.Length > 0 ? FIO[0] : "",
                LabelAge = getLabelAge(resQuery.Age),
                Symptoms = (await new db.ClientsFunc().Client_SimpAsync(ClientID)).ToList(),
                SymptomsStr = String.Join(", ", (await new db.ClientsFunc().Client_SimpAsync(ClientID)).Select(x => x.Text)).ToUpper().Replace("\n", " ").Replace(",", ", ").Replace(",  ", ", ")
            };

            CardPage1.DataContext = res;

            int s = res.ClientName.IndexOf(' ');
            if (s == -1)
            {
                res.ClientName += "  ";
                s = res.ClientName.IndexOf(' ');
            }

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
            this.Barcode2.Source = this.Barcode.Source;
            //this.QRCode.Source = NMS.SpecialTools.Barcode.GererateBarcode.getQRCodeImageSource(code, 85);

            if (res.DayStart != null)
            {
                string[] dStart = res.DayStart.Value.ToString().Split(':');
            }
            if (res.DayEnd != null)
            {
                string[] dEnd = res.DayEnd.Value.ToString().Split(':');
            }
        }

        private void RepoClientCard_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCard();
        }

        private void HB_Page2_Click(object sender, RoutedEventArgs e)
        {
            Reports.ClientCard2 Page2 = new ClientCard2();
            Page2.ClientID = ClientID;
            Page2.Show();
            Close();
        }

        System.Drawing.Printing.PrintDocument printDoc;
        void printDoc_PrintPage(object sender)
        {
            Grid NewGR = new Grid();
            NewGR = (Grid)this.CardPage1;
        }

        private void HB_Print_Click(object sender, RoutedEventArgs e)
        {
            Grid NewGR = new Grid();
            if ((String)((Button)sender).Tag == "first")
                NewGR = (Grid)this.Grid_ClientFIO;
            else if ((String)((Button)sender).Tag == "second")
                NewGR = (Grid)this.Grid_ClientInfo;
            else
                NewGR = (Grid)this.CardPage1;

            PrintDialog pd = new PrintDialog();
            pd.PrintVisual(NewGR, "Карта клиента");
        }

    }

    public class ClientCard1v2_Result_Ext : ClientCard1v2_Result
    {
        private string firstName;
        private string fatherName;
        private string lastName;
        private string labelAge;
        private string symptomsStr;
        private List<ClientSimp_Result> symptoms;

        public string LastName { get => lastName; set => lastName = value; }
        public string FatherName { get => fatherName; set => fatherName = value; }
        public string FirstName { get => firstName; set => firstName = value; }
        public string LabelAge { get => labelAge; set => labelAge = value; }
        public string SymptomsStr { get => symptomsStr; set => symptomsStr = value; }
        public List<ClientSimp_Result> Symptoms { get => symptoms; set => symptoms = value; }
    }
}
