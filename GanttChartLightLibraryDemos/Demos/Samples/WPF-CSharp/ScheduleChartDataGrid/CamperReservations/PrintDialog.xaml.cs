using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DlhSoft.Windows.Controls;

namespace Demos.WPF.CSharp.ScheduleChartDataGrid.CamperReservations
{
    /// <summary>
    /// Interaction logic for PrintDialog.xaml
    /// </summary>
    public partial class PrintDialog : Window
    {
        private const double PrintingThreshold = 12000000;
        private bool isPrinting;
        public DlhSoft.Windows.Controls.ScheduleChartDataGrid ScheduleChartDataGrid { get { return Tag as DlhSoft.Windows.Controls.ScheduleChartDataGrid; } }

        public PrintDialog()
        {
            InitializeComponent();
            Closing += (sender, e) => e.Cancel = isPrinting;
        }

        public void Load()
        {
            var appointments = ScheduleChartDataGrid.Items.SelectMany(camper => camper.GanttChartItems).ToList();
            var start = appointments.Any() ? appointments.Min(item => item.Start) : ScheduleChartDataGrid.TimelinePageStart;
            var finish = appointments.Any() ? appointments.Max(item => item.Finish) : ScheduleChartDataGrid.TimelinePageFinish;
            StartDatePicker.SelectedDate = start.Date;
            FinishDatePicker.SelectedDate = finish.Date;
            StartTimeComboBox.SelectedIndex = start.Hour < 12 ? 0 : 1;
            FinishTimeComboBox.SelectedIndex = finish.Hour < 12 ? 0 : 1;
        }

        private void PrintButton_Click(object sender, RoutedEventArgs e)
        {
            if (!StartDatePicker.SelectedDate.HasValue || !FinishDatePicker.SelectedDate.HasValue)
            { ValidationText.Text = "Choose valid start and end dates."; return; }
            var start = StartDatePicker.SelectedDate.Value.AddHours(StartTimeComboBox.SelectedIndex * 12);
            var finish = FinishDatePicker.SelectedDate.Value.AddHours(FinishTimeComboBox.SelectedIndex * 12);
            if (finish <= start) { ValidationText.Text = "The end must be after the start."; return; }
            var campers = ScheduleChartDataGrid.Items.Where(camper => !camper.IsHidden && camper.GanttChartItems.Any(item => item.Start < finish && item.Finish > start)).ToList();
            if (campers.Count == 0) { ValidationText.Text = "There are no appointments in this interval."; return; }
            var width = ScheduleChartDataGrid.Columns.Where(column => column.Visibility == Visibility.Visible).Sum(column => column.ActualWidth) + (finish - start).TotalHours * ScheduleChartDataGrid.HourWidth;
            if ((ScheduleChartDataGrid.HeaderHeight + campers.Count * ScheduleChartDataGrid.ItemHeight) * width > PrintingThreshold)
            { ValidationText.Text = "The printed output would be too big. Select a shorter timeline."; return; }
            ValidationText.Text = string.Empty;
            var dialog = new System.Windows.Controls.PrintDialog();
            if (dialog.ShowDialog() != true) return;
            ExportAppointments(start, finish, (visual, size) =>
            {
                visual.Transform = GetPageFittingTransform(size, new Size(dialog.PrintableAreaWidth, dialog.PrintableAreaHeight));
                dialog.PrintVisual(visual, "Camper Reservations");
            });
        }

        private TransformGroup GetPageFittingTransform(Size size, Size pageSize)
        {
            // Fit the grid and chart as one visual, preserving their relative positions.
            const double margin = 24;
            double scale = Math.Min(1, Math.Min(Math.Max(1, pageSize.Width - 2 * margin) / size.Width,
                                               Math.Max(1, pageSize.Height - 2 * margin) / size.Height));
            var transform = new TransformGroup();
            transform.Children.Add(new ScaleTransform(scale, scale));
            transform.Children.Add(new TranslateTransform(margin, margin));
            return transform;
        }

        private void ExportAppointments(DateTime start, DateTime finish, Action<DrawingVisual, Size> output)
        {
            var oldStart = ScheduleChartDataGrid.TimelinePageStart;
            var oldFinish = ScheduleChartDataGrid.TimelinePageFinish;
            var oldDisplayedTime = ScheduleChartDataGrid.DisplayedTime;
            var oldHourWidth = ScheduleChartDataGrid.HourWidth;
            var oldFit = ScheduleChartDataGrid.IsFittingToTimelinePageEnabled;
            var oldRows = ScheduleChartDataGrid.Items.ToDictionary(camper => camper, camper => camper.IsHidden);
            bool printed = false;
            Action restore = () =>
            {
                foreach (var camper in oldRows) camper.Key.IsHidden = camper.Value;
                ScheduleChartDataGrid.SetTimelinePage(oldStart, oldFinish);
                ScheduleChartDataGrid.HourWidth = oldHourWidth;
                ScheduleChartDataGrid.IsFittingToTimelinePageEnabled = oldFit;
                ScheduleChartDataGrid.DisplayedTime = oldDisplayedTime;
                isPrinting = false;
                PrintButton.IsEnabled = CancelButton.IsEnabled = true;
                if (printed) Close();
            };
            isPrinting = true;
            PrintButton.IsEnabled = CancelButton.IsEnabled = false;
            try
            {
                ScheduleChartDataGrid.IsFittingToTimelinePageEnabled = false;
                ScheduleChartDataGrid.SetTimelinePage(start, finish);
                foreach (var camper in ScheduleChartDataGrid.Items)
                    camper.IsHidden = oldRows[camper] || !camper.GanttChartItems.Any(item => item.Start < finish && item.Finish > start);
                ScheduleChartDataGrid.Export(new Action(() =>
                {
                    try
                    {
                        output(ScheduleChartDataGrid.GetExportDrawingVisual(), ScheduleChartDataGrid.GetExportSize());
                        printed = true;
                    }
                    catch (Exception exception) { ValidationText.Text = "Unable to print: " + exception.Message; }
                    finally
                    {
                        // Restore after the control completes its asynchronous export layout.
                        Dispatcher.BeginInvoke(restore);
                    }
                }));
            }
            catch (Exception exception)
            {
                restore();
                ValidationText.Text = "Unable to prepare printing: " + exception.Message;
            }
        }
    }

}
