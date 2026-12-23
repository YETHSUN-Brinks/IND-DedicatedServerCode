Imports BASS
Imports System.Collections
Imports System.Data
Imports System.Data.SqlClient
Namespace BASS

    Partial Class AddPickup
        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean = True
        Private Editflg As String
        Public dval As Integer
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetVal As Integer


            Try
                'Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))

                If Not Page.IsPostBack Then
                    Master.Page.Title = "Add Pickup"
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("AddPickup.aspx")

                    If RetVal > 0 Then

                        'If (RetVal And 2) / 2 Then
                        lbltitle.Text = "You Are adding Pickup to Batch Information"
                        RegistercloseScript()
                        Call GetValues()
                        Me.lbsubmit.Attributes.Add("onclick", "return ValidationCheck();")
                        Me.lbSave.Attributes.Add("onclick", "return ValidationCheck();")
                        ViewFlag = True
                        'Else
                        ' ViewFlag = False
                        ' End If
                        'ViewFlag = True

                    Else
                        ViewFlag = False
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If (ViewFlag = False) Then Server.Transfer("../blankpage.aspx")
            End Try
        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.Batch
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.Batchcollection
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                obj.WhereClause = " where batchmasterid =" & Request.QueryString("batchid")
                itm = obj.Getbatches(False)
                lblbranch.Text = itm(0).branchname
                lblbranchid.Text = itm(0).branchid
                lblcustomerid.Text = itm(0).servicecustoemrIds
                lblfromdate.Text = objcommon.getBritishFormatDate(itm(0).batchfromdate)
                lbltodate.Text = objcommon.getBritishFormatDate(itm(0).batchtodate)
                lblbatch.Text = itm(0).batchnumber
                Dim objbranchcust As New BrinksArya.BusinessLogicLayer.BranchCustomer
                BindCustomer(lblbranchid.Text)
                BindPendingPickup(itm(0).servicecustoemrIds)
                objcommon.SelectItemInCheckBoxList(chkcust, itm(0).servicecustoemrIds)


              

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
            End Try
        End Sub
        Sub BindCustomer(ByVal branchid As String)

            Dim objbank As New BrinksArya.BusinessLogicLayer.BranchCustomer
            objbank.WhereClause = " where branchid in(" & branchid & ")"
            chkcust.DataSource = objbank.GetBranchCustomer(False) 'Gets Branch Customer collection
            chkcust.DataBind()
            objbank.Dispose()
        End Sub
        Sub BindPendingPickup(ByVal customerid As String)

            Dim objbank As New BrinksArya.BusinessLogicLayer.PendingPickup
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            objbank.WhereClause = " where customerid in (" & customerid & " )" ' and Pickupdate between  '" & objcommon.GetUSFormatDate(lblfromdate.Text) & "' and '" & objcommon.GetUSFormatDate(lbltodate.Text) & "'"
            chkPending.DataSource = objbank.GetBAIPLPickup(False) 'Gets Branch Customer collection
            chkPending.DataBind()
            objbank.Dispose()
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
        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(chkPending, False)
        End Sub

        Protected Sub lbSave_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(chkPending, True)

        End Sub
        Sub SubmitValue(ByVal lstbox As CheckBoxList, ByVal VReturn As Boolean)

            Dim Objstop As New BrinksArya.BusinessLogicLayer.PendingPickup
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                If Page.IsValid = True Then

                    Dim item As ListItem
                    For Each item In lstbox.Items
                        If item.Selected = True Then
                            Objstop.cdpid = item.Value()
                            Dim customerid = objcommon.GetControlValue(Me.chkcust)
                            Objstop.customerids = customerid
                            'Objstop.branchid = lblbranchid.Text
                            Objstop.batchmasterid = Request.QueryString("batchid")
                            Objstop.AddedBy = Session("UserId")
                            Objstop.ModifiedBy = Session("UserId")

                            dval = Objstop.SavePickup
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
                If dVal >= 0 Then

                    Dim obj As New BrinksArya.BusinessLogicLayer.Common
                    If VReturn = True Then
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("Batchlisting.aspx")
                        End If
                    End If
                End If
            End Try
        End Sub

        Protected Sub chkcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkcust.SelectedIndexChanged
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim customerid = ObjCommon.GetControlValue(Me.chkcust)
            If customerid <> "" Then
                Call BindPendingPickup(customerid)
            Else
                Call BindPendingPickup(-1)
            End If
            ObjCommon.Dispose()
        End Sub
        Sub RegistercloseScript()

            btnclose.Attributes.Add("onclick", "cancelme('Batchlisting.aspx');")
        End Sub
    End Class
End Namespace


