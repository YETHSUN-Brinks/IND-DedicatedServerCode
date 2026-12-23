
Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Namespace BASS
    Partial Class StopEntry
        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean
        Private branchid As Integer
        Private billcustid As String
        Private custid As String
        Private batchdate As String
        Private fromdate As String
        Private todate As String
        Private batchno As Integer

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim RetValue As Integer
            Master.Page.Title = "Add Batch Screen"
            Try
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master 'BassMst is variable of type Master Page  '
                    RetValue = BassMst.GetPermission("Batchlisting.aspx") 'This function returns value based on rights assigned to that Page'
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            BindBranch()
                            BindBillToCustomer()
                            BindCustomers(-1, -1)
                            txtbatchdate.Text = objcommon.getBritishFormatDate(Now())
                            txtfromdate.Text = objcommon.getBritishFormatDate(Now())
                            txttodate.Text = objcommon.getBritishFormatDate(Now())
                            Applyattribute()
                        Else
                            ViewFlag = True
                        End If
                End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                If ViewFlag Then Server.Transfer("../Blankpage.aspx") 'if user don't have rights to view this page it redirects to  BlankPage'
            End Try
        End Sub
        Sub Applyattribute()
            lbclose.Attributes.Add("onClick", "cancelme('Batchlisting.aspx');")
            lbsubmits.Attributes.Add("onClick", "return ValidationCheckadd();")
        End Sub
        Sub BindBranch()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Obj.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Obj.Getbranch(True) 'Gets Branch collection
            ddlbranch.DataBind()
            Obj.Dispose()
        End Sub
        Sub BindBillToCustomer()
            Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BillToCustDt
            'objcust.WhereClause = " where branchid = " & branchid
            ddlbillcust.DataSource = objcust.GetBillToCustomer(True)
            ddlbillcust.DataBind()
            objcust.Dispose()
        End Sub
        Sub BindCustomers(ByVal branchid As Integer, ByVal billcust As Integer)
            chklcitcustomer.Visible = True
            chklcitcustomer.DataValueField = "customerid"
            Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BillToCustDt
            objcust.WhereClause = " where branchid = " & branchid & " and billtocustomerid=" & billcust
            chklcitcustomer.DataSource = objcust.GetBillToCustomerDt(False)
            chklcitcustomer.DataBind()
            objcust.Dispose()
        End Sub
        Sub BindCustomers(ByVal billcust As Integer)
            Dim i As Integer
            chklcitcustomer.Visible = True
            chklcitcustomer.DataValueField = "servicecustomerid"
            Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BillToCustDt
            objcust.WhereClause = " where  billtocustomerid=" & billcust
            chklcitcustomer.DataSource = objcust.GetBillToCustomerDetail(False)
            chklcitcustomer.DataBind()
            For i = 0 To chklcitcustomer.Items.Count - 1
                chklcitcustomer.Items(i).Selected = True
            Next
            objcust.Dispose()
        End Sub
        Private Function GetId(ByVal CheckBoxList As CheckBoxList, ByVal flg As Integer) As String
            Dim i, j As Integer
            Dim Str As String = Nothing
            Dim Id As String = Nothing
            Dim Id1 As String = Nothing
            For i = 0 To CheckBoxList.Items.Count - 1
                If CheckBoxList.Items(i).Selected = True Then
                    Str = Str & "," & CheckBoxList.Items(i).Value
                End If
            Next
            If Str Is Nothing Then
                If flg = 1 Then
                    For j = 0 To CheckBoxList.Items.Count - 1
                        Id1 = Id1 & "," & CheckBoxList.Items(j).Value
                    Next
                    If Len(Id1) <= 0 Then
                        Id = -1
                    Else
                        Id = Right(Id1, Len(Id1) - 1)
                    End If
                Else
                    Id = -1
                End If
            Else
                Id = Right(Str, Len(Str) - 1)

            End If
            Return Id
        End Function

        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            If ddlbillcust.SelectedItem.Value <> 0 Then
                Call BindCustomers(ddlbranch.SelectedItem.Value, ddlbillcust.SelectedItem.Value)
            End If
        End Sub

        'Protected Sub lbclose_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbclose.ServerClick
        '    Dim URL = "Batchlisting.aspx"
        '    Dim str As String = "<script language=javascript>window.location.href='" & URL & "'</script>"
        '    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "src", str)
        'End Sub
        Sub SaveRecord()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Batch
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BillToCustDt
            Dim itm As New BASS.BrinksArya.BusinessLogicLayer.Collections.BillToCustDtColloection
            Dim retval As Integer
            Try
                branchid = ddlbranch.SelectedItem.Value
                custid = GetId(chklcitcustomer, 1)
                batchdate = objcommon.GetUSFormatDate(txtbatchdate.Text)
                fromdate = objcommon.GetUSFormatDate(txtfromdate.Text)
                todate = objcommon.GetUSFormatDate(txttodate.Text)
                billcustid = ddlbillcust.SelectedItem.Value
                obj.branchid = branchid
                If ddlbranch.SelectedItem.Value <> 0 Then
                    obj.servicecustoemrIds = custid
                Else
                    BindCustomers(ddlbillcust.SelectedItem.Value)
                    obj.servicecustoemrIds = GetId(chklcitcustomer, 1)
                End If

                obj.billtocustoemrid = billcustid
                obj.batchdate = batchdate
                obj.batchfromdate = fromdate
                obj.batchtodate = todate
                obj.AddedBy = Session("userid")
                If ddlbranch.SelectedItem.Value <> 0 Then
                    retval = obj.Save
                Else
                    retval = obj.Savebatches
                End If
                If retval = 0 Then
                    lblmessage.Text = "Record Saved Successfully........"
                ElseIf retval = -1 Then
                    lblmessage.Text = "Record allready exits........"
                Else
                    lblmessage.Text = "Contact Administrator...."
                End If
            Catch er As Exception
                If er.Message.Substring(0, 23) = "Violation of UNIQUE KEY" Then
                    lblmessage.Text = "Record allready exits........"
                Else
                    Call TrapError(er)
                End If
            End Try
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
        Protected Sub lbsubmits_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmits.ServerClick
            SaveRecord()
        End Sub
    End Class
End Namespace

