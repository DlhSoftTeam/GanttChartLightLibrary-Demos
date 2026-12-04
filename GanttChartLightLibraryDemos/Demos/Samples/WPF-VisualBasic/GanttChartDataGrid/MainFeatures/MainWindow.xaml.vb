Imports DlhSoft.Windows.Controls
Imports DlhSoft.Windows.Data
Imports System.Collections.ObjectModel
Imports System.IO
Imports System.Windows.Threading
Imports Microsoft.Win32

Class MainWindow

    Public Sub New()
        InitializeComponent()

        AddHandler GanttChartDataGrid.PreparingCellForEdit, AddressOf GanttChartDataGrid_PreparingCellForEdit
        Dim applicationName = Me.GetType().Assembly.GetName().Name

        Dim monthStart As DateTime = DateTime.Today.Add(TimeSpan.Parse("08:00:00"))

        Dim itemPlanning As GanttChartItem = GanttChartDataGrid.Items(0)

        Dim itemAnalysis As GanttChartItem = GanttChartDataGrid.Items(1)
        itemAnalysis.Start = monthStart.AddHours(8)
        itemAnalysis.Finish = monthStart.AddDays(3).AddHours(16)
        itemAnalysis.CompletedFinish = itemAnalysis.Start
        itemAnalysis.AssignmentsContent = "Clarissa Candelaria [50%]"

        Dim itemRequirements As GanttChartItem = GanttChartDataGrid.Items(2)
        itemRequirements.Start = monthStart.AddHours(8)
        itemRequirements.Finish = monthStart.AddDays(4).AddHours(16)
        itemRequirements.CompletedFinish = itemRequirements.Start
        itemRequirements.AssignmentsContent = "Clarissa Candelaria [50%], Tyson Lamberson"

        Dim itemReview As GanttChartItem = GanttChartDataGrid.Items(3)
        itemReview.Start = monthStart.AddDays(5).AddHours(16)
        itemReview.CompletedFinish = itemReview.Start
        itemReview.AssignmentsContent = "Clarissa Candelaria"

        Dim itemArhitecture As GanttChartItem = GanttChartDataGrid.Items(4)
        itemArhitecture.Start = monthStart.AddDays(3).AddHours(8)
        itemArhitecture.Finish = monthStart.AddDays(6).AddHours(12)
        itemArhitecture.CompletedFinish = itemArhitecture.Start
        itemArhitecture.AssignmentsContent = "Steven Rush [50%], Meeting room"

        Dim itemDesign As GanttChartItem = GanttChartDataGrid.Items(5)
        itemDesign.Start = monthStart.AddDays(5).AddHours(10)
        itemDesign.Finish = monthStart.AddDays(8).AddHours(12)
        itemDesign.CompletedFinish = itemDesign.Start
        itemDesign.AssignmentsContent = "Steven Rush [50%]"

        Dim itemDevelopment As GanttChartItem = GanttChartDataGrid.Items(6)

        Dim itemStartdevelopment As GanttChartItem = GanttChartDataGrid.Items(7)
        itemStartdevelopment.Start = monthStart.AddHours(8)
        itemStartdevelopment.CompletedFinish = itemStartdevelopment.Start
        itemStartdevelopment.AssignmentsContent = "Steven Rush"

        Dim itemDatetimes As GanttChartItem = GanttChartDataGrid.Items(8)
        itemDatetimes.Start = monthStart.AddDays(3).AddHours(8)
        itemDatetimes.Finish = monthStart.AddDays(6).AddHours(12)
        itemDatetimes.CompletedFinish = monthStart.AddDays(4).AddHours(12)
        itemDatetimes.AssignmentsContent = "Joanna Mcamis"

        Dim itemSchedules As GanttChartItem = GanttChartDataGrid.Items(9)
        itemSchedules.Start = monthStart.AddDays(3).AddHours(8)
        itemSchedules.Finish = monthStart.AddDays(6).AddHours(12)
        itemSchedules.CompletedFinish = monthStart.AddDays(4).AddHours(12)
        itemSchedules.AssignmentsContent = "Clarissa Candelaria"

        Dim itemAutomationtestingfunctions As GanttChartItem = GanttChartDataGrid.Items(10)
        itemAutomationtestingfunctions.Start = monthStart.AddDays(3).AddHours(8)
        itemAutomationtestingfunctions.Finish = monthStart.AddDays(11).AddHours(12)
        itemAutomationtestingfunctions.CompletedFinish = itemAutomationtestingfunctions.Start
        itemAutomationtestingfunctions.AssignmentsContent = "Tyson Lamberson [50%]"

        Dim itemChart As GanttChartItem = GanttChartDataGrid.Items(11)

        Dim itemBars As GanttChartItem = GanttChartDataGrid.Items(12)
        itemBars.Start = monthStart.AddDays(1).AddHours(8)
        itemBars.Finish = monthStart.AddDays(4).AddHours(16)
        itemBars.CompletedFinish = monthStart.AddDays(6).AddHours(16)
        itemBars.AssignmentsContent = "Clarissa Candelaria [50%]"

        Dim itemSummarybars As GanttChartItem = GanttChartDataGrid.Items(13)
        itemSummarybars.Start = monthStart.AddDays(5).AddHours(8)
        itemSummarybars.Finish = monthStart.AddDays(8).AddHours(16)
        itemSummarybars.CompletedFinish = itemSummarybars.Start
        itemSummarybars.AssignmentsContent = "Steven Rush [50%]"

        Dim itemChartReview As GanttChartItem = GanttChartDataGrid.Items(14)
        itemChartReview.Start = monthStart.AddDays(8).AddHours(16)
        itemChartReview.CompletedFinish = itemChartReview.Start

        Dim itemLinks As GanttChartItem = GanttChartDataGrid.Items(15)
        itemLinks.Start = monthStart.AddDays(6).AddHours(8)
        itemLinks.Finish = monthStart.AddDays(9).AddHours(16)
        itemLinks.CompletedFinish = itemLinks.Start
        itemLinks.AssignmentsContent = "Steven Rush [50%]"

        Dim itemDiagramfunctions As GanttChartItem = GanttChartDataGrid.Items(16)
        itemDiagramfunctions.Start = monthStart.AddDays(4).AddHours(8)
        itemDiagramfunctions.Finish = monthStart.AddDays(7).AddHours(12)
        itemDiagramfunctions.CompletedFinish = itemDiagramfunctions.Start
        itemDiagramfunctions.AssignmentsContent = "Tyson Lamberson [50%]"

        Dim itemQualityassurance As GanttChartItem = GanttChartDataGrid.Items(17)
        itemQualityassurance.Start = monthStart.AddDays(1).AddHours(8)
        itemQualityassurance.Finish = monthStart.AddDays(16).AddHours(16)
        itemQualityassurance.CompletedFinish = itemQualityassurance.Start
        itemQualityassurance.AssignmentsContent = "Denis Kaelin, Printer"

        Dim itemProjectdelivery As GanttChartItem = GanttChartDataGrid.Items(18)
        itemProjectdelivery.Start = monthStart.AddDays(9).AddHours(8)
        itemProjectdelivery.Finish = monthStart.AddDays(11).AddHours(12)
        itemProjectdelivery.CompletedFinish = itemProjectdelivery.Start
        itemProjectdelivery.AssignmentsContent = "Clarissa Candelaria, Meeting room"

        Dim itemMaintenance As GanttChartItem = GanttChartDataGrid.Items(19)
        itemMaintenance.Start = monthStart.AddDays(11).AddHours(12)
        itemMaintenance.Finish = monthStart.AddDays(17).AddHours(12)
        itemMaintenance.CompletedFinish = itemMaintenance.Start

        Dim itemMarketing As GanttChartItem = GanttChartDataGrid.Items(20)
        itemMarketing.Start = monthStart.AddDays(9).AddHours(12)
        itemMarketing.Finish = monthStart.AddDays(14).AddHours(12)
        itemMarketing.CompletedFinish = itemMarketing.Start

        Dim itemPreparations As GanttChartItem = GanttChartDataGrid.Items(21)
        itemPreparations.Start = monthStart.AddDays(9).AddHours(8)
        itemPreparations.CompletedFinish = itemPreparations.Start
        itemPreparations.AssignmentsContent = "Joanna Mcamis, Alicia Rock"

        Dim itemColors As GanttChartItem = GanttChartDataGrid.Items(22)
        itemColors.Start = monthStart.AddDays(10).AddHours(8)
        itemColors.Finish = monthStart.AddDays(13).AddHours(12)
        itemColors.CompletedFinish = itemColors.Start
        itemColors.AssignmentsContent = "Joanna Mcamis [25%]"

        Dim itemLogo As GanttChartItem = GanttChartDataGrid.Items(23)
        itemLogo.Start = monthStart.AddDays(10).AddHours(8)
        itemLogo.Finish = monthStart.AddDays(13).AddHours(12)
        itemLogo.CompletedFinish = itemLogo.Start
        itemLogo.AssignmentsContent = "Alicia Rock [25%]"

        Dim itemSamplesapp As GanttChartItem = GanttChartDataGrid.Items(24)
        itemSamplesapp.Start = monthStart.AddDays(10).AddHours(8)
        itemSamplesapp.Finish = monthStart.AddDays(15).AddHours(12)
        itemSamplesapp.CompletedFinish = itemSamplesapp.Start
        itemSamplesapp.AssignmentsContent = "Clarissa Candelaria"

        Dim itemScreenshots As GanttChartItem = GanttChartDataGrid.Items(25)
        itemScreenshots.Start = monthStart.AddDays(11).AddHours(8)
        itemScreenshots.Finish = monthStart.AddDays(14).AddHours(16)
        itemScreenshots.CompletedFinish = itemScreenshots.Start
        itemScreenshots.AssignmentsContent = "Joanna Mcamis"

        Dim itemVideos As GanttChartItem = GanttChartDataGrid.Items(26)
        itemVideos.Start = monthStart.AddDays(14).AddHours(8)
        itemVideos.Finish = monthStart.AddDays(17).AddHours(16)
        itemVideos.CompletedFinish = itemVideos.Start
        itemVideos.AssignmentsContent = "Alicia Rock [50%]"

        itemDevelopment.Predecessors.Add(New PredecessorItem With {.Item = itemPlanning, .DependencyType = DependencyType.StartStart})
        itemArhitecture.Predecessors.Add(New PredecessorItem With {.Item = itemRequirements, .Lag = TimeSpan.FromHours(2)})
        itemDatetimes.Predecessors.Add(New PredecessorItem With {.Item = itemArhitecture})
        itemDatetimes.Predecessors.Add(New PredecessorItem With {.Item = itemDesign})
        itemAutomationtestingfunctions.Predecessors.Add(New PredecessorItem With {.Item = itemSchedules})

        ' Initialize baselines for the tasks used by the baseline display example.
        itemStartdevelopment.BaselineStart = itemStartdevelopment.Start
        itemDatetimes.BaselineStart = itemDatetimes.Start
        itemDatetimes.BaselineFinish = itemDatetimes.Finish
        itemSchedules.BaselineStart = itemSchedules.Start
        itemSchedules.BaselineFinish = itemSchedules.Finish
        itemAutomationtestingfunctions.BaselineStart = itemAutomationtestingfunctions.Start
        itemAutomationtestingfunctions.BaselineFinish = itemAutomationtestingfunctions.Finish


        ' You may uncomment the next lines of code to set default schedule and timeline visibility settings for the Gantt Chart.
        '' Working week: between Tuesday and Saturday.
        'GanttChartDataGrid.WorkingWeekStart = DayOfWeek.Tuesday
        'GanttChartDataGrid.WorkingWeekFinish = DayOfWeek.Saturday
        '' Working day: between 9 AM and 5 PM.
        'GanttChartDataGrid.VisibleDayStart = TimeOfDay.Parse("09:00:00")
        'GanttChartDataGrid.WorkingDayStart = TimeOfDay.Parse("09:00:00")
        'GanttChartDataGrid.VisibleDayFinish = TimeOfDay.Parse("17:00:00")
        'GanttChartDataGrid.WorkingDayFinish = TimeOfDay.Parse("17:00:00")
        '' Optionally, generic nonworking intervals.
        'GanttChartDataGrid.NonworkingIntervals = New ObservableCollection(Of TimeInterval)(New TimeInterval() {New TimeInterval(DateTime.Today.AddDays(1), DateTime.Today.AddDays(1).Add(TimeOfDay.MaxValue)), New TimeInterval(DateTime.Today.AddDays(3), DateTime.Today.AddDays(5).Add(TimeSpan.Parse("12:00:00")))})
        '' Optionally, specific nonworking intervals based on date parameter: recurrent breaks and holidays accepted.
        'GanttChartDataGrid.NonworkingDayIntervalProvider = Function([date])
        '                                                       If [date].Day Mod 3 = 0 Then
        '                                                           Return New DayTimeInterval() {New DayTimeInterval(TimeOfDay.MinValue, TimeOfDay.Parse("12:00:00")), New DayTimeInterval(TimeOfDay.Parse("12:30:00"), TimeOfDay.Parse("13:00:00"))}
        '                                                       ElseIf [date].DayOfWeek <> DayOfWeek.Wednesday Then
        '                                                           Return New DayTimeInterval() {New DayTimeInterval(TimeOfDay.Parse("12:00:00"), TimeOfDay.Parse("13:00:00"))}
        '                                                       End If
        '                                                       Return Nothing
        '                                                   End Function
        '' Alternatively, add working day time breaks using AddWorkingDayTimeBreak or AddWorkingDayTimeBreaks methods.
        ' GanttChartDataGrid.AddWorkingDayTimeBreak(TimeOfDay.Parse("11:30"), TimeOfDay.Parse("12:30"))

        ' You may uncomment the next lines of code to set specific schedule settings for Task 3.
        'itemSchedules.Schedule = New Schedule(DayOfWeek.Sunday, DayOfWeek.Thursday, TimeSpan.Parse("10:00:00"), TimeSpan.Parse("14:00:00"), _
        '                              New TimeInterval() {New TimeInterval(DateTime.Today.AddDays(4), DateTime.Today.AddDays(4).Add(TimeOfDay.MaxValue)), New TimeInterval(DateTime.Today.AddDays(8), DateTime.Today.AddDays(10).Add(TimeSpan.Parse("12:00:00")))}, Function([date])
        '                                                                                                                                                                                                                                                                If [date].Day Mod 10 = 0 Then
        '                                                                                                                                                                                                                                                                    Return New DayTimeInterval() {New DayTimeInterval(TimeOfDay.MinValue, TimeOfDay.Parse("12:00:00")), New DayTimeInterval(TimeOfDay.Parse("12:30:00"), TimeOfDay.Parse("13:00:00"))}
        '                                                                                                                                                                                                                                                                ElseIf [date].DayOfWeek <> DayOfWeek.Monday Then
        '                                                                                                                                                                                                                                                                    Return New DayTimeInterval() {New DayTimeInterval(TimeOfDay.Parse("12:00:00"), TimeOfDay.Parse("13:00:00"))}
        '                                                                                                                                                                                                                                                                End If
        '                                                                                                                                                                                                                                                                Return Nothing
        '                                                                                                                                                                                                                                                            End Function)
        ' GanttChartDataGrid.IsIndividualItemNonworkingTimeHighlighted = True

        ' Optionally, disable auto-scheduling for individual items (i.e. turn on manual scheduling) by setting item.AreDependencyConstraintsEnabled = false (overriding component.AreTaskDependencyConstraintsEnabled == true).
        ' itemRequirements.AreDependencyConstraintsEnabled = False

        ' You may uncomment the next lines of code to test the component performance:
        ' For i As Integer = 26 To 4096
        '    GanttChartDataGrid.Items.Add( _
        '        New GanttChartItem With _
        '        { _
        '            .Content = "Task " + i.ToString(), _
        '            .Start = DateTime.Today.AddDays(5 + i / 20), _
        '            .Finish = DateTime.Today.AddDays(5 + i / 10 + 1) _
        '        })
        ' Next

        ' Optionally, define assignable resources and their images.
        GanttChartDataGrid.AssignableResources = New ObservableCollection(Of String) From {"Clarissa Candelaria", "Tyson Lamberson", "Steven Rush", "Joanna Mcamis", "Denis Kaelin", "Alicia Rock", "Meeting room", "Printer"}
        ' GanttChartDataGrid.DisplayAssignedResourceImagesOnly = True
        GanttChartDataGrid.ResourceImages = New Dictionary(Of String, ImageSource) From {
            {"Clarissa Candelaria", New BitmapImage(New Uri(String.Format("pack://application:,,,/{0};component/Images/Clarissa.png", applicationName), UriKind.Absolute))},
            {"Tyson Lamberson", New BitmapImage(New Uri(String.Format("pack://application:,,,/{0};component/Images/Tyson.png", applicationName), UriKind.Absolute))},
            {"Steven Rush", New BitmapImage(New Uri(String.Format("pack://application:,,,/{0};component/Images/Steven.png", applicationName), UriKind.Absolute))},
            {"Joanna Mcamis", New BitmapImage(New Uri(String.Format("pack://application:,,,/{0};component/Images/Joanna.png", applicationName), UriKind.Absolute))},
            {"Denis Kaelin", New BitmapImage(New Uri(String.Format("pack://application:,,,/{0};component/Images/Denis.png", applicationName), UriKind.Absolute))},
            {"Alicia Rock", New BitmapImage(New Uri(String.Format("pack://application:,,,/{0};component/Images/Alicia.png", applicationName), UriKind.Absolute))},
            {"Meeting room", New BitmapImage(New Uri(String.Format("pack://application:,,,/{0};component/Images/MeetingRoom.png", applicationName), UriKind.Absolute))},
            {"Printer", New BitmapImage(New Uri(String.Format("pack://application:,,,/{0};component/Images/Printer.png", applicationName), UriKind.Absolute))}}

        ' Quantities used when leveling material resources.
        GanttChartDataGrid.ResourceQuantities = New Dictionary(Of String, Double) From {{"Meeting room", 4}, {"Printer", Double.PositiveInfinity}}
        ' Optionally, define task and resource costs.
        ' GanttChartDataGrid.TaskInitiationCost = 5
        itemArhitecture.ExecutionCost = 50
        ' GanttChartDataGrid.DefaultResourceUsageCost = 1
        ' GanttChartDataGrid.SpecificResourceUsageCosts = New Dictionary(Of String, Double) From {{"Clarissa Candelaria", 2}, {"Meeting room", 7}}
        GanttChartDataGrid.DefaultResourceHourCost = 10
        GanttChartDataGrid.SpecificResourceHourCosts = New Dictionary(Of String, Double) From {{"Clarissa Candelaria", 20}, {"Printer", 0.5}}

        ' Optionally, set HasFixedEffort to automatically update item assignment allocation units rather than effort upon duration changes.
        ' itemStartdevelopment.HasFixedEffort = True

        ' Optionally, set RequiresMinSchedulingBreaks to ensure specific items are scheduled with the minimum possible number of nonworking time breaks (e.g. nights, weekends).
        ' itemStartdevelopment.RequiresMinSchedulingBreaks = True

        ' Optionally, set LevelingPrority values to be considered upon leveling resources (default is zero).
        ' itemStartdevelopment.LevelingPriority = 1000

        ' Optionally, set AreHierarchyConstraintsEnabled to false to increase performance when you perform hierarchy validation in your application logic.
        GanttChartDataGrid.AreHierarchyConstraintsEnabled = False

        ' Initialize the control area.
        ScalesComboBox.SelectedIndex = 0
        ShowWeekendsCheckBox.IsChecked = True
        BaselineCheckBox.IsChecked = True
        EnableDependencyConstraintsCheckBox.IsChecked = True
    End Sub

    Private themeResourceDictionary As ResourceDictionary
    Private theme As String = "Coastal-blue"
    Public Sub New(theme As String)
        Me.New()
        Me.theme = theme
        ApplyTemplate()
    End Sub
    Public Overrides Sub OnApplyTemplate()
        LoadTheme()
        MyBase.OnApplyTemplate()
    End Sub
    Private Sub LoadTheme()
        If Not themeResourceDictionary Is Nothing Then
            GanttChartDataGrid.Resources.MergedDictionaries.Remove(themeResourceDictionary)
            themeResourceDictionary = Nothing
        End If
        If theme Is Nothing Or theme = "Default" Or theme = "Aero" Then Return
        themeResourceDictionary = New ResourceDictionary With {.Source = New Uri("/" + Me.GetType().Assembly.GetName().Name + ";component/Themes/" + theme + ".xaml", UriKind.Relative)}
        GanttChartDataGrid.Resources.MergedDictionaries.Add(themeResourceDictionary)
    End Sub

    Public Shared ReadOnly IsSelectedProperty As DependencyProperty = DependencyProperty.RegisterAttached("IsSelected", GetType(Boolean), GetType(MainWindow), New PropertyMetadata(False))
    Public Shared Function GetIsSelected(obj As DependencyObject) As Boolean
        Return CBool(obj.GetValue(IsSelectedProperty))
    End Function
    Public Shared Sub SetIsSelected(obj As DependencyObject, value As Boolean)
        obj.SetValue(IsSelectedProperty, value)
    End Sub

    Private highlightedItem As GanttChartItem
    Private taskToolTipTemplate As DataTemplate
    Private isCompletionThumbDragging As Boolean

    Private Sub CompletionThumb_PreviewMouseLeftButtonDown(sender As Object, e As MouseButtonEventArgs)
        If Not isCompletionThumbDragging Then taskToolTipTemplate = GanttChartDataGrid.ToolTipTemplate
        isCompletionThumbDragging = True
        GanttChartDataGrid.ToolTipTemplate = TryCast(Resources("CompletionOnlyToolTipTemplate"), DataTemplate)
    End Sub

    Private Sub CompletionThumb_PreviewMouseLeftButtonUp(sender As Object, e As MouseButtonEventArgs)
        RestoreTaskToolTipTemplate()
    End Sub

    Private Sub CompletionThumb_LostMouseCapture(sender As Object, e As MouseEventArgs)
        RestoreTaskToolTipTemplate()
    End Sub

    Private Sub RestoreTaskToolTipTemplate()
        If Not isCompletionThumbDragging Then Return
        isCompletionThumbDragging = False
        If taskToolTipTemplate IsNot Nothing Then GanttChartDataGrid.ToolTipTemplate = taskToolTipTemplate
    End Sub

    Private Sub GanttChartDataGrid_MouseLeftButtonUp(sender As Object, e As MouseButtonEventArgs)
        RestoreTaskToolTipTemplate()
        Dim controlPosition = e.GetPosition(GanttChartDataGrid)
        If controlPosition.X < GanttChartDataGrid.ActualWidth - GanttChartDataGrid.GanttChartView.ActualWidth Then Return
        Dim frameworkElement = TryCast(e.OriginalSource, FrameworkElement)
        Dim item = If(frameworkElement Is Nothing, Nothing, TryCast(frameworkElement.DataContext, GanttChartItem))
        If highlightedItem IsNot Nothing Then
            SetIsSelected(highlightedItem, False)
            highlightedItem = Nothing
        End If
        If item Is Nothing Then Return
        highlightedItem = item
        SetIsSelected(highlightedItem, True)
    End Sub

    Private Sub GanttChartDataGrid_PreparingCellForEdit(sender As Object, e As DataGridPreparingCellForEditEventArgs)
        ApplyCellEditorPadding(e.EditingElement)
    End Sub

    Private Shared Sub ApplyCellEditorPadding(element As DependencyObject)
        ' Date/time editors manage their own spacing, including the popup controls.
        If TypeOf element Is DateTimePicker Then Return
        Dim textBox = TryCast(element, TextBox)
        If textBox IsNot Nothing Then
            textBox.Padding = New Thickness(4, 5, 4, 5)
            textBox.VerticalContentAlignment = VerticalAlignment.Center
            Return
        End If
        ' Include the task-name editor generated by the hierarchical column.
        For i = 0 To VisualTreeHelper.GetChildrenCount(element) - 1
            ApplyCellEditorPadding(VisualTreeHelper.GetChild(element, i))
        Next
    End Sub

    ' Control area commands.
    Private Sub EditButton_Click(sender As Object, e As RoutedEventArgs)
        Dim selectedItem As GanttChartItem = TryCast(GanttChartDataGrid.SelectedItem, GanttChartItem)
        If selectedItem Is Nothing Then
            MessageBox.Show("Cannot edit as the selection is empty; you should select an item first.", "Information", MessageBoxButton.OK)
            Return
        End If
        Dim editItemDialog As New EditItemDialog With {.Owner = Application.Current.MainWindow, .DataContext = selectedItem, .Chart = GanttChartDataGrid, .AssignableResources = GanttChartDataGrid.AssignableResources}
        editItemDialog.ShowDialog()
    End Sub
    Private Sub AddNewButton_Click(sender As Object, e As RoutedEventArgs)
        Dim item As New GanttChartItem() With {
         .Content = "New Task",
         .Start = DateTime.Today,
         .Finish = DateTime.Today.AddDays(1)
        }
        GanttChartDataGrid.Items.Add(item)
        GanttChartDataGrid.SelectedItem = item
        GanttChartDataGrid.ScrollTo(item)
        GanttChartDataGrid.ScrollTo(item.Start)
    End Sub
    Private Sub InsertNewButton_Click(sender As Object, e As RoutedEventArgs)
        Dim selectedItem As GanttChartItem = TryCast(GanttChartDataGrid.SelectedItem, GanttChartItem)
        If selectedItem Is Nothing Then
            MessageBox.Show("Cannot insert a new item before selection as the selection is empty; you can either add a new item to the end of the list instead, or select an item first.", "Information", MessageBoxButton.OK)
            Return
        End If
        Dim item As New GanttChartItem() With {
         .Content = "New Task",
         .Indentation = selectedItem.Indentation,
         .Start = DateTime.Today,
         .Finish = DateTime.Today.AddDays(1)
        }
        GanttChartDataGrid.Items.Insert(selectedItem.Index, item)
        GanttChartDataGrid.SelectedItem = item
        GanttChartDataGrid.ScrollTo(item)
        GanttChartDataGrid.ScrollTo(item.Start)
    End Sub
    Private Sub DeleteButton_Click(sender As Object, e As RoutedEventArgs)
        Dim items As New List(Of GanttChartItem)()
        For Each item As GanttChartItem In GanttChartDataGrid.GetSelectedItems()
            items.Add(item)
        Next
        If items.Count <= 0 Then
            MessageBox.Show("Cannot delete the selected item(s) as the selection is empty; select an item first.", "Information", MessageBoxButton.OK)
            Return
        End If
        items.Reverse()
        Dim removableItems As New List(Of GanttChartItem)()
        For Each item As GanttChartItem In items
            If item.HasChildren Then
                MessageBox.Show(String.Format("Cannot delete {0} because it has child items; remove its child items first.", item), "Information", MessageBoxButton.OK)
                Continue For
            End If
            removableItems.Add(item)
        Next
        If removableItems.Count = 0 Then Return
        For Each item In removableItems
            GanttChartDataGrid.Items.Remove(item)
        Next
    End Sub
    Private Sub IncreaseIndentationButton_Click(sender As Object, e As RoutedEventArgs)
        Dim items As New List(Of GanttChartItem)()
        For Each item As GanttChartItem In GanttChartDataGrid.GetSelectedItems()
            items.Add(item)
        Next
        If items.Count <= 0 Then
            MessageBox.Show("Cannot increase indentation for the selected item(s) as the selection is empty; select an item first.", "Information", MessageBoxButton.OK)
            Return
        End If
        ' GanttChartDataGrid.BeginInit()
        For Each item As GanttChartItem In items
            Dim index As Integer = GanttChartDataGrid.IndexOf(item)
            If index > 0 Then
                Dim previousItem As GanttChartItem = GanttChartDataGrid(index - 1)
                If item.Indentation <= previousItem.Indentation Then
                    item.Indentation += 1
                Else
                    MessageBox.Show(String.Format("Cannot increase indentation for {0} because the previous item is its parent item; increase the indentation of its parent item first.", item), "Information", MessageBoxButton.OK)
                End If
            Else
                MessageBox.Show(String.Format("Cannot increase indentation for {0} because it is the first item; insert an item before this one first.", item), "Information", MessageBoxButton.OK)
            End If
        Next
        ' GanttChartDataGrid.EndInit()
    End Sub
    Private Sub DecreaseIndentationButton_Click(sender As Object, e As RoutedEventArgs)
        Dim items As New List(Of GanttChartItem)()
        For Each item As GanttChartItem In GanttChartDataGrid.GetSelectedItems()
            items.Add(item)
        Next
        If items.Count <= 0 Then
            MessageBox.Show("Cannot decrease indentation for the selected item(s) as the selection is empty; select an item first.", "Information", MessageBoxButton.OK)
            Return
        End If
        items.Reverse()
        ' GanttChartDataGrid.BeginInit()
        For Each item As GanttChartItem In items
            If item.Indentation > 0 Then
                Dim index As Integer = GanttChartDataGrid.IndexOf(item)
                Dim nextItem As GanttChartItem = If(index < GanttChartDataGrid.Items.Count - 1, GanttChartDataGrid(index + 1), Nothing)
                If nextItem Is Nothing OrElse item.Indentation >= nextItem.Indentation Then
                    item.Indentation -= 1
                Else
                    MessageBox.Show(String.Format("Cannot increase indentation for {0} because the next item is one of its child items; decrease the indentation of its child items first.", item), "Information", MessageBoxButton.OK)
                End If
            Else
                MessageBox.Show(String.Format("Cannot decrease indentation for {0} because it is on the first indentation level, being a root item.", item), "Information", MessageBoxButton.OK)
            End If
        Next
        ' GanttChartDataGrid.EndInit()
    End Sub
    Private Sub SetColorButton_Click(sender As Object, e As RoutedEventArgs)
        Dim items As New List(Of GanttChartItem)()
        For Each item As GanttChartItem In GanttChartDataGrid.GetSelectedItems()
            items.Add(item)
        Next
        If items.Count <= 0 Then
            MessageBox.Show("Cannot set a custom bar color to the selected item(s) as the selection is empty; select an item first.", "Information", MessageBoxButton.OK)
            Return
        End If
        For Each item As GanttChartItem In items
            GanttChartView.SetStandardBarFill(item, TryCast(Resources("CustomStandardBarFill"), Brush))
            GanttChartView.SetStandardBarStroke(item, TryCast(Resources("CustomStandardBarStroke"), Brush))
            If item.HasChildren OrElse item.IsMilestone Then
                MessageBox.Show(String.Format("The custom bar color was set to {0}, but its appearance won't change until it becomes a standard task (currently it is a {1} task).", item, If(item.HasChildren, "summary", "milestone")), "Information", MessageBoxButton.OK)
                Continue For
            End If
        Next
    End Sub
    Private Sub CopyButton_Click(sender As Object, e As RoutedEventArgs)
        If (GanttChartDataGrid.GetSelectedItemCount() <= 0) Then
            MessageBox.Show("Cannot copy selected item(s) as the selection is empty; select an item first.", "Information", MessageBoxButton.OK)
        End If
        GanttChartDataGrid.Copy()
    End Sub
    Private Sub PasteButton_Click(sender As Object, e As RoutedEventArgs)
        GanttChartDataGrid.Paste()
    End Sub
    Private Sub MoveUpButton_Click(sender As Object, e As RoutedEventArgs)
        If GanttChartDataGrid.GetSelectedItemCount() <= 0 Then
            MessageBox.Show("Cannot move selected item(s) as the selection is empty; select an item first.", "Information", MessageBoxButton.OK)
            Return
        End If
        Dim selectedItems = GanttChartDataGrid.GetSelectedItems().ToArray()
        If selectedItems.Select(Function(i) i.Parent).Distinct().Count() > 1 Then
            MessageBox.Show("Cannot move selected item(s) as the selection includes items that have different parents; select only root items or only items having the same parent.", "Information", MessageBoxButton.OK)
            Return
        End If
        ' GanttChartDataGrid.BeginInit()
        For Each item As GanttChartItem In selectedItems
            GanttChartDataGrid.MoveUp(item, True, True)
        Next
        ' GanttChartDataGrid.EndInit()
        GanttChartDataGrid.SelectedItems.Clear()
        For Each item As GanttChartItem In selectedItems
            GanttChartDataGrid.SelectedItems.Add(item)
        Next
    End Sub
    Private Sub MoveDownButton_Click(sender As Object, e As RoutedEventArgs)
        If GanttChartDataGrid.GetSelectedItemCount() <= 0 Then
            MessageBox.Show("Cannot move selected item(s) as the selection is empty; select an item first.", "Information", MessageBoxButton.OK)
            Return
        End If
        Dim selectedItems = GanttChartDataGrid.GetSelectedItems().Reverse().ToArray()
        If selectedItems.Select(Function(i) i.Parent).Distinct().Count() > 1 Then
            MessageBox.Show("Cannot move selected item(s) as the selection includes items that have different parents; select only root items or only items having the same parent.", "Information", MessageBoxButton.OK)
            Return
        End If
        ' GanttChartDataGrid.BeginInit()
        For Each item As GanttChartItem In selectedItems
            GanttChartDataGrid.MoveDown(item, True, True)
        Next
        ' GanttChartDataGrid.EndInit()
        GanttChartDataGrid.SelectedItems.Clear()
        For Each item As GanttChartItem In selectedItems
            GanttChartDataGrid.SelectedItems.Add(item)
        Next
    End Sub
    Private Sub UndoButton_Click(sender As Object, e As RoutedEventArgs)
        If GanttChartDataGrid.CanUndo() Then
            GanttChartDataGrid.Undo()
        Else
            MessageBox.Show("Currently there is no recorded action in the undo queue; perform an action first.", "Information", MessageBoxButton.OK)
        End If
    End Sub
    Private Sub RedoButton_Click(sender As Object, e As RoutedEventArgs)
        If GanttChartDataGrid.CanRedo() Then
            GanttChartDataGrid.Redo()
        Else
            MessageBox.Show("Currently there is no recorded action in the redo queue; perform an action and undo it first.", "Information", MessageBoxButton.OK)
        End If
    End Sub
    Private Sub ScaleTypeComboBox_SelectionChanged(sender As Object, e As SelectionChangedEventArgs)
        Dim selectedComboBoxItem As ComboBoxItem = TryCast(ScalesComboBox.SelectedItem, ComboBoxItem)
        Dim scalesResourceKey As String = TryCast(selectedComboBoxItem.Tag, String)
        Dim scales As ScaleCollection = TryCast(Resources(scalesResourceKey), ScaleCollection)
        GanttChartDataGrid.Scales = scales
    End Sub
    Private Sub ZoomCheckBox_Checked(sender As Object, e As RoutedEventArgs)
        originalZoom = GanttChartDataGrid.HourWidth
        GanttChartDataGrid.HourWidth = originalZoom * 2
    End Sub
    Private Sub ZoomCheckBox_Unchecked(sender As Object, e As RoutedEventArgs)
        GanttChartDataGrid.HourWidth = originalZoom
    End Sub
    Private originalZoom As Double
    Private Sub IncreaseTimelinePageButton_Click(sender As Object, e As RoutedEventArgs)
        GanttChartDataGrid.TimelinePageFinish += pageUpdateAmount
        GanttChartDataGrid.TimelinePageStart += pageUpdateAmount
    End Sub
    Private Sub DecreaseTimelinePageButton_Click(sender As Object, e As RoutedEventArgs)
        GanttChartDataGrid.TimelinePageFinish -= pageUpdateAmount
        GanttChartDataGrid.TimelinePageStart -= pageUpdateAmount
    End Sub
    Private Sub FitToTimelinePageCheckBox_Checked(sender As Object, e As RoutedEventArgs)
        ZoomCheckBox.IsChecked = False
        ZoomCheckBox.IsEnabled = False
        GanttChartDataGrid.IsFittingToTimelinePageEnabled = True
    End Sub
    Private Sub FitToTimelinePageCheckBox_Unchecked(sender As Object, e As RoutedEventArgs)
        GanttChartDataGrid.IsFittingToTimelinePageEnabled = False
        ZoomCheckBox.IsEnabled = True
    End Sub
    Private ReadOnly pageUpdateAmount As TimeSpan = TimeSpan.FromDays(7)
    Private Sub ShowWeekendsCheckBox_Checked(sender As Object, e As RoutedEventArgs)
        GanttChartDataGrid.VisibleWeekStart = DayOfWeek.Sunday
        GanttChartDataGrid.VisibleWeekFinish = DayOfWeek.Saturday
        WorkOnWeekendsCheckBox.IsEnabled = True
    End Sub
    Private Sub ShowWeekendsCheckBox_Unchecked(sender As Object, e As RoutedEventArgs)
        WorkOnWeekendsCheckBox.IsChecked = False
        WorkOnWeekendsCheckBox.IsEnabled = False
        GanttChartDataGrid.VisibleWeekStart = DayOfWeek.Monday
        GanttChartDataGrid.VisibleWeekFinish = DayOfWeek.Friday
    End Sub
    Private Sub WorkOnWeekendsCheckBox_Checked(sender As Object, e As RoutedEventArgs)
        GanttChartDataGrid.WorkingWeekStart = DayOfWeek.Sunday
        GanttChartDataGrid.WorkingWeekFinish = DayOfWeek.Saturday
    End Sub
    Private Sub WorkOnWeekendsCheckBox_Unchecked(sender As Object, e As RoutedEventArgs)
        GanttChartDataGrid.WorkingWeekStart = DayOfWeek.Monday
        GanttChartDataGrid.WorkingWeekFinish = DayOfWeek.Friday
    End Sub
    Private Sub BaselineCheckBox_Checked(sender As Object, e As RoutedEventArgs)
        GanttChartDataGrid.IsBaselineVisible = True
    End Sub
    Private Sub BaselineCheckBox_Unchecked(sender As Object, e As RoutedEventArgs)
        GanttChartDataGrid.IsBaselineVisible = False
    End Sub
    Private Sub CriticalPathCheckBox_Checked(sender As Object, e As RoutedEventArgs)
        EditButton.IsEnabled = False
        AddNewButton.IsEnabled = False
        InsertNewButton.IsEnabled = False
        IncreaseIndentationButton.IsEnabled = False
        DecreaseIndentationButton.IsEnabled = False
        DeleteButton.IsEnabled = False
        PasteButton.IsEnabled = False
        UndoButton.IsEnabled = False
        RedoButton.IsEnabled = False
        SetColorButton.IsEnabled = False
        SplitRemainingWorkButton.IsEnabled = False
        LevelResourcesButton.IsEnabled = False
        EnableDependencyConstraintsCheckBox.IsEnabled = False
        ScheduleChartButton.IsEnabled = False
        LoadProjectXmlButton.IsEnabled = False
        GanttChartDataGrid.IsReadOnly = True
        Dim criticalDelay As TimeSpan = TimeSpan.FromHours(8)
        For Each item As GanttChartItem In GanttChartDataGrid.Items
            If item.HasChildren Then Continue For
            SetCriticalPathHighlighting(item, GanttChartDataGrid.IsCritical(item, criticalDelay))
        Next
    End Sub
    Private Sub CriticalPathCheckBox_Unchecked(sender As Object, e As RoutedEventArgs)
        For Each item As GanttChartItem In GanttChartDataGrid.Items
            If item.HasChildren Then Continue For
            SetCriticalPathHighlighting(item, False)
        Next
        GanttChartDataGrid.IsReadOnly = False
        EditButton.IsEnabled = True
        AddNewButton.IsEnabled = True
        InsertNewButton.IsEnabled = True
        IncreaseIndentationButton.IsEnabled = True
        DecreaseIndentationButton.IsEnabled = True
        DeleteButton.IsEnabled = True
        PasteButton.IsEnabled = True
        UndoButton.IsEnabled = True
        RedoButton.IsEnabled = True
        SetColorButton.IsEnabled = True
        SplitRemainingWorkButton.IsEnabled = True
        LevelResourcesButton.IsEnabled = True
        EnableDependencyConstraintsCheckBox.IsEnabled = True
        ScheduleChartButton.IsEnabled = True
        LoadProjectXmlButton.IsEnabled = True
    End Sub
    Private Sub SetCriticalPathHighlighting(item As GanttChartItem, isHighlighted As Boolean)
        If Not item.IsMilestone Then
            GanttChartView.SetStandardBarFill(item, If(isHighlighted, TryCast(Resources("CustomStandardBarFill"), Brush), GanttChartDataGrid.StandardBarFill))
            GanttChartView.SetStandardBarStroke(item, If(isHighlighted, TryCast(Resources("CustomStandardBarStroke"), Brush), GanttChartDataGrid.StandardBarStroke))
        Else
            GanttChartView.SetMilestoneBarFill(item, If(isHighlighted, TryCast(Resources("CustomStandardBarFill"), Brush), GanttChartDataGrid.MilestoneBarFill))
            GanttChartView.SetMilestoneBarStroke(item, If(isHighlighted, TryCast(Resources("CustomStandardBarStroke"), Brush), GanttChartDataGrid.MilestoneBarStroke))
        End If
    End Sub
    Private Sub SplitRemainingWorkButton_Click(sender As Object, e As RoutedEventArgs)
        Dim selectedItem As GanttChartItem = GanttChartDataGrid.SelectedItem
        If selectedItem Is Nothing Or selectedItem.HasChildren Or selectedItem.IsMilestone Or Not selectedItem.HasStarted Or selectedItem.IsCompleted Then
            MessageBox.Show("Cannot split work as the selection is empty or the selected item does not represent a standard task in progress; you should select an appropriate item first.", "Information", MessageBoxButton.OK)
            Return
        End If
        GanttChartDataGrid.SplitRemainingWork(selectedItem, " (rem. work)", " (compl. work)")
    End Sub
    Private Sub ScheduleChartButton_Click(sender As Object, e As RoutedEventArgs)
        Dim originalOpacity As Double = Opacity
        Opacity = 0.5
        GanttChartDataGrid.UnassignedScheduleChartItemContent = "(Unassigned)" ' Optional
        Dim scheduleChartItems As ObservableCollection(Of ScheduleChartItem) = GanttChartDataGrid.GetScheduleChartItems()
        Dim scheduleChartWindow As New Window() With {
         .Owner = Application.Current.MainWindow, .Title = "Schedule Chart",
         .Width = 640, .Height = 480,
         .WindowStartupLocation = WindowStartupLocation.CenterOwner, .ResizeMode = ResizeMode.CanResize,
         .Content = New ScheduleChartDataGrid() With {
          .Items = scheduleChartItems, .DataGridWidth = New GridLength(0.2, GridUnitType.Star),
          .UseMultipleLinesPerRow = True, .AreIndividualItemAppearanceSettingsApplied = True, .IsAlternatingItemBackgroundInverted = True, .UnassignedScheduleChartItemContent = GanttChartDataGrid.UnassignedScheduleChartItemContent
         }
        }
        If Not themeResourceDictionary Is Nothing Then CType(scheduleChartWindow.Content, FrameworkElement).Resources.MergedDictionaries.Add(themeResourceDictionary)
        scheduleChartWindow.ShowDialog()
        GanttChartDataGrid.UpdateChangesFromScheduleChartItems(scheduleChartItems)
        GanttChartDataGrid.DisposeScheduleChartItems(scheduleChartItems)
        Opacity = originalOpacity
    End Sub
    Private Sub LoadChartButton_Click(sender As Object, e As RoutedEventArgs)
        Dim originalOpacity As Double = Opacity
        Opacity = 0.5
        Dim loadChartItems As ObservableCollection(Of LoadChartItem) = GanttChartDataGrid.GetLoadChartItems()
        selectedLoadChartItemContainer = New ObservableCollection(Of LoadChartItem)
        loadChartResourceComboBox = New ComboBox With {.ItemsSource = loadChartItems, .DisplayMemberPath = "Content", .Margin = New Thickness(4)}
        AddHandler loadChartResourceComboBox.SelectionChanged, AddressOf LoadChartResourceComboBoxSelectionChanged
        If loadChartResourceComboBox.Items.Count > 0 Then loadChartResourceComboBox.SelectedIndex = 0
        Dim dockPanel As New DockPanel()
        dockPanel.Children.Add(loadChartResourceComboBox)
        DockPanel.SetDock(loadChartResourceComboBox, Dock.Top)
        dockPanel.Children.Add(New LoadChartView() With {
          .Items = selectedLoadChartItemContainer,
          .ItemHeight = 170, .BarHeight = 166, .Height = 230, .Margin = New Thickness(4, 0, 4, 4), .VerticalAlignment = VerticalAlignment.Top
        })
        Dim loadChartWindow As New Window() With {
         .Owner = Application.Current.MainWindow, .Title = "Load Chart",
         .Width = 640, .Height = 300,
         .WindowStartupLocation = WindowStartupLocation.CenterOwner, .ResizeMode = ResizeMode.CanMinimize,
         .Content = dockPanel
        }
        If Not themeResourceDictionary Is Nothing Then
            Dim loadChartView = CType(dockPanel.Children(dockPanel.Children.Count - 1), LoadChartView)
            loadChartView.Resources.MergedDictionaries.Add(themeResourceDictionary)
            loadChartView.BarHeight = loadChartView.BarHeight - 15
            loadChartView.ItemHeight = loadChartView.ItemHeight - 15
        End If
        loadChartWindow.ShowDialog()
        GanttChartDataGrid.DisposeLoadChartItems(loadChartItems)
        Opacity = originalOpacity
    End Sub
    Private loadChartResourceComboBox As ComboBox
    Private selectedLoadChartItemContainer As ObservableCollection(Of LoadChartItem)
    Private Sub LoadChartResourceComboBoxSelectionChanged(sender As Object, e As SelectionChangedEventArgs)
        selectedLoadChartItemContainer.Clear()
        selectedLoadChartItemContainer.Add(TryCast(loadChartResourceComboBox.SelectedItem, LoadChartItem))
    End Sub
    Private Sub EditResourcesButton_Click(sender As Object, e As RoutedEventArgs)
        Dim originalOpacity As Double = Opacity
        Opacity = 0.5
        Dim resourceItems = GanttChartDataGrid.AssignableResources
        Dim dockPanel = New DockPanel()
        Dim resourceListBox = New ListBox() With {.ItemsSource = resourceItems, .SelectionMode = SelectionMode.Extended, .TabIndex = 2, .Margin = New Thickness(4)}
        Dim commandsDockPanel = New DockPanel() With {.Margin = New Thickness(4, 0, 4, 4)}
        DockPanel.SetDock(commandsDockPanel, Dock.Bottom)
        dockPanel.Children.Add(commandsDockPanel)
        Dim newResourceTextBox = New TextBox() With {.TabIndex = 0, .Margin = New Thickness(0, 0, 4, 0)}
        Dim addResourceButton = New Button() With {.Content = "Add", .IsDefault = True, .TabIndex = 1, .Margin = New Thickness(0, 0, 4, 0)}
        DockPanel.SetDock(addResourceButton, Dock.Right)
        Dim deleteResourcesButton = New Button() With {.Content = "Delete", .TabIndex = 3, .Margin = New Thickness(4, 0, 0, 0)}
        DockPanel.SetDock(deleteResourcesButton, Dock.Right)
        commandsDockPanel.Children.Add(deleteResourcesButton)
        commandsDockPanel.Children.Add(addResourceButton)
        commandsDockPanel.Children.Add(newResourceTextBox)
        dockPanel.Children.Add(resourceListBox)
        AddHandler addResourceButton.Click,
            Sub()
                Dim newResource = newResourceTextBox.Text
                If Not String.IsNullOrEmpty(newResource) AndAlso Not resourceItems.Contains(newResource) Then
                    resourceItems.Add(newResource)
                End If
                newResourceTextBox.Clear()
                resourceListBox.SelectedItem = newResource
            End Sub
        AddHandler deleteResourcesButton.Click,
            Sub()
                Dim removedResources As New List(Of String)()
                For Each resource As String In resourceListBox.SelectedItems
                    removedResources.Add(resource)
                Next
                For Each resource As String In removedResources
                    resourceItems.Remove(resource)
                Next
                newResourceTextBox.Clear()
            End Sub
        Dim resourceWindow As New Window() With {
         .Owner = Application.Current.MainWindow, .Title = "Resources",
         .Width = 640, .Height = 300,
         .WindowStartupLocation = WindowStartupLocation.CenterOwner, .ResizeMode = ResizeMode.CanMinimize,
         .Content = dockPanel
        }
        resourceWindow.ShowDialog()
        Opacity = originalOpacity
    End Sub
    Private Sub PertChartButton_Click(sender As Object, e As RoutedEventArgs)
        Dim originalOpacity As Double = Opacity
        Opacity = 0.5
        ' Optionally, specify a maximum indentation level to consider when generating PERT items as a parameter to the GetPertChartItems method call.
        Dim pertChartItems As ObservableCollection(Of DlhSoft.Windows.Controls.Pert.PertChartItem) = GanttChartDataGrid.GetPertChartItems()
        pertChartView = New Pert.PertChartView() With {
          .Items = pertChartItems,
          .PredecessorToolTipTemplate = TryCast(Resources("PertChartPredecessorToolTipTemplate"), DataTemplate)
        }
        Dim pertChartWindow As New Window() With {
         .Owner = Application.Current.MainWindow, .Title = "PERT Chart",
         .Width = 640, .Height = 480,
         .WindowStartupLocation = WindowStartupLocation.CenterOwner, .ResizeMode = ResizeMode.CanResize,
         .Content = pertChartView
        }
        ' Optionally, highlight the critical path.
        AddHandler pertChartView.AsyncPresentationCompleted, TryCast(AddressOf PertChartViewHighlightCriticalPathInternal, EventHandler)
        If Not themeResourceDictionary Is Nothing Then CType(pertChartWindow.Content, FrameworkElement).Resources.MergedDictionaries.Add(themeResourceDictionary)
        pertChartWindow.ShowDialog()
        GanttChartDataGrid.DisposePertChartItems(pertChartItems)
        Opacity = originalOpacity
    End Sub
    Private Sub PertChartViewHighlightCriticalPathInternal(sender As Object, e As EventArgs)
        For Each item In pertChartView.GetCriticalItems()
            Pert.PertChartView.SetShapeStroke(item, Brushes.Red)
            Pert.PertChartView.SetTextForeground(item, Brushes.Red)
        Next
        For Each predecessorItem In pertChartView.GetCriticalDependencies()
            Pert.PertChartView.SetDependencyLineStroke(predecessorItem, Brushes.Red)
            Pert.PertChartView.SetDependencyTextForeground(predecessorItem, Brushes.Red)
        Next
    End Sub
    Private pertChartView As Pert.PertChartView
    Private Sub NetworkDiagramButton_Click(sender As Object, e As RoutedEventArgs)
        Dim originalOpacity As Double = Opacity
        Opacity = 0.5
        ' Optionally, specify a maximum indentation level to consider when generating network items as a parameter to the GetNetworkDiagramItems method call.
        Dim networkDiagramItems As ObservableCollection(Of DlhSoft.Windows.Controls.Pert.NetworkDiagramItem) = GanttChartDataGrid.GetNetworkDiagramItems()
        networkDiagramView = New Pert.NetworkDiagramView() With {
          .Items = networkDiagramItems
        }
        Dim networkDiagramWindow As New Window() With {
         .Owner = Application.Current.MainWindow, .Title = "Network Diagram",
         .Width = 960, .Height = 600,
         .WindowStartupLocation = WindowStartupLocation.CenterOwner, .ResizeMode = ResizeMode.CanResize,
         .Content = networkDiagramView
        }
        ' Optionally, reposition start and finish milestones between the first and second rows of the view.
        AddHandler networkDiagramView.AsyncPresentationCompleted, TryCast(AddressOf NetworkDiagramViewRepositionEndsInternal, EventHandler)
        ' Optionally, highlight the critical path.
        AddHandler networkDiagramView.AsyncPresentationCompleted, TryCast(AddressOf NetworkDiagramViewHighlightCriticalPathInternal, EventHandler)
        If Not themeResourceDictionary Is Nothing Then CType(networkDiagramWindow.Content, FrameworkElement).Resources.MergedDictionaries.Add(themeResourceDictionary)
        networkDiagramWindow.ShowDialog()
        GanttChartDataGrid.DisposeNetworkDiagramItems(networkDiagramItems)
        Opacity = originalOpacity
    End Sub
    Private Sub NetworkDiagramViewRepositionEndsInternal(sender As Object, e As EventArgs)
        networkDiagramView.RepositionEnds()
    End Sub
    Private Sub NetworkDiagramViewHighlightCriticalPathInternal(sender As Object, e As EventArgs)
        For Each item In networkDiagramView.GetCriticalItems()
            Pert.NetworkDiagramView.SetShapeStroke(item, Brushes.Red)
        Next
        For Each predecessorItem In networkDiagramView.GetCriticalDependencies()
            Pert.NetworkDiagramView.SetDependencyLineStroke(predecessorItem, Brushes.Red)
        Next
    End Sub
    Private networkDiagramView As Pert.NetworkDiagramView
    Private Sub LevelResourcesButton_Click(sender As Object, e As RoutedEventArgs)
        GanttChartDataGrid.LevelResources()
    End Sub
    Private Sub ProjectStatisticsButton_Click(sender As Object, e As RoutedEventArgs)
        Dim statistics = String.Format("Start:" & vbTab & "{0:d}" & vbCrLf & "Finish:" & vbTab & "{1:d}" & vbCrLf & "Effort:" & vbTab & "{2:0.##}h" & vbCrLf & "Compl.:" & vbTab & "{3:0.##%}" & vbCrLf & "Cost:" & vbTab & "${4:0.##}",
                                       GanttChartDataGrid.GetProjectStart(), GanttChartDataGrid.GetProjectFinish(),
                                       GanttChartDataGrid.GetProjectEffort().TotalHours, GanttChartDataGrid.GetProjectCompletion(),
                                       GanttChartDataGrid.GetProjectCost())
        MessageBox.Show(statistics, "Project statistics", MessageBoxButton.OK, MessageBoxImage.Information)
    End Sub
    Private Sub EnableDependencyConstraintsCheckBox_Checked(sender As Object, e As RoutedEventArgs)
        GanttChartDataGrid.AreTaskDependencyConstraintsEnabled = True
    End Sub
    Private Sub EnableDependencyConstraintsCheckBox_Unchecked(sender As Object, e As RoutedEventArgs)
        GanttChartDataGrid.AreTaskDependencyConstraintsEnabled = False
    End Sub
    Private Sub SaveProjectXmlButton_Click(sender As Object, e As RoutedEventArgs)
        ' Select a Project XML file to save data to.
        Dim saveFileDialog As New SaveFileDialog With {.Title = "Save Project XML", .Filter = "Project XML files|*.xml", .DefaultExt = ".xml"}
        If saveFileDialog.ShowDialog() <> True Then Return
        Dim assignableResources = GanttChartDataGrid.AssignableResources
        Using stream As Stream = saveFileDialog.OpenFile()
            GanttChartDataGrid.SaveProjectXml(stream)
        End Using
    End Sub
    Private Sub LoadProjectXmlButton_Click(sender As Object, e As RoutedEventArgs)
        ' Select a Project XML file to load data from.
        Dim openFileDialog As New OpenFileDialog With {.Title = "Load Project XML", .Filter = "Project XML files|*.xml", .Multiselect = False}
        If openFileDialog.ShowDialog() <> True Then Return
        Dim assignableResources = GanttChartDataGrid.AssignableResources
        Using stream As Stream = openFileDialog.OpenFile()
            GanttChartDataGrid.LoadProjectXml(stream)
        End Using
        GanttChartDataGrid.ScrollToVerticalOffset(0)
    End Sub
    Private Sub PrintButton_Click(sender As Object, e As RoutedEventArgs)
        GanttChartDataGrid.Print("GanttChartDataGrid Sample Document")
    End Sub
    Private Sub ExportImageButton_Click(sender As Object, e As RoutedEventArgs)
        GanttChartDataGrid.Export(TryCast(AddressOf ExportImageInternal, Action))
    End Sub
    Private Sub ExportImageInternal()
        Dim saveFileDialog As New Microsoft.Win32.SaveFileDialog() With {
         .Title = "Export Image To",
         .Filter = "PNG image files|*.png"
        }
        If saveFileDialog.ShowDialog() <> True Then Return
        Dim bitmapSource As BitmapSource = GanttChartDataGrid.GetExportBitmapSource(96 * 2)
        Using stream As IO.Stream = saveFileDialog.OpenFile()
            Dim pngBitmapEncoder As New PngBitmapEncoder()
            pngBitmapEncoder.Frames.Add(BitmapFrame.Create(bitmapSource))
            pngBitmapEncoder.Save(stream)
        End Using
    End Sub
End Class
