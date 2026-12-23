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

Partial Class EmpwiseUtilization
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
        'If Not Page.IsPostBack Then
        '    Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        '    Try
        '        'RetValue = objcommon.FlmAccessPage(52, Session("GroupID"), Session("UserName"))dd
        '        'Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
        '        'If Editflg = 3 Then
        '        '    str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
        '        '    str1 = str.Substring(3)
        '        'End If
        '        RetValue = 2
        '        'Session("SerchTabId") = Request.QueryString("countTab")
        '        If RetValue <= 0 Then
        '            ViewFlag = True
        '        Else
        '            'If Editflg = 1 Then
        '            If (RetValue And 2) / 2 Then
        '                Call BindRegion()
        '                Call BindBranch()
        '                Call BindAttribute()
        '                Call bindbillcust("-1")
        '            Else
        '                ViewFlag = True
        '            End If
        '            'End If
        '        End If
        '    Catch er As Exception
        '        Call TrapError(er)
        '    Finally
        '        objcommon.Dispose()
        '        If ViewFlag Then Server.Transfer("../../blankpage.aspx")
        '    End Try
        'End If
        If Not Page.IsPostBack Then
            Dim retval As Integer
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("Recon.aspx")
                    If retval > 0 Then
                        lbltitle.Text = "Select Criteria to view the report"
                        'Me.cbremoveall.Attributes.Add("OnClick", "return allCheck()")
                        txtfromdt.Text = objcommon.getBritishFormatDate(Now.Date)
                        txttodt.Text = objcommon.getBritishFormatDate(Now.Date)
                        'Call bindshift()
                        Call BindRegion()
                        'Call BindBranch()
                        Call BindAttribute()
                        'Call bindEmp("-1")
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
    Private Sub BindBranch()
        Dim obj As New Branch
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim regionid = ObjCommon.GetControlValue(Me.chkRegion)
        obj.WhereClause = " " & Session("BRANCH_IDS") & " and zoneid  in(" & regionid & ") "
        obj.OrderBy = " Order by branchname"
        chkbranch.DataSource = obj.Getbranch(False)
        chkbranch.DataBind()
        obj.Dispose()
    End Sub

    Private Sub BindRegion()
        Dim obj As New Branch
        obj.OrderBy = " order by zonename"
        Dim arrList As SqlDataReader = obj.Getzone()
        Me.chkRegion.DataSource = arrList
        Me.chkRegion.DataBind()
        obj.Dispose()
    End Sub
    Sub bindEmp(ByVal branchid As String)
        Dim Objstate As New BiilToCust

        Objstate.WhereClause = " where branchid in (" & branchid & ")"
        Objstate.OrderBy = " order by fname "
        'Me.chkEmpName.DataSource = Objstate.GetEmployee(False)
        'Me.chkEmpName.DataBind()
        Objstate.Dispose()
    End Sub
    'Private Sub BindCustomer(ByVal whereclause As String)
    '    Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
    '    Dim billtocustomerid As String = objcommon.GetControlValue(Me.chkBilltoCust)
    '    Dim branchid As String = objcommon.GetControlValue(Me.chkbranch)
    '    Dim objcustomer As New BiilToCust
    '    Dim customerid As String = objcommon.GetControlValue(Me.chkServiceCust)
    '    'ckcustomer.DataSource = Objstate.GetBillToCustomerDetailinfo(False)
    '    'If branchid <> "" Then
    '    '    If billtocustomerid <> "" Then

    '    'If Me.chkServiceCust.SelectedItem.Value <> 0 Then
    '    objcustomer.WhereClause = " where  billtocustomerid in (" & billtocustomerid & ") and branchid in( " & branchid & ")"
    '    'Else
    '    '            whereclause = " where billtocustomerid in (" & billtocustomerid & ") and branchid in( " & branchid & ")"
    '    '        End If
    '    '    Else
    '    '        whereclause = " where billtocustomerid in (" & -1 & ") and branchid in ( " & branchid & ")"
    '    '    End If
    '    'Else
    '    '    whereclause = " where billtocustomerid in (" & -1 & ")"
    '    'End If
    '    'objcustomer.WhereClause = " where billtocustomer in (" & billtocustomerid & ")"
    '    objcustomer.OrderBy = " Order By customername"
    '    chkServiceCust.DataSource = objcustomer.GetServiceCustomerDetailinfo(False)
    '    chkServiceCust.DataBind()
    '    objcustomer.Dispose()
    'End Sub
    Private Sub BindAttribute()
        Me.txtfromdt.Text = GetDate(Now.Date)
        Me.txttodt.Text = GetDate(Now.Date)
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

    'Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) 'Handles lbsubmit.ServerClick

    '    Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
    '    Dim zoneid = ObjCommon.GetControlValue(Me.chkRegion)
    '    Dim branchid = ObjCommon.GetControlValue(Me.chkbranch)
    '    Dim regionid = ObjCommon.GetControlValue(Me.chkRegion)
    '    Dim employeeid = ObjCommon.GetControlValue(Me.chkEmpName)
    '    'Dim customerid = ObjCommon.GetControlValue(Me.chkServiceCust) 'IIf(Me.ddlbranch.SelectedValue.ToString = 0, 0, Me.ddlbranch.SelectedValue.ToString)
    '    'Dim branchname = ObjCommon.GetChkTextVale(Me.chkbranch) 'Me.ddlbranch.SelectedItem.Text.ToString
    '    Dim FromDtTm = ObjCommon.GetUSFormatDate(Me.txtfromdt.Text)
    '    Dim ToDtTm = ObjCommon.GetUSFormatDate(Me.txttodt.Text)
    '    Dim Where = WhereClause(branchid, employeeid, FromDtTm, ToDtTm, regionid)
    '    'Dim CallType = Me.ddlcalltype.SelectedItem.Value
    '    'Server.Transfer("ViewActiveATM.aspx?region=" & regionid & "&branchid=" & branchid & "&branchid=" & billtocustid & "&branchid=" & customerid & "& FromDtTm=" & ObjCommon.GetUSFormatDate(FromDtTm) & "& ToDtTm=" & ObjCommon.GetUSFormatDate(ToDtTm) & "")Server.Transfer("ViewActiveATM.aspx?region=" & regionid & "&branchid=" & branchid & "&branchid=" & billtocustid & "&branchid=" & customerid & "& FromDtTm=" & ObjCommon.GetUSFormatDate(FromDtTm) & "& ToDtTm=" & ObjCommon.GetUSFormatDate(ToDtTm) & "")
    '    Server.Transfer("ViewActiveATM.aspx?WhereClause" & Where & "")
    'End Sub

    Protected Sub chkbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkbranch.SelectedIndexChanged
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim branchid As String = objcommon.GetControlValue(Me.chkbranch)

        If branchid <> "" Then
            Call bindEmp(branchid)
            'Call BindCustomer("-1")
            'Me.chkEmpName.Items.Clear()
            ' Me.chkbranch.Items.Clear()
            'Me.chkBilltoCust.Items.Clear()
            'Me.chkServiceCust.Items.Clear()
        Else
            Call bindEmp("-1")
            ' Me.chkbranch.Items.Clear()
            'Me.chkEmpName.Items.Clear()
            'chkAllEmployee.Checked = False
            'Me.chkServiceCust.Items.Clear()
            'Me.chkServiceCust.Items.Clear()
        End If
    End Sub

    Private Function WhereClause(ByVal branchid As String, ByVal fromdate As String, ByVal todate As String, ByVal regionid As String) As String
        Dim QryBuilder As New StringBuilder
        Dim objcommon As New Common
        If (chkallBranch.Checked = False) Then
            If branchid = "" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_Branch.branchid in (" & Session("branchids") & ")") Else QryBuilder.Append(" and V_Branch.branchid in (" & Session("branchids") & ")")
            ElseIf branchid <> "" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_Branch.branchid in (" & branchid & ")") Else QryBuilder.Append(" and V_Branch.branchid in (" & branchid & ")")
            End If
        Else
            QryBuilder.Append(" ")
        End If

        'If (chkAllEmployee.Checked = False) Then
        '    If employeeid <> "" Then
        '        If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and atmofficer1.employeeid in (" & employeeid & ")") Else QryBuilder.Append(" and atmofficer1.employeeid in (" & employeeid & ")")
        '    End If
        'Else
        '    QryBuilder.Append(" ")
        'End If
        If (chlallregion.Checked = False) Then
            If regionid <> "" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_Branch.zoneid in (" & regionid & ")") Else QryBuilder.Append(" and V_Branch.zoneid in (" & regionid & ")")
            End If
        Else
            QryBuilder.Append(" ")
        End If
        'If calltypeid <> "" Then
        '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and callgroupid in (" & calltypeid & ")") Else QryBuilder.Append(" WHERE callgroupid in (" & calltypeid & ")")
        'End If

        'If statusid <> "" Then
        '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and statusid in (" & statusid & ")") Else QryBuilder.Append(" WHERE statusid in (" & statusid & ")")
        'End If

        If QryBuilder.Length > 0 Then QryBuilder.Append(" and rundate between '" & objcommon.GetUSFormatDate(fromdate) & "' and '" & objcommon.GetUSFormatDate(todate) & "'") Else QryBuilder.Append(" where rundate between '" & objcommon.GetUSFormatDate(fromdate) & "' and '" & objcommon.GetUSFormatDate(todate) & "'")
        'If QryBuilder.Length > 0 Then QryBuilder.Append(" and CALLTYPE = 'NightCall'") Else QryBuilder.Append(" where CALLTYPE = 'NightCall'")

        Return QryBuilder.ToString()
    End Function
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

    Protected Sub lbsubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.Click
        'Response.Write("<script>alert('hi')</script>")

        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim branchid = ObjCommon.GetControlValue(Me.chkbranch)
        Dim regionid = ObjCommon.GetControlValue(Me.chkRegion)
        'Dim empid = ObjCommon.GetControlValue(Me.chkEmpName)
        ' Dim customerid = ObjCommon.GetControlValue(Me.chkServiceCust) 'IIf(Me.ddlbranch.SelectedValue.ToString = 0, 0, Me.ddlbranch.SelectedValue.ToString)
        'Dim branchname = ObjCommon.GetChkTextVale(Me.chkbranch) 'Me.ddlbranch.SelectedItem.Text.ToString
        Dim FromDtTm = (Me.txtfromdt.Text)
        Dim ToDtTm = (Me.txttodt.Text)
        'Dim Where = WhereClause(branchid, empid, FromDtTm, ToDtTm, regionid)
        Dim Where = WhereClause(branchid, FromDtTm, ToDtTm, regionid)
        'Dim CallType = Me.ddlcalltype.SelectedItem.Value
        'Server.Transfer("ViewActiveATM.aspx?region=" & regionid & "&branchid=" & branchid & "&branchid=" & billtocustid & "&branchid=" & customerid & "& FromDtTm=" & ObjCommon.GetUSFormatDate(FromDtTm) & "& ToDtTm=" & ObjCommon.GetUSFormatDate(ToDtTm) & "")Server.Transfer("ViewActiveATM.aspx?region=" & regionid & "&branchid=" & branchid & "&branchid=" & billtocustid & "&branchid=" & customerid & "& FromDtTm=" & ObjCommon.GetUSFormatDate(FromDtTm) & "& ToDtTm=" & ObjCommon.GetUSFormatDate(ToDtTm) & "")
        If (rdemprpt.Checked = True) Then
            Server.Transfer("ViewEmpwiseDetail.aspx?WhereClause=" & Where & "&FromDtTm=" & FromDtTm & "&ToDtTm=" & ToDtTm & "")
        End If
        If (rdbranchrpt.Checked = True) Then
            Server.Transfer("ViewBranchwiseDetail.aspx?WhereClause=" & Where & "&FromDtTm=" & FromDtTm & "&ToDtTm=" & ToDtTm & "")
        End If
        If (rdzonerpt.Checked = True) Then
            Server.Transfer("ViewZonewiseDetail.aspx?WhereClause=" & Where & "&FromDtTm=" & FromDtTm & "&ToDtTm=" & ToDtTm & "")
        End If

    End Sub

    Protected Sub chkRegion_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkRegion.SelectedIndexChanged
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim regionid = objcommon.GetControlValue(Me.chkRegion)

        If (regionid <> "") Then
            Call BindBranch()
            ' Me.chkRegion.Items.Clear()
            ' Me.chkbranch.Items.Clear()
            'Me.chkEmpName.Items.Clear()
            'chkAllEmployee.Checked = False
            ' Me.chkServiceCust.Items.Clear()
        Else
            Me.chkbranch.Items.Clear()
            'Me.chkEmpName.Items.Clear()
            chkallBranch.Checked = False
            'chkAllEmployee.Checked = False
            'Me.chkServiceCust.Items.Clear()
        End If
    End Sub

    'Protected Sub chkEmpName_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkEmpName.SelectedIndexChanged
    '    Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Customer
    '    Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
    '    Dim empid As String = objcommon.GetControlValue(Me.chkEmpName)
    '    Dim branchid As String = objcommon.GetControlValue(Me.chkbranch)
    '    'Dim customerid As String = objcommon.GetControlValue(Me.chkBilltoCust)
    '    'Dim customerid As String = objcommon.GetControlValue(Me.chkBilltoCust)
    '    Dim whereclause As String
    '    'Me.chkbranch.Items.Clear()
    '    'Me.chkRegion.Items.Clear()

    '    If empid <> "" Then
    '        If Me.chkEmpName.SelectedItem.Value <> 0 Then
    '            whereclause = " where atmofficer1.employeeid in (" & empid & ") and V_Branch.branchid in( " & branchid & ")"
    '        Else
    '            whereclause = " where atmofficer1.employeeid in (" & -1 & ") and V_Branch.branchid in ( " & branchid & ")"
    '        End If
    '        Call BindCustomer(whereclause)
    '        'Me.chkBilltoCust.Items.Clear()
    '        'Me.chkServiceCust.Items.Clear()
    '    Else
    '        whereclause = " where atmofficer1.employeeid in (" & -1 & ")"
    '        'Me.chkBilltoCust.Items.Clear()
    '        'Me.chkServiceCust.Items.Clear()
    '    End If



    '    If Me.chkEmpName.Items.Count() > 0 Then
    '        Me.chkAllEmployee.Visible = True
    '    Else
    '        Me.chkAllEmployee.Visible = False
    '    End If
    '    obj.Dispose()
    '    objcommon.Dispose()
    'End Sub
End Class
