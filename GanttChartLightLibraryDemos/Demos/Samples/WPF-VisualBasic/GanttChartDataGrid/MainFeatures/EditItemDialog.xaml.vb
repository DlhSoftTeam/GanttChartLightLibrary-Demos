Imports System.Collections.ObjectModel
Imports System.ComponentModel
Imports System.Globalization
Imports System.Text
Imports DlhSoft.Windows.Controls
Imports ChartControl = DlhSoft.Windows.Controls.GanttChartDataGrid

Public Class EditItemDialog
    Public Property Chart As ChartControl
    Private assignableResourcesValue As IList(Of String)
    Public Property AssignableResources As IList(Of String)
        Get
            Return assignableResourcesValue
        End Get
        Friend Set(value As IList(Of String))
            assignableResourcesValue = value
        End Set
    End Property
    Private ReadOnly Property Task As GanttChartItem
        Get
            Return DirectCast(DataContext, GanttChartItem)
        End Get
    End Property
    Private ReadOnly dependencies As New ObservableCollection(Of DependencyDraft)()
    Private ReadOnly resourceDrafts As New ObservableCollection(Of ResourceDraft)()
    Private ReadOnly pendingDependencies As New HashSet(Of DependencyDraft)()
    Private validatingDependency As Boolean
    Private originalDependencies As String
    Private originalAssignments As String

    Public Sub New()
        InitializeComponent()
        AddHandler dependencies.CollectionChanged,
            Sub(sender, e)
                If e.OldItems IsNot Nothing Then
                    For Each row As DependencyDraft In e.OldItems
                        RemoveHandler row.PropertyChanged, AddressOf DependencyChanged
                    Next
                End If
                If e.NewItems IsNot Nothing Then
                    For Each row As DependencyDraft In e.NewItems
                        AddHandler row.PropertyChanged, AddressOf DependencyChanged
                    Next
                End If
            End Sub
        AddHandler Loaded, AddressOf OnLoaded
        AddHandler Closing, AddressOf Dialog_Closing
        AddHandler EditorTabs.SelectionChanged,
            Sub(sender, e)
                For Each r In resourceDrafts
                    r.RefreshCost()
                Next
            End Sub
    End Sub

    Private Sub OnLoaded(sender As Object, e As RoutedEventArgs)
        DirectionColumn.ItemsSource = New String() {"Predecessor", "Successor"}
        DependencyTypeColumn.ItemsSource = [Enum].GetValues(GetType(DependencyType))
        RelatedTaskColumn.ItemsSource = Chart.Items.Where(Function(t) t IsNot Task).Select(Function(t) New TaskChoice With {.Item = t, .Label = t.IndexString & " - " & Convert.ToString(t.Content)}).ToList()
        DependenciesGrid.ItemsSource = dependencies
        AssignmentsGrid.ItemsSource = resourceDrafts
        ReloadDependencies()
        ReloadResources()
    End Sub

    Private Sub ReloadDependencies()
        For Each row In dependencies
            RemoveHandler row.PropertyChanged, AddressOf DependencyChanged
        Next
        dependencies.Clear()
        For Each p In Task.Predecessors
            dependencies.Add(New DependencyDraft With {.Direction = "Predecessor", .Task = p.Item, .Type = p.DependencyType, .LagHours = p.Lag.TotalHours, .OriginalDependency = p, .OriginalOwner = Task})
        Next
        For Each other In Chart.Items
            For Each p In other.Predecessors.Where(Function(predecessor) predecessor.Item Is Task)
                dependencies.Add(New DependencyDraft With {.Direction = "Successor", .Task = other, .Type = p.DependencyType, .LagHours = p.Lag.TotalHours, .OriginalDependency = p, .OriginalOwner = other})
            Next
        Next
        originalDependencies = DependencySignature()
    End Sub

    Private Function DependencySignature() As String
        Return String.Join(";", dependencies.Select(Function(d) d.Direction & ":" & If(d.Task Is Nothing, "?", d.Task.Index.ToString()) & ":" & d.Type.ToString() & ":" & d.LagHours.ToString("R", CultureInfo.InvariantCulture)).OrderBy(Function(s) s))
    End Function

    Private Sub ReloadResources()
        resourceDrafts.Clear()
        Dim assigned = Chart.GetAssignments(Task).ToDictionary(Function(a) a.Key, Function(a) a.Value)
        For Each resourceName In If(AssignableResources, New String() {}).Concat(assigned.Keys).Distinct()
            Dim allocation As Double
            Dim selected = assigned.TryGetValue(resourceName, allocation)
            resourceDrafts.Add(New ResourceDraft(Task, Chart) With {.Name = resourceName, .Assigned = selected, .AllocationPercent = If(selected, allocation * 100, 100)})
        Next
        originalAssignments = AssignmentSignature()
    End Sub

    Private Function AssignmentSignature() As String
        Return String.Join(";", resourceDrafts.Select(Function(r) r.Name & ":" & r.Assigned.ToString() & ":" & r.AllocationPercent.ToString("R", CultureInfo.InvariantCulture)))
    End Function

    Private Sub AddDependency_Click(sender As Object, e As RoutedEventArgs)
        dependencies.Add(New DependencyDraft With {.Direction = "Predecessor", .Type = DependencyType.FinishStart})
        DependenciesGrid.SelectedItem = dependencies.Last()
    End Sub

    Private Sub RemoveDependency_Click(sender As Object, e As RoutedEventArgs)
        Dim selected = TryCast(DependenciesGrid.SelectedItem, DependencyDraft)
        If selected IsNot Nothing Then RejectDependency(selected)
    End Sub

    Private Sub DependencyChanged(sender As Object, e As PropertyChangedEventArgs)
        Dim row = DirectCast(sender, DependencyDraft)
        If validatingDependency OrElse row.Task Is Nothing OrElse Not pendingDependencies.Add(row) Then Return
        ' Let the ComboBox finish transferring its selection before committing/removing a row.
        Dispatcher.BeginInvoke(New Action(
            Sub()
                pendingDependencies.Remove(row)
                If Not dependencies.Contains(row) Then Return
                validatingDependency = True
                Try
                    If Not Commit(DependenciesGrid) Then Return
                    ValidateDependencyChange(row, AddressOf ConfirmChanges,
                        Sub(message) MessageBox.Show(Me, message, "Invalid dependency", MessageBoxButton.OK, MessageBoxImage.Warning))
                Finally
                    validatingDependency = False
                End Try
            End Sub), System.Windows.Threading.DispatcherPriority.Background)
    End Sub

    Private Sub RejectDependency(row As DependencyDraft)
        If row.OriginalDependency IsNot Nothing Then row.OriginalOwner.Predecessors.Remove(row.OriginalDependency)
        dependencies.Remove(row)
        ReloadDependencies()
    End Sub

    Private Shared Function Commit(grid As DataGrid) As Boolean
        Return grid.CommitEdit(DataGridEditingUnit.Cell, True) AndAlso grid.CommitEdit(DataGridEditingUnit.Row, True)
    End Function

    Private Function ProposedLinks() As List(Of Link)
        Return BuildLinks(dependencies)
    End Function

    Private Function BuildLinks(drafts As IEnumerable(Of DependencyDraft)) As List(Of Link)
        Dim result = Chart.Items.SelectMany(Function(t) t.Predecessors.Where(Function(p) t IsNot Task AndAlso p.Item IsNot Task).
            Select(Function(p) New Link With {.From = p.Item, .To = t, .Type = p.DependencyType, .Lag = p.Lag})).ToList()
        For Each d In drafts
            If d.Task Is Nothing OrElse d.Task Is Task OrElse Not Chart.Items.Contains(d.Task) Then
                Throw New InvalidOperationException("Choose another task for every dependency.")
            End If
            If Double.IsNaN(d.LagHours) OrElse Double.IsInfinity(d.LagHours) OrElse Math.Abs(d.LagHours) > 876000 Then
                Throw New InvalidOperationException("Lag must be a finite number between -876000 and 876000 hours.")
            End If
            Dim link = New Link With {.From = If(d.Direction = "Predecessor", d.Task, Task), .To = If(d.Direction = "Predecessor", Task, d.Task), .Type = d.Type, .Lag = TimeSpan.FromHours(d.LagHours)}
            If result.Any(Function(l) l.From Is link.From AndAlso l.To Is link.To) Then
                Throw New InvalidOperationException("The same pair of tasks cannot have duplicate dependencies.")
            End If
            result.Add(link)
        Next
        Return result
    End Function

    ' Expand summary-task endpoints to descendants: dates are linked by the hierarchy.
    ' This also rejects ancestor/descendant links and indirect cycles through summaries.
    Friend Shared Function HasCycle(items As IList(Of GanttChartItem), links As IEnumerable(Of Link)) As Boolean
        Dim graph = items.ToDictionary(Function(t) t, Function(t) New HashSet(Of GanttChartItem)())
        For Each link In links
            Dim sources = items.Where(Function(t) t Is link.From OrElse IsDescendant(items, t, link.From)).ToList()
            Dim targets = items.Where(Function(t) t Is link.To OrElse IsDescendant(items, t, link.To)).ToList()
            For Each a In sources
                For Each b In targets
                    graph(a).Add(b)
                Next
            Next
        Next
        Dim marks As New Dictionary(Of GanttChartItem, Integer)()
        Return items.Any(Function(t) Visit(t, graph, marks))
    End Function

    Private Shared Function IsDescendant(items As IList(Of GanttChartItem), item As GanttChartItem, parent As GanttChartItem) As Boolean
        Dim start = items.IndexOf(parent), finish = items.IndexOf(item)
        If start < 0 OrElse finish <= start Then Return False
        For i = start + 1 To finish
            If items(i).Indentation <= parent.Indentation Then Return False
        Next
        Return True
    End Function

    Private Shared Function Visit(item As GanttChartItem, graph As Dictionary(Of GanttChartItem, HashSet(Of GanttChartItem)), marks As Dictionary(Of GanttChartItem, Integer)) As Boolean
        Dim mark As Integer
        If marks.TryGetValue(item, mark) Then Return mark = 1
        marks(item) = 1
        For Each nextItem In graph(item)
            If Visit(nextItem, graph, marks) Then Return True
        Next
        marks(item) = 2
        Return False
    End Function

    Private Sub ValidateDependencyChange(row As DependencyDraft, confirm As Func(Of String, Boolean), warn As Action(Of String))
        If DependencySignature() = originalDependencies Then Return
        Try
            Dim links = BuildLinks(dependencies.Where(Function(d) d.Task IsNot Nothing))
            If HasCycle(Chart.Items.ToList(), links) Then
                Throw New InvalidOperationException("This change creates a circular dependency (possibly through a summary task). The selected dependency will be removed.")
            End If
            Dim preview As DlhSoft.Windows.Controls.GanttChartView
            IsEnabled = False
            Try
                preview = BuildPreview(links)
            Finally
                IsEnabled = True
            End Try
            Dim message As New StringBuilder("Dependencies for " & Task.IndexString & " - " & Convert.ToString(Task.Content) & ":" & vbLf & vbLf)
            message.AppendLine("Current:")
            For Each line In CurrentLinks().Select(Function(l) Describe(l))
                message.AppendLine(line)
            Next
            message.AppendLine(vbLf & "Proposed:")
            Dim changedLinks = links.Where(Function(l) l.From Is Task OrElse l.To Is Task).ToList()
            If changedLinks.Count = 0 Then message.AppendLine("No dependencies.")
            For Each line In changedLinks.Select(Function(l) Describe(l))
                message.AppendLine(line)
            Next
            message.AppendLine(vbLf & "Schedule changes:")
            Dim changes = 0
            For i = 0 To Chart.Items.Count - 1
                Dim before = Chart.Items(i), after = preview.Items(i)
                If before.Start = after.Start AndAlso before.Finish = after.Finish Then Continue For
                changes += 1
                message.AppendLine(String.Format("{0} - {1}:" & vbLf & "  Start: {2:g} → {3:g}" & vbLf & "  Finish: {4:g} → {5:g}", before.IndexString, before.Content, before.Start, after.Start, before.Finish, after.Finish))
            Next
            If changes = 0 Then message.AppendLine("No start or finish dates change.")
            message.AppendLine(vbLf & "Apply these changes?")
            message.AppendLine("If you decline, this dependency will be removed.")
            If changes > 0 AndAlso Not confirm(message.ToString()) Then
                RejectDependency(row)
                Return
            End If
            ' All validation and scheduling preview happen on separate objects before this point.
            Dim enforce = Chart.AreTaskDependencyConstraintsEnabled
            Chart.AreTaskDependencyConstraintsEnabled = False
            Try
                For Each item In Chart.Items
                    For Each p In item.Predecessors.Where(Function(predecessor) item Is Task OrElse predecessor.Item Is Task).ToList()
                        If Not changedLinks.Any(Function(l) l.To Is item AndAlso l.From Is p.Item AndAlso l.Type = p.DependencyType AndAlso l.Lag = p.Lag) Then item.Predecessors.Remove(p)
                    Next
                Next
                For Each l In changedLinks
                    If Not l.To.Predecessors.Any(Function(p) p.Item Is l.From AndAlso p.DependencyType = l.Type AndAlso p.Lag = l.Lag) Then
                        l.To.Predecessors.Add(New PredecessorItem With {.Item = l.From, .DependencyType = l.Type, .Lag = l.Lag})
                    End If
                Next
            Finally
                Chart.AreTaskDependencyConstraintsEnabled = enforce
            End Try
            If enforce Then Chart.EnsureDependencyConstraints()
            ReloadDependencies()
            For Each r In resourceDrafts
                r.RefreshCost()
            Next
        Catch ex As InvalidOperationException
            warn(ex.Message & vbLf & "The dependency has been removed.")
            RejectDependency(row)
        End Try
    End Sub

    Private Function CurrentLinks() As IEnumerable(Of Link)
        Return Chart.Items.SelectMany(Function(t) t.Predecessors.Where(Function(p) t Is Task OrElse p.Item Is Task).Select(Function(p) New Link With {.From = p.Item, .To = t, .Type = p.DependencyType, .Lag = p.Lag}))
    End Function

    Private Shared Function Describe(l As Link) As String
        Return String.Format("{0} - {1} → {2} - {3} ({4}, lag {5:0.##} h)", l.From.IndexString, l.From.Content, l.To.IndexString, l.To.Content, l.Type, l.Lag.TotalHours)
    End Function

    Private Function BuildPreview(links As List(Of Link)) As DlhSoft.Windows.Controls.GanttChartView
        Dim preview = New DlhSoft.Windows.Controls.GanttChartView With {.AreTaskDependencyConstraintsEnabled = False, .AreHierarchyConstraintsEnabled = Chart.AreHierarchyConstraintsEnabled, .Schedule = Chart.Schedule, .ResourceSchedules = Chart.ResourceSchedules}
        preview.ApplyTemplate()
        preview.BeginUpdateItems()
        For Each t In Chart.Items
            preview.Items.Add(New GanttChartItem With {.Content = t.Content, .Indentation = t.Indentation, .Start = t.Start, .Finish = t.Finish, .CompletedFinish = t.CompletedFinish, .IsMilestone = t.IsMilestone, .AssignmentsContent = t.AssignmentsContent, .Schedule = t.Schedule, .AreDependencyConstraintsEnabled = t.AreDependencyConstraintsEnabled, .HasFixedEffort = t.HasFixedEffort})
        Next
        For Each l In links
            preview.Items(Chart.Items.IndexOf(l.To)).Predecessors.Add(New PredecessorItem With {.Item = preview.Items(Chart.Items.IndexOf(l.From)), .DependencyType = l.Type, .Lag = l.Lag})
        Next
        preview.EndUpdateItems()
        preview.AreTaskDependencyConstraintsEnabledMaxSteps = Chart.AreTaskDependencyConstraintsEnabledMaxSteps
        preview.AreTaskDependencyConstraintsEnabled = Chart.AreTaskDependencyConstraintsEnabled
        If preview.AreTaskDependencyConstraintsEnabled Then preview.EnsureDependencyConstraints()
        ' The library queues hierarchy and scheduling work on the dispatcher.
        preview.Dispatcher.Invoke(New Action(Sub()
                                             End Sub), System.Windows.Threading.DispatcherPriority.ApplicationIdle)
        If preview.AreTaskDependencyConstraintsEnabled Then preview.EnsureDependencyConstraints()
        preview.Dispatcher.Invoke(New Action(Sub()
                                             End Sub), System.Windows.Threading.DispatcherPriority.ApplicationIdle)
        Return preview
    End Function

    Private Function ConfirmChanges(text As String) As Boolean
        Dim dialog = New Window With {.Title = "Confirm dependency changes", .Owner = Me, .Width = 680, .Height = 520, .WindowStartupLocation = WindowStartupLocation.CenterOwner, .FontFamily = FontFamily, .FontSize = 13}
        Dim panel = New DockPanel With {.Margin = New Thickness(20)}
        Dim buttons = New StackPanel With {.Orientation = Orientation.Horizontal, .HorizontalAlignment = HorizontalAlignment.Right, .Margin = New Thickness(0, 16, 0, 0)}
        Dim yes = New Button With {.Content = "Apply changes", .Padding = New Thickness(18, 8, 18, 8), .Margin = New Thickness(0, 0, 10, 0)}
        Dim no = New Button With {.Content = "Remove dependency", .Padding = New Thickness(18, 8, 18, 8), .IsCancel = True, .IsDefault = True}
        AddHandler yes.Click, Sub(s, e) dialog.DialogResult = True
        AddHandler no.Click, Sub(s, e) dialog.DialogResult = False
        buttons.Children.Add(yes)
        buttons.Children.Add(no)
        DockPanel.SetDock(buttons, Dock.Bottom)
        panel.Children.Add(buttons)
        panel.Children.Add(New TextBox With {.Text = text, .IsReadOnly = True, .TextWrapping = TextWrapping.Wrap, .VerticalScrollBarVisibility = ScrollBarVisibility.Auto, .BorderThickness = New Thickness(0)})
        dialog.Content = panel
        Return dialog.ShowDialog().GetValueOrDefault()
    End Function

    Private Sub ApplyAssignments_Click(sender As Object, e As RoutedEventArgs)
        If Not Commit(AssignmentsGrid) Then Return
        If resourceDrafts.Any(Function(r) Double.IsNaN(r.AllocationPercent) OrElse Double.IsInfinity(r.AllocationPercent) OrElse r.AllocationPercent < 0 OrElse (r.Assigned AndAlso r.AllocationPercent = 0)) Then
            MessageBox.Show(Me, "Assigned resources require a positive, finite allocation percentage.", "Invalid allocation", MessageBoxButton.OK, MessageBoxImage.Warning)
            Return
        End If
        ' Let the library format resource names and fractional units for the current culture.
        Dim draft As New GanttChartItem()
        For Each r In resourceDrafts.Where(Function(resource) resource.Assigned)
            Chart.AddAssignment(draft, New KeyValuePair(Of String, Double)(r.Name, r.AllocationPercent / 100))
        Next
        Task.AssignmentsContent = draft.AssignmentsContent
        ReloadResources()
    End Sub

    Private Sub Dialog_Closing(sender As Object, e As CancelEventArgs)
        If Not Commit(DependenciesGrid) OrElse Not Commit(AssignmentsGrid) Then
            e.Cancel = True
            Return
        End If
        If DependencySignature() <> originalDependencies OrElse AssignmentSignature() <> originalAssignments Then
            e.Cancel = MessageBox.Show(Me, "Discard unapplied dependency and assignment edits? Definition changes have already been applied.", "Unapplied changes", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) <> MessageBoxResult.Yes
        End If
    End Sub

    Private Sub CloseButton_Click(sender As Object, e As RoutedEventArgs)
        Close()
    End Sub

    Public NotInheritable Class TaskChoice
        Public Property Item As GanttChartItem
        Public Property Label As String
    End Class

    Public NotInheritable Class DependencyDraft
        Implements INotifyPropertyChanged
        Private directionValue As String
        Private taskValue As GanttChartItem
        Private typeValue As DependencyType
        Private lagHoursValue As Double
        Public Property Direction As String
            Get
                Return directionValue
            End Get
            Set(value As String)
                If directionValue = value Then Return
                directionValue = value
                Changed("Direction")
            End Set
        End Property
        Public Property Task As GanttChartItem
            Get
                Return taskValue
            End Get
            Set(value As GanttChartItem)
                If taskValue Is value Then Return
                taskValue = value
                Changed("Task")
            End Set
        End Property
        Public Property Type As DependencyType
            Get
                Return typeValue
            End Get
            Set(value As DependencyType)
                If typeValue = value Then Return
                typeValue = value
                Changed("Type")
            End Set
        End Property
        Public Property LagHours As Double
            Get
                Return lagHoursValue
            End Get
            Set(value As Double)
                If lagHoursValue.Equals(value) Then Return
                lagHoursValue = value
                Changed("LagHours")
            End Set
        End Property
        Friend OriginalDependency As PredecessorItem
        Friend OriginalOwner As GanttChartItem
        Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged
        Private Sub Changed(name As String)
            RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(name))
        End Sub
    End Class

    Friend NotInheritable Class Link
        Public [From] As GanttChartItem
        Public [To] As GanttChartItem
        Public Type As DependencyType
        Public Lag As TimeSpan
    End Class

    Public NotInheritable Class ResourceDraft
        Implements INotifyPropertyChanged
        Private ReadOnly task As GanttChartItem
        Private ReadOnly chart As ChartControl
        Private assignedValue As Boolean
        Private allocationPercentValue As Double
        Public Sub New(task As GanttChartItem, chart As ChartControl)
            Me.task = task
            Me.chart = chart
        End Sub
        Public Property Name As String
        Public Property Assigned As Boolean
            Get
                Return assignedValue
            End Get
            Set(value As Boolean)
                assignedValue = value
                RefreshCost()
            End Set
        End Property
        Public Property AllocationPercent As Double
            Get
                Return allocationPercentValue
            End Get
            Set(value As Double)
                allocationPercentValue = value
                RefreshCost()
            End Set
        End Property
        Public ReadOnly Property ResourceType As String
            Get
                Return If(chart.ResourceQuantities IsNot Nothing AndAlso chart.ResourceQuantities.ContainsKey(Name), "Material", "Human")
            End Get
        End Property
        Public ReadOnly Property Cost As Double
            Get
                If Not Assigned Then Return 0
                Dim usage = chart.DefaultResourceUsageCost, hourly = chart.DefaultResourceHourCost, value As Double
                If chart.SpecificResourceUsageCosts IsNot Nothing AndAlso chart.SpecificResourceUsageCosts.TryGetValue(Name, value) Then usage = value
                If chart.SpecificResourceHourCosts IsNot Nothing AndAlso chart.SpecificResourceHourCosts.TryGetValue(Name, value) Then hourly = value
                Return AllocationPercent / 100 * (usage + If(task.IsMilestone, 0, task.Effort.TotalHours * hourly))
            End Get
        End Property
        Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged
        Public Sub RefreshCost()
            RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs("Cost"))
        End Sub
    End Class
End Class
