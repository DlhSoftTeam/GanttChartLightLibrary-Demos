using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using DlhSoft.Windows.Controls;
using DlhSoft.Windows.Data;

namespace Demos.WPF.CSharp.ScheduleChartDataGrid.CamperReservations
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DateTime month = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        private GanttChartItem selectedAppointment;
        private ScheduleChartItem selectedCamper;
        private bool updatingSelection;
        private DateTime originalStart, originalFinish;
        private ScheduleChartItem originalCamper;
        private GanttChartItem draggedAppointment;
        private string theme = "Generic-bright";

        public MainWindow()
        {
            InitializeComponent();
            ScheduleChartDataGrid.WorkingDayStart = ScheduleChartDataGrid.VisibleDayStart = TimeOfDay.MinValue;
            ScheduleChartDataGrid.WorkingDayFinish = ScheduleChartDataGrid.VisibleDayFinish = TimeOfDay.MaxValue;
            ScheduleChartDataGrid.WorkingWeekStart = ScheduleChartDataGrid.VisibleWeekStart = DayOfWeek.Sunday;
            ScheduleChartDataGrid.WorkingWeekFinish = ScheduleChartDataGrid.VisibleWeekFinish = DayOfWeek.Saturday;
            ScheduleChartDataGrid.GetScale(0).HeaderContentProvider = (start, finish) => start.ToString("MMMM yyyy", CultureInfo.GetCultureInfo("en-US"));
            ScheduleChartDataGrid.GetScale(1).HeaderContentProvider = (start, finish) => start.ToString("dd MMM");
            ScheduleChartDataGrid.GetScale(2).IntervalProvider = (start, finish) =>
            {
                var intervals = new List<ScaleInterval>();
                for (var date = start.Date; date < finish; date = date.AddHours(12))
                    intervals.Add(new ScaleInterval(date, date.AddHours(12)));
                return intervals;
            };
            ScheduleChartDataGrid.GetScale(2).HeaderContentProvider = (start, finish) => start.Hour == 0 ? "00–12" : "12–24";
            foreach (string name in new[] { "Sunny Explorer · 4 seats", "Coastal Cruiser · 3 seats", "Forest Retreat · 4 seats", "Mountain Escape · 4 seats", "Weekend Wanderer · 4 seats", "Family Voyager · 5 seats" })
                ScheduleChartDataGrid.Items.Add(new ScheduleChartItem { Content = name });
            AddAppointment(0, "Rossi family", 0, 2.5, "#36BE7C");
            AddAppointment(0, "Cleaning", 3, 4.5, "#347FD3");
            AddAppointment(1, "Lewis couple", 1.5, 2.5, "#36BE7C");
            AddAppointment(1, "Transfer", 2.5, 3.5, "#347FD3");
            AddAppointment(2, "Corporate tour", 0, 3.5, "#F2A313");
            AddAppointment(4, "Weekend rental", 0.5, 2.5, "#EF738E");
            AddAppointment(5, "Maintenance", 2, 5.5, "#8D98A4");
            ShowMonth();
            SelectAppointment(ScheduleChartDataGrid.Items[0], ScheduleChartDataGrid.Items[0].GanttChartItems[0]);
        }

        public MainWindow(string theme) : this()
        {
            this.theme = theme;
            ApplyTemplate();
        }
        public override void OnApplyTemplate()
        {
            if (theme != null && theme != "Default" && theme != "Aero")
            {
                var resources = new ResourceDictionary { Source = new Uri("/" + GetType().Assembly.GetName().Name + ";component/Themes/" + theme + ".xaml", UriKind.Relative) };
                ScheduleChartDataGrid.Resources.MergedDictionaries.Add(resources);
            }
            base.OnApplyTemplate();
        }
        private void AddAppointment(int camperIndex, string title, double start, double finish, string color)
        {
            var item = new GanttChartItem { Content = title, Start = month.AddDays(start), Finish = month.AddDays(finish) };
            SetColor(item, color);
            ScheduleChartDataGrid.Items[camperIndex].GanttChartItems.Add(item);
        }
        private static void SetColor(GanttChartItem item, string color)
        {
            var brush = (Brush)new BrushConverter().ConvertFromString(color);
            GanttChartView.SetStandardBarFill(item, brush);
            GanttChartView.SetStandardBarStroke(item, brush);
        }
        private void ShowMonth()
        {
            ScheduleChartDataGrid.SetTimelinePage(month, month.AddMonths(1));
            ScheduleChartDataGrid.DisplayedTime = month;
        }
        private void PreviousMonthButton_Click(object sender, RoutedEventArgs e) { month = month.AddMonths(-1); ShowMonth(); }
        private void NextMonthButton_Click(object sender, RoutedEventArgs e) { month = month.AddMonths(1); ShowMonth(); }
        private void TodayButton_Click(object sender, RoutedEventArgs e) { month = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1); ShowMonth(); }
        private void PrintButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new PrintDialog { Owner = Application.Current.MainWindow, Tag = ScheduleChartDataGrid };
            dialog.Load();
            dialog.ShowDialog();
        }
        public static readonly DependencyProperty IsSelectedProperty = DependencyProperty.RegisterAttached("IsSelected", typeof(bool), typeof(MainWindow), new PropertyMetadata(false));
        public static bool GetIsSelected(DependencyObject obj) { return (bool)obj.GetValue(IsSelectedProperty); }
        public static void SetIsSelected(DependencyObject obj, bool value) { obj.SetValue(IsSelectedProperty, value); }
        private ScheduleChartItem FindCamper(GanttChartItem item)
        {
            return ScheduleChartDataGrid.Items.FirstOrDefault(camper => camper.GanttChartItems.Contains(item));
        }
        private void SelectAppointment(ScheduleChartItem camper, GanttChartItem item)
        {
            if (selectedAppointment != null) SetIsSelected(selectedAppointment, false);
            selectedCamper = camper;
            selectedAppointment = item;
            if (item != null) SetIsSelected(item, true);
            updatingSelection = true;
            ScheduleChartDataGrid.SelectedItem = camper;
            AppointmentsList.ItemsSource = camper == null ? null : camper.GanttChartItems;
            AppointmentsList.SelectedItem = item;
            updatingSelection = false;
            SelectionText.Text = camper == null ? "Select a camper to manage its appointments." : camper.Content + (item == null ? "\nNo appointment selected." : string.Format("\n{0}\n{1:dd MMM yyyy HH:mm} – {2:dd MMM yyyy HH:mm}", item.Content, item.Start, item.Finish));
        }
        private void ScheduleChartDataGrid_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            var element = e.OriginalSource as FrameworkElement;
            var item = element == null ? null : element.DataContext as GanttChartItem;
            // Apply selection after the grid has processed its own mouse event.
            Dispatcher.BeginInvoke(new Action(() =>
            {
                ValidateDrag();
                SelectAppointment(item == null ? ScheduleChartDataGrid.SelectedItem as ScheduleChartItem : FindCamper(item), item);
            }));
        }
        private void AppointmentsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!updatingSelection) SelectAppointment(selectedCamper, AppointmentsList.SelectedItem as GanttChartItem);
        }
        private void AppointmentsList_MouseDoubleClick(object sender, MouseButtonEventArgs e) { if (selectedAppointment != null) EditAppointment(); }

        private void AddCamperButton_Click(object sender, RoutedEventArgs e)
        {
            var name = new TextBox { Text = "Happy Camper", Margin = new Thickness(0, 8, 0, 12) };
            var panel = new StackPanel { Margin = new Thickness(16) };
            var dialog = new Window { Title = "Add Camper", Width = 360, SizeToContent = SizeToContent.Height, Owner = Application.Current.MainWindow, WindowStartupLocation = WindowStartupLocation.CenterOwner, ResizeMode = ResizeMode.NoResize, Content = panel };
            panel.Children.Add(new TextBlock { Text = "Camper name" });
            panel.Children.Add(name);
            var save = new Button { Content = "Add Camper", IsDefault = true, Padding = new Thickness(12, 6, 12, 6) };
            panel.Children.Add(save);
            save.Click += (s, args) =>
            {
                if (string.IsNullOrWhiteSpace(name.Text)) { MessageBox.Show(dialog, "Enter a camper name."); return; }
                if (ScheduleChartDataGrid.Items.Any(camper => string.Equals(Convert.ToString(camper.Content), name.Text.Trim(), StringComparison.OrdinalIgnoreCase))) { MessageBox.Show(dialog, "A camper with this name already exists."); return; }
                dialog.DialogResult = true;
            };
            if (dialog.ShowDialog() != true) return;
            var item = new ScheduleChartItem { Content = name.Text.Trim() };
            ScheduleChartDataGrid.Items.Add(item);
            SelectAppointment(item, null);
        }
        private void DeleteCamperButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedCamper == null) return;
            if (MessageBox.Show(Application.Current.MainWindow, "Delete this camper and all its appointments?", "Delete Camper", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            ScheduleChartDataGrid.Items.Remove(selectedCamper);
            SelectAppointment(ScheduleChartDataGrid.Items.FirstOrDefault(), null);
        }
        private void AddAppointmentButton_Click(object sender, RoutedEventArgs e) { EditAppointment(true); }
        private void EditAppointmentButton_Click(object sender, RoutedEventArgs e) { if (selectedAppointment != null) EditAppointment(); }
        private void DeleteAppointmentButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedAppointment == null) return;
            if (MessageBox.Show(Application.Current.MainWindow, "Delete the selected appointment?", "Delete Appointment", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            selectedCamper.GanttChartItems.Remove(selectedAppointment);
            SelectAppointment(selectedCamper, null);
        }
        private bool Overlaps(ScheduleChartItem camper, GanttChartItem item, DateTime start, DateTime finish)
        {
            // Adjacent appointments may share a checkout/check-in boundary.
            return camper.GanttChartItems.Any(other => other != item && start < other.Finish && finish > other.Start);
        }
        private void EditAppointment(bool adding = false)
        {
            if (selectedCamper == null) { MessageBox.Show(Application.Current.MainWindow, "Select or add a camper first."); return; }
            var item = adding ? new GanttChartItem { Content = "New reservation", Start = month, Finish = month.AddDays(1) } : selectedAppointment;
            var dialog = new AppointmentDialog { Owner = Application.Current.MainWindow };
            dialog.CamperComboBox.ItemsSource = ScheduleChartDataGrid.Items;
            dialog.CamperComboBox.SelectedItem = selectedCamper;
            dialog.TitleTextBox.Text = Convert.ToString(item.Content);
            dialog.StartDatePicker.SelectedDate = item.Start.Date;
            dialog.FinishDatePicker.SelectedDate = item.Finish.Date;
            dialog.StartTimeComboBox.SelectedIndex = item.Start.Hour < 12 ? 0 : 1;
            dialog.FinishTimeComboBox.SelectedIndex = item.Finish.Hour < 12 ? 0 : 1;
            var colors = new[] { "#36BE7C", "#347FD3", "#F2A313", "#EF738E", "#8D98A4" };
            dialog.ColorComboBox.ItemsSource = new[] { "Green – Reservation", "Blue – Service", "Amber – Group booking", "Pink – Short break", "Gray – Maintenance" };
            var currentColor = GanttChartView.GetStandardBarFill(item) as SolidColorBrush;
            dialog.ColorComboBox.SelectedIndex = adding || currentColor == null ? 0 : Math.Max(0, Array.FindIndex(colors, color => ((SolidColorBrush)new BrushConverter().ConvertFromString(color)).Color == currentColor.Color));
            dialog.SaveButton.Click += (sender, e) =>
            {
                var camper = dialog.CamperComboBox.SelectedItem as ScheduleChartItem;
                if (camper == null || string.IsNullOrWhiteSpace(dialog.TitleTextBox.Text) || !dialog.StartDatePicker.SelectedDate.HasValue || !dialog.FinishDatePicker.SelectedDate.HasValue)
                { dialog.ValidationText.Text = "Enter a title, camper, and valid dates."; return; }
                var start = dialog.StartDatePicker.SelectedDate.Value.AddHours(dialog.StartTimeComboBox.SelectedIndex * 12);
                var finish = dialog.FinishDatePicker.SelectedDate.Value.AddHours(dialog.FinishTimeComboBox.SelectedIndex * 12);
                if (finish <= start) { dialog.ValidationText.Text = "Finish must be after start."; return; }
                if (Overlaps(camper, item, start, finish)) { dialog.ValidationText.Text = "This camper already has an appointment during that period."; return; }
                if (!adding) selectedCamper.GanttChartItems.Remove(item);
                item.Content = dialog.TitleTextBox.Text.Trim();
                item.Start = start;
                item.Finish = finish;
                SetColor(item, colors[dialog.ColorComboBox.SelectedIndex]);
                camper.GanttChartItems.Add(item);
                SelectAppointment(camper, item);
                dialog.DialogResult = true;
            };
            dialog.ShowDialog();
        }
        private void ScheduleChartDataGrid_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var element = e.OriginalSource as FrameworkElement;
            draggedAppointment = element == null ? null : element.DataContext as GanttChartItem;
            if (draggedAppointment == null) return;
            originalCamper = FindCamper(draggedAppointment);
            originalStart = draggedAppointment.Start;
            originalFinish = draggedAppointment.Finish;
        }
        private void ValidateDrag()
        {
            var item = draggedAppointment;
            draggedAppointment = null;
            if (item == null || originalCamper == null) return;
            var camper = FindCamper(item);
            if (camper == null || item.Finish <= item.Start || Overlaps(camper, item, item.Start, item.Finish))
            {
                if (camper != originalCamper)
                {
                    if (camper != null) camper.GanttChartItems.Remove(item);
                    originalCamper.GanttChartItems.Add(item);
                }
                item.Start = originalStart;
                item.Finish = originalFinish;
                MessageBox.Show(Application.Current.MainWindow, "The appointment cannot overlap another appointment for this camper.", "Appointment Conflict");
            }
        }
    }
}
