Imports System.Globalization
Imports System.Linq
Imports System.Windows.Controls
Imports System.Windows.Input
Imports System.Windows.Media
Imports DlhSoft.Windows.Controls
Imports DlhSoft.Windows.Data

''' <summary>
''' Interaction logic for MainWindow.xaml
''' </summary>
Partial Public Class MainWindow
    Inherits Window

    Private month As New Date(Date.Today.Year, Date.Today.Month, 1)
    Private selectedAppointment As GanttChartItem
    Private selectedCamper As ScheduleChartItem
    Private updatingSelection As Boolean
    Private originalStart, originalFinish As Date
    Private originalCamper As ScheduleChartItem
    Private draggedAppointment As GanttChartItem
    Private theme As String = "Generic-bright"

    Public Sub New()
        InitializeComponent()
        ScheduleChartDataGrid.WorkingDayStart = TimeOfDay.MinValue
        ScheduleChartDataGrid.VisibleDayStart = TimeOfDay.MinValue
        ScheduleChartDataGrid.WorkingDayFinish = TimeOfDay.MaxValue
        ScheduleChartDataGrid.VisibleDayFinish = TimeOfDay.MaxValue
        ScheduleChartDataGrid.WorkingWeekStart = DayOfWeek.Sunday
        ScheduleChartDataGrid.VisibleWeekStart = DayOfWeek.Sunday
        ScheduleChartDataGrid.WorkingWeekFinish = DayOfWeek.Saturday
        ScheduleChartDataGrid.VisibleWeekFinish = DayOfWeek.Saturday
        ScheduleChartDataGrid.GetScale(0).HeaderContentProvider = Function(start, finish) start.ToString("MMMM yyyy", CultureInfo.GetCultureInfo("en-US"))
        ScheduleChartDataGrid.GetScale(1).HeaderContentProvider = Function(start, finish) start.ToString("dd MMM")
        ScheduleChartDataGrid.GetScale(2).IntervalProvider = Function(start, finish)
                                                               Dim intervals As New List(Of ScaleInterval)
                                                               Dim current = start.Date
                                                               While current < finish
                                                                   intervals.Add(New ScaleInterval(current, current.AddHours(12)))
                                                                   current = current.AddHours(12)
                                                               End While
                                                               Return intervals
                                                           End Function
        ScheduleChartDataGrid.GetScale(2).HeaderContentProvider = Function(start, finish) If(start.Hour = 0, "00–12", "12–24")
        For Each name As String In {"Sunny Explorer · 4 seats", "Coastal Cruiser · 3 seats", "Forest Retreat · 4 seats", "Mountain Escape · 4 seats", "Weekend Wanderer · 4 seats", "Family Voyager · 5 seats"}
            ScheduleChartDataGrid.Items.Add(New ScheduleChartItem With {.Content = name})
        Next
        AddAppointment(0, "Rossi family", 0, 2.5, "#36BE7C")
        AddAppointment(0, "Cleaning", 3, 4.5, "#347FD3")
        AddAppointment(1, "Lewis couple", 1.5, 2.5, "#36BE7C")
        AddAppointment(1, "Transfer", 2.5, 3.5, "#347FD3")
        AddAppointment(2, "Corporate tour", 0, 3.5, "#F2A313")
        AddAppointment(4, "Weekend rental", 0.5, 2.5, "#EF738E")
        AddAppointment(5, "Maintenance", 2, 5.5, "#8D98A4")
        ShowMonth()
        SelectAppointment(ScheduleChartDataGrid.Items(0), ScheduleChartDataGrid.Items(0).GanttChartItems(0))
    End Sub

    Public Sub New(theme As String)
        Me.New()
        Me.theme = theme
        ApplyTemplate()
    End Sub
    Public Overrides Sub OnApplyTemplate()
        If theme IsNot Nothing AndAlso theme <> "Default" AndAlso theme <> "Aero" Then
            Dim resources As New ResourceDictionary With {.Source = New Uri("/" & Me.GetType().Assembly.GetName().Name & ";component/Themes/" & theme & ".xaml", UriKind.Relative)}
            ScheduleChartDataGrid.Resources.MergedDictionaries.Add(resources)
        End If
        MyBase.OnApplyTemplate()
    End Sub
    Private Sub AddAppointment(camperIndex As Integer, title As String, start As Double, finish As Double, color As String)
        Dim item As New GanttChartItem With {.Content = title, .Start = month.AddDays(start), .Finish = month.AddDays(finish)}
        SetColor(item, color)
        ScheduleChartDataGrid.Items(camperIndex).GanttChartItems.Add(item)
    End Sub
    Private Shared Sub SetColor(item As GanttChartItem, color As String)
        Dim brush = DirectCast(New BrushConverter().ConvertFromString(color), Brush)
        GanttChartView.SetStandardBarFill(item, brush)
        GanttChartView.SetStandardBarStroke(item, brush)
    End Sub
    Private Sub ShowMonth()
        ScheduleChartDataGrid.SetTimelinePage(month, month.AddMonths(1))
        ScheduleChartDataGrid.DisplayedTime = month
    End Sub
    Private Sub PreviousMonthButton_Click(sender As Object, e As RoutedEventArgs)
        month = month.AddMonths(-1)
        ShowMonth()
    End Sub
    Private Sub NextMonthButton_Click(sender As Object, e As RoutedEventArgs)
        month = month.AddMonths(1)
        ShowMonth()
    End Sub
    Private Sub TodayButton_Click(sender As Object, e As RoutedEventArgs)
        month = New Date(Date.Today.Year, Date.Today.Month, 1)
        ShowMonth()
    End Sub
    Private Sub PrintButton_Click(sender As Object, e As RoutedEventArgs)
        Dim dialog As New PrintDialog With {.Owner = System.Windows.Application.Current.MainWindow, .Tag = ScheduleChartDataGrid}
        dialog.Load()
        dialog.ShowDialog()
    End Sub

    Public Shared ReadOnly IsSelectedProperty As DependencyProperty = DependencyProperty.RegisterAttached("IsSelected", GetType(Boolean), GetType(MainWindow), New PropertyMetadata(False))
    Public Shared Function GetIsSelected(obj As DependencyObject) As Boolean
        Return CBool(obj.GetValue(IsSelectedProperty))
    End Function
    Public Shared Sub SetIsSelected(obj As DependencyObject, value As Boolean)
        obj.SetValue(IsSelectedProperty, value)
    End Sub
    Private Function FindCamper(item As GanttChartItem) As ScheduleChartItem
        Return ScheduleChartDataGrid.Items.FirstOrDefault(Function(camper) camper.GanttChartItems.Contains(item))
    End Function
    Private Sub SelectAppointment(camper As ScheduleChartItem, item As GanttChartItem)
        If selectedAppointment IsNot Nothing Then SetIsSelected(selectedAppointment, False)
        selectedCamper = camper
        selectedAppointment = item
        If item IsNot Nothing Then SetIsSelected(item, True)
        updatingSelection = True
        ScheduleChartDataGrid.SelectedItem = camper
        AppointmentsList.ItemsSource = If(camper Is Nothing, Nothing, camper.GanttChartItems)
        AppointmentsList.SelectedItem = item
        updatingSelection = False
        SelectionText.Text = If(camper Is Nothing, "Select a camper to manage its appointments.", Convert.ToString(camper.Content) & If(item Is Nothing, vbLf & "No appointment selected.", String.Format(vbLf & "{0}" & vbLf & "{1:dd MMM yyyy HH:mm} – {2:dd MMM yyyy HH:mm}", item.Content, item.Start, item.Finish)))
    End Sub
    Private Sub ScheduleChartDataGrid_PreviewMouseLeftButtonUp(sender As Object, e As MouseButtonEventArgs)
        Dim element = TryCast(e.OriginalSource, FrameworkElement)
        Dim item = If(element Is Nothing, Nothing, TryCast(element.DataContext, GanttChartItem))
        ' Apply selection after the grid has processed its own mouse event.
        Dispatcher.BeginInvoke(New Action(Sub()
                                              ValidateDrag()
                                              SelectAppointment(If(item Is Nothing, TryCast(ScheduleChartDataGrid.SelectedItem, ScheduleChartItem), FindCamper(item)), item)
                                          End Sub))
    End Sub
    Private Sub AppointmentsList_SelectionChanged(sender As Object, e As SelectionChangedEventArgs)
        If Not updatingSelection Then SelectAppointment(selectedCamper, TryCast(AppointmentsList.SelectedItem, GanttChartItem))
    End Sub
    Private Sub AppointmentsList_MouseDoubleClick(sender As Object, e As MouseButtonEventArgs)
        If selectedAppointment IsNot Nothing Then EditAppointment()
    End Sub
    Private Sub AddCamperButton_Click(sender As Object, e As RoutedEventArgs)
        Dim name As New TextBox With {.Text = "Happy Camper", .Margin = New Thickness(0, 8, 0, 12)}
        Dim panel As New StackPanel With {.Margin = New Thickness(16)}
        Dim dialog As New Window With {.Title = "Add Camper", .Width = 360, .SizeToContent = SizeToContent.Height, .Owner = Application.Current.MainWindow, .WindowStartupLocation = WindowStartupLocation.CenterOwner, .ResizeMode = ResizeMode.NoResize, .Content = panel}
        panel.Children.Add(New TextBlock With {.Text = "Camper name"})
        panel.Children.Add(name)
        Dim save As New Button With {.Content = "Add Camper", .IsDefault = True, .Padding = New Thickness(12, 6, 12, 6)}
        panel.Children.Add(save)
        AddHandler save.Click, Sub(s, args)
                                   If String.IsNullOrWhiteSpace(name.Text) Then
                                       MessageBox.Show(dialog, "Enter a camper name.")
                                       Return
                                   End If
                                   If ScheduleChartDataGrid.Items.Any(Function(camper) String.Equals(Convert.ToString(camper.Content), name.Text.Trim(), StringComparison.OrdinalIgnoreCase)) Then
                                       MessageBox.Show(dialog, "A camper with this name already exists.")
                                       Return
                                   End If
                                   dialog.DialogResult = True
                               End Sub
        If Not dialog.ShowDialog().GetValueOrDefault() Then Return
        Dim item As New ScheduleChartItem With {.Content = name.Text.Trim()}
        ScheduleChartDataGrid.Items.Add(item)
        SelectAppointment(item, Nothing)
    End Sub
    Private Sub DeleteCamperButton_Click(sender As Object, e As RoutedEventArgs)
        If selectedCamper Is Nothing Then Return
        If MessageBox.Show(Application.Current.MainWindow, "Delete this camper and all its appointments?", "Delete Camper", MessageBoxButton.YesNo, MessageBoxImage.Question) <> MessageBoxResult.Yes Then Return
        ScheduleChartDataGrid.Items.Remove(selectedCamper)
        SelectAppointment(ScheduleChartDataGrid.Items.FirstOrDefault(), Nothing)
    End Sub
    Private Sub AddAppointmentButton_Click(sender As Object, e As RoutedEventArgs)
        EditAppointment(True)
    End Sub
    Private Sub EditAppointmentButton_Click(sender As Object, e As RoutedEventArgs)
        If selectedAppointment IsNot Nothing Then EditAppointment()
    End Sub
    Private Sub DeleteAppointmentButton_Click(sender As Object, e As RoutedEventArgs)
        If selectedAppointment Is Nothing Then Return
        If MessageBox.Show(Application.Current.MainWindow, "Delete the selected appointment?", "Delete Appointment", MessageBoxButton.YesNo, MessageBoxImage.Question) <> MessageBoxResult.Yes Then Return
        selectedCamper.GanttChartItems.Remove(selectedAppointment)
        SelectAppointment(selectedCamper, Nothing)
    End Sub
    Private Function Overlaps(camper As ScheduleChartItem, item As GanttChartItem, start As Date, finish As Date) As Boolean
        ' Adjacent appointments may share a checkout/check-in boundary.
        Return camper.GanttChartItems.Any(Function(other) other IsNot item AndAlso start < other.Finish AndAlso finish > other.Start)
    End Function
    Private Sub EditAppointment(Optional adding As Boolean = False)
        If selectedCamper Is Nothing Then
            MessageBox.Show(Application.Current.MainWindow, "Select or add a camper first.")
            Return
        End If
        Dim item = If(adding, New GanttChartItem With {.Content = "New reservation", .Start = month, .Finish = month.AddDays(1)}, selectedAppointment)
        Dim dialog As New AppointmentDialog With {.Owner = Application.Current.MainWindow}
        dialog.CamperComboBox.ItemsSource = ScheduleChartDataGrid.Items
        dialog.CamperComboBox.SelectedItem = selectedCamper
        dialog.TitleTextBox.Text = Convert.ToString(item.Content)
        dialog.StartDatePicker.SelectedDate = item.Start.Date
        dialog.FinishDatePicker.SelectedDate = item.Finish.Date
        dialog.StartTimeComboBox.SelectedIndex = If(item.Start.Hour < 12, 0, 1)
        dialog.FinishTimeComboBox.SelectedIndex = If(item.Finish.Hour < 12, 0, 1)
        Dim colors = {"#36BE7C", "#347FD3", "#F2A313", "#EF738E", "#8D98A4"}
        dialog.ColorComboBox.ItemsSource = {"Green – Reservation", "Blue – Service", "Amber – Group booking", "Pink – Short break", "Gray – Maintenance"}
        Dim currentColor = TryCast(GanttChartView.GetStandardBarFill(item), SolidColorBrush)
        dialog.ColorComboBox.SelectedIndex = If(adding OrElse currentColor Is Nothing, 0, Math.Max(0, Array.FindIndex(colors, Function(color) DirectCast(New BrushConverter().ConvertFromString(color), SolidColorBrush).Color = currentColor.Color)))
        AddHandler dialog.SaveButton.Click, Sub(sender, e)
                                                Dim camper = TryCast(dialog.CamperComboBox.SelectedItem, ScheduleChartItem)
                                                If camper Is Nothing OrElse String.IsNullOrWhiteSpace(dialog.TitleTextBox.Text) OrElse Not dialog.StartDatePicker.SelectedDate.HasValue OrElse Not dialog.FinishDatePicker.SelectedDate.HasValue Then
                                                    dialog.ValidationText.Text = "Enter a title, camper, and valid dates."
                                                    Return
                                                End If
                                                Dim start = dialog.StartDatePicker.SelectedDate.Value.AddHours(dialog.StartTimeComboBox.SelectedIndex * 12)
                                                Dim finish = dialog.FinishDatePicker.SelectedDate.Value.AddHours(dialog.FinishTimeComboBox.SelectedIndex * 12)
                                                If finish <= start Then
                                                    dialog.ValidationText.Text = "Finish must be after start."
                                                    Return
                                                End If
                                                If Overlaps(camper, item, start, finish) Then
                                                    dialog.ValidationText.Text = "This camper already has an appointment during that period."
                                                    Return
                                                End If
                                                If Not adding Then selectedCamper.GanttChartItems.Remove(item)
                                                item.Content = dialog.TitleTextBox.Text.Trim()
                                                item.Start = start
                                                item.Finish = finish
                                                SetColor(item, colors(dialog.ColorComboBox.SelectedIndex))
                                                camper.GanttChartItems.Add(item)
                                                SelectAppointment(camper, item)
                                                dialog.DialogResult = True
                                            End Sub
        dialog.ShowDialog()
    End Sub
    Private Sub ScheduleChartDataGrid_PreviewMouseLeftButtonDown(sender As Object, e As MouseButtonEventArgs)
        Dim element = TryCast(e.OriginalSource, FrameworkElement)
        draggedAppointment = If(element Is Nothing, Nothing, TryCast(element.DataContext, GanttChartItem))
        If draggedAppointment Is Nothing Then Return
        originalCamper = FindCamper(draggedAppointment)
        originalStart = draggedAppointment.Start
        originalFinish = draggedAppointment.Finish
    End Sub
    Private Sub ValidateDrag()
        Dim item = draggedAppointment
        draggedAppointment = Nothing
        If item Is Nothing OrElse originalCamper Is Nothing Then Return
        Dim camper = FindCamper(item)
        If camper Is Nothing OrElse item.Finish <= item.Start OrElse Overlaps(camper, item, item.Start, item.Finish) Then
            If camper IsNot originalCamper Then
                If camper IsNot Nothing Then camper.GanttChartItems.Remove(item)
                originalCamper.GanttChartItems.Add(item)
            End If
            item.Start = originalStart
            item.Finish = originalFinish
            MessageBox.Show(Application.Current.MainWindow, "The appointment cannot overlap another appointment for this camper.", "Appointment Conflict")
        End If
    End Sub
End Class
