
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


Partial Class REPORT_PickUpReport
    Inherits System.Web.UI.Page
    Private dval As Integer
    Private Editflg As String
    Private flmcallid As String
    Private RetValue As Integer
    Private ViewFlag As Boolean
    Public dstatm As New DataSet()




    Dim QryBuilder As New StringBuilder
    Dim dsFlmCallCount As New DataSet()
    Dim dsFlmCallCountBranch As New DataSet()
    Dim DataTable1 As DataTable
    Dim DataRow1 As DataRow
    Dim Branch = Nothing, Code = Nothing, Status As String = Nothing

    Private Property chkServiceCust As Object


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            Dim retval As Integer
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("Recon.aspx")
                    If retval > 0 Then
                        lbltitle.Text = "Select Criteria to view the report"

                        txtfromdt.Text = objcommon.getBritishFormatDate(Now.Date)
                        txttodt.Text = objcommon.getBritishFormatDate(Now.Date)

                        Call BindRegion()
                        bindbillcust("-1")
                        BindCustomer(0)
                        Call BindAttribute()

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

    Private Sub BindRegion()
        Dim obj As New Branch
        obj.OrderBy = " order by zonename"
        Dim arrList As SqlDataReader = obj.Getzone()
        Me.chkRegion.DataSource = arrList
        Me.chkRegion.DataBind()
        obj.Dispose()
    End Sub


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

    Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) 'Handles lbsubmit.ServerClick

        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim branchid = ObjCommon.GetControlValue(Me.chkbranch)
        Dim regionid = ObjCommon.GetControlValue(Me.chkRegion)
        Dim billtocustid = ddlBillingCustomer.SelectedItem.Value
        Dim customerid = ddlCustomer.SelectedItem.Value
        'Dim branchname = ObjCommon.GetChkTextVale(Me.chkbranch) 'Me.ddlbranch.SelectedItem.Text.ToString
        Dim FromDtTm = ObjCommon.GetUSFormatDate(Me.txtfromdt.Text)
        Dim ToDtTm = ObjCommon.GetUSFormatDate(Me.txttodt.Text)
        Dim Where = WhereClause(branchid, billtocustid, customerid, FromDtTm, ToDtTm, regionid)
        'Dim CallType = Me.ddlcalltype.SelectedItem.Value
        'Server.Transfer("ViewActiveATM.aspx?region=" & regionid & "&branchid=" & branchid & "&branchid=" & billtocustid & "&branchid=" & customerid & "& FromDtTm=" & ObjCommon.GetUSFormatDate(FromDtTm) & "& ToDtTm=" & ObjCommon.GetUSFormatDate(ToDtTm) & "")Server.Transfer("ViewActiveATM.aspx?region=" & regionid & "&branchid=" & branchid & "&branchid=" & billtocustid & "&branchid=" & customerid & "& FromDtTm=" & ObjCommon.GetUSFormatDate(FromDtTm) & "& ToDtTm=" & ObjCommon.GetUSFormatDate(ToDtTm) & "")
        Server.Transfer("ViewActiveATM.aspx?WhereClause" & Where & "")
    End Sub

    'Protected Sub chkbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkbranch.SelectedIndexChanged
    '    Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
    '    Dim branchid As String = objcommon.GetControlValue(Me.chkbranch)

    '    If branchid <> "" Then
    '        Call bindbillcust(branchid)
    '        ddlCustomer.SelectedValue = 0
    '    Else
    '        Call bindbillcust("-1")
    '        ddlCustomer.SelectedValue = 0
    '    End If
    'End Sub

    Private Function WhereClause(ByVal branchid As String, ByVal billtocustomerid As String, ByVal customerid As String, ByVal fromdate As String, ByVal todate As String, ByVal regionid As String) As String
        Dim QryBuilder As New StringBuilder
        Dim objcommon As New Common
        If (chkallBranch.Checked = False) Then
            If branchid = "" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and bh.branchid in (" & Session("branchids") & ")") Else QryBuilder.Append(" and bh.branchid in (" & Session("branchids") & ")")
            ElseIf branchid <> "" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and bh.branchid in (" & branchid & ")") Else QryBuilder.Append(" and bh.branchid in (" & branchid & ")")
            End If
        Else
            QryBuilder.Append(" ")
        End If

        If billtocustomerid <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and bc.billtocustomerid in (" & billtocustomerid & ")") Else QryBuilder.Append(" and bc.billtocustomerid in (" & billtocustomerid & ")")

        Else
        QryBuilder.Append(" ")
        End If

        If customerid <> "" Then
            If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and c.customerid in (" & customerid & ")") Else QryBuilder.Append(" and c.customerid in (" & customerid & ")")

        Else
        QryBuilder.Append(" ")
        End If
        If (chlallregion.Checked = False) Then
            If regionid <> "" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and bh.zoneid in (" & regionid & ")") Else QryBuilder.Append(" and bh.zoneid in (" & regionid & ")")
            End If
        Else
            QryBuilder.Append(" ")
        End If


        Return QryBuilder.ToString()
    End Function

    
    Private Sub BindCustomer(ByVal whereclause As String)
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common

        Dim branchid As String = objcommon.GetControlValue(Me.chkbranch)
        Dim objcustomer As New BiilToCust
        Dim obj As New BrinksArya.BusinessLogicLayer.Indent
        If ddlBillingCustomer.SelectedItem.Value > 0 Then
            obj.WhereClause = " where billtocustomerid in (" & ddlBillingCustomer.SelectedItem.Value & ") "
            obj.OrderBy = " Order By customername"
            ddlCustomer.DataSource = obj.GetBillServiceCustomer(False)
            ddlCustomer.DataBind()
            ddlCustomer.Items.Insert(0, New ListItem("------Select-------", "0"))
        End If
       
        objcustomer.Dispose()
    End Sub
    Sub bindbillcust(ByVal branchid As String)
        Dim Objstate As New BiilToCust

        'Objstate.WhereClause = " where branchid in (" & branchid & ")"
        Objstate.OrderBy = " order by billtocustomer "
        Me.ddlBillingCustomer.DataSource = Objstate.GetAtmBillToCustomer(False)
        Me.ddlBillingCustomer.DataBind()
        ddlBillingCustomer.Items.Insert(0, New ListItem("------Select-------", "0"))
        Objstate.Dispose()
    End Sub
    Protected Sub lbsubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.Click
        'Response.Write("<script>alert('hi')</script>")
        Dim jscript As String = ""
        If ddlBillingCustomer.SelectedItem.Value = 0 Then
            jscript = "<script language=JavaScript>alert('Billing customer is mandatory. Please select Billing customer.')</script>"
            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            Exit Sub
        ElseIf ddlCustomer.SelectedItem.Value = 0 Then
            jscript = "<script language=JavaScript>alert('Service Customer is mandatory. Please select Service Customer ')</script>"
            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
        ElseIf ddlBillingCustomer.SelectedItem.Value > 0 And ddlCustomer.SelectedItem.Value > 0 Then

            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim branchid = ObjCommon.GetControlValue(Me.chkbranch)
            Dim regionid = ObjCommon.GetControlValue(Me.chkRegion)
            'Dim reporttype As String
            Dim billtocustid = ddlBillingCustomer.SelectedItem.Value
            Dim customerid = ddlCustomer.SelectedItem.Value  'IIf(Me.ddlbranch.SelectedValue.ToString = 0, 0, Me.ddlbranch.SelectedValue.ToString)
            'Dim branchname = ObjCommon.GetChkTextVale(Me.chkbranch) 'Me.ddlbranch.SelectedItem.Text.ToString
            Dim FromDtTm = (Me.txtfromdt.Text)
            Dim ToDtTm = (Me.txttodt.Text)


            Server.Transfer("ViewPickupReport.aspx?FromDtTm=" & FromDtTm & "&ToDtTm=" & ToDtTm & "&regionid=" & regionid & "&branchid=" & branchid & "&billtocustid=" & ddlBillingCustomer.SelectedItem.Value & "&customerids=" & customerid & "")
        Else
            jscript = "<script language=JavaScript>alert('Billing customer and Service Customer are mandatory. Please select Billing customer and Service Customer ')</script>"

            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)

        End If



    End Sub

    Protected Sub chkRegion_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkRegion.SelectedIndexChanged
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim regionid = objcommon.GetControlValue(Me.chkRegion)

        If (regionid <> "") Then
            Call BindBranch()
            ' Me.chkRegion.Items.Clear()
            ' Me.chkbranch.Items.Clear()
            'Me.ddlBillingCustomer.SelectedValue = 0
            'Me.ddlCustomer.SelectedValue = 0
        Else
            Me.chkbranch.Items.Clear()
            'Me.ddlBillingCustomer.SelectedValue = 0
            'Me.ddlCustomer.Items.Clear()
        End If
    End Sub

    Protected Sub ddlBillingCustomer_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlBillingCustomer.SelectedIndexChanged
        Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Customer
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim billtocustomerid As String = Me.ddlBillingCustomer.SelectedItem.Value
        Dim branchid As String = objcommon.GetControlValue(Me.chkbranch)
        'Dim customerid As String = objcommon.GetControlValue(Me.chkBilltoCust)
        'Dim customerid As String = objcommon.GetControlValue(Me.chkBilltoCust)
        Dim whereclause As String
        'Me.chkbranch.Items.Clear()
        'Me.chkRegion.Items.Clear()

        If billtocustomerid <> "" Then
            If Me.ddlBillingCustomer.SelectedItem.Value <> 0 Then
                whereclause = " where billtocustomerid in (" & billtocustomerid & ") and branchid in( " & branchid & ")"
            Else
                whereclause = " where billtocustomerid in (" & -1 & ") and branchid in ( " & branchid & ")"
            End If
            Call BindCustomer(whereclause)
            'Me.chkBilltoCust.Items.Clear()
            'Me.chkServiceCust.Items.Clear()
        Else
            whereclause = " where billtocustomerid in (" & -1 & ")"
            'Me.chkBilltoCust.Items.Clear()
            Me.ddlCustomer.Items.Clear()
        End If



        'If Me.chkServiceCust.Items.Count() > 0 Then
        '    Me.chkALLCustomer.Visible = True
        'Else
        '    Me.chkALLCustomer.Visible = False
        'End If
        obj.Dispose()
        objcommon.Dispose()
    End Sub
End Class
