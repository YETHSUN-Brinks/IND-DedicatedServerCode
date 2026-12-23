Imports BASS

Partial Class REPORT_EODReplPending
    Inherits System.Web.UI.Page
    Private ViewFlag As Boolean
    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load, Me.Load
        Dim RetValue As Integer
        Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

        Try

            If Not Page.IsPostBack Then
                Master.Page.Title = "EOD/REPL Pending Report"
                'lbsubmit.Attributes.Add("onClick", "return CheckTodate(); ")
                Dim BassMst As MPBASSMain = Me.Master

                RetValue = BassMst.GetPermission("EODReplPending")
                'RetValue = 15
                If RetValue <= 0 Then
                    ViewFlag = True
                Else
                    If (RetValue And 1) / 1 Then

                        Call bindregion()
                        Call bindservicetype()
                        Call bindrejectedreason()
                        Call bindbillcust(-1)
                        Call bindCust(-1, -1)

                        txtfromdate.Text = objcommon.getBritishFormatDate(Now().Date)
                        txttodate.Text = objcommon.getBritishFormatDate(Now().Date)
                        'lbsubmit.Attributes.Add("onclick", "return CheckTodate();checktotime(" & ddlcutoffhr.ClientID & "," & ddlcutoffmin.ClientID & ");")
                        lbsubmit.Attributes.Add("onclick", "return CheckTodate();")
                    Else
                        ViewFlag = True
                    End If
                End If
            End If
        Catch er As Exception
            ''Call TrapError(er)
        Finally

            If ViewFlag Then Server.Transfer("../Blankpage.aspx")
        End Try
    End Sub
    Public Sub bindregion()
        Dim Objzone As New BASS.BrinksArya.BusinessLogicLayer.zone
        Objzone.OrderBy = " order by zonename "
        chkzone.DataSource = Objzone.Get_zone(False)
        chkzone.DataBind()
        Objzone.Dispose()
    End Sub
    Public Sub bindservicetype()

        chkServiceType.DataSource = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, "Select * from T_serviceType order by servicetype")
        chkServiceType.DataBind()

    End Sub
    Public Sub bindrejectedreason()
        Dim Objrejectedreason As New BASS.BrinksArya.BusinessLogicLayer.RejectedReason
        Objrejectedreason.OrderBy = " order by rejectedreason "
        chkcbrreason.DataSource = Objrejectedreason.GetRejectReason()
        chkcbrreason.DataBind()
        Objrejectedreason.Dispose()
    End Sub
    Public Sub bindatmofficer(ByVal branchid As String)

        chkatmofficer.DataSource = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, "Select employeeid,fname + ' ' + lname as employeename  from T_Employee where statusid=36 and branchid in (" & branchid & " ) order by fname")
        chkatmofficer.DataBind()

    End Sub

    Public Sub bindbranch(ByVal zoneid As String)
        Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
        Objbranch.OrderBy = " order by branchname "
        Objbranch.WhereClause = Session("BRANCH_IDS") & " and zoneid in (" & zoneid & ")"
        chkbranch.DataSource = Objbranch.Getbranch(False)
        chkbranch.DataBind()
        Objbranch.Dispose()
    End Sub
    Sub bindbillcust(ByVal branchid As String)

        Dim Objstate As New BrinksArya.BusinessLogicLayer.BiilToCust
        Objstate.OrderBy = "order by billtocustomer"
        chkbillcust.DataSource = Objstate.GetAtmBillToCustomer(False)
        Me.chkbillcust.DataBind()
        Objstate.Dispose()

    End Sub

    Public Sub bindCust(ByVal billtocustomerid As String, ByVal branchid As String)
        Dim obj As New BrinksArya.BusinessLogicLayer.Customer
        obj.OrderBy = " order by customername"
        If branchid <> "" Then
            obj.WhereClause = " where billtocustomerid in(" & billtocustomerid & ") and branchid  in (" & branchid & ") "
        Else
            obj.WhereClause = " where billtocustomerid in(" & billtocustomerid & ")"
        End If

        chkcust.DataSource = obj.GetCustomerForMasterRun()
        Me.chkcust.DataBind()
        obj.Dispose()

    End Sub



    Private Function GetText(ByVal chkl As CheckBoxList)
        Dim i As Integer
        Dim str, name As String

        For i = 0 To chkl.Items.Count - 1
            If chkl.Items(i).Selected = True Then
                str = str & "," & chkl.Items(i).Text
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
    Function GetValueUncheck(ByVal cbl As CheckBoxList) As String
        Dim objItem As ListItem
        Dim StrBuilder As StringBuilder = New StringBuilder
        StrBuilder.Append("")
        For Each objItem In CType(cbl, CheckBoxList).Items
            If objItem.Selected = False Then
                If StrBuilder.Length > 0 Then StrBuilder.Append(COMMA + objItem.Value) Else StrBuilder.Append(objItem.Value)
            End If
        Next
        Return StrBuilder.ToString

    End Function
    Function GetTextUncheck(ByVal cbl As CheckBoxList) As String
        Dim objItem As ListItem
        Dim StrBuilder As StringBuilder = New StringBuilder
        StrBuilder.Append("")
        For Each objItem In CType(cbl, CheckBoxList).Items
            If objItem.Selected = False Then
                If StrBuilder.Length > 0 Then StrBuilder.Append(COMMA + objItem.Text) Else StrBuilder.Append(objItem.Text)
            End If
        Next
        Return StrBuilder.ToString

    End Function
    Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
        Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
        'IIf(Me.ddlbranch.SelectedValue.ToString = 0, 0, Me.ddlbranch.SelectedValue.ToString)


        Dim customername = ObjCommon.GetControlTextValue(Me.chkcust)
        Dim branchname = ObjCommon.GetControlTextValue(Me.chkbranch) 'Me.ddlbranch.SelectedItem.Text.ToString
        Dim billtocustomer = ObjCommon.GetControlTextValue(Me.chkbillcust)
        Dim strReportName As String
        Dim strRptTitle As String

        Dim regionid = ObjCommon.GetControlValue(Me.chkzone)
        Dim branchid = ObjCommon.GetControlValue(Me.chkbranch)
        Dim billtocustomerid = ObjCommon.GetControlValue(Me.chkbillcust)
        Dim customerid = ObjCommon.GetControlValue(Me.chkcust)

        Dim servicetypeid = ObjCommon.GetControlValue(Me.chkServiceType)
        Dim atmreasonid = ObjCommon.GetControlValue(Me.chkcbrreason)
        Dim atmofficerid = ObjCommon.GetControlValue(Me.chkatmofficer)


        Server.Transfer("ViewEODReplPendingReport.aspx?zoneid=" & regionid & "&branchid=" & branchid & "&billtocustomerid=" & billtocustomerid & "&customerid=" & customerid & "&servicetypeid=" & servicetypeid & "&atmreasonid=" & atmreasonid & "&atmofficerid=" & atmofficerid & "&fromdate=" & txtfromdate.Text & "&todate=" & txttodate.Text & "")
    End Sub
    Protected Sub chkbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkbranch.SelectedIndexChanged
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim branch = ObjCommon.GetControlValue(Me.chkbranch)
        'Dim billcust = ObjCommon.GetControlValue(Me.chkbillcust)
        If branch <> "" Then
            Call bindbillcust(branch)
            Call bindCust(-1, -1)
            Call bindatmofficer(branch)

        Else
            Call bindbillcust(-1)
            Call bindCust(-1, -1)
            Call bindatmofficer(-1)
        End If
        ObjCommon.Dispose()
    End Sub

    Protected Sub chkbillcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkbillcust.SelectedIndexChanged
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim branch = ObjCommon.GetControlValue(Me.chkbranch)
        Dim billcust = ObjCommon.GetControlValue(Me.chkbillcust)
        'Dim billcust = ObjCommon.GetControlValue(Me.dllbillcst)
        If billcust <> "" Then
            Call bindCust(billcust, branch)
        Else
            Call bindCust(-1, -1)
        End If

        ObjCommon.Dispose()
    End Sub


    Protected Sub chkcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkcust.SelectedIndexChanged
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim branch = ObjCommon.GetControlValue(Me.chkbranch)
        Dim billcust = ObjCommon.GetControlValue(Me.chkbillcust)
        Dim cust = ObjCommon.GetControlValue(Me.chkcust)
        If cust <> "" Then

        Else

        End If
        'Call BindFeederBranch(billcust, branch, cust)
    End Sub

    Protected Sub chkzone_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles chkzone.SelectedIndexChanged
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim zone = ObjCommon.GetControlValue(Me.chkzone)

        'Dim billcust = ObjCommon.GetControlValue(Me.dllbillcst)
        If zone <> "" Then
            Call bindbranch(zone)
        Else
            Call bindbranch(-1)
            Call bindbillcust(-1)
            Call bindCust(-1, -1)
        End If

        ObjCommon.Dispose()
    End Sub

End Class
