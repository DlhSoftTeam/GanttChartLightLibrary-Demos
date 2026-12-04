Imports DlhSoft.Windows.Controls
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Windows.Media
Imports System.Windows.Media.Imaging

Partial Public Class MainWindow
    Inherits Window

    Public Sub New()
        InitializeComponent()
        Dim applicationName As String = Me.GetType().Assembly.GetName().Name
        GanttChartDataGrid.AssignableResources = New ObservableCollection(Of String) From {"Clarissa Candelaria", "Steven Rush", "Tyson Lamberson", "Joanna Mcamis"}
        GanttChartDataGrid.ResourceImages = New Dictionary(Of String, ImageSource) From {
            {"Clarissa Candelaria", New BitmapImage(New Uri(String.Format("pack://application:,,,/{0};component/Images/Clarissa.png", applicationName), UriKind.Absolute))},
            {"Steven Rush", New BitmapImage(New Uri(String.Format("pack://application:,,,/{0};component/Images/Steven.png", applicationName), UriKind.Absolute))},
            {"Tyson Lamberson", New BitmapImage(New Uri(String.Format("pack://application:,,,/{0};component/Images/Tyson.png", applicationName), UriKind.Absolute))},
            {"Joanna Mcamis", New BitmapImage(New Uri(String.Format("pack://application:,,,/{0};component/Images/Joanna.png", applicationName), UriKind.Absolute))}}
        GanttChartDataGrid.DisplayAssignedResourceImagesOnly = True

        Dim itemRequirements As GanttChartItem = GanttChartDataGrid.Items(1)
        itemRequirements.Start = Date.Today.AddHours(8)
        itemRequirements.Finish = Date.Today.AddDays(3).AddHours(16)
        itemRequirements.CompletedFinish = Date.Today.AddHours(12)
        itemRequirements.AssignmentsContent = "Clarissa Candelaria, Steven Rush [50%]"

        Dim itemInterfaceDesign As GanttChartItem = GanttChartDataGrid.Items(2)
        itemInterfaceDesign.Start = Date.Today.AddDays(2).AddHours(8)
        itemInterfaceDesign.Finish = Date.Today.AddDays(5).AddHours(16)
        itemInterfaceDesign.CompletedFinish = itemInterfaceDesign.Start
        itemInterfaceDesign.AssignmentsContent = "Steven Rush"
        itemInterfaceDesign.Predecessors.Add(New PredecessorItem With {.Item = itemRequirements})

        Dim itemImplementation As GanttChartItem = GanttChartDataGrid.Items(4)
        itemImplementation.Start = Date.Today.AddDays(4).AddHours(8)
        itemImplementation.Finish = Date.Today.AddDays(8).AddHours(16)
        itemImplementation.CompletedFinish = itemImplementation.Start
        itemImplementation.AssignmentsContent = "Clarissa Candelaria, Steven Rush [50%]"
        itemImplementation.Predecessors.Add(New PredecessorItem With {.Item = itemInterfaceDesign})

        Dim itemTesting As GanttChartItem = GanttChartDataGrid.Items(5)
        itemTesting.Start = Date.Today.AddDays(8).AddHours(8)
        itemTesting.Finish = Date.Today.AddDays(12).AddHours(16)
        itemTesting.CompletedFinish = itemTesting.Start
        itemTesting.AssignmentsContent = "Tyson Lamberson"
        itemTesting.Predecessors.Add(New PredecessorItem With {.Item = itemImplementation})

        Dim itemDocumentation As GanttChartItem = GanttChartDataGrid.Items(6)
        itemDocumentation.Start = Date.Today.AddDays(4).AddHours(8)
        itemDocumentation.Finish = Date.Today.AddDays(8).AddHours(16)
        itemDocumentation.CompletedFinish = itemDocumentation.Start
        itemDocumentation.AssignmentsContent = "Joanna Mcamis [50%]"
        itemDocumentation.Predecessors.Add(New PredecessorItem With {.Item = itemInterfaceDesign})

        Dim itemReleaseReview As GanttChartItem = GanttChartDataGrid.Items(7)
        itemReleaseReview.Start = Date.Today.AddDays(10).AddHours(16)
        itemReleaseReview.CompletedFinish = itemReleaseReview.Start
        itemReleaseReview.AssignmentsContent = "Clarissa Candelaria, Tyson Lamberson, Joanna Mcamis"
        itemReleaseReview.Predecessors.Add(New PredecessorItem With {.Item = itemTesting})
        itemReleaseReview.Predecessors.Add(New PredecessorItem With {.Item = itemDocumentation})
    End Sub

    Private theme As String = "Generic-bright"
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
        If theme Is Nothing OrElse theme = "Default" OrElse theme = "Aero" Then Return
        Dim dictionary = New ResourceDictionary With {.Source = New Uri("/" & Me.GetType().Assembly.GetName().Name & ";component/Themes/" & theme & ".xaml", UriKind.Relative)}
        GanttChartDataGrid.Resources.MergedDictionaries.Add(dictionary)
    End Sub
End Class
