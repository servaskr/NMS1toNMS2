using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace NMS.Tools.Messenger
{
    public static class WindowMessage
    {
        private static Window window;
        private static DispatcherTimer windowDisplayTimer;
        private const int MAX_REMIND_TIMER_VALUE = 60;
        private const int MIN_REMIND_TIMER_VALUE = 5;
        private static TextBox textBoxOfCountChange;

        private static string GetTextMassage(string v)
        {
            switch (v)
            {
                case "i": return "возможно есть проблемы с интернет-соединением . . .";
                default: return v.Trim();
                //default: return "всё работает нормально!";
            }
        }

        /// <summary>
        /// if has remind timer start button (hasTimerStartButton = true) not initialize window display timer.
        /// </summary>
        /// <param name="view">text</param>
        /// <param name="strColor">text color</param>
        /// <param name="hasRemindTimer">has remind timer start button</param>
        public static void Show(string view, string strColor = "red", bool hasRemindTimer = false)
        {
            try // на случай непредвиденных ошибок (например: обращение к объектам WPF из другого потока)
            {
                // text
                TextBlock textBlock = new TextBlock()
                {
                    Text = GetTextMassage(view),
                    FontStyle = (FontStyle)new FontStyleConverter().ConvertFromString("Italic"),
                    //FontWeight = (FontWeight)new FontWeightConverter().ConvertFromString("Bold"),
                    //TextDecorations = TextDecorations.Underline,
                    FontSize = 15,
                    Margin = new Thickness(10, 0, 10, 5),
                    Foreground = strColor == "green" ? System.Windows.Media.Brushes.Green : System.Windows.Media.Brushes.Red
                };
                Grid.SetColumn(textBlock, 0);

                // grid
                Grid mainGrid = new Grid()
                {
                    Name = "mainGrid"
                };

                mainGrid.RowDefinitions.Add(new RowDefinition { Height = (GridLength)new GridLengthConverter().ConvertFromString("Auto") });
                mainGrid.RowDefinitions.Add(new RowDefinition { Height = (GridLength)new GridLengthConverter().ConvertFromString("Auto") });
                mainGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = (GridLength)new GridLengthConverter().ConvertFromString("Auto") });
                mainGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = (GridLength)new GridLengthConverter().ConvertFromString("*") });
                mainGrid.Children.Add(textBlock);

                if (hasRemindTimer)
                {
                    mainGrid.Children.Add(GetRemindTimer());
                } else
                {
                    mainGrid.Children.Add(GetOKButton());
                }

                // window
                window = new Window
                {
                    Title = "NMS Message",
                    SizeToContent = SizeToContent.WidthAndHeight,
                    Owner = Application.Current.MainWindow,
                    Content = mainGrid,
                    ResizeMode = ResizeMode.NoResize,
                    Topmost = true,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };
                window.Closing += Window_Closing;
                if (!hasRemindTimer)
                {
                    InitializeWindowDisplayTimer();
                }
                window.ShowDialog();
                // принудительно освободить объекты
                windowDisplayTimer = null;
                window.Owner = null; window = null;
            }
            catch (Exception) {}
        }

        private static Button GetContinueButton(int columnNum = 0, int rowNum = 0)
        {
            // button
            Button buttonContinue = new Button()
            {
                Name = "BT_Continue",
                Content = "continue",
                Background = System.Windows.Media.Brushes.White,
                Width = 100,
                BorderThickness = new Thickness(1),
                Margin = new Thickness(10, 0, 10, 7),
                ToolTip = "продолжить"
            };
            buttonContinue.Click += ButtonContinue_Click;
            Grid.SetColumn(buttonContinue, columnNum);
            Grid.SetRow(buttonContinue, rowNum);
            return buttonContinue;
        }

        private static Button GetOKButton(int columnNum = 1, int rowNum = 0, double width = 100)
        {
            Button buttonOK = new Button()
            {
                Name = "BT_OK",
                Content = "OK",
                Background = System.Windows.Media.Brushes.White,
                Width = width,
                BorderThickness = new Thickness(1),
                Margin = new Thickness(10, 0, 10, 7),
                ToolTip = "O'key"
            };
            buttonOK.Click += ButtonContinue_Click;
            Grid.SetColumn(buttonOK, columnNum);
            Grid.SetRow(buttonOK, rowNum);
            return buttonOK;
        }

        #region remind_timer
        private static Grid GetCountChangeControl(int columnNum = 0, int rowNum = 1)
        {
            #region text_box
            textBoxOfCountChange = new TextBox
            {
                Name = "TB_CountChange",
                Text = 0.ToString(),
                FontSize = 13.5,
                FontWeight = FontWeights.SemiBold,
                FontStyle = FontStyles.Italic,
                //TextDecorations = TextDecorations.Underline,
                HorizontalContentAlignment = HorizontalAlignment.Center,
                VerticalContentAlignment = VerticalAlignment.Center,
                Foreground = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString("#FFC77E6B"),
                //Background = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString("#CCF0F8FF"),
                BorderThickness = new Thickness(0),
            };
            textBoxOfCountChange.PreviewTextInput += TB_CountChange_PreviewTextInput;
            textBoxOfCountChange.TextChanged += TB_CountChange_TextChanged;
            Grid.SetColumn(textBoxOfCountChange, 0);
            #endregion text_box

            #region arrow_up
            // arrow up trigger
            Trigger triggerOfArrowUp = new Trigger
            {
                Property = ListBoxItem.IsMouseOverProperty,
                Value = true,
            };
            triggerOfArrowUp.Setters.Add(new Setter(System.Windows.Shapes.Polygon.FillProperty, System.Windows.Media.Brushes.Gray));

            // arrow up style
            Style styleOfArrowUp = new Style(targetType: typeof(System.Windows.Shapes.Polygon));
            styleOfArrowUp.Setters.Add(new Setter(System.Windows.Shapes.Polygon.FillProperty, System.Windows.Media.Brushes.Gainsboro));
            styleOfArrowUp.Triggers.Add(triggerOfArrowUp);

            // arrow up template
            ControlTemplate controlTemplateOfArrowUp = new ControlTemplate(targetType: typeof(Button));
            FrameworkElementFactory elementFactoryOfArrowUp = new FrameworkElementFactory(type: typeof(System.Windows.Shapes.Polygon));
            elementFactoryOfArrowUp.SetValue(System.Windows.Shapes.Polygon.PointsProperty, new System.Windows.Media.PointCollection() { new Point(0, 10), new Point(5, 0), new Point(10, 10) });
            elementFactoryOfArrowUp.SetValue(System.Windows.Shapes.Polygon.StyleProperty, styleOfArrowUp);
            controlTemplateOfArrowUp.VisualTree = elementFactoryOfArrowUp;

            // arrow up button
            Button arrowUpButton = new Button
            {
                Name = "BT_ArrowUp",
                Width = 10,
                Height = 10,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Template = controlTemplateOfArrowUp,
            };
            arrowUpButton.Click += BT_ArrowUp_Click;
            Grid.SetColumn(arrowUpButton, 1);
            Grid.SetRow(arrowUpButton, 0);
            #endregion arrow_up

            #region arrow_down
            // arrow down trigger
            Trigger triggerOfArrowDown = new Trigger
            {
                Property = ListBoxItem.IsMouseOverProperty,
                Value = true,
            };
            triggerOfArrowDown.Setters.Add(new Setter(System.Windows.Shapes.Polygon.FillProperty, System.Windows.Media.Brushes.Gray));

            // arrow down style
            Style styleOfArrowDown = new Style(targetType: typeof(System.Windows.Shapes.Polygon));
            styleOfArrowDown.Setters.Add(new Setter(System.Windows.Shapes.Polygon.FillProperty, System.Windows.Media.Brushes.Gainsboro));
            styleOfArrowDown.Triggers.Add(triggerOfArrowDown);

            // arrow down template
            ControlTemplate controlTemplateOfArrowDown = new ControlTemplate(targetType: typeof(Button));
            FrameworkElementFactory elementFactoryOfArrowDown = new FrameworkElementFactory(type: typeof(System.Windows.Shapes.Polygon));
            elementFactoryOfArrowDown.SetValue(System.Windows.Shapes.Polygon.PointsProperty, new System.Windows.Media.PointCollection() { new Point(0, 0), new Point(5, 10), new Point(10, 0) });
            elementFactoryOfArrowDown.SetValue(System.Windows.Shapes.Polygon.StyleProperty, styleOfArrowDown);
            controlTemplateOfArrowDown.VisualTree = elementFactoryOfArrowDown;

            // arrow down button
            Button arrowDownButton = new Button
            {
                Name = "BT_ArrowDown",
                Width = 10,
                Height = 10,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Template = controlTemplateOfArrowDown,
            };
            arrowDownButton.Click += BT_ArrowDown_Click;
            Grid.SetColumn(arrowDownButton, 1);
            Grid.SetRow(arrowDownButton, 1);
            #endregion arrow_down

            Grid arrowsGrid = new Grid();
            arrowsGrid.RowDefinitions.Add(new RowDefinition { Height = (GridLength)new GridLengthConverter().ConvertFromString("12") });
            arrowsGrid.RowDefinitions.Add(new RowDefinition { Height = (GridLength)new GridLengthConverter().ConvertFromString("12") });
            arrowsGrid.Children.Add(arrowUpButton);
            arrowsGrid.Children.Add(arrowDownButton);
            Grid.SetColumn(arrowsGrid, 1);

            Grid mainGridOfCountChange = new Grid()
            {
                Height = 22,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 7),
            };
            mainGridOfCountChange.ColumnDefinitions.Add(new ColumnDefinition { Width = (GridLength)new GridLengthConverter().ConvertFromString("*") });
            mainGridOfCountChange.ColumnDefinitions.Add(new ColumnDefinition { Width = (GridLength)new GridLengthConverter().ConvertFromString("18") });
            mainGridOfCountChange.Children.Add(textBoxOfCountChange);
            mainGridOfCountChange.Children.Add(arrowsGrid);
            Grid.SetColumn(mainGridOfCountChange, columnNum);
            Grid.SetRow(mainGridOfCountChange, rowNum);

            return mainGridOfCountChange;
        }

        private static void BT_ArrowUp_Click(object sender, RoutedEventArgs e)
        {
            int newCount = MAX_REMIND_TIMER_VALUE;
            if (int.TryParse(textBoxOfCountChange.Text, out int count))
            {
                newCount = count < MAX_REMIND_TIMER_VALUE ? count + 1 : count;
            }
            textBoxOfCountChange.Text = String.Format("{0}", newCount);
        }

        private static void BT_ArrowDown_Click(object sender, RoutedEventArgs e)
        {
            int newCount = MIN_REMIND_TIMER_VALUE;
            if (int.TryParse(textBoxOfCountChange.Text, out int count))
            {
                if (count > MIN_REMIND_TIMER_VALUE)
                {
                    newCount = count - 1;
                }
            }
            textBoxOfCountChange.Text = String.Format("{0}", newCount);
        }

        private static void TB_CountChange_TextChanged(object sender, TextChangedEventArgs e)
        {
            string curStr = textBoxOfCountChange.Text;
            int result = MIN_REMIND_TIMER_VALUE;
            if (!int.TryParse(curStr, out result))
            {
                curStr = curStr.Replace(".", "").Replace(",", "");
                int.TryParse(curStr, out result);
            }
            if (result < MIN_REMIND_TIMER_VALUE) result = MIN_REMIND_TIMER_VALUE;
            else if (result > MAX_REMIND_TIMER_VALUE) result = MAX_REMIND_TIMER_VALUE;
            textBoxOfCountChange.Text = String.Format("{0}", result);
        }

        private static void TB_CountChange_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[0-9]");
            e.Handled = !regex.IsMatch(e.Text);
        }

        private static Button GetRemindButton(int columnNum = 0, int rowNum = 0)
        {
            Button remindTimerButton = new Button()
            {
                Name = "BT_Remind",
                Content = "НАПОМНИТЬ",
                Background = System.Windows.Media.Brushes.White,
                Width = 100,
                BorderThickness = new Thickness(1),
                Margin = new Thickness(10, 0, 10, 7),
                ToolTip = "отложить"
            };
            remindTimerButton.Click += ButtonContinue_Click;
            Grid.SetColumn(remindTimerButton, columnNum);
            Grid.SetRow(remindTimerButton, rowNum);

            return remindTimerButton;
        }

        private static Grid GetRemindTimer(int columnNum = 1, int rowNum = 0)
        {
            Grid remindTimerGrid = new Grid();
            remindTimerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = (GridLength)new GridLengthConverter().ConvertFromString("Auto") });
            remindTimerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = (GridLength)new GridLengthConverter().ConvertFromString("Auto") });
            remindTimerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = (GridLength)new GridLengthConverter().ConvertFromString("Auto") });
            remindTimerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = (GridLength)new GridLengthConverter().ConvertFromString("Auto") });
            remindTimerGrid.Children.Add(GetOKButton(columnNum: 0, width: 100));
            remindTimerGrid.Children.Add(GetRemindButton(columnNum: 2));
            remindTimerGrid.Children.Add(GetCountChangeControl(columnNum: 3));
            Grid.SetColumn(remindTimerGrid, columnNum);
            Grid.SetRow(remindTimerGrid, rowNum);
            return remindTimerGrid;
        }
        #endregion remind_timer

        private static void InitializeWindowDisplayTimer()
        {
            windowDisplayTimer = new DispatcherTimer
            {
                Interval = new TimeSpan(0, 0, 5)
            };
            windowDisplayTimer.Tick += new EventHandler(WindowDisplayTimer_Elapsed);
            windowDisplayTimer.Start();
        }

        private static void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (windowDisplayTimer != null) windowDisplayTimer.Stop();
        }

        private static void WindowDisplayTimer_Elapsed(object sender, EventArgs e)
        {
            if (window != null) window.Close();
        }

        private static void ButtonContinue_Click(object sender, RoutedEventArgs e)
        {
            if (window != null) window.Close();
        }
    }
}
