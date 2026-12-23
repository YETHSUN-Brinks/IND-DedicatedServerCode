Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS

Namespace BASS
    Partial Class management_feeder_editfeederbranch
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private ViewFlag As Boolean = True
        Private dVal As Integer
        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

            Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
            If Not Page.IsPostBack Then
                ' Adding new record
               

                If Editflg = 3 Then
                    str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                    str1 = str.Substring(3)
                End If
                If Editflg = 1 Or Editflg = 3 Then
                    lbltitle.Text = "You are adding Feeder Branch"
                    txtmodifiedby.Text = Session("UserName")
                    lblmodifiedby.Text = "Modified By"
                    lblmodifiedon.Text = "Modified On"
                    bindbranch()
                    BindBillingCust()
                    ' BindCustomer()

                End If
                RegisterCloseScript()
                'Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                'Me.ddlcustomer.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                'Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                If Editflg = 2 Then

                    lbltitle.Text = "You are modifying Feeder Branch"
                    txtmodifiedby.Text = Session("UserName")
                    lblmodifiedby.Text = "Modified By"
                    lblmodifiedon.Text = "Modified On"
                    bindbranch()
                    BindBillingCust()

                    Call GetValues()

                    Dim atmds As DataSet = GetAtmFedderbranchcount(Request.QueryString("id"))
                    Dim fbatmcount As Integer = atmds.Tables(0).Rows.Count()
                    If fbatmcount > 0 Then
                        ddlbillingcust.Enabled = False
                        ddlcustomer.Enabled = False
                        ddlbranch.Enabled = False
                        GridViewAtm.DataSource = atmds.Tables(0)
                        GridViewAtm.DataBind()
                        atmdiv.Visible = True
                    Else
                        ddlbillingcust.Enabled = True
                        ddlcustomer.Enabled = True
                        ddlbranch.Enabled = True
                        atmdiv.Visible = False
                    End If

                    ' ViewFlag = True
                    'Else
                    '    ViewFlag = False
                End If

                txtmodifiedon.Text = Now
                'Else
                '    ViewFlag = False
            End If

        End Sub
        Private Sub GetValues()
            Dim objFeeder As New BASS.BrinksArya.BusinessLogicLayer.FeederBranch
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.FeederBranchCollection
            objFeeder.WhereClause = " where FeederBranchId = " & Request.QueryString("id")
            itm = objFeeder.GetFeeder
            txtfeederbranchname.Text = itm(0).FeederBranchName
            Me.txtfeederbranchcode.Text = itm(0).feederbranchcode
            txtAccno.Text = itm(0).account_number
            Me.txtsponserbank.Text = itm(0).sponserbank
            'ddlbranch.SelectedItem.Text = itm(0).branchName
            'ddlbillingcust.SelectedItem.Text = itm(0).billtocustomer
            If Not ddlbillingcust.Items.FindByValue(itm(0).billtocustomerid) Is Nothing Then
                ddlbillingcust.Items.FindByValue(itm(0).billtocustomerid).Selected = True
            End If



            If Not ddlbranch.Items.FindByValue(itm(0).branchid) Is Nothing Then
                ddlbranch.Items.FindByValue(itm(0).branchid).Selected = True
            End If

            Call BindCustomer(ddlbillingcust.SelectedItem.Value)

            If Not ddlcustomer.Items.FindByValue(itm(0).customerid) Is Nothing Then
                ddlcustomer.Items.FindByValue(itm(0).customerid).Selected = True
            End If

            'If Not ddlbranch.Items.FindByValue(itm(0).branchid) Is Nothing Then
            '    ddlbranch.Items.FindByValue(itm(0).branchid).Selected = True
            'End If
            'ddlcustomer.SelectedItem.Text = itm(0).Customername
            'bindlocation(itm(0).branchid)
            'If Not ddlloc.Items.FindByValue(itm(0).locationid) Is Nothing Then
            '    ddlloc.Items.FindByValue(itm(0).locationid).Selected = True
            'End If

            'txtremarks.Text = itm(0).remarks

        End Sub
        Sub BindCustomer()
            Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            objcust.OrderBy = " Order by customercode"
            'objcust.WhereClause = " where  billtocustomerid = " & billtocustomerid

            ddlcustomer.DataSource = objcust.GetBillToCustomer(True) 'Gets Customers Collection
            ddlcustomer.DataBind()
            objcust.Dispose()
        End Sub



        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('feederbranchname.aspx');")
            End If
        End Sub
        Public Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            ddlbranch.Dispose()
        End Sub
        Sub BindBillingCust()
            Dim objbillingcust As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            objbillingcust.OrderBy = " Order by billtocustomer"
            'objbillingcust.WhereClause = " where branchid=" & branchid
            ddlbillingcust.DataSource = objbillingcust.GetAtmBillToCustomer(True)
            ddlbillingcust.DataBind()
            objbillingcust.Dispose()
        End Sub
        Sub BindCustomer(ByVal billtocustomerid As Integer)
            Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            objcust.OrderBy = " Order by customercode"
            objcust.WhereClause = " where  billtocustomerid = " & billtocustomerid

            ddlcustomer.DataSource = objcust.GetBillToCustomer(True) 'Gets Customers Collection
            ddlcustomer.DataBind()
            objcust.Dispose()
        End Sub

        Protected Sub ddlbillingcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbillingcust.SelectedIndexChanged
            Call BindCustomer(ddlbillingcust.SelectedItem.Value)
        End Sub

        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub

        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim ObjFeeder As New BrinksArya.BusinessLogicLayer.FeederBranch
            Dim dval As Integer
            Try
                If Page.IsValid = True Then
                    ObjFeeder.FeederBranchId = Request.QueryString("id")
                    ObjFeeder.FeederBranchName = txtfeederbranchname.Text
                    ObjFeeder.customerid = ddlcustomer.SelectedItem.Value.ToString  'ddlstate.SelectedItem.Value.ToString
                    ObjFeeder.branchid = ddlbranch.SelectedItem.Value.ToString
                    ObjFeeder.billtocustomerid = ddlbillingcust.SelectedItem.Value.ToString
                    ObjFeeder.remarks = txtremarks.Text
                    ObjFeeder.account_number = txtAccno.Text
                    ObjFeeder.modifiedBy = Session("UserId")
                    ObjFeeder.AddedBy = Session("UserId")
                    ObjFeeder.FeederBranchCode = Me.txtfeederbranchcode.Text
                    ObjFeeder.SponserBank = Me.txtsponserbank.Text

                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dval = ObjFeeder.Save()
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                            'If VReturn = True Then
                            '    If Request.QueryString("flg") = 3 Then
                            '        Server.Transfer(str1)
                            '    Else
                            '        Server.Transfer("city.aspx")
                            '    End If
                            'End If
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = ObjFeeder.Edit()
                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                            'If VReturn = True Then
                            '    Server.Transfer("city.aspx")
                            'End If
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    End If
                End If

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dval >= 0 Then
                    If VReturn = True Then
                        ObjFeeder.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("feederbranchname.aspx")
                        End If
                    End If
                End If
            End Try

        End Sub

        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub

          Private Function GetAtmFedderbranchcount(ByVal fbid As Integer) As DataSet
            'Dim query As String = "select * from T_Atm  where FeederBranchId=" & fbid & "and handoverdate is null "
            Dim query As String = "select branchname,atmnumber,custatmnumber from T_Atm inner join V_Branch on T_Atm.flmbranchid =V_Branch.branchid  where FeederBranchId=" & fbid
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, query)

        End Function

    End Class
End Namespace
