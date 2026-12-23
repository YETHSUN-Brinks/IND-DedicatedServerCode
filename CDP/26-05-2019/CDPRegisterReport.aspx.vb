Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Imports BASS
Imports BASS.BrinksArya.BusinessLogicLayer
Imports System.Globalization
Partial Class REPORTS_CDPRegisterReport
    Inherits System.Web.UI.Page
    Private ViewFlag As Boolean
    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim RetValue As Integer
        Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
        Try

            If Not Page.IsPostBack Then
                Master.Page.Title = "Summary Report"
                'tsservicecustomer.Visible = False

                Dim BassMst As MPBASSMain = Me.Master

                RetValue = BassMst.GetPermission("CDPMISReport.aspx") '"StopTOReport.aspx")

                If RetValue <= 0 Then
                    ViewFlag = True
                Else
                    If (RetValue And 1) / 1 Then

                        bindbranch()
                        Call bindbillcust(-1)
                        Call bindCust(-1, -1)
                        txtfromdate.Text = objcommon.getBritishFormatDate(Now().Date)
                        txtTodate.Text = objcommon.getBritishFormatDate(Now().Date)

                        lbsubmit.Attributes.Add("onclick", "return CheckTodate();")
                    Else
                        ViewFlag = True
                    End If
                End If
            End If
        Catch er As Exception
            'Call TrapError(er)
        Finally

            If ViewFlag Then Server.Transfer("../../../Blankpage.aspx")
        End Try
    End Sub

    Public Sub bindbranch()
        Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
        Objbranch.WhereClause = Session("BRANCH_IDS")
        chkbranch.DataSource = Objbranch.Getbranch(False)
        chkbranch.DataBind()
        Objbranch.Dispose()
    End Sub

    Public Sub bindbillcust(ByVal branchid As String)

        Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
        Objstate.OrderBy = "order by billtocustomer"
        Objstate.WhereClause = " where branchid in(" & branchid & ")"
        chkbillcust.DataSource = Objstate.GetCdpBillCustomer2(False)


        Me.chkbillcust.DataBind()
        Objstate.Dispose()

    End Sub

    Public Sub bindCust(ByVal branchid As String, ByVal billtocustomerid As String)
        Dim obj As New BASS.BrinksArya.BusinessLogicLayer.brbilltocust
        obj.OrderBy = " order by customername"
        obj.WhereClause = " where billtocustomerid in(" & billtocustomerid & ") and  branchid in(" & branchid & ")"
        chkcust.DataSource = obj.GetBillToCustomerDetailNew(False)
        Me.chkcust.DataBind()
        obj.Dispose()

    End Sub

    Protected Sub chkbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkbranch.SelectedIndexChanged
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim branch = ObjCommon.GetControlValue(Me.chkbranch)
        'Dim billcust = ObjCommon.GetControlValue(Me.dllbillcst)
        If branch <> "" Then
            Call bindbillcust(branch)
        Else
            Call bindbillcust(-1)
        End If
        ObjCommon.Dispose()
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
        Dim branchid As String 'IIf(Me.ddlbranch.SelectedValue.ToString = 0, 0, Me.ddlbranch.SelectedValue.ToString)
        Dim billtocustomerid As String
        Dim servicecustomercode As String


        If chlallbranch.Checked = True Then
            branchid = "0"
            'branchid = ObjCommon.GetControlValue(Me.chkbranch)
			
        Else
            branchid = ObjCommon.GetControlValue(Me.chkbranch)
        End If
        If CheckBox2.Checked = True Then

           billtocustomerid = "0"
          'billtocustomerid = ObjCommon.GetControlValue(Me.chkbillcust)		
        Else
            billtocustomerid = ObjCommon.GetControlValue(Me.chkbillcust)
        End If
        Dim fromdate = ObjCommon.GetUSFormatDate(txtfromdate.Text)

        Dim Todate = ObjCommon.GetUSFormatDate(txtTodate.Text)


        If CheckBox1.Checked = True Then
          servicecustomercode = "0"
	  'servicecustomercode = ObjCommon.GetControlValue(Me.chkcust)
        Else
            servicecustomercode = ObjCommon.GetControlValue(Me.chkcust)
        End If

        Response.Redirect("ViewCDPRegister.aspx?whereclause= &Pickupdate=" & fromdate & "&BranchId=" & branchid & "&Billtocustomerid=" & billtocustomerid & "&servicecustomercode=" & servicecustomercode & "&Todate=" & Todate)


    End Sub

    Protected Sub chkbillcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkbillcust.SelectedIndexChanged
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim branch = ObjCommon.GetControlValue(Me.chkbranch)
        Dim billcust = ObjCommon.GetControlValue(Me.chkbillcust)

        'Dim billcust = ObjCommon.GetControlValue(Me.dllbillcst)

        If branch <> "" And billcust <> "" Then
            tsservicecustomer.Visible = True

            Call bindCust(branch, billcust)
        Else

            If billcust <> "" Then
                Call bindCust(-1, billcust)
            End If
            If branch <> "" Then
                Call bindCust(branch, -1)
            End If


        End If


        ObjCommon.Dispose()
    End Sub

End Class
