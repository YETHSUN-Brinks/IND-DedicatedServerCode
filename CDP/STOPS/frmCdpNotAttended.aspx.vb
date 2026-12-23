Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Data.SqlClient
Namespace BASS
    Partial Class STOPS_frmCdpNotAttended
        Inherits System.Web.UI.Page
        Dim dsReason As New DataSet
        Private Image_Name As String = Nothing
        Private Image As String
        Private ViewFlag As Boolean
        Private dVal As Integer

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            lbSave.Attributes.Add("onclick", "javascript:return onSelectedIndexChanged();")
            Submit1.Attributes.Add("onclick", "javascript:return onSelectedIndexChanged();")
            'ibsearch.Attributes.Add("onclick", "javascript:return autoSelect();")
            'Me.lbCancel.Attributes.Add("onclick", "javascript:return cancel();")
            If Not IsPostBack Then
                Me.txtStopdate.Text = objcommon.getBritishFormatDate(Date.Now())
                BindBranch(Nothing)
                BindCustomer(-1, -1)
                Call BindBillingCust()
                Call BindReasons(Nothing)
                lblsearch.Text = " and v_branch.branchid = -1 "
                Call bindNotAttendedgrid("branchname,customername,stopname")

                lbSave.Visible = True


            End If

        End Sub
        Sub BindBranch(ByVal ComandName As String)
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Obj.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Obj.Getbranch(True) 'Gets Branch collection
            ddlbranch.DataBind()
            Obj.Dispose()
        End Sub
        Sub BindCustomer(ByVal branchid As Integer, ByVal BillTOCustomerid As Integer)

            Dim whereclause As String
            whereclause = " where billtocustomerid in (" & BillTOCustomerid & ") and branchid in( " & branchid & ")"
            Dim orderby As String = " order by customername"
            Dim SqlQuery As String = "Select distinct servicecustomerid AS customerid, ServiceCustomer as customername from V_CDPBillToCustomer " & whereclause & orderby
            ddlcustname.DataSource = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, SqlQuery)
            ddlcustname.DataBind()
            ddlcustname.Items.Insert(0, New ListItem("--Select--", 0))
        End Sub

        Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            If ddlbranch.SelectedItem.Value <> "" And ddlBillingCustomer.SelectedItem.Value <> "" Then
                Call BindCustomer(ddlbranch.SelectedItem.Value, ddlBillingCustomer.SelectedItem.Value)
            End If

        End Sub

        Sub BindBillingCust()
            Dim objbillingcust As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            objbillingcust.OrderBy = " Order by billtocustomer"
            'objbillingcust.WhereClause = " where branchid=" & branchid
            ddlBillingCustomer.DataSource = objbillingcust.GetCitCustomer(True)
            ddlBillingCustomer.DataBind()
            objbillingcust.Dispose()
        End Sub

        Protected Sub ddlBillingCustomer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlBillingCustomer.SelectedIndexChanged
            If ddlbranch.SelectedItem.Value <> "" And ddlBillingCustomer.SelectedItem.Value <> "" Then
                Call BindCustomer(ddlbranch.SelectedItem.Value, ddlBillingCustomer.SelectedItem.Value)
            End If
        End Sub
        Sub BindReasons(ByVal ComandName As String)
            Dim orderby As String = " order by rejectedreason"
            Dim SqlQuery As String = "Select rejectedreasonid AS rejectedreasonid, rejectedreason as rejectedreason from  T_RejectedReason where parentid = " & ConfigurationManager.AppSettings("ParentReasonID") & "and  isdeleted=0" & orderby
            ddlReason.DataSource = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, SqlQuery)
            ddlReason.DataBind()
            ddlReason.Items.Insert(0, New ListItem("--Select--", 0))
            dsReason.Dispose()
        End Sub

        Protected Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            If Page.IsValid = True Then


                Dim strQuery As New StringBuilder
                Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

                If Convert.ToInt32(ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" and v_branch.branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and v_branch.branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))

                End If
                If Convert.ToInt32(ddlBillingCustomer.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" and billtocustomerid=" & ObjCommon.StringHandler(ddlBillingCustomer.SelectedItem.Value)) Else strQuery.Append(" and billtocustomerid=" & ObjCommon.StringHandler(ddlBillingCustomer.SelectedItem.Value))

                End If

                'If Not Convert.ToInt32(ddlcustname.SelectedItem.Text = "--Select--") > 0 Then
                '    If strQuery.Length = 0 Then strQuery.Append(" and t_customer.customerid=" & ObjCommon.StringHandler(ddlcustname.SelectedItem.Value)) Else strQuery.Append(" and t_customer.customerid=" & ObjCommon.StringHandler(ddlcustname.SelectedItem.Value))
                'End If


                If Not Convert.ToInt32(ddlcustname.SelectedValue) = 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" and t_customer.customerid=" & ObjCommon.StringHandler(ddlcustname.SelectedItem.Value)) Else strQuery.Append(" and t_customer.customerid=" & ObjCommon.StringHandler(ddlcustname.SelectedItem.Value))
                End If

                If Not txtcuststopid.Text.Trim.Equals("") Then
                    strQuery.Append(" and stopname like '%" & ObjCommon.StringHandler(txtcuststopid.Text.Trim) & "%'")
                End If

                lblsearch.Text = strQuery.ToString


                Dim SqlQuery As String = "Select rejectedreasonid AS rejectedreasonid, rejectedreason as rejectedreason from  T_RejectedReason where parentid =43 "
                dsReason = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, SqlQuery)


                Call bindNotAttendedgrid("branchname,customername,stopname")

                If Me.ddlBillingCustomer.SelectedValue = 3 Then
                    Me.txtRemarks.Enabled = False
                Else
                    Me.txtRemarks.Enabled = True
                End If
            End If


        End Sub


        Protected Sub DgNotAttended_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles DgNotAttended.ItemDataBound
            Dim ibsort As ImageButton

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    'FindControl() finds a control in the datagrid'
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = Image
                        ibsort.Visible = True
                    End If

            End Select


        End Sub

        Protected Sub DgNotAttended_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles DgNotAttended.PageIndexChanged
            DgNotAttended.CurrentPageIndex = e.NewPageIndex
            'Call bindgrid()
            Call bindNotAttendedgrid("branchname,customername,stopname")
        End Sub
        Private Overloads Sub bindNotAttendedgrid(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.CdpIncompelteStop
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            DgNotAttended.CurrentPageIndex = 0
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Obj.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN1
            Else
                Obj.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP1
            End If

            Dim dataset As New DataSet
            Obj.WhereClause = lblsearch.Text
            Obj.stopdate = ObjCommon.GetUSFormatDate(txtStopdate.Text.Trim)

            DgNotAttended.DataSource = Obj.getdata()

            If DgNotAttended.Items.Count <= 1 Then
                If DgNotAttended.CurrentPageIndex <= DgNotAttended.PageCount And DgNotAttended.CurrentPageIndex > 0 Then
                    DgNotAttended.CurrentPageIndex = DgNotAttended.CurrentPageIndex - 1
                End If
            End If
            DgNotAttended.DataBind()
            lbSave.Visible = True

            Obj.Dispose()
        End Sub


        'Public Sub bindgrid()

        '    Dim ds As New DataSet
        '    ds = Session("dataset")
        '    DgNotAttended.DataSource = ds
        '    DgNotAttended.DataBind()

        'End Sub
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            bindNotAttendedgrid(imgbtn.CommandName)
        End Sub
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            bindNotAttendedgrid(imgbtn.CommandName)
        End Sub
        Private Property SortOrder() As String
            Get
                Dim o As Object = ViewState("SortOrder")
                If o Is Nothing Then
                    Return [String].Empty
                End If
                Return CStr(o)
            End Get
            Set(ByVal Value As String)
                If Value = SortOrder Then
                    ' same as current sort file, toggle sort direction
                    SortAscending = Not SortAscending
                End If
                ViewState("SortOrder") = Value
            End Set
        End Property
        Private Property SortAscending() As Boolean

            Get
                Dim o As Object = ViewState("SortAscending")
                If o Is Nothing Then
                    Return True
                End If
                Return CBool(o)
            End Get

            Set(ByVal Value As Boolean)
                ViewState("SortAscending") = Value
            End Set

        End Property

        Protected Sub lbSave_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(False)
        End Sub
        Protected Sub Submit1_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Submit1.ServerClick
            SubmitValue(True)
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim Obj As New BrinksArya.BusinessLogicLayer.CdpIncompelteStop
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ival As Integer
            Try
                If Page.IsValid = True Then

                    Dim iCount As Integer
                    Dim lblstopname As Label
                    Dim hdn As HiddenField
                    For iCount = 0 To DgNotAttended.Items.Count - 1
                        If (CType(DgNotAttended.Items(iCount).FindControl("chkall"), CheckBox)).Checked = True Then
                            lblstopname = CType(DgNotAttended.Items(iCount).FindControl("lblstopname"), Label)
                            hdn = CType(DgNotAttended.Items(iCount).FindControl("hdnstopid"), HiddenField)
                            Dim oComman As New BrinksArya.BusinessLogicLayer.Common
                            Dim CheckDuplicate As Boolean
                            Obj.branchid = ddlbranch.SelectedItem.Value
                            Obj.stopid = Convert.ToInt32(hdn.Value)
                            'pdate = oComman.getBritishFormatDate(txtdate.Text)
                            Obj.pickupdate = ObjCommon.GetUSFormatDate(txtStopdate.Text)
                            Obj.depslipno = CType(DgNotAttended.Items(iCount).FindControl("txtDepositSlipno"), TextBox).Text
                            Obj.sealno = ""
                            Obj.scratchcardno = ""
                            Obj.dsn1000 = 0
                            Obj.pcn1000 = 0
                            Obj.dsn500 = 0
                            Obj.pcn500 = 0
                            Obj.dsn100 = 0
                            Obj.pcn100 = 0
                            Obj.dsn50 = 0
                            Obj.pcn50 = 0
                            Obj.dsn20 = 0
                            Obj.pcn20 = 0
                            Obj.dsn10 = 0
                            Obj.pcn10 = 0
                            Obj.dsn5 = 0
                            Obj.pcn5 = 0
                            Obj.dsn2 = 0
                            Obj.pcn2 = 0
                            Obj.dsn1 = 0
                            Obj.pcn1 = 0
                            Obj.dsc5 = 0
                            Obj.pcc5 = 0
                            Obj.dsc2 = 0
                            Obj.pcc2 = 0
                            Obj.dsc1 = 0
                            Obj.pcc1 = 0
                            Obj.dsc50 = 0
                            Obj.pcc50 = 0
                            Obj.dsc25 = 0
                            Obj.pcc25 = 0




                            Obj.iscoinentry = 0
                            Obj.AddedBy = Session("userid")
                            Obj.Reasonid = ddlReason.SelectedItem.Value
                            Obj.IsAttended = 0
                            Obj.Remarks = txtRemarks.Text
                            Obj.IsCounted = 1

                            ival = Obj.Save(CheckDuplicate)

                            If ival = -3 Then
                                lblmessage.Text = "<b><i><font color=Red size=1>Deposit Slip No :- " & Obj.depslipno & " already exist  </i></b>"
                                Exit For
                            End If
                        End If

                    Next

                    If ival > 0 Then
                        lblmessage.Text = REC_ADDED
                        Call bindNotAttendedgrid("branchname,customername,stopname")
                    ElseIf ival = -1 Then
                        lblmessage.Text = REC_EXISTS_DUP
                    ElseIf ival = -2 Then
                        lblmessage.Text = CONTACT_ADMIN
                    ElseIf ival = -3 Then
                        lblmessage.Text = "<b><i><font color=Red size=1>Deposit Slip No :- " & Obj.depslipno & " already exist  </i></b>"
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                If ival > 0 Then
                    If VReturn = True Then
                        Obj.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("../STOPS/StopEntry.aspx")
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
        Protected Sub lbCancel_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbCancel.ServerClick
            Response.Redirect("stopentry.aspx")
        End Sub

        Protected Sub ddlReason_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlReason.SelectedIndexChanged
            'Dim orderby As String = " order by rejectedreason"
            'Dim where As String = " where parentid = " & ConfigurationManager.AppSettings("ParentReasonID") & " and rejectedreasonid =" & ddlReason.SelectedItem.Value
            If Not ddlReason.SelectedItem.Text = "--Select --" Then
                Dim SqlQuery As String = "Select remarks  from  T_RejectedReason where parentid = " & ConfigurationManager.AppSettings("ParentReasonID") & " and rejectedreasonid =" & ddlReason.SelectedItem.Value
                Dim ds As New DataSet
                ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, SqlQuery)
                txtRemarks.Text = ds.Tables(0).Rows(0)(0)
            Else
                txtRemarks.Text = ""
            End If


        End Sub
    End Class
End Namespace
