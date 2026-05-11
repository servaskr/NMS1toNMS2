using NMS.NMS_Service;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace NMS.Reports
{
    /// <summary>
    /// Логика взаимодействия для HelpViewer.xaml
    /// </summary>
    public partial class HelpViewer : Window
    {
        private static HelpViewer winHelpViewer;
        private object _parentWin;
        private double _targetPositionLeft, _targetPositionTop, _targetWinHeight;
        private const double _targetWintWidth = 800;
        private List<long> _listPartID;
        private bool _enableNavigatePageButtons;
        private int _curNumPage = 0;

        private HelpViewer()
        {
            Owner = MainWindow._main;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            InitializeComponent();
        }

        public async static void GetHelpViewer(object parentWin, List<long> listPartID = null)
        {
            // если окно уже существует, то будем делать что-то только в случае изменения контента
            if (winHelpViewer != null)
            {
                if (listPartID == null && winHelpViewer._listPartID == null) return;
                if (listPartID != null && winHelpViewer._listPartID != null)
                    if (EqualsListPartID(listPartID, winHelpViewer._listPartID)) return;
            }

            // отказ, если неопознанный родитель
            if (parentWin.GetType().BaseType.Name != "UserControl" &&
                parentWin.GetType().BaseType.Name != "Window")
                return;

            // выгрузить подвязанные к событиям действия
            if (winHelpViewer != null)
            {
                if (winHelpViewer._parentWin.GetType().BaseType.Name == "UserControl")
                    ((UserControl)winHelpViewer._parentWin).Unloaded -= HelpViewer_UnloadedParent;
                else if (winHelpViewer._parentWin.GetType().BaseType.Name == "Window")
                    ((Window)winHelpViewer._parentWin).Unloaded -= HelpViewer_UnloadedParent;
            }

            // привязать действия к событиям
            if (parentWin.GetType().BaseType.Name == "UserControl")
                ((UserControl)parentWin).Unloaded += HelpViewer_UnloadedParent;
            else if (parentWin.GetType().BaseType.Name == "Window")
                ((Window)parentWin).Unloaded += HelpViewer_UnloadedParent;

            bool newWin = false;
            if (winHelpViewer == null)
            {
                winHelpViewer = new HelpViewer();
                newWin = true;
            }

            winHelpViewer._parentWin = parentWin;
            winHelpViewer._listPartID = listPartID;
            winHelpViewer.InitializeNavigatePageButtons();

            if (newWin) winHelpViewer.Show();
            else await winHelpViewer.LoadHelpPage();
        }

        private static bool EqualsListPartID(List<long> list1, List<long> list2)
        {
            if (list1 == null && list2 == null) return true;
            if (list1 == null && list2 != null) return false;
            if (list1 != null && list2 == null) return false;
            if (list1.Count() != list2.Count()) return false;
            for (int i = 0; i < list1.Count(); i++)
            {
                if (list1[i] != list2[i]) return false;
            }
            return true;
        }

        private static void HelpViewer_UnloadedParent(object sender, RoutedEventArgs e)
        {
            DelHelpViewer();
        }

        public static void DelHelpViewer()
        {
            if (winHelpViewer == null) return;
            winHelpViewer.ShowWindowCloseAnimation();
        }

        private void WinHelpViewer_Loaded(object sender, RoutedEventArgs e)
        {
            InitTargetsForAnimation();
            ShowWindowMoveAnimation();
        }

        private void InitTargetsForAnimation()
        {
            //Left -= (Left - MainWindow._main.Left) / 2;
            Top += Top - MainWindow._main.Top - 15;

            _targetPositionLeft = 20; _targetPositionTop = 12;
            if (MainWindow._main.WindowState != WindowState.Maximized)
            {
                _targetPositionLeft += MainWindow._main.Left;
                _targetPositionTop += MainWindow._main.Top;
            };

            _targetWinHeight = MainWindow._main.ActualHeight - 50;
        }

        private void InitializeNavigatePageButtons()
        {
            _curNumPage = 0; // при инициализации навигации сбрасываем номер текущей страницы
            if (_listPartID.Count() > 1) _enableNavigatePageButtons = true;
            else _enableNavigatePageButtons = false;
        }

        #region animation
        private void ShowSideAnimation(double startLengthSide = 215.0, double endLengthSide = 800.0, string nameSide = "Width")
        {
            EasingDoubleKeyFrame frame1 = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 0)),
                Value = startLengthSide,
            };
            EasingDoubleKeyFrame frame2 = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 1)),
                Value = endLengthSide,
            };
            DoubleAnimationUsingKeyFrames doubleAnimation = new DoubleAnimationUsingKeyFrames();
            doubleAnimation.KeyFrames.Add(frame1);
            doubleAnimation.KeyFrames.Add(frame2);
            doubleAnimation.FillBehavior = FillBehavior.Stop;

            Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath(string.Format("(FrameworkElement.{0})",nameSide)));
            Storyboard.SetTarget(doubleAnimation, WinHelpViewer);
            Storyboard animation = new Storyboard();

            if (nameSide == "Width")
            {
                if (endLengthSide > startLengthSide)
                    animation.Completed += (object sender, EventArgs e) => ShowSideAnimation(28, 450, "Height");
                else
                    animation.Completed += (object sender, EventArgs e) => WinHelpViewer.Close();
            }
            else if (nameSide == "Height")
                if (endLengthSide < startLengthSide)
                    animation.Completed += (object sender, EventArgs e) => ShowSideAnimation(800, 0, "Width");

            animation.AutoReverse = false;
            animation.Children.Add(doubleAnimation);
            animation.Begin();
        }

        private void ShowWindowOpenAnimationBig()
        {
            EasingDoubleKeyFrame frameWidth = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 10)),
                Value = 800,
            };

            EasingDoubleKeyFrame frameHeight = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 10)),
                Value = 500,
            };

            DoubleAnimationUsingKeyFrames doubleAnimationWidth = new DoubleAnimationUsingKeyFrames();
            doubleAnimationWidth.KeyFrames.Add(frameWidth);
            doubleAnimationWidth.FillBehavior = FillBehavior.HoldEnd;

            DoubleAnimationUsingKeyFrames doubleAnimationHeight = new DoubleAnimationUsingKeyFrames();
            doubleAnimationHeight.KeyFrames.Add(frameHeight);
            doubleAnimationHeight.FillBehavior = FillBehavior.HoldEnd;

            Storyboard.SetTargetProperty(doubleAnimationWidth, new PropertyPath("(FrameworkElement.Width)"));
            Storyboard.SetTarget(doubleAnimationWidth, WinHelpViewer);
            Storyboard.SetTargetProperty(doubleAnimationHeight, new PropertyPath("(FrameworkElement.Height)"));
            Storyboard.SetTarget(doubleAnimationHeight, WinHelpViewer);

            Storyboard animation = new Storyboard();
            animation.AutoReverse = false;
            animation.Children.Add(doubleAnimationWidth);
            animation.Children.Add(doubleAnimationHeight);
            animation.Begin();
        }

        private void ShowWindowCloseAnimation()
        {
            EasingDoubleKeyFrame frameHeight = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 0, 0, 800)),
                Value = 0,
            };

            DoubleAnimationUsingKeyFrames doubleAnimationHeight = new DoubleAnimationUsingKeyFrames();
            doubleAnimationHeight.KeyFrames.Add(frameHeight);
            doubleAnimationHeight.FillBehavior = FillBehavior.HoldEnd;

            Storyboard.SetTargetProperty(doubleAnimationHeight, new PropertyPath("(FrameworkElement.Height)"));
            Storyboard.SetTarget(doubleAnimationHeight, winHelpViewer);

            Storyboard animation = new Storyboard();
            animation.AutoReverse = false;
            animation.Children.Add(doubleAnimationHeight);
            animation.Completed += (object sender, EventArgs e) => { if (winHelpViewer != null) { winHelpViewer.Close(); winHelpViewer = null; }};
            animation.Begin();
        }

        private void ShowWindowOpenAnimation()
        {
            EasingDoubleKeyFrame frameHeight = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 1)),
                //Value = 500,
                Value = _targetWinHeight,
            };

            DoubleAnimationUsingKeyFrames doubleAnimationHeight = new DoubleAnimationUsingKeyFrames();
            doubleAnimationHeight.KeyFrames.Add(frameHeight);
            doubleAnimationHeight.FillBehavior = FillBehavior.HoldEnd;

            Storyboard.SetTargetProperty(doubleAnimationHeight, new PropertyPath("(FrameworkElement.Height)"));
            Storyboard.SetTarget(doubleAnimationHeight, winHelpViewer);

            Storyboard animation = new Storyboard();
            animation.AutoReverse = false;
            animation.Children.Add(doubleAnimationHeight);
            animation.Begin();
        }

        private void ShowWindowMoveAnimation()
        {
            EasingDoubleKeyFrame frameLeft = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 1)),
                Value = _targetPositionLeft,
            };
            EasingDoubleKeyFrame frameTop = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 1)),
                Value = _targetPositionTop,
            };
            EasingDoubleKeyFrame frameWidth = new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 1)),
                Value = _targetWintWidth,
            };

            DoubleAnimationUsingKeyFrames doubleAnimationLeft = new DoubleAnimationUsingKeyFrames();
            doubleAnimationLeft.KeyFrames.Add(frameLeft);
            doubleAnimationLeft.FillBehavior = FillBehavior.HoldEnd;

            DoubleAnimationUsingKeyFrames doubleAnimationTop = new DoubleAnimationUsingKeyFrames();
            doubleAnimationTop.KeyFrames.Add(frameTop);
            doubleAnimationTop.FillBehavior = FillBehavior.HoldEnd;

            DoubleAnimationUsingKeyFrames doubleAnimationWidth = new DoubleAnimationUsingKeyFrames();
            doubleAnimationWidth.KeyFrames.Add(frameWidth);
            doubleAnimationWidth.FillBehavior = FillBehavior.HoldEnd;

            Storyboard.SetTargetProperty(doubleAnimationLeft, new PropertyPath("(Window.Left)"));
            Storyboard.SetTarget(doubleAnimationLeft, WinHelpViewer);
            Storyboard.SetTargetProperty(doubleAnimationTop, new PropertyPath("(Window.Top)"));
            Storyboard.SetTarget(doubleAnimationTop, WinHelpViewer);
            Storyboard.SetTargetProperty(doubleAnimationWidth, new PropertyPath("(Window.Width)"));
            Storyboard.SetTarget(doubleAnimationWidth, WinHelpViewer);

            Storyboard animation = new Storyboard();
            animation.AutoReverse = false;
            animation.Children.Add(doubleAnimationLeft);
            animation.Children.Add(doubleAnimationTop);
            animation.Children.Add(doubleAnimationWidth);
            animation.Completed += (object sender, EventArgs e) => LoadHelpPage();
            animation.Begin();
        }

        private Storyboard ShowRunMessageAnimation()
        {
            TB_Message.Visibility = Visibility.Visible;
            SplineThicknessKeyFrame frame1 = new SplineThicknessKeyFrame()
            {
                
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 0)),
                Value = new Thickness(10, 0, 0, 0),
            };
            SplineThicknessKeyFrame frame2 = new SplineThicknessKeyFrame()
            {

                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 2)),
                Value = new Thickness(430, 0, 0, 0),
            };
            ThicknessAnimationUsingKeyFrames thicknessAnimationMess = new ThicknessAnimationUsingKeyFrames();
            thicknessAnimationMess.KeyFrames.Add(frame1);
            thicknessAnimationMess.KeyFrames.Add(frame2);
            thicknessAnimationMess.FillBehavior = FillBehavior.Stop;

            Storyboard.SetTargetProperty(thicknessAnimationMess, new PropertyPath("(Margin)"));
            Storyboard.SetTarget(thicknessAnimationMess, TB_Message);

            Storyboard animation = new Storyboard();
            animation.AutoReverse = true;
            animation.Children.Add(thicknessAnimationMess);
            animation.Completed += (object sender, EventArgs e) => TB_Message.Visibility = Visibility.Collapsed;
            return animation;
        }

        private Storyboard _animationMessage;
        private void CreateMessageAnimation()
        {
            EasingColorKeyFrame frame1 = new EasingColorKeyFrame()
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 0)),
                Value = ((SolidColorBrush)Application.Current.Resources["AppMenuBackGround"]).Color,
            };
            EasingColorKeyFrame frame2 = new EasingColorKeyFrame()
            {
                KeyTime = KeyTime.FromTimeSpan(new TimeSpan(0, 0, 1)),
                Value = Colors.Transparent,
            };

            ColorAnimationUsingKeyFrames colorAnimation = new ColorAnimationUsingKeyFrames();
            colorAnimation.KeyFrames.Add(frame1);
            colorAnimation.KeyFrames.Add(frame2);
            colorAnimation.FillBehavior = FillBehavior.Stop;

            Storyboard.SetTargetProperty(colorAnimation, new PropertyPath("(TextBlock.Foreground).(SolidColorBrush.Color)"));
            Storyboard.SetTarget(colorAnimation, TB_Message);

            _animationMessage = new Storyboard();
            //_animationMessage.Duration = TimeSpan.FromSeconds(2);
            //_animationMessage.SpeedRatio = 0.5;
            //_animationMessage.Completed += (object sender, EventArgs e) => TB_Message.Visibility = Visibility.Collapsed;
            _animationMessage.AutoReverse = true;
            _animationMessage.RepeatBehavior = RepeatBehavior.Forever;
            _animationMessage.Children.Add(colorAnimation);
        }

        private void StartShowAnimationMessage()
        {
            CreateMessageAnimation();
            if (_animationMessage != null)
            {
                TB_Message.Visibility = Visibility.Visible;
                _animationMessage.Begin();
            }
        }

        private void StopShowAnimationMessage()
        {
            TB_Message.Visibility = Visibility.Collapsed;
            if (_animationMessage != null)
                _animationMessage.Remove();
        }
        #endregion animation

        private void CantGetHelpPage()
        {
            TB_Message.Text = ". . . отсутствует справка по этому разделу . . .";
            StartShowAnimationMessage();
        }

        private void VisibleCountPages()
        {
            TB_Message.Text = "страница " + (_curNumPage + 1).ToString() + " из " + _listPartID.Count();
            TB_Message.Visibility = Visibility.Visible;
        }

        async Task LoadHelpPage()
        {
            if (_listPartID == null || _listPartID.Count() == 0 || _curNumPage < 0 || _curNumPage > _listPartID.Count() - 1)
            {
                RT_Box.Document.Blocks.Clear();
                CantGetHelpPage();
                return;
            }
            long _pageID = _listPartID[_curNumPage];

            TB_Message.Text = ". . . загружаю раздел . . .";

            StartShowAnimationMessage();

            LibBookPartRow_Result _contentPage;

            try
            {
                _contentPage = await new NMSServiceClient().LibBookPartRowAsync(_pageID);
            }
            catch (System.ServiceModel.CommunicationException)
            {
                _contentPage = new LibBookPartRow_Result();
                NMS.Tools.Messenger.WindowMessage.Show("i");
            }

            if (_contentPage.Content != null && _contentPage.Content.Length > 0)
            {
                TextRange range = new TextRange(RT_Box.Document.ContentStart, RT_Box.Document.ContentEnd);

                using (MemoryStream stream = new MemoryStream())
                {
                    await stream.WriteAsync(_contentPage.Content, 0, +_contentPage.Content.Length);
                    //streamRes.Write(stream.GetBuffer(), 0, (int)stream.Length); // пример объединения содержимого stream
                    range.Load(stream, DataFormats.Rtf);
                }

                RT_Box.ScrollToHome();
                //RT_Box.Visibility = Visibility.Visible;

                StopShowAnimationMessage();

                if (ActualHeight != _targetWinHeight)
                    ShowWindowOpenAnimation();

                VisibleCountPages();
            }
            else
                RT_Box.Document.Blocks.Clear();
        }

        private async void BT_PreviousBlock_Click(object sender, RoutedEventArgs e)
        {
            _curNumPage--;
            if (_curNumPage < 0) _curNumPage = _listPartID.Count() - 1;
            await LoadHelpPage();
        }

        private async void BT_NextBlock_Click(object sender, RoutedEventArgs e)
        {
            _curNumPage++;
            if (_curNumPage == _listPartID.Count()) _curNumPage = 0;
            await LoadHelpPage();
        }

        private void WinHelpViewer_MouseEnter(object sender, MouseEventArgs e)
        {
            if (_enableNavigatePageButtons)
            {
                BT_NextBlock.Visibility = Visibility.Visible;
                BT_PreviousBlock.Visibility = Visibility.Visible;
            }
            else
            {
                BT_NextBlock.Visibility = Visibility.Hidden;
                BT_PreviousBlock.Visibility = Visibility.Hidden;
            }
        }

        private void WinHelpViewer_MouseLeave(object sender, MouseEventArgs e)
        {
            BT_NextBlock.Visibility = Visibility.Hidden;
            BT_PreviousBlock.Visibility = Visibility.Hidden;
        }

        private void WinHelpViewer_MouseDown(object sender, MouseButtonEventArgs e)
        {
            DragMove();
        }

        private void BT_Close_Click(object sender, RoutedEventArgs e)
        {
            ShowWindowCloseAnimation();
        }
    }
}
