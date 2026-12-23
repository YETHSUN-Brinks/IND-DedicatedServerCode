Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS

Partial Class management_SLA_SLAedit
    Inherits System.Web.UI.Page

    Private Viewflag As Boolean = True
    Private Editflg As String
    Private dVal As Integer

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        Dim RetVal As Integer

        Master.Page.Title = " Edit SLA"
        Try



            If Not Page.IsPostBack Then
                Editflg = Convert.ToInt16(Request.QueryString("flg"))
                Dim BassMst As MPBASSMain = Me.Master
                RetVal = BassMst.GetPermission("SLATypeList.aspx")
                RegisterCloseScript()
                If RetVal > 0 Then
                    If Editflg = 1 Then

                        lbltitle.Text = "You are adding SLA information"
                        txtmodifiedby.Text = Session("UserName") 
			
                        lblmodifiedby.Text = "Added By"
                        lblmodifiedon.Text = "Added On"

                        Call bindBillCust()
                        Call bindCust(-1, -1)
                        Viewflag = True
                    ElseIf Editflg = 2 Then
                        If (RetVal And 4) / 4 Then
                            lbltitle.Text = "You are modifying SLA information"
                            Call bindBillCust()
                            Call bindCust(-1, -1)
                            txtmodifiedby.Text = Session("UserName")
 			    txtmodifiedon.Text = CREATED_DATETIME                        
                            lblmodifiedby.Text = "Modified By"
                            lblmodifiedon.Text = "Modified On"
                            Call GetValues()

                            Viewflag = True
                        Else
                            Viewflag = False
                        End If

                    Else
                        Viewflag = False
                    End If

                End If
            End If


        Catch er As Exception
            Call TrapError(er)
        Finally

            If (Viewflag = False) Then Server.Transfer("../../Blankpage.aspx")
        End Try
    End Sub

    

    Private Sub GetValues()
        Dim obj As New BrinksArya.BusinessLogicLayer.SLA
        Dim itm As New BrinksArya.BusinessLogicLayer.Collections.SLATypeCollection

        obj.whereClause = " where SLAid = " & Request.QueryString("id")
        itm = obj.GetSLA()

        If Not ddlBillTocust.Items.FindByValue(itm(0).billtoCustid) Is Nothing Then
            ddlBillTocust.Items.FindByValue(itm(0).billtoCustid).Selected = True
            If ddlBillTocust.Items.Count > 1 Then
                bindCust(itm(0).billtoCustid, 0)

            End If
        End If
        If Not ddlServiceCust.Items.FindByValue(itm(0).ServiceCustid) Is Nothing Then
            ddlServiceCust.Items.FindByValue(itm(0).ServiceCustid).Selected = True
        End If
        rdblSLA.SelectedValue = itm(0).SLAType
        obj.Dispose()
        itm = Nothing

    End Sub


    Public Sub bindCust(ByVal billtocustomerid As String, ByVal branchid As String)
        Dim obj As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
        obj.OrderBy = " order by customername"
        obj.WhereClause = " where billtocustomerid in(" & billtocustomerid & ") "
        ddlServiceCust.DataSource = obj.GetATMCustomerCBR(True)
        Me.ddlServiceCust.DataBind()
        obj.Dispose()
    End Sub

    Public Sub bindBillCust()
        Dim obj As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
        obj.OrderBy = " order by billtocustomer"
        'obj.WhereClause = " where billtocustomerid in(" & billtocustomerid & ") "
        ddlBillTocust.DataSource = obj.GetAtmBillToCustomer(True)
        Me.ddlBillTocust.DataBind()
        obj.Dispose()

    End Sub
    Sub RegisterCloseScript()
        If Request.QueryString("flg") = 3 Then
            btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
        Else
            btnclose.Attributes.Add("onclick", "cancelme('SLATypeList.aspx');")
        End If
    End Sub
    Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
        SubmitValue(False)
    End Sub
    Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
        SubmitValue(True)
    End Sub

    Private Sub SubmitValue(ByVal VReturn As Boolean)
        Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.SLA

        Try
            If Page.IsValid = True Then
                Obj.slaid = Request.QueryString("id")
                Obj.billtoCustid = ddlBillTocust.SelectedValue
                Obj.ServiceCustid = ddlServiceCust.SelectedValue
                Obj.SLAType = rdblSLA.SelectedValue

                If Request.QueryString("flg") = 1 Then
                    Obj.addedby = Session("UserId")
                    dVal = Obj.Save()
                    If dVal >= 0 Then
                        lblmessage.Text = REC_ADDED
                    ElseIf dVal = -1 Then
                        lblmessage.Text = REC_EXISTS
                    Else
                        lblmessage.Text = CONTACT_ADMIN
                    End If
                ElseIf Request.QueryString("flg") = 2 Then
                    Obj.modifiedby = Session("UserId")
                    dVal = Obj.Edit()
                    If dVal >= 0 Then
                        lblmessage.Text = REC_MODIDIED
                    ElseIf dVal = -1 Then
                        lblmessage.Text = REC_EXISTS
                    Else
                        lblmessage.Text = CONTACT_ADMIN
                    End If
                End If
            End If
        Catch ex As Exception
            Call TrapError(ex)
        Finally
            If dVal >= 0 Then
                If VReturn = True Then
                    Obj.Dispose()
                    If Request.QueryString("flg") = 3 Then
                        Server.Transfer(str1)
                    Else
                        Server.Transfer("SLATypeList.aspx")
                    End If
                End If
            End If
        End Try

    End Sub
    Protected Sub ddlBillTocust_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlBillTocust.SelectedIndexChanged
        bindCust(ddlBillTocust.SelectedValue, 0)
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
