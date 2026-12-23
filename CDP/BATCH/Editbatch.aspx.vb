
Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya.BusinessLogicLayer

Namespace BASS
    Partial Class Editbatch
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
            Master.Page.Title = "Edit Batch Screen"
            Try
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master 'BassMst is variable of type Master Page  '
                    RetValue = BassMst.GetPermission("Batchlisting.aspx") 'This function returns value based on rights assigned to that Page'
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            BindCustomers(-1, -1)
                            getvalues()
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
            lbremoves.Attributes.Add("onClick", "return ValidationCheckrem();")
        End Sub
        
        Sub BindCustomers(ByVal branchid As Integer, ByVal billcust As Integer)
            Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BillToCustDt
            objcust.WhereClause = " where branchid = " & branchid & " and billtocustomerid=" & billcust
            chklcitcustomer.DataSource = objcust.GetBillToCustomerDt(False)
            chklcitcustomer.DataBind()
            objcust.Dispose()
        End Sub
        Sub bindcst(ByVal srvid As String, ByVal branchid As Integer)
            Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BillToCustDt
            objcust.WhereClause = " where  branchid = " & branchid & " and servicecustomerid not in (" & srvid & ")"
            chklcitcustomer.DataSource = objcust.GetBillToCustomerDt(False)
            chklcitcustomer.DataBind()
            objcust.Dispose()
        End Sub
        Sub bindremcst(ByVal srvid As String, ByVal branchid As Integer)
            Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BillToCustDt
            objcust.WhereClause = " where  branchid = " & branchid & " and servicecustomerid in (" & srvid & ")"
            chklremccst.DataSource = objcust.GetBillToCustomerDt(False)
            chklremccst.DataBind()
            objcust.Dispose()
        End Sub
        Sub getvalues()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Batch
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim itm As New BASS.BrinksArya.BusinessLogicLayer.Collections.Batchcollection
            Dim batchid As Integer
            Dim cstids As String
            batchid = Request.QueryString("batchid")
            Obj.WhereClause = " where batchmasterid = " & batchid & ""
            itm = Obj.Getbatches(False)
            lblbranch.Text = itm(0).branchname
            txtbatchdate.Text = objcommon.getBritishFormatDate(itm(0).batchdate)
            txtfromdate.Text = objcommon.getBritishFormatDate(itm(0).batchfromdate)
            txttodate.Text = objcommon.getBritishFormatDate(itm(0).batchtodate)
            txtfromdate.Enabled = False
            txttodate.Enabled = False
            cstids = itm(0).servicecustoemrIds
            bindcst(cstids, itm(0).branchid)
            bindremcst(cstids, itm(0).branchid)
            Obj.Dispose()
            objcommon.Dispose()
        End Sub
        Private Function GetIds(ByVal CheckBoxList As CheckBoxList, ByVal flg As Integer) As String
            Dim i, j As Integer
            Dim Str As String = Nothing
            Dim Id As String = Nothing
            Dim Id1 As String = Nothing
            For i = 0 To CheckBoxList.Items.Count - 1
                If CheckBoxList.Items(i).Selected = False Then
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

        Sub EditRecord()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Batch
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BillToCustDt
            Dim itm As New BASS.BrinksArya.BusinessLogicLayer.Collections.BillToCustDtColloection
            Dim retval As Integer
            Dim cstadd, cstrem As String
            Try
                obj.batchmasterid = Request.QueryString("batchid")
                obj.branchid = Request.QueryString("branchid")
                obj.batchdate = objcommon.GetUSFormatDate(txtbatchdate.Text)
                obj.batchfromdate = objcommon.GetUSFormatDate(txtfromdate.Text)
                obj.batchtodate = objcommon.GetUSFormatDate(txttodate.Text)
                obj.AddedBy = Session("userid")
                custid = GetId(chklcitcustomer, 0)
                'cstrem = GetIds(chklremccst, 0)
                If custid = "-1" Then
                    custid = ""
                End If
                obj.servicecustoemrIds = custid
                retval = obj.Edit
                If retval = 0 Then
                    lblmessage.Text = "Record Saved Successfully........"
                ElseIf retval = -1 Then
                    lblmessage.Text = "Record allready exits........"
                Else
                    lblmessage.Text = "Contact Administrator...."
                End If
                getvalues()
            Catch er As Exception
                If er.Message.Substring(0, 23) = "Violation of UNIQUE KEY" Then
                    lblmessage.Text = "Record allready exits........"
                Else
                    Call TrapError(er)
                End If
            End Try
        End Sub
        Sub RemoveRecord()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.Batch
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BillToCustDt
            Dim itm As New BASS.BrinksArya.BusinessLogicLayer.Collections.BillToCustDtColloection
            Dim retval As Integer
            Dim cstrem As String
            Try
                obj.batchmasterid = Request.QueryString("batchid")
                obj.branchid = Request.QueryString("branchid")
                obj.batchdate = objcommon.GetUSFormatDate(txtbatchdate.Text)
                obj.batchfromdate = objcommon.GetUSFormatDate(txtfromdate.Text)
                obj.batchtodate = objcommon.GetUSFormatDate(txttodate.Text)
                obj.AddedBy = Session("userid")
                cstrem = GetIds(chklremccst, 1)
               
                obj.servicecustoemrIds = cstrem
                retval = obj.Remove

                If retval = 0 Then
                    lblmessage1.Text = "Record Removed Successfully........"
                ElseIf retval = -1 Then
                    lblmessage1.Text = "Record allready Removed........"
                Else
                    lblmessage1.Text = "Contact Administrator...."
                End If
                getvalues()
            Catch er As Exception
                If er.Message.Substring(0, 23) = "Violation of UNIQUE KEY" Then
                    lblmessage.Text = "Record allready Removed........"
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
            EditRecord()
        End Sub

        Protected Sub lbremoves_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbremoves.ServerClick
            RemoveRecord()
        End Sub
    End Class
End Namespace

