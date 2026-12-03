Imports System.Linq
Imports System.Windows.Controls
Imports System.Windows.Media
Imports DlhSoft.Windows.Controls

''' <summary>
''' Interaction logic for PrintDialog.xaml
''' </summary>
Partial Public Class PrintDialog
    Inherits Window

    Private Const PrintingThreshold As Double = 12000000
    Private isPrinting As Boolean
    Public ReadOnly Property ScheduleChartDataGrid As DlhSoft.Windows.Controls.ScheduleChartDataGrid
        Get
            Return TryCast(Tag, DlhSoft.Windows.Controls.ScheduleChartDataGrid)
        End Get
    End Property

    Public Sub New()
        InitializeComponent()
        AddHandler Closing, Sub(sender, e) e.Cancel = isPrinting
    End Sub

    Public Sub Load()
        Dim appointments = ScheduleChartDataGrid.Items.SelectMany(Function(camper) camper.GanttChartItems).ToList()
        Dim start = If(appointments.Any(), appointments.Min(Function(item) item.Start), ScheduleChartDataGrid.TimelinePageStart)
        Dim finish = If(appointments.Any(), appointments.Max(Function(item) item.Finish), ScheduleChartDataGrid.TimelinePageFinish)
        StartDatePicker.SelectedDate = start.Date
        FinishDatePicker.SelectedDate = finish.Date
        StartTimeComboBox.SelectedIndex = If(start.Hour < 12, 0, 1)
        FinishTimeComboBox.SelectedIndex = If(finish.Hour < 12, 0, 1)
    End Sub

    Private Sub PrintButton_Click(sender As Object, e As RoutedEventArgs)
        If Not StartDatePicker.SelectedDate.HasValue OrElse Not FinishDatePicker.SelectedDate.HasValue Then
            ValidationText.Text = "Choose valid start and end dates."
            Return
        End If
        Dim start = StartDatePicker.SelectedDate.Value.AddHours(StartTimeComboBox.SelectedIndex * 12)
        Dim finish = FinishDatePicker.SelectedDate.Value.AddHours(FinishTimeComboBox.SelectedIndex * 12)
        If finish <= start Then
            ValidationText.Text = "The end must be after the start."
            Return
        End If
        Dim campers = ScheduleChartDataGrid.Items.Where(Function(camper) Not camper.IsHidden AndAlso camper.GanttChartItems.Any(Function(item) item.Start < finish AndAlso item.Finish > start)).ToList()
        If campers.Count = 0 Then
            ValidationText.Text = "There are no appointments in this interval."
            Return
        End If
        Dim width = ScheduleChartDataGrid.Columns.Where(Function(column) column.Visibility = Visibility.Visible).Sum(Function(column) column.ActualWidth) + (finish - start).TotalHours * ScheduleChartDataGrid.HourWidth
        If (ScheduleChartDataGrid.HeaderHeight + campers.Count * ScheduleChartDataGrid.ItemHeight) * width > PrintingThreshold Then
            ValidationText.Text = "The printed output would be too big. Select a shorter timeline."
            Return
        End If
        ValidationText.Text = String.Empty
        Dim dialog As New System.Windows.Controls.PrintDialog()
        If Not dialog.ShowDialog().GetValueOrDefault() Then Return
        ExportAppointments(start, finish,
            Sub(visual, size)
                visual.Transform = GetPageFittingTransform(size, New Size(dialog.PrintableAreaWidth, dialog.PrintableAreaHeight))
                dialog.PrintVisual(visual, "Camper Reservations")
            End Sub)
    End Sub

    Private Function GetPageFittingTransform(size As Size, pageSize As Size) As TransformGroup
        ' Fit the grid and chart as one visual, preserving their relative positions.
        Const margin As Double = 24
        Dim scale = Math.Min(1, Math.Min(Math.Max(1, pageSize.Width - 2 * margin) / size.Width,
                                       Math.Max(1, pageSize.Height - 2 * margin) / size.Height))
        Dim transform As New TransformGroup()
        transform.Children.Add(New ScaleTransform(scale, scale))
        transform.Children.Add(New TranslateTransform(margin, margin))
        Return transform
    End Function

    Private Sub ExportAppointments(start As Date, finish As Date, output As Action(Of DrawingVisual, Size))
        Dim oldStart = ScheduleChartDataGrid.TimelinePageStart
        Dim oldFinish = ScheduleChartDataGrid.TimelinePageFinish
        Dim oldDisplayedTime = ScheduleChartDataGrid.DisplayedTime
        Dim oldHourWidth = ScheduleChartDataGrid.HourWidth
        Dim oldFit = ScheduleChartDataGrid.IsFittingToTimelinePageEnabled
        Dim oldRows = ScheduleChartDataGrid.Items.ToDictionary(Function(camper) camper, Function(camper) camper.IsHidden)
        Dim printed As Boolean = False
        Dim restore As Action = Sub()
                                    For Each camper In oldRows
                                        camper.Key.IsHidden = camper.Value
                                    Next
                                    ScheduleChartDataGrid.SetTimelinePage(oldStart, oldFinish)
                                    ScheduleChartDataGrid.HourWidth = oldHourWidth
                                    ScheduleChartDataGrid.IsFittingToTimelinePageEnabled = oldFit
                                    ScheduleChartDataGrid.DisplayedTime = oldDisplayedTime
                                    isPrinting = False
                                    PrintButton.IsEnabled = True
                                    CancelButton.IsEnabled = True
                                    If printed Then Close()
                                End Sub
        isPrinting = True
        PrintButton.IsEnabled = False
        CancelButton.IsEnabled = False
        Try
            ScheduleChartDataGrid.IsFittingToTimelinePageEnabled = False
            ScheduleChartDataGrid.SetTimelinePage(start, finish)
            For Each camper In ScheduleChartDataGrid.Items
                camper.IsHidden = oldRows(camper) OrElse Not camper.GanttChartItems.Any(Function(item) item.Start < finish AndAlso item.Finish > start)
            Next
            ScheduleChartDataGrid.Export(New Action(Sub()
                                                      Try
                                                          output(ScheduleChartDataGrid.GetExportDrawingVisual(), ScheduleChartDataGrid.GetExportSize())
                                                          printed = True
                                                      Catch exception As Exception
                                                          ValidationText.Text = "Unable to print: " & exception.Message
                                                      Finally
                                                          ' Restore after the control completes its asynchronous export layout.
                                                          Dispatcher.BeginInvoke(restore)
                                                      End Try
                                                  End Sub))
        Catch exception As Exception
            restore()
            ValidationText.Text = "Unable to prepare printing: " & exception.Message
        End Try
    End Sub
End Class

