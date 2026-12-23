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
Imports System.Globalization

Partial Class ActivityATMCount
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
    Dim strzone As String = ""

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim ss As IList = DateTimeFormatInfo.CurrentInfo.MonthNames.Take(12).ToList()

        If Not Page.IsPostBack Then

            Dim retval As Integer
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("Recon.aspx")

                    If retval > 0 Then
                        lbltitle.Text = "Select Criteria to view the report"
                        Call Zones()
                        Call BindService()
                        Call BindActivity()
                        Call month()
                        Call Year()
                        Call BindBranch()
                        Call bindbillcust("-1")
                        ViewFlag = True
                        'lbsubmit.Attributes.Add("onclick", "return validate();")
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

    Sub BindActivity()

        Me.Chklactivity.DataSource = GetActivity()
        Me.Chklactivity.DataBind()

    End Sub
    Sub BindService()
        Dim obj As New BrinksArya.BusinessLogicLayer.ServiceGroup
        'obj.WhereClause = "where servicegroupid =" & Me.lblgrpid.Text.Trim
        obj.OrderBy = " order by servicegroup"
        Me.chklservicegroup.DataSource = obj.GetServiceGroup(False)
        Me.chklservicegroup.DataBind()
        obj.Dispose()
    End Sub
    Private Sub BindBranch()
        Dim obj As New Branch
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim regionid = ObjCommon.GetControlValue(Me.chkRegion)
        obj.WhereClause = " where branchid  in(" & Session("branchids") & ")"
        obj.OrderBy = " Order by branchname"
        chkbranch.DataSource = obj.Getbranch(False)
        chkbranch.DataBind()
        obj.Dispose()
    End Sub

    Private Sub BindRegion()
        Dim obj As New Branch
        obj.WhereClause = " where zoneid in (" & strzone & ")"
        obj.OrderBy = " order by zonename"
        Dim arrList As SqlDataReader = obj.Getzone()
        Me.chkRegion.DataSource = arrList
        Me.chkRegion.DataBind()
        obj.Dispose()
    End Sub
    Sub bindbillcust(ByVal branchid As String)
        Dim Objstate As New BiilToCust
        'Objstate.WhereClause = " where branchid in (" & branchid & ")"
        Objstate.OrderBy = " order by billtocustomer "
        'Me.chkBilltoCust.DataSource = Objstate.GetCitCustomer(False)
        'Me.chkBilltoCust.DataBind()
        Objstate.Dispose()
    End Sub
    Private Sub BindCustomer(ByVal whereclause As String)
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        'Dim billtocustomerid As String = objcommon.GetControlValue(Me.chkBilltoCust)
        Dim branchid As String = objcommon.GetControlValue(Me.chkbranch)
        Dim objcustomer As New BiilToCust
        'Dim customerid As String = objcommon.GetControlValue(Me.chkServiceCust) 
        'objcustomer.WhereClause = " where  billtocustomerid in (" & billtocustomerid & ") and branchid in( " & branchid & ")"      
        objcustomer.OrderBy = " Order By customername"
        'chkServiceCust.DataSource = objcustomer.GetServiceCustomerDetailinfo(False)
        'chkServiceCust.DataBind()
        objcustomer.Dispose()
    End Sub
   
    Private Function GetDate(ByVal Date1 As DateTime) As String
        Return Format(Date1.Date, "dd/MM/yyyy")
    End Function
    Public Function gettime(ByVal mydate As DateTime) As String
        Return Format(mydate, "HH:mm")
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

   

    Protected Sub chkbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkbranch.SelectedIndexChanged
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim branchid As String = objcommon.GetControlValue(Me.chkbranch)

        If branchid <> "" Then
            'Call bindbillcust(branchid)
            'Me.chkServiceCust.Items.Clear()
        Else
            'Call bindbillcust("-1")
            'Me.chkBilltoCust.Items.Clear()
            'Me.chkServiceCust.Items.Clear()

        End If
    End Sub

    'Private Function WhereClause(ByVal branchid As String, ByVal billtocustomerid As String, ByVal customerid As String, ByVal month As String, ByVal year As String, ByVal regionid As String, ByVal serviceid As String, ByVal activityid As String) As String
    '    Dim QryBuilder As New StringBuilder
    '    Dim objcommon As New Common
    '    If (chkallBranch.Checked = False) Then
    '        If branchid = "" Then
    '            If Len(QryBuilder.ToString) > 0 Then
    '                QryBuilder.Append(" and bh.branchid in (" & Session("branchids") & ")")
    '            Else
    '                QryBuilder.Append(" and bh.branchid in (" & Session("branchids") & ")")
    '            End If
    '        ElseIf branchid <> "" Then
    '            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and bh.branchid in (" & branchid & ")") Else QryBuilder.Append(" and bh.branchid in (" & branchid & ")")
    '        End If
    '    Else
    '        QryBuilder.Append(" ")
    '    End If
    '    If (chkAllBilltocust.Checked = False) Then
    '        If billtocustomerid <> "" Then
    '            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and bc.billtocustomerid in (" & billtocustomerid & ")") Else QryBuilder.Append(" and bc.billtocustomerid in (" & billtocustomerid & ")")
    '        End If
    '    Else
    '        QryBuilder.Append(" ")
    '    End If
    '    If (chkALLCustomer.Checked = False) Then
    '        If customerid <> "" Then
    '            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and c.customerid in (" & customerid & ")") Else QryBuilder.Append(" and c.customerid in (" & customerid & ")")
    '        End If
    '    Else
    '        QryBuilder.Append(" ")
    '    End If
    '    If (chlallregion.Checked = False) Then
    '        If regionid <> "" Then
    '            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and bh.zoneid in (" & regionid & ")") Else QryBuilder.Append(" and bh.zoneid in (" & regionid & ")")
    '        End If
    '    Else
    '        QryBuilder.Append(" ")
    '    End If

    '    Return QryBuilder.ToString()
    'End Function
    'Protected Sub chkBilltoCust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkBilltoCust.SelectedIndexChanged
    '    Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Customer
    '    Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
    '    Dim billtocustomerid As String = objcommon.GetControlValue(Me.chkBilltoCust)
    '    Dim branchid As String = objcommon.GetControlValue(Me.chkbranch)
    '    'Dim customerid As String = objcommon.GetControlValue(Me.chkBilltoCust)
    '    'Dim customerid As String = objcommon.GetControlValue(Me.chkBilltoCust)
    '    Dim whereclause As String
    '    'Me.chkbranch.Items.Clear()
    '    'Me.chkRegion.Items.Clear()

    '    If billtocustomerid <> "" Then
    '        If Me.chkBilltoCust.SelectedItem.Value <> 0 Then
    '            whereclause = " where billtocustomerid in (" & billtocustomerid & ") and branchid in( " & branchid & ")"
    '        Else
    '            whereclause = " where billtocustomerid in (" & -1 & ") and branchid in ( " & branchid & ")"
    '        End If
    '        Call BindCustomer(whereclause)
    '        'Me.chkBilltoCust.Items.Clear()
    '        'Me.chkServiceCust.Items.Clear()
    '    Else
    '        whereclause = " where billtocustomerid in (" & -1 & ")"
    '        'Me.chkBilltoCust.Items.Clear()
    '        Me.chkServiceCust.Items.Clear()
    '    End If



    '    If Me.chkServiceCust.Items.Count() > 0 Then
    '        Me.chkALLCustomer.Visible = True
    '    Else
    '        Me.chkALLCustomer.Visible = False
    '    End If
    '    obj.Dispose()
    '    objcommon.Dispose()
    'End Sub

  

    Protected Sub chkRegion_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkRegion.SelectedIndexChanged
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim regionid = objcommon.GetControlValue(Me.chkRegion)

        If (regionid <> "") Then
            'Call BindBranch()
            'Me.chkBilltoCust.Items.Clear()
            'Me.chkServiceCust.Items.Clear()
        Else
            'Me.chkbranch.Items.Clear()
            'Me.chkBilltoCust.Items.Clear()
            'Me.chkServiceCust.Items.Clear()
        End If
    End Sub



    Public Function GetActivity() As DataSet
        Dim SqlQuery As String = " Select * from T_Activity "
        Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)
    End Function

    Public Sub Zones()
        Dim zoneids As DataSet = GetZoneids()
        For Each zoneid As DataRow In zoneids.Tables(0).Rows

            strzone = strzone & "," & zoneid("zoneid").ToString()
        Next
        strzone = Right(strzone, Len(strzone) - 1)
        Call BindRegion()

    End Sub

    Public Function GetZoneids() As DataSet

        Dim SqlQuery As String = " Select distinct zoneid from v_branch  where branchid  in(" & Session("branchids") & ")"
        Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)

    End Function


    Enum Months

        Jan = 1
        Feb = 2
        Mar = 3
        Apr = 4
        May = 5
        June = 6
        July = 7
        Aug = 8
        Sep = 9
        Oct = 10
        Nov = 11
        Dec = 12

    End Enum
    Private Sub month()
        Dim itemValues As Array = System.Enum.GetValues(GetType(Months))
        Dim itemNames As Array = System.Enum.GetNames(GetType(Months))

        For i As Integer = 0 To itemNames.Length - 1
            Dim item As New ListItem(itemNames(i), itemValues(i))
            ddlmonth.Items.Add(item)
        Next
        ddlmonth.Items.Insert(0, "---Select---")

        Dim sMonthName As String = DateTime.Today.ToString("MMM")


        ddlmonth.Items.FindByText(sMonthName).Selected = True
    End Sub
  

    Private Sub Year()

        For yearstart As Integer = 2010 To DateTime.Now.Year
            If yearstart <= DateTime.Now.Year Then
                ddlyear.Items.Add(yearstart.ToString())
            End If
        Next

        ddlyear.Items.Insert(0, "---Select---")

        Dim YearName As String = DateTime.Now.Year.ToString()


        ddlyear.Items.FindByText(YearName).Selected = True
      
    End Sub

    Protected Sub btnsubmit_Click(sender As Object, e As System.EventArgs) Handles btnsubmit.Click

        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common

        Dim branchid = ObjCommon.GetControlValue(Me.chkbranch)
        Dim regionid = ObjCommon.GetControlValue(Me.chkRegion)
        Dim billtocustid = ""
        'ObjCommon.GetControlValue(Me.chkBilltoCust)
        Dim customerid = ""
        'ObjCommon.GetControlValue(Me.chkServiceCust)
        Dim serviceid = ObjCommon.GetControlValue(Me.chklservicegroup)
        Dim activityid = ObjCommon.GetControlValue(Me.Chklactivity)
        Dim month As String = ddlmonth.SelectedItem.Value
        Dim year As String = ddlyear.SelectedItem.Text
        Dim MonthName As String = ddlmonth.SelectedItem.Text
        Dim reporttype As String

        If (rdbtnSummaryrpt.Checked = True) Then
            reporttype = "Summary"  
        ElseIf (rdbtnDeatilATMrpt.Checked = True) Then
            reporttype = "Detail"
        End If

        Response.Redirect("ViewActivityATMCount.aspx?branchid=" & branchid & "&regionid=" & regionid & "&billtocustid=" & billtocustid & "&customerid=" & customerid & "&serviceid=" & serviceid & "&activityid=" & activityid & "&month=" & month & "&year=" & year & "&reporttype=" & reporttype & "&MonthName=" & MonthName)

    End Sub
End Class
