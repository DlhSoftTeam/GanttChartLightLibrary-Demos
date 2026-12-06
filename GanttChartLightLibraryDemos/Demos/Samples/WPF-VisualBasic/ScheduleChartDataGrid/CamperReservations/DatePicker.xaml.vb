Imports System.Globalization
Imports System.Windows.Controls
Imports System.Windows.Input
Imports System.Windows.Media

Partial Public Class DatePicker
    Inherits UserControl

    Private Shared ReadOnly activePicker As New WeakReference(Nothing)
    Private displayMonth, menuMonth, selectedDateValue As Date

    Public Sub New()
        InitializeComponent()
        ' Keep calendar input separate from the chart hosting this picker.
        DirectCast(PickerPopup.Parent, Panel).Children.Remove(PickerPopup)
        PickerPopup.PlacementTarget = PickerButton
        AddHandler Unloaded, Sub(sender, e) PickerPopup.IsOpen = False
    End Sub

    Public Shared ReadOnly SelectedDateProperty As DependencyProperty = DependencyProperty.Register(
        "SelectedDate", GetType(Date?), GetType(DatePicker),
        New FrameworkPropertyMetadata(Nothing, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault))

    Public Property SelectedDate As Date?
        Get
            Return CType(GetValue(SelectedDateProperty), Date?)
        End Get
        Set(value As Date?)
            SetValue(SelectedDateProperty, value)
        End Set
    End Property

    Private Function CalendarButton(text As String) As Button
        Return New Button With {.Content = text, .Style = DirectCast(Resources("CalendarButton"), Style), .MinHeight = 24, .FontSize = 11}
    End Function

    Private Sub RenderMonth()
        MonthHeading.Content = displayMonth.ToString("MMMM yyyy", CultureInfo.CurrentCulture)
        PreviousMonthButton.IsEnabled = displayMonth > Date.MinValue
        NextMonthButton.IsEnabled = displayMonth.Year < 9999 OrElse displayMonth.Month < 12
        WeekdayLabels.Children.Clear()
        DayButtons.Children.Clear()
        Dim format = CultureInfo.CurrentCulture.DateTimeFormat
        Dim firstDay = CInt(format.FirstDayOfWeek)
        For i As Integer = 0 To 6
            WeekdayLabels.Children.Add(New TextBlock With {.Text = format.AbbreviatedDayNames((firstDay + i) Mod 7), .HorizontalAlignment = HorizontalAlignment.Center, .Margin = New Thickness(0, 2, 0, 2)})
        Next
        Dim offset = (CInt(displayMonth.DayOfWeek) - firstDay + 7) Mod 7
        For i As Integer = 0 To 41
            Dim ticks = displayMonth.Ticks + CLng(i - offset) * TimeSpan.TicksPerDay
            If ticks < Date.MinValue.Ticks OrElse ticks > Date.MaxValue.Ticks Then
                DayButtons.Children.Add(New Border())
                Continue For
            End If
            Dim current As New Date(ticks)
            Dim button = CalendarButton(current.Day.ToString(CultureInfo.CurrentCulture))
            button.Tag = current
            button.Foreground = If(current.Month = displayMonth.Month, DirectCast(Resources("CalendarTextBrush"), Brush), Brushes.Gray)
            button.Background = If(current = selectedDateValue, DirectCast(Resources("CalendarSelectionBrush"), Brush), Brushes.Transparent)
            If current = Date.Today Then button.BorderBrush = DirectCast(Resources("CalendarTodayBrush"), Brush)
            System.Windows.Automation.AutomationProperties.SetName(button, current.ToString("D", CultureInfo.CurrentCulture))
            AddHandler button.Click, AddressOf Day_Click
            DayButtons.Children.Add(button)
        Next
    End Sub

    Private Sub Day_Click(sender As Object, e As RoutedEventArgs)
        selectedDateValue = DirectCast(DirectCast(sender, Button).Tag, Date)
        displayMonth = New Date(selectedDateValue.Year, selectedDateValue.Month, 1)
        RenderMonth()
        e.Handled = True
    End Sub

    Private Sub RefreshMonthMenu()
        NearbyMonths.Children.Clear()
        Dim index = (menuMonth.Year - 1) * 12 + menuMonth.Month - 1
        For i As Integer = Math.Max(0, index - 3) To Math.Min(119987, index + 3)
            Dim month As New Date(i \ 12 + 1, i Mod 12 + 1, 1)
            Dim button = CalendarButton(month.ToString("MMMM yyyy", CultureInfo.CurrentCulture))
            button.Tag = month
            button.FontWeight = FontWeights.SemiBold
            If month = displayMonth Then button.Background = DirectCast(Resources("CalendarSelectionBrush"), Brush)
            AddHandler button.Click, AddressOf Month_Click
            NearbyMonths.Children.Add(button)
        Next
    End Sub

    Private Sub Month_Click(sender As Object, e As RoutedEventArgs)
        displayMonth = DirectCast(DirectCast(sender, Button).Tag, Date)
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
        If (delta < 0 AndAlso displayMonth = Date.MinValue) OrElse (delta > 0 AndAlso displayMonth.Year = 9999 AndAlso displayMonth.Month = 12) Then Return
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
    Private Sub PickerPopup_Closed(sender As Object, e As EventArgs)
        If Object.ReferenceEquals(activePicker.Target, Me) Then activePicker.Target = Nothing
        ShowMonthMenu(False)
    End Sub
    Private Sub PickerPopup_Opened(sender As Object, e As EventArgs)
        Dim previous = TryCast(activePicker.Target, DatePicker)
        If previous IsNot Nothing AndAlso previous IsNot Me Then previous.PickerPopup.IsOpen = False
        activePicker.Target = Me
        Dim value = If(SelectedDate, Date.Today)
        selectedDateValue = value.Date
        displayMonth = New Date(value.Year, value.Month, 1)
        ShowMonthMenu(False)
        RenderMonth()
    End Sub
    Private Sub ApplyButton_Click(sender As Object, e As RoutedEventArgs)
        PickerPopup.IsOpen = False
        SetCurrentValue(SelectedDateProperty, selectedDateValue)
        Dim binding = GetBindingExpression(SelectedDateProperty)
        If binding IsNot Nothing Then binding.UpdateSource()
        e.Handled = True
    End Sub
    Private Sub CancelButton_Click(sender As Object, e As RoutedEventArgs)
        PickerPopup.IsOpen = False
        e.Handled = True
    End Sub
    Private Sub PickerPopup_PreviewKeyDown(sender As Object, e As KeyEventArgs)
        If e.Key = Key.Escape Then
            PickerPopup.IsOpen = False
            e.Handled = True
        End If
    End Sub
End Class

Public Class DatePopup
    Inherits System.Windows.Controls.Primitives.Popup

    Protected Overrides Function GetUIParentCore() As DependencyObject
        ' Do not route calendar input back to the chart through PlacementTarget.
        Return Nothing
    End Function
End Class
