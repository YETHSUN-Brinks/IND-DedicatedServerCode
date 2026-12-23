Imports System.Data
Imports System.Text
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.GlobalValues
Imports System.Net.Mail
Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports CrystalDecisions.Web
Imports System.IO
Imports BASS

Partial Class ActiveATM
    Inherits System.Web.UI.Page
    ' Cahnge In Live Server For Send Mail 1.195.22.150
    Private dval As Integer
    Private Editflg As String
    Private flmcallid As String
    Private RetValue As Integer
    Private ViewFlag As Boolean
    Public dstatm As New DataSet()

    Dim crTableLogOnInfo As New TableLogOnInfo
    Dim crConnectionInfo As New ConnectionInfo
    Dim crDatabase As CrystalDecisions.CrystalReports.Engine.Database
    Dim crTables As CrystalDecisions.CrystalReports.Engine.Tables
    Dim crTable As CrystalDecisions.CrystalReports.Engine.Table

    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument
    Dim QryBuilder As New StringBuilder
    Dim dsFlmCallCount As New DataSet()
    Dim dsFlmCallCountBranch As New DataSet()
    Dim DataTable1 As DataTable
    Dim DataRow1 As DataRow
    Dim Branch = Nothing, Code = Nothing, Status As String = Nothing

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            Dim retval As Integer
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    'retval = BassMst.GetPermission("Recon.aspx")

                    retval = 1

                    If retval > 0 Then
                        lbltitle.Text = "Select Criteria to view the report"
                        ' txtfromdt.Text = objcommon.getBritishFormatDate(Now.Date)
                        'txttodt.Text = objcommon.getBritishFormatDate(Now.Date)
                        Call BindRegion()
                        Call BindYear(ddlyear)
                        'Call BindAttribute()

                        'Call BindMonth(ddlmonth)



                        ViewFlag = True
                    Else
                        ViewFlag = False
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                If (ViewFlag = False) Then Server.Transfer("../blankpage.aspx")
            End Try
        End If
    End Sub
#Region "Bind Function"
    Private Sub BindBranch()
        Dim obj As New Branch
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim regionid = ObjCommon.GetControlValue(Me.chkRegion)
        obj.WhereClause = " where zoneid  in(" & regionid & ")"
        obj.OrderBy = " Order by branchname"
        chkbranch.DataSource = obj.Getbranch(False)
        chkbranch.DataBind()
        obj.Dispose()
    End Sub
    '
    Private Sub BindRegion()
        Dim obj As New Branch
        Dim OrderBy As String = " order by zonename"
        Dim WhereClause As String = " where branchid  in (" & Session("branchids") & ")"
        Dim arrList As SqlDataReader = Getfilterzone(WhereClause, OrderBy)
        Me.chkRegion.DataSource = arrList
        Me.chkRegion.DataBind()
        obj.Dispose()
    End Sub

    'Private Sub BindAttribute()
    '    Me.txtfromdt.Text = GetDate(Now.Date)
    '    Me.txttodt.Text = GetDate(Now.Date)
    'End Sub
    Private Function GetDate(ByVal Date1 As DateTime) As String
        Return Format(Date1.Date, "dd/MM/yyyy")
    End Function
    Public Function gettime(ByVal mydate As DateTime) As String
        Return Format(mydate, "HH:mm")
    End Function

    Public Function Getfilterzone(ByVal WhereClause As String, ByVal OrderBy As String) As SqlDataReader
        Dim SqlQuery As String = "select distinct zoneid,zonename from V_Branch " & WhereClause & OrderBy
        Return GetDataReader(SqlQuery)
    End Function

    Private Function GetDataReader(ByVal Query As String) As SqlDataReader
        Return BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, Query)
    End Function

#End Region

#Region "Comman Error Functions"
    '*****************************************************************************
    'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
    '*****************************************************************************
    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'dval = -1
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        'Response.Redirect(ERROR_PAGE11)
        traperror.Dispose()
    End Sub
    Private Overloads Sub TrapError(ByVal ex As String)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'dval = -1
        Session("Message") = traperror.TrapError(ex)
        'Response.Redirect(ERROR_PAGE11)
        traperror.Dispose()
    End Sub
    Sub RegisterCloseScript()
        If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 2 Then
            btnclose.Attributes.Add("onclick", "cancelme('../flmTabs.aspx?countTab=0');")
        Else
            btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
        End If
    End Sub
#End Region

    'Public Function BindMonth(ByVal ddlmonth As DropDownList)
    '    Dim objmonth As New BrinksArya.BusinessLogicLayer.Common
    '    Try
    '        objmonth.GetMonth(ddlmonth)
    '        objmonth.Dispose()
    '    Catch ex As Exception
    '        Call TrapError(ex)
    '    End Try
    'End Function

    Public Function BindYear(ByVal ddyear As DropDownList)
        Dim objyear As New BrinksArya.BusinessLogicLayer.Common
        Try
            objyear.GetYear(ddyear)
            objyear.Dispose()
        Catch ex As Exception
            Call TrapError(ex)
        End Try
    End Function


    Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) 'Handles lbsubmit.ServerClick

        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        'Dim branchid = ObjCommon.GetControlValue(Me.chkbranch)

        'Dim FromDtTm = ObjCommon.GetUSFormatDate(Me.txtfromdt.Text)
        'Dim ToDtTm = ObjCommon.GetUSFormatDate(Me.txttodt.Text)

        'Dim Where = WhereClause(branchid, FromDtTm, ToDtTm)

        'Response.Redirect("ViewEmpoloyeeUtilizationReport.aspx?whereclause=" & Where)

        Dim reportType As String
        Dim branchid = ObjCommon.GetControlValue(Me.chkbranch)
        ' Dim FromDtTm = ObjCommon.GetUSFormatDate(Me.txtfromdt.Text)
        'Dim ToDtTm = ObjCommon.GetUSFormatDate(Me.txttodt.Text)

        If branchid = "" Then
            branchid = Session("branchids")
        End If

        If rbemployee.Checked = True Then

            reportType = "Employee"

        ElseIf rbvehicle.Checked = True Then

            reportType = "Vehicle"

        End If

        'Dim month As String = ddlmonth.SelectedValue
        Dim year As String = ddlyear.SelectedValue
        Dim fromDate As String = txtFromDate.Text.Trim()
        Dim toDate As String = txtToDate.Text.Trim()

        Dim parsedFromDate As Date
        Dim parsedToDate As Date

        If Date.TryParse(txtFromDate.Text.Trim(), parsedFromDate) Then
            fromDate = parsedFromDate.ToString("dd-MM-yyyy")
        Else
            fromDate = ""
        End If

        If Date.TryParse(txtToDate.Text.Trim(), parsedToDate) Then
            toDate = parsedToDate.ToString("dd-MM-yyyy")
        Else
            toDate = ""
        End If

        Dim Where As String = WhereClause(branchid, fromDate, toDate, year)
        Server.Transfer("ViewEmpoloyeeUtilizationReport.aspx?whereclause=" & Where & "&reportType=" & reportType & "&fromdate=" & fromDate & "&todate=" & toDate & "&year=" & year & "&branchid=" & branchid)


        'Dim url As String = "ViewEmpoloyeeUtilizationReport.aspx?" &
        '            "fromdate=" & Server.UrlEncode(fromDate) &
        '            "&todate=" & Server.UrlEncode(toDate) &
        '            "&branchid=" & Server.UrlEncode(branchid) &
        '            "&reportType=" & Server.UrlEncode(reportType)

        'Dim Where = WhereClause(branchid, month, year)

        'Server.Transfer("ViewEmpoloyeeUtilizationReport.aspx?whereclause=" & Where & "&reportType=" & reportType & "&month=" & month & "&year=" & year & "&branchid=" & branchid)




    End Sub

    Protected Sub chkbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkbranch.SelectedIndexChanged
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim branchid As String = objcommon.GetControlValue(Me.chkbranch)

        If branchid <> "" Then
            'Call bindbillcust(branchid)
            'Call BindCustomer("-1")
            'Me.chkServiceCust.Items.Clear()
            ' Me.chkbranch.Items.Clear()
            'Me.chkBilltoCust.Items.Clear()
            'Me.chkServiceCust.Items.Clear()
        Else
            'Call bindbillcust("-1")
            ' Me.chkbranch.Items.Clear()
            'Me.chkBilltoCust.Items.Clear()
            'Me.chkServiceCust.Items.Clear()
            'Me.chkServiceCust.Items.Clear()
        End If
    End Sub

    Private Function WhereClause(ByVal branchid As String, ByVal fromdate As String, ByVal todate As String, ByVal year As String) As String
        Dim QryBuilder As New StringBuilder

        ' Branch condition
        If branchid = "" Then
            QryBuilder.Append(" AND T_DailyRun.branchid IN (" & Session("branchids") & ")")
        Else
            QryBuilder.Append(" AND T_DailyRun.branchid IN (" & branchid & ")")
        End If

        ' Date filtering logic
        If fromdate <> "" And todate <> "" Then
            ' Dates are provided, use BETWEEN
            QryBuilder.Append(" AND CONVERT(date, rundate) BETWEEN CONVERT(date, '" & fromdate & "', 105) AND CONVERT(date, '" & todate & "', 105)")
        ElseIf year <> "" Then
            ' Fall back to full year if no from/to date
            QryBuilder.Append(" AND YEAR(rundate) = " & year)
        End If

        Return QryBuilder.ToString()
    End Function


    Protected Sub lbsubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.Click

        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common

        Dim reportType As String

        Dim branchid = ObjCommon.GetControlValue(Me.chkbranch)
        ' Dim FromDtTm = ObjCommon.GetUSFormatDate(Me.txtfromdt.Text)
        ' Dim ToDtTm = ObjCommon.GetUSFormatDate(Me.txttodt.Text)

        If branchid = "" Then

            branchid = Session("branchids")

        End If

        If rbemployee.Checked = True Then

            reportType = "Employee"

        ElseIf rbvehicle.Checked = True Then

            reportType = "Vehicle"

        End If

        Dim year As String = ddlyear.SelectedValue
        Dim fromDate As String = txtFromDate.Text.Trim()
        Dim toDate As String = txtToDate.Text.Trim()

        Dim parsedFromDate As Date
        Dim parsedToDate As Date

        If Date.TryParse(txtFromDate.Text.Trim(), parsedFromDate) Then
            fromDate = parsedFromDate.ToString("dd-MM-yyyy")
        Else
            fromDate = ""
        End If

        If Date.TryParse(txtToDate.Text.Trim(), parsedToDate) Then
            toDate = parsedToDate.ToString("dd-MM-yyyy")
        Else
            toDate = ""
        End If


        Dim Where As String = WhereClause(branchid, fromDate, toDate, year)
        Server.Transfer("ViewEmpoloyeeUtilizationReport.aspx?whereclause=" & Where & "&reportType=" & reportType & "&fromdate=" & fromDate & "&todate=" & toDate & "&year=" & year & "&branchid=" & branchid)

        'Dim month As String = ddlmonth.SelectedValue
        'Dim Where = WhereClause(branchid, month, year)

        'Server.Transfer("ViewEmpoloyeeUtilizationReport.aspx?whereclause=" & Where & "&reportType=" & reportType & "&month=" & month & "&year=" & year & "&branchid=" & branchid)

    End Sub

    Protected Sub chkRegion_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkRegion.SelectedIndexChanged
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim regionid = objcommon.GetControlValue(Me.chkRegion)

        If (regionid <> "") Then
            Call BindBranch()

        Else
            Me.chkbranch.Items.Clear()

        End If
    End Sub
End Class
