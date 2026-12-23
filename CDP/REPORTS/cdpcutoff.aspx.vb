Imports System.Data
Imports System.Text
Imports System.Data.SqlClient

Namespace BASS
    Public Class REPORTS_cdpcutoff
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetValue As Integer
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Try

                If Not Page.IsPostBack Then
                    Master.Page.Title = "Branch wise Summary Report"
                    'lbsubmit.Attributes.Add("onClick", "return CheckTodate(); ")
                    Dim BassMst As MPBASSMain = Me.Master

                    RetValue = BassMst.GetPermission("CDPMISReport.aspx") '"StopTOReport.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then

                            bindbranch()
                            Call bindbillcust(-1)
                            Call bindCust(-1, -1)
                            'BindBillCustomer()
                            txtfromdate.Text = objcommon.getBritishFormatDate(Now().Date)
                            Call bindhours()
                            Call bindminutes()
                            'txttodate.Text = objcommon.getBritishFormatDate(Now().Date)
                            'lbsubmit.Attributes.Add("onclick", "return CheckTodate();checktotime(" & ddlcutoffhr.ClientID & "," & ddlcutoffmin.ClientID & ");")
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
        Sub bindbillcust(ByVal branchid As String)

            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            Objstate.OrderBy = "order by billtocustomer"
            Objstate.WhereClause = " where branchid in(" & branchid & ")"
            chkbillcust.DataSource = Objstate.GetCdpBillCustomer2(False)
            Me.chkbillcust.DataBind()
            Objstate.Dispose()

        End Sub

        Public Sub bindCust(ByVal billtocustomerid As String, ByVal branchid As String)
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.brbilltocust
            obj.OrderBy = " order by customername"
            obj.WhereClause = " where billtocustomerid in(" & billtocustomerid & ") and  branchid in(" & branchid & ")"
            chkcust.DataSource = obj.GetBillToCustomerDetailinfo(False)
            Me.chkcust.DataBind()
            obj.Dispose()

        End Sub


        Public Sub bindhours()
            Dim Objhr As New BASS.BrinksArya.BusinessLogicLayer.Common
            Objhr.getHours(Me.ddlcutoffhr)
            ddlcutoffhr.DataBind()
            ddlcutoffhr.Items.FindByValue(18).Selected = True
            Objhr.Dispose()
        End Sub

        Public Sub bindminutes()
            Dim Objmin As New BASS.BrinksArya.BusinessLogicLayer.Common
            Objmin.getMinutes(Me.ddlcutoffmin)
            ddlcutoffmin.DataBind()
            ddlcutoffmin.Items.FindByValue(30).Selected = True
            Objmin.Dispose()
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
            Dim branchid = ObjCommon.GetControlValue(Me.chkbranch) 'IIf(Me.ddlbranch.SelectedValue.ToString = 0, 0, Me.ddlbranch.SelectedValue.ToString)
            Dim billtocustomerid = ObjCommon.GetControlValue(Me.chkbillcust)
            Dim customerid As String
            Dim customername
            Dim custname As String

            If branchid = "" Then
                branchid = Session("branchids")
                customerid = "A"
            Else
                customerid = ObjCommon.GetControlValue(Me.chkcust)
            End If
            customername = ObjCommon.GetControlTextValue(Me.chkcust)

            If billtocustomerid = "" Then
                If customerid <> "A" Then
                    customername = "B"
                    customerid = "B"
                End If
                'customername = "B"
            Else

                If customerid = "" Then
                    If chkcust.Items.Count = 0 Then
                        customerid = "A"
                        customername = ObjCommon.GetControlTextValue(Me.chkcust)
                    Else
                        customerid = GetValueUncheck(chkcust)
                        custname = GetTextUncheck(Me.chkcust)
                        customername = "B"
                    End If
                End If

            End If


                'Dim customerid = GetId(Me.chkcust, False)
                Dim branchname = ObjCommon.GetControlTextValue(Me.chkbranch) 'Me.ddlbranch.SelectedItem.Text.ToString
                'Dim customername = GetText(Me.chkcust)
                Dim billtocustomer = ObjCommon.GetControlTextValue(Me.chkbillcust)


                Dim hr = Me.ddlcutoffhr.SelectedItem.Text & ":" & Me.ddlcutoffmin.SelectedItem.Text
                'Session("branchname") = branchname
                Server.Transfer("viewcdpcutoff.aspx?style=" & Me.ddlview.SelectedItem.Text & "&branchid=" & branchid & "&branchname=" & branchname & "&billtocustid=" & billtocustomerid & "&billtocust=" & billtocustomer & "&custid=" & customerid & "&customername=" & customername & "&hours=" & hr & "&fromdate=" & txtfromdate.Text)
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
        'Private Function GetId(ByVal CheckBoxList As CheckBoxList, ByVal flg As Integer) As String
        '    Dim i, j As Integer
        '    Dim Str As String = Nothing
        '    Dim Id As String = Nothing
        '    Dim Id1 As String = Nothing
        '    For i = 0 To CheckBoxList.Items.Count - 1
        '        If CheckBoxList.Items(i).Selected = True Then
        '            Str = Str & "," & CheckBoxList.Items(i).Value
        '        End If
        '    Next
        '    If Str Is Nothing Then
        '        If flg = 1 Then
        '            For j = 0 To CheckBoxList.Items.Count - 1
        '                Id1 = Id1 & "," & CheckBoxList.Items(j).Value
        '            Next
        '            If Len(Id1) <= 0 Then
        '                Id = 0
        '            Else
        '                Id = Right(Id1, Len(Id1) - 1)
        '            End If
        '        Else
        '            Id = 0
        '        End If
        '    Else
        '        Id = Right(Str, Len(Str) - 1)

        '    End If
        '    Return Id
        'End Function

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
    End Class
End Namespace
