Imports System.ComponentModel
Imports System.Globalization

Public Partial Class DateTimePicker
    Inherits UserControl

    Private Shared ReadOnly hours As String() = Enumerable.Range(0, 24).Select(Function(value) value.ToString("00")).ToArray()
    Private Shared ReadOnly minutes As String() = Enumerable.Range(0, 60).Select(Function(value) value.ToString("00")).ToArray()
    Private Shared ReadOnly activePicker As New WeakReference(Nothing)
    Private displayMonth As DateTime
    Private menuMonth As DateTime
    Private selectedDate As DateTime
    Private editingGrid As DataGrid
    Private editingCell As DataGridCell

    Public Sub New()
        InitializeComponent()
        ' Keep popup input separate from the Gantt grid while anchoring it to the visible button.
        DirectCast(PickerPopup.Parent, Panel).Children.Remove(PickerPopup)
        PickerPopup.PlacementTarget = PickerButton
        AddHandler Unloaded, Sub(sender, e) PickerPopup.IsOpen = False
        HourSelector.ItemsSource = hours
        MinuteSelector.ItemsSource = minutes
    End Sub

    Public Shared ReadOnly SelectedDateTimeProperty As DependencyProperty = DependencyProperty.Register(
        "SelectedDateTime", GetType(DateTime?), GetType(DateTimePicker),
        New FrameworkPropertyMetadata(Nothing, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault))

    Public Property SelectedDateTime As DateTime?
        Get
            Return CType(GetValue(SelectedDateTimeProperty), DateTime?)
        End Get
        Set(value As DateTime?)
            SetValue(SelectedDateTimeProperty, value)
        End Set
    End Property

    Public Event SelectedDateTimeChanging As EventHandler(Of DateTimeChangingEventArgs)

    Private Function CalendarButton(text As String) As Button
        Return New Button With {.Content = text, .Style = DirectCast(Resources("CalendarButton"), Style), .MinHeight = 24, .FontSize = 11}
    End Function

    Private Sub RenderMonth()
        MonthHeading.Content = displayMonth.ToString("MMMM yyyy", CultureInfo.CurrentCulture)
        PreviousMonthButton.IsEnabled = displayMonth > DateTime.MinValue
        NextMonthButton.IsEnabled = displayMonth.Year < 9999 OrElse displayMonth.Month < 12
        WeekdayLabels.Children.Clear()
        DayButtons.Children.Clear()
        Dim format = CultureInfo.CurrentCulture.DateTimeFormat
        Dim firstDay = CInt(format.FirstDayOfWeek)
        For i = 0 To 6
            WeekdayLabels.Children.Add(New TextBlock With {.Text = format.AbbreviatedDayNames((firstDay + i) Mod 7), .HorizontalAlignment = HorizontalAlignment.Center, .Margin = New Thickness(0, 2, 0, 2)})
        Next
        Dim offset = (CInt(displayMonth.DayOfWeek) - firstDay + 7) Mod 7
        For i = 0 To 41
            Dim ticks = displayMonth.Ticks + CLng(i - offset) * TimeSpan.TicksPerDay
            If ticks < DateTime.MinValue.Ticks OrElse ticks > DateTime.MaxValue.Ticks Then
                DayButtons.Children.Add(New Border())
                Continue For
            End If
            Dim day = New DateTime(ticks)
            Dim button = CalendarButton(day.Day.ToString(CultureInfo.CurrentCulture))
            button.Tag = day
            button.Foreground = If(day.Month = displayMonth.Month, DirectCast(Resources("CalendarTextBrush"), Brush), Brushes.Gray)
            button.Background = If(day = selectedDate, DirectCast(Resources("CalendarSelectionBrush"), Brush), Brushes.Transparent)
            If day = DateTime.Today Then button.BorderBrush = DirectCast(Resources("CalendarTodayBrush"), Brush)
            System.Windows.Automation.AutomationProperties.SetName(button, day.ToString("D", CultureInfo.CurrentCulture))
            AddHandler button.Click, AddressOf Day_Click
            DayButtons.Children.Add(button)
        Next
    End Sub

    Private Sub Day_Click(sender As Object, e As RoutedEventArgs)
        selectedDate = DirectCast(DirectCast(sender, Button).Tag, DateTime)
        displayMonth = New DateTime(selectedDate.Year, selectedDate.Month, 1)
        RenderMonth()
        e.Handled = True
    End Sub

    Private Sub RefreshMonthMenu()
        NearbyMonths.Children.Clear()
        Dim index = (menuMonth.Year - 1) * 12 + menuMonth.Month - 1
        For i = Math.Max(0, index - 3) To Math.Min(119987, index + 3)
            Dim month = New DateTime(i \ 12 + 1, i Mod 12 + 1, 1)
            Dim button = CalendarButton(month.ToString("MMMM yyyy", CultureInfo.CurrentCulture))
            button.Tag = month
            button.FontWeight = FontWeights.SemiBold
            If month = displayMonth Then button.Background = DirectCast(Resources("CalendarSelectionBrush"), Brush)
            AddHandler button.Click, AddressOf Month_Click
            NearbyMonths.Children.Add(button)
        Next
    End Sub

    Private Sub Month_Click(sender As Object, e As RoutedEventArgs)
        displayMonth = DirectCast(DirectCast(sender, Button).Tag, DateTime)
        ShowMonthMenu(False)
        RenderMonth()
        e.Handled = True
    End Sub

    Private Sub ShowMonthMenu(show As Boolean)
        MonthMenu.Visibility = If(show, Visibility.Visible, Visibility.Collapsed)
        DaysPanel.Visibility = If(show, Visibility.Collapsed, Visibility.Visible)
    End Sub

    Private Sub MonthHeading_Click(sender As Object, e As RoutedEventArgs)
        Dim show = MonthMenu.Visibility <> Visibility.Visible
        menuMonth = displayMonth
        RefreshMonthMenu()
        ShowMonthMenu(show)
        e.Handled = True
    End Sub

    Private Sub PreviousYear_Click(sender As Object, e As RoutedEventArgs)
        If menuMonth.Year > 1 Then menuMonth = menuMonth.AddYears(-1)
        RefreshMonthMenu()
        e.Handled = True
    End Sub

    Private Sub NextYear_Click(sender As Object, e As RoutedEventArgs)
        If menuMonth.Year < 9999 Then menuMonth = menuMonth.AddYears(1)
        RefreshMonthMenu()
        e.Handled = True
    End Sub

    Private Sub MoveMonth(delta As Integer)
        If (delta < 0 AndAlso displayMonth = DateTime.MinValue) OrElse (delta > 0 AndAlso displayMonth.Year = 9999 AndAlso displayMonth.Month = 12) Then Return
        displayMonth = displayMonth.AddMonths(delta)
        RenderMonth()
        If MonthMenu.Visibility = Visibility.Visible Then
            menuMonth = displayMonth
            RefreshMonthMenu()
        End If
    End Sub

    Private Sub PreviousMonth_Click(sender As Object, e As RoutedEventArgs)
        MoveMonth(-1)
        e.Handled = True
    End Sub

    Private Sub NextMonth_Click(sender As Object, e As RoutedEventArgs)
        MoveMonth(1)
        e.Handled = True
    End Sub

    Private Sub PickerButton_Click(sender As Object, e As RoutedEventArgs)
        PickerPopup.IsOpen = True
        e.Handled = True
    End Sub

    Private Shared Function FindAncestor(Of T As DependencyObject)(element As DependencyObject) As T
        Dim parent = VisualTreeHelper.GetParent(element)
        While parent IsNot Nothing
            If TypeOf parent Is T Then Return DirectCast(parent, T)
            parent = VisualTreeHelper.GetParent(parent)
        End While
        Return Nothing
    End Function

    Private Sub KeepCellEditing(sender As Object, e As DataGridCellEditEndingEventArgs)
        If PickerPopup.IsOpen AndAlso editingCell IsNot Nothing AndAlso e.Column Is editingCell.Column AndAlso e.Row Is FindAncestor(Of DataGridRow)(editingCell) Then e.Cancel = True
    End Sub

    Private Sub PickerPopup_Closed(sender As Object, e As EventArgs)
        If ReferenceEquals(activePicker.Target, Me) Then activePicker.Target = Nothing
        ShowMonthMenu(False)
        If editingGrid IsNot Nothing Then RemoveHandler editingGrid.CellEditEnding, AddressOf KeepCellEditing
        editingGrid = Nothing
        editingCell = Nothing
    End Sub

    Private Sub PickerPopup_Opened(sender As Object, e As EventArgs)
        Dim previous = TryCast(activePicker.Target, DateTimePicker)
        If previous IsNot Nothing AndAlso previous IsNot Me Then previous.PickerPopup.IsOpen = False
        activePicker.Target = Me
        editingCell = FindAncestor(Of DataGridCell)(Me)
        editingGrid = FindAncestor(Of DataGrid)(Me)
        If editingGrid IsNot Nothing Then AddHandler editingGrid.CellEditEnding, AddressOf KeepCellEditing
        Dim value = If(SelectedDateTime, DateTime.Today)
        selectedDate = value.Date
        displayMonth = New DateTime(value.Year, value.Month, 1)
        ShowMonthMenu(False)
        HourSelector.SelectedIndex = value.Hour
        MinuteSelector.SelectedIndex = value.Minute
        RenderMonth()
    End Sub

    Private Sub ApplyButton_Click(sender As Object, e As RoutedEventArgs)
        If HourSelector.SelectedIndex < 0 OrElse MinuteSelector.SelectedIndex < 0 Then Return
        Dim value = selectedDate.AddHours(HourSelector.SelectedIndex).AddMinutes(MinuteSelector.SelectedIndex)
        Dim changing = New DateTimeChangingEventArgs(value)
        RaiseEvent SelectedDateTimeChanging(Me, changing)
        If changing.Cancel Then Return
        Dim grid = editingGrid
        ' Release the edit guard before writing and committing the actual grid cell.
        PickerPopup.IsOpen = False
        SetCurrentValue(SelectedDateTimeProperty, value)
        Dim binding = GetBindingExpression(SelectedDateTimeProperty)
        If binding IsNot Nothing Then binding.UpdateSource()
        If grid IsNot Nothing Then
            grid.CommitEdit(DataGridEditingUnit.Cell, True)
            grid.CommitEdit(DataGridEditingUnit.Row, True)
        End If
        e.Handled = True
    End Sub

    Private Sub CancelButton_Click(sender As Object, e As RoutedEventArgs)
        PickerPopup.IsOpen = False
        e.Handled = True
    End Sub

    Private Sub PickerPopup_PreviewKeyDown(sender As Object, e As KeyEventArgs)
        If e.Key = Key.Escape Then e.Handled = True
    End Sub
End Class

Public Class DateTimePopup
    Inherits System.Windows.Controls.Primitives.Popup

    Protected Overrides Function GetUIParentCore() As DependencyObject
        ' Prevent the Gantt grid from intercepting calendar input through PlacementTarget.
        Return Nothing
    End Function
End Class

Public Class DateTimeChangingEventArgs
    Inherits CancelEventArgs

    Public Sub New(selectedDateTime As DateTime)
        Me.SelectedDateTime = selectedDateTime
    End Sub

    Public Property SelectedDateTime As DateTime
        Get
            Return selectedValue
        End Get
        Private Set(value As DateTime)
            selectedValue = value
        End Set
    End Property
    Private selectedValue As DateTime
End Class
