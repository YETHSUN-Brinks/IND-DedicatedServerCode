

Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Namespace BASS
    Partial Class AddIgnorepickup
        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean
        Public dval As Integer
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim RetValue As Integer
            Master.Page.Title = "CDP Ignore Listing"

            Try
                If Not Page.IsPostBack Then
                    'bastopid.CpdId = ""
                    ' Me.bastopid.IsEdit = "0"
                    Dim BassMst As MPBASSMain = Me.Master 'BassMst is variable of type Master Page  '
                    RetValue = BassMst.GetPermission("StopEntry.aspx") 'This function returns value based on rights assigned to that Page'
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then 'check whether user has permission to view this page or not '

                            Me.lbsubmit.Attributes.Add("onclick", "return ValidationCheck();")
                            Me.lbSave.Attributes.Add("onclick", "return ValidationCheck();")
                            BindBranch()
                            BindCustomer(-1)
                            BindBillCustomer()
                            'BindPendingPickup(-1)
                            ddlbranch.ClearSelection()
                            ddlbranch.Items.FindByValue(0).Selected = True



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
        Private Sub BindBillCustomer()
            Dim O As New BrinksArya.BusinessLogicLayer.BiilToCust
            O.OrderBy = "order by billtocustomer"
            dllbillcst.DataSource = O.GetCitCustomer(True)
            dllbillcst.DataBind()
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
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
        '******************************
        'Binds a Customer dropdownlist'
        '******************************
        Sub BindCustomer(ByVal branchid As Integer)

            Dim objbank As New BrinksArya.BusinessLogicLayer.BranchCustomer
            objbank.WhereClause = " where branchid =" & branchid
            chklcustname.DataSource = objbank.GetBranchCustomer(False) 'Gets Branch Customer collection
            chklcustname.DataBind()
            objbank.Dispose()
        End Sub
        Sub BindBranch()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Obj.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Obj.Getbranch(True) 'Gets Branch collection
            ddlbranch.DataBind()
            Obj.Dispose()
        End Sub
        Sub BindPendingPickup()

            Dim objbank As New BrinksArya.BusinessLogicLayer.PendingPickup
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim customerid = objcommon.GetControlValue(chklcustname)
            If customerid = "" Then
                objbank.WhereClause = lblsearch.Text
            Else
                objbank.WhereClause = lblsearch.Text & "and customerid in (" & customerid & " )" ' and Pickupdate between  '" & objcommon.GetUSFormatDate(lblfromdate.Text) & "' and '" & objcommon.GetUSFormatDate(lbltodate.Text) & "'"
            End If
            'objbank.WhereClause = lblsearch.Text & "and customerid in (" & customerid & " )" ' and Pickupdate between  '" & objcommon.GetUSFormatDate(lblfromdate.Text) & "' and '" & objcommon.GetUSFormatDate(lbltodate.Text) & "'"
            chkPending.DataSource = objbank.GetPickup(False) 'Gets Branch Customer collection
            chkPending.DataBind()
            objbank.Dispose()
        End Sub
        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Call BindCustomer(ddlbranch.SelectedItem.Value)
        End Sub
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

            Try

                If Convert.ToInt32(ddlbranch.SelectedValue) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
                End If

                If Not txtpickupdate.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE pickupdate = '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txtpickupdate.Text)) & " '") Else strQuery.Append(" and pickupdate = '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txtpickupdate.Text.Trim)) & " '")
                End If
                If Not Me.txtstop.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE stopname like '%" & ObjCommon.StringHandler(txtstop.Text) & "%'") Else strQuery.Append(" and stopname like '%" & ObjCommon.StringHandler(Me.txtstop.Text) & "%'")
                End If

                If Convert.ToInt32(dllbillcst.SelectedValue) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE billtocustomerid=" & ObjCommon.StringHandler(dllbillcst.SelectedItem.Value)) Else strQuery.Append(" and billtocustomerid =" & ObjCommon.StringHandler(dllbillcst.SelectedItem.Value))

                End If





                lblsearch.Text = strQuery.ToString

                Call BindPendingPickup()
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub
        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(chkPending, False)
        End Sub

        Protected Sub lbSave_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(chkPending, True)

        End Sub
        Sub SubmitValue(ByVal lstbox As CheckBoxList, ByVal VReturn As Boolean)

            Dim Objstop As New BrinksArya.BusinessLogicLayer.IgnoreListing
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                If Page.IsValid = True Then

                    Dim item As ListItem
                    For Each item In lstbox.Items
                        If item.Selected = True Then
                            Objstop.cdpid = item.Value()
                            Dim customerid = objcommon.GetControlValue(Me.chklcustname)
                            Objstop.Remarks = txtremarks.Text
                            Objstop.AddedBy = Session("UserId")
                            Objstop.ModifiedBy = Session("UserId")

                            dval = Objstop.Save
                            If dval >= 0 Then
                                lblmessage.Text = REC_ADDED

                            ElseIf dval = -1 Then
                                lblmessage.Text = REC_EXISTS
                            Else
                                lblmessage.Text = CONTACT_ADMIN
                            End If

                        End If
                    Next
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dval >= 0 Then

                    Dim obj As New BrinksArya.BusinessLogicLayer.Common
                    If VReturn = True Then
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("../Batch/IgnoreListing.aspx")
                        End If
                    End If
                End If
            End Try
        End Sub
        'Protected Sub chklcustname_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chklcustname.SelectedIndexChanged
        '    Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        '    Dim customerid = ObjCommon.GetControlValue(Me.chklcustname)
        '    If customerid <> "" Then
        '        Call BindPendingPickup(customerid)
        '    Else
        '        Call BindPendingPickup(-1)
        '    End If
        '    ObjCommon.Dispose()
        'End Sub
    End Class
End Namespace

