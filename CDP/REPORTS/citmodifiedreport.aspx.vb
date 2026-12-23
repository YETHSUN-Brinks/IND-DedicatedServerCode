
Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Namespace BASS
    Partial Class REPORTS_citmodifiedreport
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetValue As Integer
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Try

                If Not Page.IsPostBack Then
                    Master.Page.Title = "CIT Modified Report"
                    'lbsubmit.Attributes.Add("onClick", "return CheckTodate(); ")
                    Dim BassMst As MPBASSMain = Me.Master

                    RetValue = BassMst.GetPermission("CITModifiedReport.aspx") '"CITModifiedReport.aspx")
                    'RetValue = BassMst.GetPermission("CDPMISReport.aspx")
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            bindbillingstoptype()
                            bindbranch()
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
        Public Sub bindbillingstoptype()

            Dim ds As DataSet = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, "Select billingstopid, billingstopname from T_BillingStopType ")
            ddlbillingstoptype.DataSource = ds
            ddlbillingstoptype.DataBind()
            Dim li As New ListItem
            li.Text = " Select All"
            li.Value = ""
            ddlbillingstoptype.Items.Insert(0, li)
        End Sub
        Sub bindbillcust(ByVal branchid As String)

            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            Objstate.OrderBy = "order by billtocustomer"
            Objstate.WhereClause = " where branchid in(" & branchid & ")"
            chkbillcust.DataSource = Objstate.GetCdpBillCustomer2(True)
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
            Dim branchid As String = "NA"
            branchid = ObjCommon.GetControlValue(Me.chkbranch) 'IIf(Me.ddlbranch.SelectedValue.ToString = 0, 0, Me.ddlbranch.SelectedValue.ToString)
            branchid = IIf(branchid = "", "NA", ObjCommon.GetControlValue(Me.chkbranch))

            Dim billtocustomerid As String = "NA"
            billtocustomerid = ObjCommon.GetControlValue(Me.chkbillcust)
            billtocustomerid = IIf(billtocustomerid = "0", "NA", ObjCommon.GetControlValue(Me.chkbillcust))

            Dim customerid As String = "NA"
            customerid = ObjCommon.GetControlValue(Me.chkcust)
            customerid = IIf(customerid = "", "NA", ObjCommon.GetControlValue(Me.chkcust))

            Dim billingstoptypeid As String = "NA"
            billingstoptypeid = IIf(ddlbillingstoptype.SelectedValue = "", "NA", ddlbillingstoptype.SelectedValue)

            Response.Redirect("~/Reports/citmodifiedreportdisplay.aspx?branchcode=" & branchid & "&billtocustomtercode=" & billtocustomerid & "&servicecustomercode=" & customerid & "&fromdate=" & ObjCommon.GetUSFormatDate(txtfromdate.Text) & "&todate=" & ObjCommon.GetUSFormatDate(txttodate.Text) & "&stoptypecode=" & billingstoptypeid & "")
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

        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
    End Class
End Namespace
