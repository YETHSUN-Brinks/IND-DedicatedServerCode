Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
Imports BASS
Partial Class REPORT_RegionBranchwiseDashReport
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            Dim retval As Integer
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    lbltitle.Text = "Select Criteria to view the report"
                    If rdbtnboth.Checked = True Then
                        hdregion.Visible = True
                        hdbranch.Visible = True
                    End If
                    Call BindMonth1()
                    Call BindYear1()
                    Call BindMonth2()
                    Call BindYear2()
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try
        End If
    End Sub
    Private Sub BindRegion()
        'Dim obj As New BrinksArya.BusinessLogicLayer.Branch
        'obj.OrderBy = " order by [Region Name]"
        'Dim arrList As SqlDataReader = obj.Getzonenew()
        'Me.chkRegion.DataSource = arrList
        'Me.chkRegion.DataBind()
        'obj.Dispose()

        Dim Objzone As New BASS.BrinksArya.BusinessLogicLayer.zone
        Objzone.OrderBy = " order by zonename "
        chkRegion.DataSource = Objzone.Get_zone(False)
        chkRegion.DataBind()
        Objzone.Dispose()
    End Sub
    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Server.Transfer("../ErrMessage.aspx")
        traperror.Dispose()
    End Sub
    Private Overloads Sub TrapError(ByVal ex As String)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        Session("Message") = traperror.TrapError(ex)
        Server.Transfer(ERROR_PAGE)
        traperror.Dispose()
    End Sub
    Private Sub bindBranch()
        'Dim obj As New BrinksArya.BusinessLogicLayer.Branch
        'obj.OrderBy = " order by [BRANCH NAME]"
        'Dim arrList As SqlDataReader = obj.Getbranchnew()
        'ddlbranch.DataSource = arrList
        'ddlbranch.DataBind()
        'obj.Dispose()

        Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
        Objbranch.OrderBy = " order by branchname "
        ddlbranch.DataSource = Objbranch.Getbranch(False)
        ddlbranch.DataBind()
        Objbranch.Dispose()

    End Sub
    Private Sub bindBranch1()
        'Dim obj As New BrinksArya.BusinessLogicLayer.Branch
        'Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        'Dim regionnm = GetText(Me.chkRegion)
        'obj.WhereClause = " where [Region Name]  in(" & regionnm & ")"
        'obj.OrderBy = " Order by [BRANCH NAME]"
        'ddlbranch.DataSource = obj.Getzonebranchnew()
        'ddlbranch.DataBind()
        'obj.Dispose()

        Dim regionnm = GetText(Me.chkRegion)
        Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
        Objbranch.OrderBy = " order by branchname "
        Objbranch.WhereClause = "where zoneid in (" & regionnm & ")"
        ddlbranch.DataSource = Objbranch.Getbranch(False)
        ddlbranch.DataBind()
        Objbranch.Dispose()
    End Sub
    Public Function BindYear1()
        Dim objyear As New BrinksArya.BusinessLogicLayer.Common
        objyear.GetYear(Me.ddlyear1)
        objyear.Dispose()
    End Function
    Public Function BindYear2()
        Dim objyear As New BrinksArya.BusinessLogicLayer.Common
        objyear.GetYear(Me.ddlyear2)
        objyear.Dispose()
    End Function
    Public Function BindMonth2()
        Dim objmonth As New BrinksArya.BusinessLogicLayer.Common
        objmonth.GetMonth(Me.ddlmonth2)
        objmonth.Dispose()
    End Function
    Public Function BindMonth1()
        Dim objmonth As New BrinksArya.BusinessLogicLayer.Common
        objmonth.GetMonth(Me.ddlmonth1)
        objmonth.Dispose()
    End Function
    Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
        Dim frmdate As String
        Dim todate As String
        Dim month1 As String
        Dim month2 As String
        Dim year1 As String
        Dim year2 As String
        Dim branchnames As String
        Dim Regionnames As String
        Dim output As String
        If Page.IsValid = True Then

            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            If rdbtnboth.Checked = True Then
                branchnames = ""
                Regionnames = ""
                If ddlmonth1.SelectedIndex <> "0" And ddlmonth2.SelectedIndex <> "0" And ddlyear1.SelectedIndex <> "0" And ddlyear2.SelectedIndex <> "0" Then
                    month1 = ddlmonth1.SelectedItem.Value
                    year1 = ddlyear1.SelectedItem.Value
                    month2 = ddlmonth2.SelectedItem.Value
                    year2 = ddlyear2.SelectedItem.Value
                    output = Cal(month1, year1, month2, year2)
                    Server.Transfer("ViewRegionbranchwiseReport.aspx?branchname=" & branchnames & "&Regionname=" & Regionnames & "&MonthYear=" & output)
                Else
                    lblmessage.Text = "Please Select Month and Year"
                End If
            ElseIf rdbtnconsolidated.Checked = True Then
                Regionnames = GetText(Me.chkRegion)
                branchnames = GetText(Me.ddlbranch)
                If Regionnames <> "" Then
                    If ddlmonth1.SelectedIndex <> "0" And ddlmonth2.SelectedIndex <> "0" And ddlyear1.SelectedIndex <> "0" And ddlyear2.SelectedIndex <> "0" Then
                        month1 = ddlmonth1.SelectedItem.Value
                        year1 = ddlyear1.SelectedItem.Value
                        month2 = ddlmonth2.SelectedItem.Value
                        year2 = ddlyear2.SelectedItem.Value
                        output = Cal(month1, year1, month2, year2)
                        Server.Transfer("ViewRegionbranchwiseReport.aspx?branchname=" & branchnames & "&Regionname=" & Regionnames & "&MonthYear=" & output)
                    Else
                        lblmessage.Text = "Please Select Month and Year"
                    End If
                Else
                    lblmessage.Text = "Please Select atleast one Region"
                End If
            Else
                Regionnames = GetText(Me.chkRegion)
                branchnames = GetText(Me.ddlbranch)
                If branchnames <> "" Then
                    If ddlmonth1.SelectedIndex <> "0" And ddlmonth2.SelectedIndex <> "0" And ddlyear1.SelectedIndex <> "0" And ddlyear2.SelectedIndex <> "0" Then
                        month1 = ddlmonth1.SelectedItem.Value
                        year1 = ddlyear1.SelectedItem.Value
                        month2 = ddlmonth2.SelectedItem.Value
                        year2 = ddlyear2.SelectedItem.Value
                        output = Cal(month1, year1, month2, year2)
                        Server.Transfer("ViewRegionbranchwiseReport.aspx?branchname=" & branchnames & "&Regionname=" & Regionnames & "&MonthYear=" & output)
                    Else
                        lblmessage.Text = "Please Select Month and Year"
                    End If
                Else
                    lblmessage.Text = "Please Select atleast one Branch"
                End If
            End If

        End If
    End Sub


    Private Function GetText(ByVal chkl As CheckBoxList)
        Dim i As Integer
        Dim str, name As String

        For i = 0 To chkl.Items.Count - 1
            If chkl.Items(i).Selected = True Then
                str = str & "," & chkl.Items(i).Value
            End If
        Next


        If str Is Nothing Then
            name = ""
        Else
            name = Right(str, Len(str) - 1)
            name = name.Replace("&", " and ")
        End If

        Return name
    End Function
    'Private Function GetText1(ByVal chkl As CheckBoxList)
    '    Dim i As Integer
    '    Dim str, name As String
    '    For i = 0 To chkl.Items.Count - 1
    '        If chkl.Items(i).Selected = True Then
    '            str = str & ",'" & chkl.Items(i).Text & "'"
    '        End If
    '    Next
    '    If str Is Nothing Then
    '        name = ""
    '    Else
    '        name = Right(str, Len(str) - 1)
    '        name = name.Replace("&", " and ")
    '    End If

    '    Return name
    'End Function

    Protected Sub rdbtnconsolidated_CheckedChanged(sender As Object, e As System.EventArgs) Handles rdbtnconsolidated.CheckedChanged
        If rdbtnconsolidated.Checked = True Then
            Call BindRegion()
            hdregion.Visible = True
            hdbranch.Visible = False
        Else
            hdregion.Visible = True
            hdbranch.Visible = True
        End If
    End Sub

    Protected Sub rdbtnfeederbranchwise_CheckedChanged(sender As Object, e As System.EventArgs) Handles rdbtnfeederbranchwise.CheckedChanged
        If rdbtnfeederbranchwise.Checked = True Then
            Call BindRegion()
            hdregion.Visible = True
            hdbranch.Visible = False
            ddlbranch.Items.Clear()
        Else
            hdregion.Visible = True
            hdbranch.Visible = True
        End If
    End Sub

    Protected Sub rdbtnboth_CheckedChanged(sender As Object, e As System.EventArgs) Handles rdbtnboth.CheckedChanged
        If rdbtnboth.Checked = True Then
            hdregion.Visible = True
            hdbranch.Visible = True
            ddlbranch.Items.Clear()
            chkRegion.Items.Clear()
        End If
    End Sub
    Public Function Cal(ByVal FromMonth As Integer, ByVal FromYear As Integer, ByVal ToMonth As Integer, ByVal ToYear As Integer) As String
        Dim Result As String = ""
        Dim sb As StringBuilder = New StringBuilder()
        Dim dtFrom As DateTime = New DateTime(FromYear, FromMonth, 1)
        Dim dtTo As DateTime = New DateTime(ToYear, ToMonth, 1)
        While dtFrom <= dtTo
            Dim lstrMonth As String = String.Empty
            Dim lintMonth As Integer = dtFrom.Month
            Dim lintYear As Integer = dtFrom.Year
            Select Case lintMonth
                Case 1
                    lstrMonth = "JAN" & dtFrom.ToString("yy")
                Case 2
                    lstrMonth = "FEB" & dtFrom.ToString("yy")
                Case 3
                    lstrMonth = "MAR" & dtFrom.ToString("yy")
                Case 4
                    lstrMonth = "APR" & dtFrom.ToString("yy")
                Case 5
                    lstrMonth = "MAY" & dtFrom.ToString("yy")
                Case 6
                    lstrMonth = "JUN" & dtFrom.ToString("yy")
                Case 7
                    lstrMonth = "JUL" & dtFrom.ToString("yy")
                Case 8
                    lstrMonth = "AUG" & dtFrom.ToString("yy")
                Case 9
                    lstrMonth = "SEPT" & dtFrom.ToString("yy")
                Case 10
                    lstrMonth = "OCT" & dtFrom.ToString("yy")
                Case 11
                    lstrMonth = "NOV" & dtFrom.ToString("yy")
                Case 12
                    lstrMonth = "DEC" & dtFrom.ToString("yy")
            End Select

            dtFrom = dtFrom.AddMonths(1)
            If sb.Length > 0 Then
                sb.Append(",")
                sb.Append(lstrMonth)
            Else
                sb.Append(lstrMonth)
            End If
        End While

        Result = sb.ToString()
        Return Result
    End Function
    Protected Sub chkRegion_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles chkRegion.SelectedIndexChanged
        If rdbtnfeederbranchwise.Checked = True Then
            Dim Regionnames As String
            Regionnames = GetText(Me.chkRegion)
            If Regionnames <> "" Then
                bindBranch1()
                hdbranch.Visible = True
            Else
                ddlbranch.Items.Clear()
                hdbranch.Visible = False
            End If
        End If
    End Sub
End Class
