Imports System.Data.SqlClient
Imports System.Data
Imports System
Imports System.Globalization

Namespace BASS
    Partial Class AddATMINHR

        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewFlag As Boolean = True
        Protected WithEvents cvetime As System.Web.UI.WebControls.CompareValidator

        Private dVal As Integer
        Private G_routeid As Integer = 0
        Dim ds As New DataSet
        Dim edit As New Integer
        Dim Isdeleteeditallow As Integer
        Dim chkcount As Integer = 0


        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer("../../ErrMessage.aspx")
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer("../../ErrMessage.aspx")
            traperror.Dispose()
        End Sub

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            Try
                btnCancel.Visible = True
                Isdeleteeditallow = Request.QueryString("Isdeleteeditallow")

                If Not Page.IsPostBack Then

                    ViewState("filter") = "desc"

                    lblprjname.Text = "<font size=5 color=#ffffff face=Impact>&nbsp;Brinks </font>" & _
                                  "<font size=5 color=#ffffff face=impact><i>e</i></font>&nbsp;" & _
                                  "<font size=5 color=#ffffff face=Impact>Routing</font>&nbsp;" & _
                                  "<font size=3 color=#ffffff face=Impact>v</font>&nbsp;" & _
                                  "<font size=5 color=#ffffff face=Impact>" & ConfigurationManager.AppSettings("version") & "</font>&nbsp;" & _
                                  "<font size=5 color=#ffffff face=Impact>" & ConfigurationManager.AppSettings("servername1") & " Server</font>"
                    imglogo.ImageUrl = "~/Images/logo.gif"
                    lblusername.Text = " " & Session("UserName")
                    'Button1.Attributes.Add("onclick", "cancelme('../dr/drlist.aspx');")
                    Dim objcomm As New BrinksArya.BusinessLogicLayer.Common
                    txtrundate.Text = Request.QueryString("rundate")

                    bindbranch()

                    ddlcustomer.Items.Insert(0, "--Select--")
                    ddlDailyrun.Items.Add("--Select--")



                    Dim flg As Integer
                    Dim Branchid As Integer

                    Dim drid As String


                    flg = Request.QueryString("flg")

                    Branchid = Request.QueryString("Branchid")


                    If (flg = 1 Or flg = 2) Then
                        GetMergeRunNoDetailsForCompletedRoute()

                    Else
                        bindRunNo_pageload()
                    End If

                    ' Runno = Request.QueryString("Runno")
                    drid = Request.QueryString("drid")

                    ddlBranch.SelectedValue = Branchid


                    If flg = 1 Or flg = 2 Then

                        bindAtmOfficer(Branchid, ddlATMOfficer)
                        bindAtmOfficer(Branchid, ddlATMOfficer2)

                        BindMergedDatanullatmofficers()

                        ddlRunNo.SelectedValue = drid

                        'btnUpdateAll.Visible = True
                        btnUpdateAll.Visible = False
                        BindMergedViewData()
                        'btnsubmit.Text = "Update"
                        btnsubmit.Text = "Submit"
                        Session("BtnPress") = 0
                    End If

                    lblbheader.Text = "Adding ATM officer for Hoilday Route"
                    bindRunType()
                    binBilltoCustomer()
                    btnCancel.Visible = True
                    getIndentdata()
                    bindmasterRunatm()
                End If

                AddHandler dgMagrationatm.ItemCommand, AddressOf dgMagrationatm_ItemCommand
            Catch ex As Exception
                TrapError(ex)
            End Try

        End Sub

        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlBranch.DataSource = Objbranch.Getbranch(True)
            ddlBranch.DataBind()
            Objbranch.Dispose()
        End Sub

        Sub getIndentdata()
            Dim Objdailyrun As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim dsindentdata As DataSet
            Dim rundate As String = DateTime.ParseExact(txtrundate.Text, "d/M/yyyy", CultureInfo.InvariantCulture).ToString("M/d/yyyy")
            Objdailyrun.branchid = ddlBranch.SelectedValue
            Objdailyrun.rundate = rundate
            dsindentdata = Objdailyrun.GetIndentdata()
            If dsindentdata.Tables(0).Rows.Count > 0 Then
                lbluploadedIndent.Text = dsindentdata.Tables(0).Rows(0)("UploadedIndent").ToString()
                lblAssignIndent.Text = dsindentdata.Tables(0).Rows(0)("AssignIndent").ToString()
                lblPendingIndent.Text = dsindentdata.Tables(0).Rows(0)("PendingIndent").ToString()

            Else

                lbluploadedIndent.Text = "0"
                lblAssignIndent.Text = "0"
                lblPendingIndent.Text = "0"


            End If



        End Sub


        Protected Sub ddlBranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlBranch.SelectedIndexChanged
            bindRunNo()
            bindAtmOfficer(ddlBranch.SelectedValue, ddlATMOfficer)
            getIndentdata()

        End Sub

        Sub bindRunNo()

            Dim rundate As String = DateTime.ParseExact(txtrundate.Text, "d/M/yyyy", CultureInfo.InvariantCulture).ToString("M/d/yyyy")
            Dim Objdailyrun As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Objdailyrun.runtypeid = 6
            Objdailyrun.branchid = ddlBranch.SelectedValue
            Objdailyrun.rundate = rundate

            ddlRunNo.DataSource = Objdailyrun.GetMergeRunNoDetails()
            ddlRunNo.DataValueField = "dailyrunid"
            ddlRunNo.DataTextField = "runno"
            ddlRunNo.DataBind()
            ddlRunNo.Items.Insert(0, "--Select--")

        End Sub

        Sub GetMergeRunNoDetailsForCompletedRoute()

            Dim rundate As String = DateTime.ParseExact(txtrundate.Text, "d/M/yyyy", CultureInfo.InvariantCulture).ToString("M/d/yyyy")
            Dim Objdailyrun As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Objdailyrun.runtypeid = 6
            Objdailyrun.Flag = Request.QueryString("flg")
            Objdailyrun.branchid = Request.QueryString("Branchid")
            Objdailyrun.rundate = rundate

            ddlRunNo.DataSource = Objdailyrun.GetMergeRunNoDetailsForCompletedRoute()
            ddlRunNo.DataValueField = "dailyrunid"
            ddlRunNo.DataTextField = "runno"
            ddlRunNo.DataBind()
            If (Request.QueryString("drid") <> Nothing) Then
                'ddlRunNo.SelectedValue = Request.QueryString("drid")
                'ddlRunNo.SelectedIndex = ddlRunNo.Items.IndexOf(ddlRunNo.Items.FindByValue(Request.QueryString("drid")))
                ddlRunNo.Items.FindByText(Request.QueryString("RunNo")).Selected = True
            End If
            ' ddlRunNo.Items.Insert(0, "--Select--")

        End Sub


        Sub bindRunNo_pageload()

            Dim rundate As String = DateTime.ParseExact(txtrundate.Text, "d/M/yyyy", CultureInfo.InvariantCulture).ToString("M/d/yyyy")
            Dim Objdailyrun As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Objdailyrun.runtypeid = 6
            Objdailyrun.branchid = Request.QueryString("Branchid")
            Objdailyrun.rundate = rundate

            ddlRunNo.DataSource = Objdailyrun.GetMergeRunNoDetails()
            ddlRunNo.DataValueField = "dailyrunid"
            ddlRunNo.DataTextField = "runno"
            ddlRunNo.DataBind()
            ' ddlRunNo.Items.Insert(0, "--Select--")

        End Sub


        Sub binBilltoCustomer()
            Dim Objbillcustomer As New BASS.BrinksArya.BusinessLogicLayer.Customer
            ddlbillingcust.DataSource = Objbillcustomer.GetMergeBillToCustomerDetail()
            ddlbillingcust.DataBind()
            ddlbillingcust.Items.Insert(0, "--Select--")

        End Sub

        Protected Sub ddlbillingcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbillingcust.SelectedIndexChanged

            If ddlbillingcust.SelectedIndex <> 0 Then


                Dim Objcustomer As New BASS.BrinksArya.BusinessLogicLayer.Customer
                Objcustomer.WhereClause = "where branchid = " & ddlBranch.SelectedValue & "and billtocustomerid = " & ddlbillingcust.SelectedValue
                Dim ds As New DataSet
                ds = Objcustomer.GetMergeCustomerDetail()
                If ds.Tables.Count > 0 Then

                    ddlcustomer.Items.Remove("--Select--")
                    ddlcustomer.DataSource = ds
                    ddlcustomer.DataBind()
                    ddlcustomer.Items.Insert(0, "--Select--")


                End If

            End If


        End Sub

        Sub bindRunType()
            Dim Objruntype As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            ddlRunType.DataSource = Objruntype.BindMergeRunType()
            ddlRunType.DataBind()
            ddlRunType.Items.Insert(0, "--Select--")

        End Sub

        Sub bindAtmOfficer(ByVal branchid As Integer, ByVal drop As DropDownList)


            Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
            objemp.WhereClause = "where statusid = 36 and isatmorole=1 and branchid=" & branchid
            objemp.OrderBy = " order by fname"
            drop.DataSource = objemp.Getbranchemployees_dataset()
            drop.DataBind()
            drop.Items.Insert(0, "--Select--")

            objemp.Dispose()
            If ViewState("AtmOffId") <> Nothing Then
                drop.SelectedValue = ViewState("AtmOffId")
            End If

            ds = objemp.Getbranchemployees_dataset()


        End Sub

        Private Function bindAtmOfficerinDDL(ByVal locktypeid As Integer) As DataView



            'If locktypeid = 2 Then
            '    ds.Tables(0).DefaultView.RowFilter = "ismhlock = 1"
            'ElseIf locktypeid = 3 Then
            '    ds.Tables(0).DefaultView.RowFilter = "issnglock = 1"
            'End If

            'Return ds.Tables(0).DefaultView.ToTable()

            bindAtmOfficer(Request.QueryString("branchid"), ddlATMOfficer)

            Dim dv As New DataView
            dv = New DataView(ds.Tables(0))
            If locktypeid = 2 Then
                dv.RowFilter = "ismhlock = 1"

            ElseIf locktypeid = 3 Then

                dv.RowFilter = "issnglock = 1"
            End If

            Return dv

            dv.Dispose()


        End Function

        'Sub Visibaleditdelete()

        '    For Each datalistitem In dgMagrationViewatm.Items

        '        Dim ImageButton1 As ImageButton = DirectCast(datalistitem.FindControl("ImageButton1"), ImageButton)
        '        Dim cmddel As ImageButton = DirectCast(datalistitem.FindControl("cmddel"), ImageButton)

        '        ImageButton1.Visible = True
        '        cmddel.Visible = True

        '    Next

        'End Sub


        'Sub bindServiceType(ByVal drop As DropDownList)
        '    Dim ObjServicetype As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
        '    drop.DataSource = ObjServicetype.BindMergeServiceType()

        '    drop.DataBind()
        '    drop.SelectedItem.Text = "Holiday Replenishment"
        '    drop.Enabled = False


        'End Sub

        Sub bindServiceType(ByVal drop As DropDownList, ByVal servicegroupid As Integer, ByVal servicesubgroupid As Integer, ByVal ServiceTypeid As Integer)
            Dim ObjServicetype As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            drop.DataSource = ObjServicetype.BindMergeServiceType(servicegroupid, servicesubgroupid)
            drop.DataBind()
            If ServiceTypeid = 9 Then
                drop.Items.FindByValue("9").Selected = True
            ElseIf ServiceTypeid = 169 Then
                drop.Items.FindByValue("169").Selected = True
            ElseIf ServiceTypeid = 205 Then
                drop.Items.FindByValue("205").Selected = True
            End If
            drop.Enabled = False

        End Sub

        Protected Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim dttable As DataTable
            Dim btnPress As Integer
            btnPress = 1
            Session("BtnPress") = btnPress
            dttable = bindSearchResult()

            '  bindAtmOfficer(Request.QueryString("branchid"), ddlATMOfficer)
            bindAtmOfficer(ddlBranch.SelectedValue, ddlATMOfficer)

            'If dttable IsNot Nothing AndAlso dttable.Rows.Count > 0 Then

            dgMagrationatm.DataSource = dttable
            dgMagrationatm.DataBind()
            btnsubmit.Visible = True
            btnCancel.Visible = True
            'End If


            btnsubmit.Text = "Submit"

        End Sub

        Protected Function bindSearchResult() As DataTable

            Dim result As String = DateTime.ParseExact(txtrundate.Text, "d/M/yyyy", CultureInfo.InvariantCulture).ToString("M/d/yyyy")

            Dim ObjSearch As New BrinksArya.BusinessLogicLayer.AtmForMasterRun
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            ' If ddlRunNo.SelectedIndex = 0 Then

            'ObjSearch.dailyrunid = ddlRunNo.SelectedValue

            ' Else



            '  End If


            If ddlBranch.SelectedIndex = 0 Then
                '  ObjSearch.branchid =  ddlBranch.SelectedIndex
                ObjSearch.branchid = Request.QueryString("Branchid")

            Else
                ObjSearch.branchid = ddlBranch.SelectedValue

            End If

            If ddlbillingcust.SelectedIndex = 0 Then
                ObjSearch.billtocustomer = ddlbillingcust.SelectedIndex
            Else
                ObjSearch.billtocustomer = ddlbillingcust.SelectedValue

            End If

            If ddlcustomer.SelectedIndex = 0 Then
                ObjSearch.customerid = ddlcustomer.SelectedIndex
            Else
                ObjSearch.customerid = ddlcustomer.SelectedValue

            End If

            If ddlmachinetype.SelectedIndex = 0 Then
                ObjSearch.AddedBy = ddlmachinetype.SelectedIndex
            Else
                ObjSearch.AddedBy = ddlmachinetype.SelectedValue

            End If

            If ddlDailyrun.SelectedIndex = 0 Then
                ObjSearch.routeid = ddlDailyrun.SelectedIndex
            Else
                ObjSearch.routeid = ddlDailyrun.SelectedValue

            End If
            ' for upper run no
            'If ddlRunNo.SelectedIndex = 0 Then

            '    ObjSearch.upperrouteid = ddlRunNo.SelectedIndex
            'Else

            '    ObjSearch.upperrouteid = ddlRunNo.SelectedValue

            'End If

            ObjSearch.dailyrunid = ddlRunNo.SelectedValue


            If Chkindent.Checked = True Then

                ObjSearch.ModifiedBy = 1

            Else

                ObjSearch.ModifiedBy = 0

            End If

            If RadioBtnIndent.SelectedValue = 1 Then

                ObjSearch.indent = 1

            Else

                ObjSearch.indent = 0

            End If

            If RadioBtnIndent.SelectedValue = 0 Then

                ObjSearch.Nonindent = 1

            Else

                ObjSearch.Nonindent = 0

            End If




            ObjSearch.rundate = result

            ObjSearch.atmnumber = txtatmid.Text
            ObjSearch.customername = txtCustatm.Text

            If ddlRunType.SelectedIndex = 0 Then
                ObjSearch.runtypeid = ddlRunType.SelectedIndex
            Else
                ObjSearch.runtypeid = ddlRunType.SelectedValue
            End If

            If ddlDayNo.SelectedIndex = 0 Then

                ObjSearch.dayno = ddlDayNo.SelectedIndex

            Else
                ObjSearch.dayno = ddlDayNo.SelectedValue

            End If

            'ObjSearch.dayno = ddlDayNo.SelectedValue
            ' ObjSearch.runtypeid = 0
            ' ObjSearch.dayno = 0
            'ObjSearch.routeid = 0

            Dim dt As DataTable


            If Session("UserName").ToString.ToUpper() = "khatavkarrb".ToUpper Then
                dt = ObjSearch.BindMergeBranchSearchWithBNACRM()
            Else
                dt = ObjSearch.BindMergeBranchSearch()
            End If

            If dt.Rows.Count > 0 Then
                Return dt
            Else
                Return dt
            End If


            Return Nothing

        End Function

        Sub BindMergedViewData()

            Dim ObjSearchView As New BrinksArya.BusinessLogicLayer.DailyRun

            Dim dtview As DataSet

            ObjSearchView.dailyrunid = ddlRunNo.SelectedValue
            dtview = ObjSearchView.BindMergeBranchSearchView()
            lbltotalcount.Text = dtview.Tables(0).Rows.Count

            If dtview.Tables.Count > 0 Then
                If dtview.Tables(0).Rows.Count Then
                    dgMagrationViewatm.DataSource = dtview.Tables(0)
                    dgMagrationViewatm.DataBind()
                Else
                    dgMagrationViewatm.DataSource = "" 'Nothing
                    dgMagrationViewatm.DataBind()
                    dgMagrationViewatm.ShowHeader = True


                End If

            End If
        End Sub
        Sub BindMergedDatanullatmofficers()

            Dim ObjSearchView As New BrinksArya.BusinessLogicLayer.DailyRun

            Dim dtview As DataSet

            ObjSearchView.dailyrunid = ddlRunNo.SelectedValue
            dtview = ObjSearchView.BindMergeBranchnullatmofficersSearchView()

            If dtview.Tables.Count > 0 Then
                If dtview.Tables(0).Rows.Count Then
                    dgMagrationatm.DataSource = dtview.Tables(0)
                    dgMagrationatm.DataBind()
                    btnsubmit.Visible = True
                    btnCancel.Visible = True
                Else
                    dgMagrationatm.DataSource = "" ' Nothing
                    dgMagrationatm.DataBind()
                    btnsubmit.Visible = False
                    btnCancel.Visible = True
                    dgMagrationatm.ShowHeader = True


                End If

            End If
        End Sub




        Protected Sub dgMagrationViewatm_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgMagrationViewatm.ItemDataBound
            'If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Or e.Item.ItemType = ListItemType.Header Then
            If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
                Dim ImageButton1 As ImageButton = DirectCast(e.Item.FindControl("ImageButton1"), ImageButton)
                Dim cmddel As ImageButton = DirectCast(e.Item.FindControl("cmddel"), ImageButton)
                Dim cbatmview As CheckBox = DirectCast(e.Item.FindControl("cbatmview"), CheckBox)
                '  Dim CheckAllview As CheckBox = DirectCast(e.Item.FindControl("CheckAllview"), CheckBox)

                ImageButton1.Visible = True
                cmddel.Visible = True


                cmddel.Attributes.Add("onclick", "return getconfirm();")

                If Isdeleteeditallow = 1 Then

                    ImageButton1.Visible = False
                    cmddel.Visible = False
                    btnUpdateAll.Visible = False
                    cbatmview.Visible = False

                End If

            End If

            If e.Item.ItemType = ListItemType.Header Then

                Dim CheckAllview As CheckBox = DirectCast(e.Item.FindControl("CheckAllview"), CheckBox)

                CheckAllview.Visible = True
                If Isdeleteeditallow = 1 Then


                    btnUpdateAll.Visible = False
                    CheckAllview.Visible = False

                End If

            End If


        End Sub


        Protected Sub dgMagrationatm_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgMagrationatm.ItemDataBound
            If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
                Dim ddl As DropDownList = CType(e.Item.Cells(5).FindControl("ddlgrdAtmOfficer"), DropDownList)
                Dim ddl2 As DropDownList = CType(e.Item.Cells(6).FindControl("ddlgrdAtmOfficer2"), DropDownList)
                Dim hndAtmOffid As HiddenField = DirectCast(e.Item.FindControl("hndAtmoffid"), HiddenField)
                Dim hndAtmOffid2 As HiddenField = DirectCast(e.Item.FindControl("hndAtmoffid2"), HiddenField)
                Dim lbllocktype As Label = DirectCast(e.Item.FindControl("lbllocktype"), Label)
                Dim Hdndailyrunatmids As HiddenField = DirectCast(e.Item.FindControl("Hdndailyrunatmids"), HiddenField)
                Dim Hdnmachinetype As HiddenField = CType(e.Item.FindControl("HdnMachinetype"), HiddenField)


                If lbllocktype.Text = "MH" Then
                    'ddl.Items.Remove("--Select--")
                    ddl.DataSource = bindAtmOfficerinDDL(2)
                    ddl.DataBind()
                    ' ddl.Items.Insert(0, "--Select--")


                    If hndAtmOffid.Value = 0 Then

                        ddl.Items.Insert(0, "--Select--")

                    Else
                        ddl.SelectedValue = hndAtmOffid.Value

                    End If

                ElseIf lbllocktype.Text = "SNG" Then
                    'ddl.Items.Remove("--Select--")
                    ddl.DataSource = bindAtmOfficerinDDL(3)
                    ddl.DataBind()
                    ' ddl.Items.Insert(0, "--Select--")


                    If hndAtmOffid.Value = 0 Then

                        ddl.Items.Insert(0, "--Select--")

                    Else
                        ddl.SelectedValue = hndAtmOffid.Value

                    End If


                Else
                    ' ddl.Items.Remove("--Select--")
                    ddl.DataSource = bindAtmOfficerinDDL(4)
                    ddl.DataBind()
                    '  ddl.Items.Insert(0, "--Select--")

                    If hndAtmOffid.Value = 0 Then

                        ddl.Items.Insert(0, "--Select--")

                    Else
                        ddl.SelectedValue = hndAtmOffid.Value

                    End If



                End If

                bindAtmOfficer(ddlBranch.SelectedValue, ddl2)

                ' for edit 
                If edit = 1 Then
                    'bindAtmOfficer(ddlBranch.SelectedValue, ddl)
                    ddl.SelectedValue = hndAtmOffid.Value
                    If hndAtmOffid2.Value = 0 Then

                        ddl2.SelectedIndex = 0

                    Else
                        ddl2.SelectedValue = hndAtmOffid2.Value

                    End If


                End If
                'end

                Dim ddlService As DropDownList = CType(e.Item.Cells(8).FindControl("ddlServicetype"), DropDownList)
                'bindServiceType(ddlService)
                If Hdnmachinetype.Value = "1" Then
                    bindServiceType(ddlService, 5, 3, 9)
                ElseIf Hdnmachinetype.Value = "5" Then
                    bindServiceType(ddlService, 19, 34, 169)
                ElseIf Hdnmachinetype.Value = "6" Then
                    bindServiceType(ddlService, 20, 37, 205)

                End If

            End If


        End Sub

        Protected Sub btnApplytoAll2_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnApplytoAll2.Click
            Try
                Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
                If ddlATMOfficer.SelectedItem.Text = ddlATMOfficer2.SelectedItem.Text Then

                    Dim message As String = " "
                    ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('ATM Officer2 not be same as ATM Officer1');", True)
                    ddlATMOfficer2.SelectedIndex = 0

                Else
                    If dgMagrationatm.Items.Count > 0 Then

                        Dim item As DataGridItem
                        For Each item In dgMagrationatm.Items

                            Dim CB As CheckBox
                            CB = item.FindControl("cbatm")
                            If CB.Checked = True Then




                                Dim ddl2 As DropDownList = item.FindControl("ddlgrdAtmOfficer2")

                                If Not ddl2.Items.FindByValue(ddlATMOfficer2.SelectedValue) Is Nothing Then

                                    ddl2.SelectedValue = ddlATMOfficer2.SelectedValue

                                Else

                                    ddl2.SelectedIndex = 0


                                End If

                            End If
                        Next

                    End If

                End If
            Catch ex As Exception

            End Try

        End Sub


        Protected Sub btnApplytoAll_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnApplytoAll.Click
            Try

                Dim objemp As New BASS.BrinksArya.BusinessLogicLayer.branchemployees
                If ddlATMOfficer.SelectedItem.Text = ddlATMOfficer2.SelectedItem.Text Then

                    Dim message As String = " "
                    ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('ATM Officer1 not be same as ATM Officer2');", True)
                    ddlATMOfficer.SelectedIndex = 0

                Else
                    If dgMagrationatm.Items.Count > 0 Then
                        Dim item As DataGridItem

                        For Each item In dgMagrationatm.Items

                            'Dim ddl As DropDownList = item.FindControl("ddlgrdAtmOfficer")
                            'ddl.SelectedValue = ddlATMOfficer.SelectedValue
                            Dim CB As CheckBox
                            CB = item.FindControl("cbatm")
                            If CB.Checked = True Then


                                Dim lbllocktype As Label = item.FindControl("lbllocktype")
                                Dim ddl As DropDownList = item.FindControl("ddlgrdAtmOfficer")
                                Dim ddl2 As DropDownList = item.FindControl("ddlgrdAtmOfficer2")


                                'If ddl.SelectedValue = ddl2.SelectedValue Then

                                '    ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('ATM Officer1 not be same as ATM Officer2');", True)
                                '    Return

                                'End If



                                If lbllocktype.Text = "MH" Then

                                    If Not ddl.Items.FindByValue(ddlATMOfficer.SelectedValue) Is Nothing Then

                                        ddl.SelectedValue = ddlATMOfficer.SelectedValue

                                    Else

                                        ddl.SelectedIndex = 0


                                    End If


                                ElseIf lbllocktype.Text = "SNG" Then

                                    If Not ddl.Items.FindByValue(ddlATMOfficer.SelectedValue) Is Nothing Then

                                        ddl.SelectedValue = ddlATMOfficer.SelectedValue

                                    Else

                                        ddl.SelectedIndex = 0


                                    End If
                                Else

                                    If Not ddl.Items.FindByValue(ddlATMOfficer.SelectedValue) Is Nothing Then

                                        ddl.SelectedValue = ddlATMOfficer.SelectedValue

                                    Else

                                        ddl.SelectedIndex = 0

                                    End If


                                End If


                                '  ddl2.SelectedValue = ddlATMOfficer.SelectedValue
                            End If

                        Next
                    End If

                End If

            Catch ex As Exception

            End Try
        End Sub

        Protected Sub ddlATMOfficer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlATMOfficer.SelectedIndexChanged
            If ddlATMOfficer.SelectedIndex = 0 Then
                btnApplytoAll.Enabled = False

            Else
                btnApplytoAll.Enabled = True


            End If
        End Sub

        Protected Sub ddlATMOfficer2_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlATMOfficer2.SelectedIndexChanged
            If ddlATMOfficer2.SelectedIndex = 0 Then
                btnApplytoAll2.Enabled = True

            Else
                btnApplytoAll2.Enabled = True


            End If
        End Sub



        Protected Sub btnsubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmit.Click

            Dim Objdailyrun As New BASS.BrinksArya.BusinessLogicLayer.DailyRun

            If btnsubmit.Text = "Update" Then

                Dim dt As New DataTable()
                '  dt.Columns.AddRange(New DataColumn(4) {New DataColumn("dailyrunid", GetType(Integer)), New DataColumn("atmid", GetType(Integer)), New DataColumn("atmoffice1empid", GetType(Integer), New DataColumn("indentid", GetType(Integer), New DataColumn("servicetypeid", GetType(String)))})
                ' by sahkti dt.Columns.AddRange(New DataColumn(4) {New DataColumn("dailyrunid", GetType(String)), New DataColumn("atmid", GetType(String)), New DataColumn("atmoffice1empid", GetType(String)), New DataColumn("indentid", GetType(Integer)), New DataColumn("servicetypeid", GetType(Integer))})
                dt.Columns.AddRange(New DataColumn(5) {New DataColumn("dailyrunid", GetType(String)), New DataColumn("dailyrunatmid", GetType(Integer)), New DataColumn("atmid", GetType(String)), New DataColumn("atmoffice1empid", GetType(String)), New DataColumn("atmoffice2empid", GetType(String)), New DataColumn("servicetypeid", GetType(Integer))})

                For Each datalistitem In dgMagrationatm.Items

                    Dim CB As CheckBox
                    CB = datalistitem.FindControl("cbatm")
                    If CB.Checked = True Then


                        Dim ddlgrdAtmOfficer As DropDownList = datalistitem.FindControl("ddlgrdAtmOfficer")
                        Dim ddlgrdAtmOfficer2 As DropDownList = datalistitem.FindControl("ddlgrdAtmOfficer2")
                        Dim ddlServicetype As DropDownList = datalistitem.FindControl("ddlServicetype")
                        Dim HdnMachinetype As HiddenField = datalistitem.FindControl("HdnMachinetype")
                        ddlgrdAtmOfficer.SelectedValue = ddlgrdAtmOfficer.SelectedValue
                        ddlgrdAtmOfficer2.SelectedValue = ddlgrdAtmOfficer2.SelectedValue

                        If ddlgrdAtmOfficer.SelectedValue = ddlgrdAtmOfficer2.SelectedValue Then

                            ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('ATM Officer1 not be same as ATM Officer2');", True)
                            Return

                        End If

                        If ddlgrdAtmOfficer.SelectedItem.Text <> "" Then
                            If ddlgrdAtmOfficer2.SelectedValue = "--Select--" Then
                                ddlgrdAtmOfficer2.SelectedIndex = 0
                            End If

                            Dim strrouteatm As String = UpdateATMToAlreadyAssignRoute(ddlgrdAtmOfficer.SelectedValue, ddlRunNo.SelectedValue, ddlgrdAtmOfficer2.SelectedIndex, txtrundate.Text)
                            If strrouteatm = "" Then
                                Dim strroute As String = CheckATMOfficerExistence(ddlgrdAtmOfficer.SelectedValue, ddlBranch.SelectedValue, 1, ddlgrdAtmOfficer.SelectedItem.Text)
                                If strroute <> "" Then
                                    Return


                                End If
                                If strroute = "" Then

                                End If
                            End If



                        End If

                        If HdnMachinetype.Value = 5 Then
                            ddlServicetype.SelectedValue = 169
                        ElseIf HdnMachinetype.Value = 6 Then
                            ddlServicetype.SelectedValue = 205
                        Else
                            ddlServicetype.SelectedValue = 9
                        End If

                        Dim lblbilltocust As String = DirectCast(datalistitem.FindControl("lblbilltocust"), Label).Text
                        Dim lblcustname As String = DirectCast(datalistitem.FindControl("lblcustname"), Label).Text
                        Dim lblatmid As String = DirectCast(datalistitem.FindControl("lblatmid"), Label).Text
                        Dim lblatmsite As String = DirectCast(datalistitem.FindControl("lblatmsite"), Label).Text
                        Dim lblIndentAmount As String = DirectCast(datalistitem.FindControl("lblIndentAmount"), Label).Text
                        Dim lbllocktype As String = DirectCast(datalistitem.FindControl("lbllocktype"), Label).Text
                        Dim hndAtmid As HiddenField = DirectCast(datalistitem.FindControl("hndAtmid"), HiddenField)
                        Dim Hdndailyrunatmids As HiddenField = DirectCast(datalistitem.FindControl("Hdndailyrunatmids"), HiddenField)

                        Dim atmoffice1empid, atmoffice2empid, servicetypeid, atmid, indentid, Hdndailyrunatmidss As Integer

                        Dim dailyrunid As String

                        atmoffice1empid = ddlgrdAtmOfficer.SelectedValue
                        If ddlgrdAtmOfficer2.SelectedIndex = 0 Then

                            atmoffice2empid = 0

                        Else

                            atmoffice2empid = ddlgrdAtmOfficer2.SelectedValue

                        End If


                        servicetypeid = ddlServicetype.SelectedValue
                        atmid = hndAtmid.Value
                        dailyrunid = ddlRunNo.SelectedValue

                        If (lblIndentAmount = "") Then

                            indentid = 0

                        Else

                            indentid = lblIndentAmount

                        End If

                        Hdndailyrunatmidss = Hdndailyrunatmids.Value
                        dt.Rows.Add(dailyrunid, Hdndailyrunatmidss, atmid, atmoffice1empid, atmoffice2empid, servicetypeid)
                    End If


                Next


                If (dt.Rows.Count > 0) Then


                    Objdailyrun.AddedBy = Session("UserId")
                    Objdailyrun.dt = dt
                    Objdailyrun.dailyrunid = ddlRunNo.SelectedValue

                    Objdailyrun.UpdateAtmInMergedRoute()

                    bindAtmOfficer(ddlBranch.SelectedValue, ddlATMOfficer)


                    BindMergedDatanullatmofficers()

                    BindMergedViewData()

                End If


            ElseIf btnsubmit.Text = "Submit" Then

                Dim dt As New DataTable()
                Dim count As Integer
                count = 0

                dt.Columns.AddRange(New DataColumn(9) {New DataColumn("dailyrunid", GetType(String)), New DataColumn("atmid", GetType(String)), New DataColumn("atmoffice1empid", GetType(String)), New DataColumn("atmoffice2empid", GetType(String)), New DataColumn("indentid", GetType(Integer)), New DataColumn("indentamount", GetType(Integer)), New DataColumn("servicetypeid", GetType(Integer)), New DataColumn("isexistsinroute", GetType(String)), New DataColumn("dailyrunatmid", GetType(String)), New DataColumn("oldRunno", GetType(String))})


                For Each datalistitem In dgMagrationatm.Items

                    Dim CB As CheckBox
                    CB = datalistitem.FindControl("cbatm")
                    If CB.Checked = True Then

                        Dim ddlgrdAtmOfficer As DropDownList = datalistitem.FindControl("ddlgrdAtmOfficer")
                        Dim ddlgrdAtmOfficer2 As DropDownList = datalistitem.FindControl("ddlgrdAtmOfficer2")
                        Dim ddlServicetype As DropDownList = datalistitem.FindControl("ddlServicetype")
                        Dim HdnMachinetype As HiddenField = datalistitem.FindControl("HdnMachinetype")
                        ddlgrdAtmOfficer.SelectedValue = ddlgrdAtmOfficer.SelectedValue

                        If ddlgrdAtmOfficer.SelectedValue = ddlgrdAtmOfficer2.SelectedValue Then

                            ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('ATM Officer1 not be same as ATM Officer2');", True)
                            Return
                        End If


                        If ddlgrdAtmOfficer.SelectedItem.Text <> "" Then
                            If ddlgrdAtmOfficer2.SelectedValue = "--Select--" Then
                                ddlgrdAtmOfficer2.SelectedIndex = 0
                            End If

                            Dim strrouteatm As String = UpdateATMToAlreadyAssignRoute(ddlgrdAtmOfficer.SelectedValue, ddlRunNo.SelectedValue, ddlgrdAtmOfficer2.SelectedIndex, txtrundate.Text)
                            If strrouteatm = "" Then
                                Dim strroute As String = CheckATMOfficerExistence(ddlgrdAtmOfficer.SelectedValue, ddlBranch.SelectedValue, 1, ddlgrdAtmOfficer.SelectedItem.Text)
                                If strroute <> "" Then
                                    Return


                                End If
                                If strroute = "" Then

                                End If
                            End If



                        End If

                        If HdnMachinetype.Value = 5 Then
                            ddlServicetype.SelectedValue = 169
                        ElseIf HdnMachinetype.Value = 6 Then
                            ddlServicetype.SelectedValue = 205
                        Else
                            ddlServicetype.SelectedValue = 9
                        End If

                        Dim lblbilltocust As String = DirectCast(datalistitem.FindControl("lblbilltocust"), Label).Text
                        Dim lblcustname As String = DirectCast(datalistitem.FindControl("lblcustname"), Label).Text
                        Dim lblatmid As String = DirectCast(datalistitem.FindControl("lblatmid"), Label).Text
                        Dim lblatmsite As String = DirectCast(datalistitem.FindControl("lblatmsite"), Label).Text
                        Dim lblIndentAmount As String = DirectCast(datalistitem.FindControl("lblIndentAmount"), Label).Text
                        Dim lbllocktype As String = DirectCast(datalistitem.FindControl("lbllocktype"), Label).Text
                        Dim hndAtmid As HiddenField = DirectCast(datalistitem.FindControl("hndAtmid"), HiddenField)
                        Dim Hdndailyrunatmids As HiddenField = DirectCast(datalistitem.FindControl("Hdndailyrunatmids"), HiddenField)
                        Dim Hdnisexistsinroute As HiddenField = DirectCast(datalistitem.FindControl("Hdnisexistsinroute"), HiddenField)
                        Dim Hdnindentid As HiddenField = DirectCast(datalistitem.FindControl("Hdnindentid"), HiddenField)
                        Dim lbloldrunno As String = DirectCast(datalistitem.FindControl("lblRunno"), Label).Text

                        Dim atmoffice1empid, atmoffice2empid, servicetypeid, atmid, indentid, dailyrunatmid, indentamount As Integer
                        Dim dailyrunid, isexistsinroute As String

                        If Hdnindentid.Value = "" Then

                            indentid = Nothing

                        Else

                            indentid = Hdnindentid.Value

                        End If

                        If lblIndentAmount = "" Then

                            indentamount = Nothing

                        Else

                            'indentamount = Convert.ToInt64(lblIndentAmount)
                            indentamount = lblIndentAmount

                        End If


                        'dailyrunatmid = Hdndailyrunatmids.Value
                        dailyrunatmid = 0

                        isexistsinroute = Hdnisexistsinroute.Value
                        isexistsinroute = "NO"
                        atmoffice1empid = ddlgrdAtmOfficer.SelectedValue

                        If ddlgrdAtmOfficer2.SelectedIndex = 0 Then

                            atmoffice2empid = 0

                        Else

                            atmoffice2empid = ddlgrdAtmOfficer2.SelectedValue

                        End If

                        servicetypeid = ddlServicetype.SelectedValue
                        atmid = hndAtmid.Value
                        dailyrunid = ddlRunNo.SelectedValue
                        dt.Rows.Add(dailyrunid, atmid, atmoffice1empid, atmoffice2empid, indentid, indentamount, servicetypeid, isexistsinroute, dailyrunatmid, lbloldrunno)



                    End If



                Next

                If (dt.Rows.Count > 0) Then


                    Objdailyrun.AddedBy = Session("UserId")
                    Objdailyrun.dt = dt
                    If Request.QueryString("flg") = "1" Then
                        Objdailyrun.iscompleted = 0
                    ElseIf Request.QueryString("flg") = "2" Then
                        Objdailyrun.iscompleted = 1
                    End If

                    Objdailyrun.dailyrunid = ddlRunNo.SelectedValue
                    Objdailyrun.InsertAtmInMergedRoute()


                    'Dim dttable As DataTable
                    'dttable = bindSearchResult()




                    'bindAtmOfficer(ddlBranch.SelectedValue, ddlATMOfficer)

                    'If dttable IsNot Nothing AndAlso dttable.Rows.Count > 0 Then


                    '    dgMagrationatm.DataSource = dttable
                    '    dgMagrationatm.DataBind()
                    '    btnsubmit.Visible = True
                    '    btnCancel.Visible = True

                    'Else

                    '    dgMagrationatm.DataSource = Nothing
                    '    dgMagrationatm.DataBind()
                    '    btnsubmit.Visible = False
                    '    btnCancel.Visible = False
                    '    dgMagrationatm.ShowHeader = True



                    'End If

                    BindMergedViewData()




                End If

                If Session("BtnPress") = 1 Then
                    Dim dttable As DataTable
                    dttable = bindSearchResult()




                    bindAtmOfficer(ddlBranch.SelectedValue, ddlATMOfficer)

                    If dttable IsNot Nothing AndAlso dttable.Rows.Count > 0 Then


                        dgMagrationatm.DataSource = dttable
                        dgMagrationatm.DataBind()
                        btnsubmit.Visible = True
                        btnCancel.Visible = True

                    Else

                        dgMagrationatm.DataSource = Nothing
                        dgMagrationatm.DataBind()
                        btnsubmit.Visible = False
                        btnCancel.Visible = True
                        dgMagrationatm.ShowHeader = True



                    End If
                Else
                    BindMergedDatanullatmofficers()
                End If


                'ScriptManager.RegisterStartupScript(Me, [GetType](), "SHOWALERT", "alert('Please select ATM');", True)
                'Return
                'Dim Objdailyrun As New BASS.BrinksArya.BusinessLogicLayer.DailyRun


            End If

            getIndentdata()

        End Sub

        Protected Sub ddlRunNo_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlRunNo.SelectedIndexChanged
            Dim dttable As DataTable
            dttable = bindSearchResult()

            Dim dv_name As New DataView(dttable)

            dv_name.RowFilter = "isindentuploaded >= 'YES'"

            If dv_name.Count > 0 Then
                dgMagrationatm.DataSource = dv_name
                dgMagrationatm.DataBind()
                btnsubmit.Visible = True
                btnCancel.Visible = True


            End If
            BindMergedViewData()
            btnUpdateAll.Visible = True



        End Sub

        Protected Sub dgMagrationatm_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgMagrationatm.ItemCommand

            If TypeOf e.CommandSource Is LinkButton Then

                Dim cmd As String = CType(e.CommandSource, LinkButton).CommandName
                Dim dt As New DataTable()
                ' dt.Columns.AddRange(New DataColumn(5) {New DataColumn("lblbilltocust", GetType(String)), New DataColumn("lblcustname", GetType(String)), New DataColumn("lblatmid", GetType(String)), New DataColumn("lblIndentAmount", GetType(Integer)), New DataColumn("lbllocktype", GetType(String)), New DataColumn("lblRunno", GetType(String))})
                dt.Columns.AddRange(New DataColumn(13) {New DataColumn("AtmOffId", GetType(Integer)), New DataColumn("AtmOffId2", GetType(Integer)), New DataColumn("billtocustomer", GetType(String)), New DataColumn("customername", GetType(String)), New DataColumn("atmnumber", GetType(String)), New DataColumn("atmsite", GetType(String)), New DataColumn("requestedamount", GetType(String)), New DataColumn("locktypecode", GetType(String)), New DataColumn("atmid", GetType(Integer)), New DataColumn("dailyrunatmids", GetType(Integer)), New DataColumn("isexistsinroute", GetType(String)), New DataColumn("indentid", GetType(Integer)), New DataColumn("stoptypeid", GetType(Integer)), New DataColumn("runno", GetType(String))})

                For Each datalistitem In dgMagrationatm.Items

                    Dim lblbilltocust As String = DirectCast(datalistitem.FindControl("lblbilltocust"), Label).Text
                    Dim lblcustname As String = DirectCast(datalistitem.FindControl("lblcustname"), Label).Text
                    Dim lblatmid As String = DirectCast(datalistitem.FindControl("lblatmid"), Label).Text
                    Dim hndAtmid As HiddenField = DirectCast(datalistitem.FindControl("hndAtmid"), HiddenField)
                    Dim lblatmsite As String = DirectCast(datalistitem.FindControl("lblatmsite"), Label).Text
                   

                    Dim lblIndentAmount As String = DirectCast(datalistitem.FindControl("lblIndentAmount"), Label).Text

                    Dim lbllocktype As String = DirectCast(datalistitem.FindControl("lbllocktype"), Label).Text
                    Dim hndAtmoffid As HiddenField = DirectCast(datalistitem.FindControl("hndAtmoffid"), HiddenField)
                    Dim hndAtmoffid2 As HiddenField = DirectCast(datalistitem.FindControl("hndAtmoffid2"), HiddenField)
                    Dim Hdndailyrunatmids As HiddenField = DirectCast(datalistitem.FindControl("Hdndailyrunatmids"), HiddenField)
                    Dim Hdnisexistsinroute As HiddenField = DirectCast(datalistitem.FindControl("Hdnisexistsinroute"), HiddenField)
                    Dim Hdnindentid As HiddenField = DirectCast(datalistitem.FindControl("Hdnindentid"), HiddenField)
                    Dim Hdnmachinetype As HiddenField = DirectCast(datalistitem.FindControl("HdnMachinetype"), HiddenField)
                    Dim lbloldrunno As String = DirectCast(datalistitem.FindControl("lblRunno"), Label).Text




                    Dim AtmOffId, AtmOffId2, ViewAtmid, dailyrunatmids, indentid, stoptypeid As Integer
                    Dim isexistsinroute As String

                    If HdnMachinetype.Value = "" Then

                        stoptypeid = Nothing
                    Else
                        stoptypeid = HdnMachinetype.Value
                    End If

                    If Hdnindentid.Value = "" Then

                        indentid = Nothing

                    Else

                        indentid = Hdnindentid.Value

                    End If


                    If Hdnisexistsinroute.Value = "" Then

                        isexistsinroute = ""

                    Else

                        isexistsinroute = Hdnisexistsinroute.Value

                    End If

                    AtmOffId = hndAtmoffid.Value


                    If (hndAtmoffid2.Value = "") Then

                        AtmOffId2 = 0
                    Else
                        AtmOffId2 = hndAtmoffid2.Value
                    End If

                    ViewAtmid = hndAtmid.Value

                    If Hdndailyrunatmids.Value = "" Then
                        dailyrunatmids = 0
                    Else
                        dailyrunatmids = Hdndailyrunatmids.Value
                    End If


                    dt.Rows.Add(AtmOffId, AtmOffId2, lblbilltocust, lblcustname, lblatmid, lblatmsite, lblIndentAmount, lbllocktype, ViewAtmid, dailyrunatmids, isexistsinroute, indentid, stoptypeid, lbloldrunno)





                Next


                'Dim dttable As DataTable
                'dttable = bindSearchResult()

                Dim dv_name As New DataView(dt)



                If ViewState("filter") = "desc" Then

                    ViewState("filter") = "asc"

                Else

                    ViewState("filter") = "desc"

                End If

                If cmd = "Runno" Then
                    dv_name.Sort = "runno" + " " + ViewState("filter")
                ElseIf cmd = "locktype" Then
                    dv_name.Sort = "locktypecode" + " " + ViewState("filter")
                ElseIf cmd = "IndentAmount" Then
                    dv_name.Sort = "requestedamount" + " " + ViewState("filter")
                ElseIf cmd = "atmnumber" Then
                    dv_name.Sort = "atmnumber" + " " + ViewState("filter")
                ElseIf cmd = "billcustomername" Then
                    dv_name.Sort = "billtocustomer" + " " + ViewState("filter")
                ElseIf cmd = "customername" Then
                    dv_name.Sort = "customername" + " " + ViewState("filter")
                End If



                If dv_name.Count > 0 Then

                    dgMagrationatm.DataSource = dv_name
                    dgMagrationatm.DataBind()

                End If




            Else

                Dim chk As CheckBox = DirectCast(e.Item.FindControl("cbatm"), CheckBox)

                Dim ddlgrdAtmOfficer As DropDownList = DirectCast(e.Item.FindControl("ddlgrdAtmOfficer"), DropDownList)
                Dim ddlgrdAtmOfficer2 As DropDownList = DirectCast(e.Item.FindControl("ddlgrdAtmOfficer2"), DropDownList)

                If chk.Checked = True Then

                    chkcount = 1
                    chkcount = chkcount + 1
                Else
                    chkcount = chkcount - 1
                End If

                If chk.Checked = True Then
                    If e.CommandName = "ddl1changed" Then
                        If ddlgrdAtmOfficer.SelectedItem.Text <> "" Then
                            'ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('ATM Officer1 not be same as ATM Officer2');", True)
                            CheckATMOfficerExistence(ddlgrdAtmOfficer.SelectedValue, ddlBranch.SelectedValue, 1, ddlgrdAtmOfficer.SelectedItem.Text)
                            ddlgrdAtmOfficer.SelectedIndex = 0
                        End If
                    End If

                Else

                    ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Kindly check the checkbox first');", True)
                    ddlgrdAtmOfficer.SelectedIndex = 0
                End If



            End If

        End Sub
        'Private Sub OnCheckedChangedEvent(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '    'In here add your code to set the back color of the row using the row ItemIndex

        'End Sub

        'Private Sub dgMagrationatm_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgMagrationatm.ItemCreated

        '    Dim cb As CheckBox
        '    cb = CType(e.Item.Cells(0).FindControl("cbatm"), CheckBox)
        '    AddHandler cb.CheckedChanged, New EventHandler(AddressOf OnCheckedChangedEvent)

        'End Sub


        Protected Sub dgMagrationViewatm_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgMagrationViewatm.ItemCommand
            If e.CommandName = "Edit" Then

                Dim dt As New DataTable()
                'dt.Columns.AddRange(New DataColumn(4) {New DataColumn("dailyrunid", GetType(Integer)), New DataColumn("atmid", GetType(Integer)), New DataColumn("atmoffice1empid", GetType(Integer), New DataColumn("indentid", GetType(Integer), New DataColumn("servicetypeid", GetType(String)))})
                'dt.Columns.AddRange(New DataColumn(7) {New DataColumn("AtmOffId", GetType(Integer)), New DataColumn("billtocustomer", GetType(String)), New DataColumn("customername", GetType(String)), New DataColumn("atmnumber", GetType(String)), New DataColumn("atmsite", GetType(String)), New DataColumn("requestedamount", GetType(String)), New DataColumn("locktypecode", GetType(String)), New DataColumn("atmid", GetType(Integer))})
                dt.Columns.AddRange(New DataColumn(13) {New DataColumn("AtmOffId", GetType(Integer)), New DataColumn("AtmOffId2", GetType(Integer)), New DataColumn("billtocustomer", GetType(String)), New DataColumn("customername", GetType(String)), New DataColumn("atmnumber", GetType(String)), New DataColumn("atmsite", GetType(String)), New DataColumn("requestedamount", GetType(String)), New DataColumn("locktypecode", GetType(String)), New DataColumn("atmid", GetType(Integer)), New DataColumn("dailyrunatmids", GetType(Integer)), New DataColumn("isexistsinroute", GetType(String)), New DataColumn("indentid", GetType(Integer)), New DataColumn("stoptypeid", GetType(Integer)), New DataColumn("runno", GetType(String))})


                'Dim ImageButton1 As ImageButton = DirectCast(e.Item.FindControl("ImageButton1"), ImageButton)
                'Dim cmddel As ImageButton = DirectCast(e.Item.FindControl("cmddel"), ImageButton)

                'ImageButton1.Visible = True
                'cmddel.Visible = True


                Dim AtmOffIds As HiddenField = CType(e.Item.FindControl("hndAtmOffId"), HiddenField)
                Dim AtmOffIds2 As HiddenField = CType(e.Item.FindControl("hndAtmOffId2"), HiddenField)
                Dim billtocustomer As String = CType(e.Item.FindControl("lblbilltocustomer"), Label).Text
                Dim customername As String = CType(e.Item.FindControl("lblcustview"), Label).Text
                Dim AtmNo As String = CType(e.Item.FindControl("lblatmidview"), Label).Text
                Dim atmsite As String = CType(e.Item.FindControl("lblatmaddressview"), Label).Text
                Dim requestedamount As String = CType(e.Item.FindControl("lblIndentAmountview"), Label).Text
                'Dim locktypecode As String = CType(e.Item.FindControl("lblservicetype"), Label).Text
                Dim locktypecode As String = CType(e.Item.FindControl("lbllocktypeview1"), Label).Text
                Dim Atmid As HiddenField = CType(e.Item.FindControl("hndAtmidView"), HiddenField)
                Dim dailyrunatmid As HiddenField = CType(e.Item.FindControl("hndDailyRunAtmId"), HiddenField)

                Dim Hdnisexistsinroute As HiddenField = CType(e.Item.FindControl("Hdnisexistsinroute"), HiddenField)
                Dim Hdnindentid As HiddenField = CType(e.Item.FindControl("Hdnindentid"), HiddenField)

                Dim Hdnmachinetype As HiddenField = CType(e.Item.FindControl("HdnMachinetype"), HiddenField)
                Dim runno As String = CType(e.Item.FindControl("lblRunno"), Label).Text


                Dim AtmOffId, AtmOffId2, ViewAtmid, dailyrunatmids, indentid, stoptypeid As Integer
                Dim isexistsinroute As String

                If Hdnmachinetype.Value = "" Then

                    stoptypeid = Nothing
                Else
                    stoptypeid = Hdnmachinetype.Value
                End If

                If Hdnindentid.Value = "" Then

                    indentid = Nothing

                Else

                    indentid = Hdnindentid.Value

                End If


                If Hdnisexistsinroute.Value = "" Then

                    isexistsinroute = ""

                Else

                    isexistsinroute = Hdnisexistsinroute.Value

                End If

                AtmOffId = AtmOffIds.Value


                If (AtmOffIds2.Value = "") Then

                    AtmOffId2 = 0
                Else
                    AtmOffId2 = AtmOffIds2.Value
                End If

                ViewAtmid = Atmid.Value
                dailyrunatmids = dailyrunatmid.Value

                dt.Rows.Add(AtmOffId, AtmOffId2, billtocustomer, customername, AtmNo, atmsite, requestedamount, locktypecode, ViewAtmid, dailyrunatmids, isexistsinroute, indentid, stoptypeid, runno)
                If dt.Rows.Count > 0 Then

                    dgMagrationatm.DataSource = ""
                    btnsubmit.Text = "Update"
                    ViewState("AtmOffId") = AtmOffId


                    edit = 1

                    dgMagrationatm.DataSource = dt
                    dgMagrationatm.DataBind()
                    btnsubmit.Visible = True
                    lblbheader.Text = "Updating ATM officer for Hoilday Route"


                End If

            ElseIf e.CommandName = "Delete" Then



                Dim Objdailyrun As New BASS.BrinksArya.BusinessLogicLayer.DailyRun

                Dim dailyrunatmid As HiddenField = CType(e.Item.FindControl("hndDailyRunAtmId"), HiddenField)

                Objdailyrun.dailyrunatmid = dailyrunatmid.Value

                Objdailyrun.deleteAtmInMergedRoute()


                BindMergedViewData()

                ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Record deleted Successfully.');", True)


                Dim dttable As DataTable
               
                dttable = bindSearchResult()
                bindAtmOfficer(ddlBranch.SelectedValue, ddlATMOfficer)
                dgMagrationatm.DataSource = dttable
                dgMagrationatm.DataBind()



            End If






        End Sub

        Protected Sub btnUpdateAll_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdateAll.Click

            Dim dt As New DataTable()
            lblbheader.Text = "Updating ATM officer for Hoilday Route"
            'dt.Columns.AddRange(New DataColumn(7) {New DataColumn("AtmOffId", GetType(Integer)), New DataColumn("billtocustomer", GetType(String)), New DataColumn("customername", GetType(String)), New DataColumn("atmnumber", GetType(String)), New DataColumn("atmsite", GetType(String)), New DataColumn("requestedamount", GetType(String)), New DataColumn("locktypecode", GetType(String)), New DataColumn("atmid", GetType(Integer))})
            dt.Columns.AddRange(New DataColumn(11) {New DataColumn("AtmOffId", GetType(Integer)), New DataColumn("AtmOffId2", GetType(Integer)), New DataColumn("billtocustomer", GetType(String)), New DataColumn("customername", GetType(String)), New DataColumn("atmnumber", GetType(String)), New DataColumn("atmsite", GetType(String)), New DataColumn("requestedamount", GetType(String)), New DataColumn("locktypecode", GetType(String)), New DataColumn("atmid", GetType(Integer)), New DataColumn("dailyrunatmids", GetType(Integer)), New DataColumn("isexistsinroute", GetType(String)), New DataColumn("indentid", GetType(Integer))})
            For Each datalistitem In dgMagrationViewatm.Items

                'Dim ImageButton1 As ImageButton = DirectCast(datalistitem.FindControl("ImageButton1"), ImageButton)
                'Dim cmddel As ImageButton = DirectCast(datalistitem.FindControl("cmddel"), ImageButton)

                'ImageButton1.Visible = True
                'cmddel.Visible = True

                Dim CB As CheckBox
                CB = datalistitem.FindControl("cbatmview")
                If CB.Checked = True Then




                    Dim AtmOffIds As HiddenField = DirectCast(datalistitem.FindControl("hndAtmOffId"), HiddenField)
                    Dim AtmOffIds2 As HiddenField = DirectCast(datalistitem.FindControl("hndAtmOffId2"), HiddenField)
                    Dim billtocustomer As String = DirectCast(datalistitem.FindControl("lblbilltocustomer"), Label).Text
                    Dim customername As String = DirectCast(datalistitem.FindControl("lblcustview"), Label).Text
                    Dim AtmNo As String = DirectCast(datalistitem.FindControl("lblatmidview"), Label).Text
                    Dim atmsite As String = DirectCast(datalistitem.FindControl("lblatmaddressview"), Label).Text
                    Dim requestedamount As String = DirectCast(datalistitem.FindControl("lblIndentAmountview"), Label).Text
                    Dim locktypecode As String = DirectCast(datalistitem.FindControl("lbllocktypeview1"), Label).Text
                    Dim Atmid As HiddenField = DirectCast(datalistitem.FindControl("hndAtmidView"), HiddenField)
                    Dim dailyrunatmid As HiddenField = DirectCast(datalistitem.FindControl("hndDailyRunAtmId"), HiddenField)

                    Dim Hdnisexistsinroute As HiddenField = DirectCast(datalistitem.FindControl("Hdnisexistsinroute"), HiddenField)
                    Dim Hdnindentid As HiddenField = DirectCast(datalistitem.FindControl("Hdnindentid"), HiddenField)


                    Dim AtmOffId, AtmOffId2, ViewAtmid, dailyrunatmids, indentid As Integer
                    Dim isexistsinroute As String

                    If Hdnisexistsinroute.Value = "" Then

                        isexistsinroute = ""

                    Else

                        isexistsinroute = Hdnisexistsinroute.Value

                    End If




                    AtmOffId = AtmOffIds.Value

                    If (AtmOffIds2.Value = "") Then
                        AtmOffId2 = 0
                    Else
                        AtmOffId2 = AtmOffIds2.Value
                    End If

                    If Hdnindentid.Value = "" Then

                        indentid = Nothing

                    Else

                        indentid = Hdnindentid.Value

                    End If


                    ViewAtmid = Atmid.Value
                    dailyrunatmids = dailyrunatmid.Value

                    dt.Rows.Add(AtmOffId, AtmOffId2, billtocustomer, customername, AtmNo, atmsite, requestedamount, locktypecode, ViewAtmid, dailyrunatmids, isexistsinroute, indentid)
                    edit = 1



                End If
            Next




            If (dt.Rows.Count > 0) Then
                dgMagrationatm.DataSource = ""
                dgMagrationatm.DataSource = dt
                dgMagrationatm.DataBind()
                btnsubmit.Visible = True
                btnsubmit.Text = "Update"
                btnCancel.Visible = True
                ' ViewState("dtview") = dt

                dt.Dispose()
            End If
        End Sub

        Protected Sub btnCancel_Click(sender As Object, e As System.EventArgs) Handles btnCancel.Click
            If Request.QueryString("flg") = "2" Then
                Server.Transfer("../rs/editrsdetail.aspx?flg=2&id=" & Request.QueryString("drid") & "&rid=" & Request.QueryString("rid"))
                '"editrsdetail.aspx?flg=2&id=" & drid & "&rid=" & rid
            Else
                Server.Transfer("../dr/drlist.aspx")
            End If

        End Sub

        'Method is for checking that selected ATM Officer is already assign or not for same rundate
        Private Function CheckATMOfficerExistence(AtmOff As Integer, Branch As Integer, ATMOffNo As Integer, Name As String) As String
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim ds As DataSet
            Dim ATMOffva As Integer
            obj.rundate = txtrundate.Text
            obj.atmofficer1empid = AtmOff
            obj.branchid = Branch

            ATMOffva = ATMOffNo
            ds = obj.GetATMOfficerCountForRun()
            If (ds.Tables.Count > 0) Then

                If (ds.Tables(0).Rows.Count > 0) Then
                    Dim activityGuids As New List(Of String)()
                    For Each row As DataRow In ds.Tables(0).Rows

                        activityGuids.Add(Convert.ToString(row.Item("routeid")))

                    Next
                    Dim routids As String = [String].Join(",", activityGuids.ToArray())
                    Dim massage As String = Name & " is already assign to Route " + routids
                    ScriptManager.RegisterStartupScript(Page, Page.GetType, Guid.NewGuid().ToString(), "alert('" & massage & "')", True)
                    Return routids
                End If

            End If
        End Function

        Private Function UpdateATMToAlreadyAssignRoute(AtmOff1 As Integer, runno As String, AtmOff2 As Integer, rundate As String) As String
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim dsatm As DataSet
            obj.runno = ddlRunNo.SelectedItem.Text
            obj.atmofficer1empid = AtmOff1
            obj.atmofficer2empid = AtmOff2
            obj.rundate = txtrundate.Text

            'strdate = DateTime.ParseExact(txtrundate.Text, "yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture)


            dsatm = obj.UpdateATMtoAlreadyAssignRoute()
            If (dsatm.Tables.Count > 0) Then
                If (dsatm.Tables(0).Rows.Count > 0) Then
                    Dim activityGuids As New List(Of String)()
                    For Each row As DataRow In dsatm.Tables(0).Rows

                        activityGuids.Add(Convert.ToString(row.Item("routeid")))

                    Next
                    Dim routid As String = [String].Join(",", activityGuids.ToArray())
                    Return routid
                End If
            End If
        End Function


        Protected Sub ddlgrdAtmOfficer2_SelectedIndexChanged1(sender As Object, e As System.EventArgs)
            For Each datalistitem In dgMagrationatm.Items
                Dim CB As CheckBox
                CB = datalistitem.FindControl("cbatm")
                Dim ddlgrdAtmOfficer As DropDownList = datalistitem.FindControl("ddlgrdAtmOfficer")
                Dim ddlgrdAtmOfficer2 As DropDownList = datalistitem.FindControl("ddlgrdAtmOfficer2")
                If CB.Checked = True Then

                    If ddlgrdAtmOfficer2.SelectedItem.Text <> "" Then
                        'ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('ATM Officer2 not be same as ATM Officer1');", True)
                        CheckATMOfficerExistence(ddlgrdAtmOfficer2.SelectedValue, ddlBranch.SelectedValue, 1, ddlgrdAtmOfficer2.SelectedItem.Text)
                        ddlgrdAtmOfficer2.SelectedIndex = 0
                    End If
                Else
                    ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Kindly check the checkbox first');", True)
                    ddlgrdAtmOfficer2.SelectedIndex = 0
                End If

            Next
        End Sub

        Protected Sub ddlgrdAtmOfficer_SelectedIndexChanged1(sender As Object, e As System.EventArgs)
            For Each datalistitem In dgMagrationatm.Items
                Dim CB As CheckBox
                CB = datalistitem.FindControl("cbatm")
                'Dim ddlgrdAtmOfficer As DropDownList = datalistitem.FindControl("ddlgrdAtmOfficer")
                Dim ddlgrdAtmOfficer As DropDownList = DirectCast(datalistitem.FindControl("ddlgrdAtmOfficer"), DropDownList)
                Dim ddlgrdAtmOfficer2 As DropDownList = datalistitem.FindControl("ddlgrdAtmOfficer2")
                If CB.Checked = True Then

                    If ddlgrdAtmOfficer.SelectedItem.Text <> "" Then
                        'ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('ATM Officer1 not be same as ATM Officer2');", True)
                        CheckATMOfficerExistence(ddlgrdAtmOfficer.SelectedValue, ddlBranch.SelectedValue, 1, ddlgrdAtmOfficer.SelectedItem.Text)
                        ddlgrdAtmOfficer.SelectedIndex = 0
                    End If
                ElseIf CB.Checked = False Then

                    ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Kindly check the checkbox first');", True)
                    ddlgrdAtmOfficer.SelectedIndex = 0
                End If

                'CheckATMOfficerExistence(ddlgrdAtmOfficer.SelectedValue, ddlBranch.SelectedValue, 1, ddlgrdAtmOfficer.SelectedItem.Text)
            Next
        End Sub

        Protected Sub dgMagrationatm_ItemCreated(sender As Object, e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgMagrationatm.ItemCreated
            If e.Item.ItemType = ListItemType.EditItem Then

                Dim ddlgrdAtmOfficer As DropDownList = DirectCast(e.Item.FindControl("ddlgrdAtmOfficer"), DropDownList)
                'ddlgrdAtmOfficer.SelectedIndexChanged += new EventHandler(dropdownlist1_SelectedIndexChanged); 
                AddHandler ddlgrdAtmOfficer.SelectedIndexChanged, AddressOf ddlgrdAtmOfficer_SelectedIndexChanged1
            End If
        End Sub

        Protected Sub ddlDayNo_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlDayNo.SelectedIndexChanged


            bindmasterRunatm()

        End Sub
        Sub bindmasterRunatm()
            Dim Objruntype As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            If ddlBranch.SelectedIndex = 0 Then
                Objruntype.branchid = ddlBranch.SelectedIndex
            Else
                Objruntype.branchid = ddlBranch.SelectedValue
            End If

            If ddlRunType.SelectedIndex = 0 Then
                Objruntype.runtypeid = ddlRunType.SelectedIndex
            Else
                Objruntype.runtypeid = ddlRunType.SelectedValue
            End If

            If ddlRunNo.SelectedIndex = 0 Then
                Objruntype.runno = ddlRunNo.SelectedIndex
            Else
                Objruntype.runno = ddlRunNo.SelectedValue
            End If

            If ddlDayNo.SelectedIndex = 0 Then
                Objruntype.dayno = ddlDayNo.SelectedIndex
            Else
                Objruntype.dayno = ddlDayNo.SelectedValue
            End If

            Objruntype.dailyrunid = ddlRunNo.SelectedValue

            If Chkindent.Checked = True Then

                Objruntype.AddedBy = 1

            Else

                Objruntype.AddedBy = 0

            End If



            ddlDailyrun.DataSource = Objruntype.Getdailyrunatm()
            ddlDailyrun.DataBind()
            ddlDailyrun.Items.Insert(0, "--Select--")
        End Sub

        Protected Sub Chkindent_CheckedChanged(sender As Object, e As System.EventArgs) Handles Chkindent.CheckedChanged

            bindmasterRunatm()

        End Sub
    End Class

End Namespace


