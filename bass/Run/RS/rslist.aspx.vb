Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Data.SqlClient
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Namespace BASS
    Public Class rslist
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean
        Private Image As String
        Private Image_Name As String
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load, Me.Load
            Dim RetValue As Long
            Master.Page.Title = "Route Sheet Data Entry"
            Dim ObjAuthorize As New BrinksArya.BusinessLogicLayer.Authorize
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim browser As System.Web.HttpBrowserCapabilities = Request.Browser
            If browser.Browser = "IE" Then
                pnlpopup.Style.Value = "display: none; margin-top:-30%; margin-left:530px;"
            Else
                pnlpopup.Style.Value = "display: none;"
            End If

            Try

                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("rslist.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        'RouteIMEIiConVisible()

                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            'Session("IsApproveAllowed") = (RetValue And 16) / 16
                            'Session("IsRejectAllowed") = (RetValue And 32) / 32
                            'Session("IsAssignAtmOffAllowed") = (RetValue And 1024) / 1024
                            'Session("IsCloseRouteAllowed") = (RetValue And 262144) / 262144
                            dgatm.CurrentPageIndex = 0
                            dgatm.PagerStyle.Mode = PagerMode.NumericPages
                            dgatm.PageSize = PAGE_SIZE
                            dgatm.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            Me.rundate.Text = objcommon.getBritishFormatDate(Now())
                            'txtday.Attributes.Add("OnKeypress", ONLY_NUMBERWITHEnter)
                            txtroute.Attributes.Add("OnKeypress", ONLY_NUMBERWITHEnter)
                            'txtshift.Attributes.Add("OnKeypress", ONLY_NUMBERWITHEnter)

                            Call bindbranch()
                            Call BindRunType()

                            'ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            End If
                            ddlbranch.ClearSelection()
                            lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid") & " and rundate='" & Now.Today & "'"

                            '  lblsearch.Text = " where rundate =' " & Now.Today & " ' and branchid=" & Session("branchid")
                            'lblsearch.Text = session("BRANCH_IDS")
                            Call BindRSList("runno")
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                If ViewFlag Then Server.Transfer("../../blankpage.aspx")
            End Try
        End Sub
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub

        Private Overloads Sub BindRSList(ByVal ComandName As String)
            Dim objrslist As New BrinksArya.BusinessLogicLayer.DailyRun

            objrslist.WhereClause = lblsearch.Text & " and iscompleted=1 and isclose in (0,2) "
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                objrslist.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN1
            Else
                objrslist.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP1
            End If
            Dim GetVeh As ArrayList = objrslist.GetDailyRun()
            dgatm.DataSource = GetVeh
            dgatm.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(dgatm.PageCount, dgatm.CurrentPageIndex, GetVeh.Count)

        End Sub

        'Private Sub RouteIMEIiConVisible()
        '    Dim dt As New DataTable()
        '    Dim connStr As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
        '    Dim con As New SqlConnection(connStr)
        '    Dim branchid As Integer = Convert.ToInt32(Session("branchid"))
        '    Dim sqlCmd As New SqlCommand("SELECT * FROM Tbl_BranchwiseImage WHERE brnachid = @branchid", con)
        '    sqlCmd.Parameters.AddWithValue("@branchid", branchid)
        '    Dim sqlDa As New SqlDataAdapter(sqlCmd)

        '    Try
        '        con.Open()
        '        sqlDa.Fill(dt)

        '        If dt.Rows.Count = 0 Then
        '            Session("ROUTEIMEI") = 0
        '        End If
        '    Catch ex As Exception
        '        ' Handle exception
        '    Finally
        '        con.Close()
        '    End Try
        'End Sub



        Private Sub dgatm_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemDataBound

            Dim hledit As HyperLink
            Dim hlplus1, hlreasign, hlrs As HyperLink
            Dim ibsort, ibtransfer, ImeiEdit As ImageButton
            Dim ibedit, hlplus As ImageButton
            Dim lblisclose, lbledt, lblBranchid, LblIsHistoricalRun, LblHistRun, LblRunTypeId, LblRunType, lblisdcv As Label
            Dim dailyrunid, atmoff1, lbled As String
            Dim rid As String
            Dim hdnisIMEINoChanged As HiddenField

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If

                Case ListItemType.Item

                    dailyrunid = dgatm.DataKeys(e.Item.ItemIndex)

                    LblRunTypeId = CType(e.Item.FindControl("LblRunTypeId"), Label)
                    LblRunType = CType(e.Item.FindControl("LblRunType"), Label)
                    rid = LblRunTypeId.Text.ToString()
                    lblisdcv = CType(e.Item.FindControl("lblisdcv"), Label)
                    hdnisIMEINoChanged = CType(e.Item.FindControl("hdnisIMEINoChanged"), HiddenField)
                    ImeiEdit = CType(e.Item.FindControl("ImeiEdit"), ImageButton)

                    If Session("ROUTEIMEI") = "1" And Session("IsApproveAllowed") = 1 Then
                        If hdnisIMEINoChanged.Value = 1 Then
                            ImeiEdit.Visible = True
                            ImeiEdit.ToolTip = "Approve IMEI Configuration"
                        Else
                            ImeiEdit.Visible = False
                        End If
                    End If




                    If LblRunTypeId.Text = 1 Then
                        LblRunType.Text = "Master Run"
                    ElseIf LblRunTypeId.Text = 2 Then
                        If lblisdcv.Text = "1" Then
                            LblRunType.Text = "Daily Run - DCV"
                        Else
                            LblRunType.Text = "Daily Run"
                        End If
                    ElseIf LblRunTypeId.Text = 3 Then
                        If lblisdcv.Text = "1" Then
                            LblRunType.Text = "Addhoc Run - DCV"
                        Else
                            LblRunType.Text = "Addhoc Run"
                        End If
                    ElseIf LblRunTypeId.Text = 5 Then
                        LblRunType.Text = "Miscellaneous Run"
                    ElseIf LblRunTypeId.Text = 4 Then
                        LblRunType.Text = "FLM Run"
                        ' shakti 11.08.2016
                    ElseIf LblRunTypeId.Text = 6 Then
                        LblRunType.Text = "Hoilday Run"
                        'end

                    Else
                        LblRunType.Text = ""
                    End If

                    Dim imei As Integer = hdnisIMEINoChanged.Value

                    lbledt = CType(e.Item.FindControl("lbledt"), Label)
                    hlreasign = CType(e.Item.FindControl("hlreasign"), HyperLink)
                    ibtransfer = CType(e.Item.FindControl("ibtransfer"), ImageButton)
                    ImeiEdit.Attributes.Add("OnClick", "return OpenImeiEdit('" & dailyrunid & "', " & imei & ");")

                    hlplus = CType(e.Item.FindControl("hlplus"), ImageButton)
                    lblBranchid = CType(e.Item.FindControl("lblBranchid"), Label)

                    LblIsHistoricalRun = CType(e.Item.FindControl("LblIsHistoricalRun"), Label)
                    LblHistRun = CType(e.Item.FindControl("LblHistRun"), Label)

                    If lbledt.Text = "01/01/1900 00:00" Then
                        lbledt.Text = ""
                    End If


                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                hledit.ToolTip = EDIT_RECORD

                If LblIsHistoricalRun.Text = "True" Then
                    LblHistRun.Text = "No"
                    hledit.NavigateUrl = "../hr/edithr.aspx?flg=2&id=" & dailyrunid
                    hlreasign.Visible = False
                    ibtransfer.Visible = False
                    hlplus.Attributes.Add("OnClick", "return OpenDataEntryWindow('" & dailyrunid & "','" & lblBranchid.Text & "');")

                Else
                    LblHistRun.Text = "Yes"
                    ' shakti 08.11.2016
                    'hledit.NavigateUrl = "editrslist.aspx?flg=2&id=" & dailyrunid & "&rid=" & rid
                    hledit.NavigateUrl = "editrslist.aspx?flg=2&id=" & dailyrunid & "&rid=" & rid & "&RunTypeId=" & LblRunTypeId.Text & "&rundate=" & rundate.Text
                    ' end
                    hlreasign.Visible = True
                    ibtransfer.Visible = True
                End If


                If LblRunTypeId.Text = "5" Then

                    'atmoff1 = CType(e.Item.FindControl("lblatmoff"), Label).Text
                    hlreasign = CType(e.Item.FindControl("hlreasign"), HyperLink)
                    hlreasign.Visible = False
                    'hlreasign.ToolTip = "Reasign Atm Officer"
                    'hlreasign.NavigateUrl = "reasignatm.aspx?flg=2&id=" & dailyrunid
                Else
                    atmoff1 = CType(e.Item.FindControl("lblatmoff"), Label).Text
                    hlreasign = CType(e.Item.FindControl("hlreasign"), HyperLink)
                    hlreasign.ToolTip = "Reasign Atm Officer"
                    hlreasign.NavigateUrl = "reasignatm.aspx?flg=2&id=" & dailyrunid
                End If


                If LblRunTypeId.Text = "6" Then

                    atmoff1 = CType(e.Item.FindControl("lblatmoff"), Label).Text
                    hlreasign = CType(e.Item.FindControl("hlreasign"), HyperLink)
                    hlreasign.ToolTip = "Reassign Atm Officer"
                    hlreasign.NavigateUrl = "ReassignATMOfficerHoildayRun.aspx?flg=2&id=" & dailyrunid & "&Branchid=" & lblBranchid.Text


                End If




                lblisclose = CType(e.Item.FindControl("lblisclose"), Label)
                ibedit = CType(e.Item.FindControl("ibedit"), ImageButton)

                hlrs = CType(e.Item.FindControl("hlrs"), HyperLink)
                hlrs.ToolTip = "Edit Header and Details"
                hlrs.Attributes.Add("href", "javascript:viewrs('" & dailyrunid & "');")

                If Not Session("GroupId") = ConfigurationManager.AppSettings("cscadminid") Then
                    If lblisclose.Text = "2" Then
                        ibedit.Visible = False
                        hledit.Visible = False
                        hlreasign.Visible = False
                        hlplus1.Visible = False
                        e.Item.BackColor = System.Drawing.Color.Cyan
                    End If
                End If


                    'ibprint = CType(e.Item.FindControl("ibprint"), ImageButton)
                    'ibprint.Attributes.Add("onclick", "return getconfirm();")
                    If LblRunTypeId.Text = "6" Then


                        ibtransfer = CType(e.Item.FindControl("ibtransfer"), ImageButton)
                        ibtransfer.Attributes.Add("OnClick", "return openflmcalldetailswindow('" & dailyrunid & "');")
                        ibedit.Attributes.Add("onClick", "return GetConfirmClose();")
                    Else

                        ibtransfer = CType(e.Item.FindControl("ibtransfer"), ImageButton)
                        ibtransfer.Attributes.Add("OnClick", "return OpenWindow1(1,'" & dailyrunid & "',0);")
                        ibedit.Attributes.Add("onClick", "return GetConfirmClose();")
                    End If


                Case (ListItemType.AlternatingItem)

                dailyrunid = dgatm.DataKeys(e.Item.ItemIndex)

                LblRunTypeId = CType(e.Item.FindControl("LblRunTypeId"), Label)
                LblRunType = CType(e.Item.FindControl("LblRunType"), Label)
                    rid = LblRunTypeId.Text.ToString()
                    ImeiEdit = CType(e.Item.FindControl("ImeiEdit"), ImageButton)

                    lblisdcv = CType(e.Item.FindControl("lblisdcv"), Label)

                    hdnisIMEINoChanged = CType(e.Item.FindControl("hdnisIMEINoChanged"), HiddenField)

                    If Session("ROUTEIMEI") = "1" And Session("IsApproveAllowed") = 1 Then
                        If hdnisIMEINoChanged.Value = 1 Then
                            ImeiEdit.Visible = True
                            ImeiEdit.ToolTip = "Approve IMEI Configuration"
                        Else
                            ImeiEdit.Visible = False
                        End If
                    End If

                    If LblRunTypeId.Text = 1 Then
                    LblRunType.Text = "Master Run"
                ElseIf LblRunTypeId.Text = 2 Then
                    If lblisdcv.Text = "1" Then
                        LblRunType.Text = "Daily Run - DCV"
                    Else
                        LblRunType.Text = "Daily Run"
                    End If
                ElseIf LblRunTypeId.Text = 3 Then
                    If lblisdcv.Text = "1" Then
                        LblRunType.Text = "Addhoc Run - DCV"
                    Else
                        LblRunType.Text = "Addhoc Run"
                    End If
                ElseIf LblRunTypeId.Text = 5 Then
                    LblRunType.Text = "Miscellaneous Run"
                ElseIf LblRunTypeId.Text = 4 Then
                    LblRunType.Text = "FLM Run"
                    ' shakti 11.08.2016
                ElseIf LblRunTypeId.Text = 6 Then
                    LblRunType.Text = "Hoilday Run"
                    'end

                Else
                    LblRunType.Text = ""
                End If

                lbledt = CType(e.Item.FindControl("lbledt"), Label)

                hlreasign = CType(e.Item.FindControl("hlreasign"), HyperLink)
                ibtransfer = CType(e.Item.FindControl("ibtransfer"), ImageButton)


                    hlplus = CType(e.Item.FindControl("hlplus"), ImageButton)
                lblBranchid = CType(e.Item.FindControl("lblBranchid"), Label)
                LblHistRun = CType(e.Item.FindControl("LblHistRun"), Label)


                If lbledt.Text = "01/01/1900 00:00" Then
                    lbledt.Text = ""
                End If
                hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                hledit.ToolTip = EDIT_RECORD

                LblIsHistoricalRun = CType(e.Item.FindControl("LblIsHistoricalRun"), Label)

                If LblIsHistoricalRun.Text = "True" Then
                    LblHistRun.Text = "No"
                    hledit.NavigateUrl = "../hr/edithr.aspx?flg=2&id=" & dailyrunid
                    hlreasign.Visible = False
                    ibtransfer.Visible = False
                    hlplus.Attributes.Add("OnClick", "return OpenDataEntryWindow('" & dailyrunid & "','" & lblBranchid.Text & "');")

                Else
                    LblHistRun.Text = "Yes"
                    ' shakti 08.11.2016
                    ' hledit.NavigateUrl = "editrslist.aspx?flg=2&id=" & dailyrunid & "&rid=" & rid
                    hledit.NavigateUrl = "editrslist.aspx?flg=2&id=" & dailyrunid & "&rid=" & rid & "&RunTypeId=" & LblRunTypeId.Text & "&rundate=" & rundate.Text
                    'end
                    hlreasign.Visible = True
                    ibtransfer.Visible = True
                End If

                If LblRunTypeId.Text = "5" Then

                    'atmoff1 = CType(e.Item.FindControl("lblatmoff"), Label).Text
                    hlreasign = CType(e.Item.FindControl("hlreasign"), HyperLink)
                    hlreasign.Visible = False
                    'hlreasign.ToolTip = "Reasign Atm Officer"
                    'hlreasign.NavigateUrl = "reasignatm.aspx?flg=2&id=" & dailyrunid
                Else
                    atmoff1 = CType(e.Item.FindControl("lblatmoff"), Label).Text
                    hlreasign = CType(e.Item.FindControl("hlreasign"), HyperLink)
                    hlreasign.ToolTip = "Reasign Atm Officer"
                    hlreasign.NavigateUrl = "reasignatm.aspx?flg=2&id=" & dailyrunid 'NEELAM
                End If

                If LblRunTypeId.Text = "6" Then

                    atmoff1 = CType(e.Item.FindControl("lblatmoff"), Label).Text
                    hlreasign = CType(e.Item.FindControl("hlreasign"), HyperLink)
                    hlreasign.ToolTip = "Reassign Atm Officer"
                    hlreasign.NavigateUrl = "ReassignATMOfficerHoildayRun.aspx?flg=2&id=" & dailyrunid & "&Branchid=" & lblBranchid.Text


                End If
                'atmoff1 = CType(e.Item.FindControl("lblatmoff"), Label).Text
                ''hlplus = CType(e.Item.FindControl("hlplus"), HyperLink)
                ''hlplus.ToolTip = EDIT_RECORD & " ATM Information"
                ''hlplus.NavigateUrl = "editrsdetail.aspx?flg=2&id=" & dailyrunid

                'hlreasign = CType(e.Item.FindControl("hlreasign"), HyperLink)
                'hlreasign.ToolTip = "Reasign Atm Officer"
                'hlreasign.NavigateUrl = "reasignatm.aspx?flg=2&id=" & dailyrunid

                lblisclose = CType(e.Item.FindControl("lblisclose"), Label)
                ibedit = CType(e.Item.FindControl("ibedit"), ImageButton)
                If Not Session("GroupId") = ConfigurationManager.AppSettings("cscadminid") Then
                    If lblisclose.Text = "2" Then
                        ibedit.Visible = False
                        hledit.Visible = False
                        hlreasign.Visible = False
                        hlplus1.Visible = False
                        e.Item.BackColor = System.Drawing.Color.Cyan
                    End If
                End If
                hlrs = CType(e.Item.FindControl("hlrs"), HyperLink)
                hlrs.ToolTip = "Edit Header and Details"
                'hlrs.NavigateUrl = "ViewRs.aspx?flg=2&id=" & dailyrunid
                hlrs.Attributes.Add("href", "javascript:viewrs('" & dailyrunid & "');")

                'ibprint = CType(e.Item.FindControl("ibprint"), ImageButton)
                'ibprint.Attributes.Add("onclick", "return getconfirm();")

                If LblRunTypeId.Text = "6" Then


                    ibtransfer = CType(e.Item.FindControl("ibtransfer"), ImageButton)
                    ibtransfer.Attributes.Add("OnClick", "return openflmcalldetailswindow('" & dailyrunid & "');")
                    ibedit.Attributes.Add("onClick", "return GetConfirmClose();")
                Else
                        Dim imei As Integer = hdnisIMEINoChanged.Value
                        ibtransfer = CType(e.Item.FindControl("ibtransfer"), ImageButton)
                    ibtransfer.Attributes.Add("OnClick", "return OpenWindow1(1,'" & dailyrunid & "',0);")
                    ImeiEdit = CType(e.Item.FindControl("ImeiEdit"), ImageButton)
                        ImeiEdit.Attributes.Add("OnClick", "return OpenImeiEdit('" & dailyrunid & "', " & imei & ");")
                        ibedit.Attributes.Add("onClick", "return GetConfirmClose();")
                End If


                'ibtransfer = CType(e.Item.FindControl("ibtransfer"), ImageButton)
                'ibtransfer.Attributes.Add("OnClick", "return OpenWindow1(1,'" & dailyrunid & "',0);")
                'ibedit.Attributes.Add("onClick", "return GetConfirmClose();")
                End Select

        End Sub 'dgatm_ItemDataBound
        Public Function GetDateTime(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy HH:mm")
        End Function
        Public Function GetDate(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy ")
        End Function
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

            Try

                strQuery.Append(Session("BRANCH_IDS"))
                ' Search on Location
                If Not Me.rundate.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" where rundate ='" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.rundate.Text)) & "'") Else strQuery.Append(" and rundate = '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(Me.rundate.Text)) & "'")
                End If

                If Not Me.txtrunno.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" where runno ='" & ObjCommon.StringHandler(Me.txtrunno.Text) & "'") Else strQuery.Append(" and runno = '" & ObjCommon.StringHandler(Me.txtrunno.Text) & "'")
                End If

                If Not ddlday.SelectedItem.Value.Trim.Equals("--Select--") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE dayno = " & ObjCommon.StringHandler(ddlday.SelectedItem.Value.Trim)) Else strQuery.Append(" and dayno = " & ObjCommon.StringHandler(ddlday.SelectedItem.Value.Trim))
                End If
                If Not txtroute.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE routeno = " & ObjCommon.StringHandler(txtroute.Text.Trim)) Else strQuery.Append(" and routeno =" & ObjCommon.StringHandler(txtroute.Text.Trim))
                End If
                If Not ddlshift.SelectedItem.Value.Trim.Equals("--Select--") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE shiftid = " & ObjCommon.StringHandler(ddlshift.SelectedItem.Value.Trim)) Else strQuery.Append(" and shiftid =" & ObjCommon.StringHandler(ddlshift.SelectedItem.Value.Trim))
                End If

                If Convert.ToInt32(Me.ddlbranch.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" where branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedValue)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedValue))
                End If

                Dim runtypeQry As String = ""

                If Me.ddlruntype.SelectedItem.Value = "SR" Then
                    runtypeQry = " runtypeid = 2"
                ElseIf Me.ddlruntype.SelectedItem.Value = "AD" Then
                    runtypeQry = " runtypeid = 3"
                ElseIf Me.ddlruntype.SelectedItem.Value = "FR" Then
                    runtypeQry = " runtypeid = 4"
                ElseIf Me.ddlruntype.SelectedItem.Value = "MISCR" Then
                    runtypeQry = " runtypeid = 5"
                ElseIf Me.ddlruntype.SelectedItem.Value = "HR" Then
                    runtypeQry = " runtypeid = 5"
                ElseIf Me.ddlruntype.SelectedItem.Value = "SR_DCV" Then
                    runtypeQry = " runtypeid = 2 and IsDCVRoute = 1"
                ElseIf Me.ddlruntype.SelectedItem.Value = "AD_DCV" Then
                    runtypeQry = " runtypeid = 3 and IsDCVRoute = 1"
                End If

                If runtypeQry.Length > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" where " & runtypeQry) Else strQuery.Append(" and " & runtypeQry)
                End If

                lblsearch.Text = strQuery.ToString
                ' Bind the data grid with filtered records
                Call BindRSList(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub 'ibsearch_Click
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindRSList(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindRSList(imgbtn.CommandName)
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

        '*********************************************************************
        '
        ' SortAscending property is tracked in ViewState
        '
        '*********************************************************************
        Property SortAscending() As Boolean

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
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Private Sub dgatm_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemCreated
            ' GlobelFunction.SetGridColour(e)
        End Sub



        Private Sub BindRunType()
            Dim dt As New DataTable()
            Dim connStr As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
            Dim con As New SqlConnection(connStr)

            Dim sqlCmd As New SqlCommand("uspGetRuntype", con)
            sqlCmd.CommandType = CommandType.StoredProcedure

            Dim sqlDa As New SqlDataAdapter()

            sqlDa.SelectCommand = sqlCmd
            sqlDa.Fill(dt)
            If dt.Rows.Count > 0 Then
                ddlruntype.DataSource = dt
                ddlruntype.DataBind()
                ddlruntype.Items.Insert(0, New ListItem("--Select--", 0))
            End If
            con.Close()
        End Sub

        Private Sub dgatm_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgatm.ItemCommand
            'Dim drid As String = dgatm.DataKeys(e.Item.ItemIndex)
            Dim ExceptionId As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim oC As New BrinksArya.BusinessLogicLayer.Common
            Dim objDailyRun As New BrinksArya.BusinessLogicLayer.DailyRun
            Dim LblIsHistoricalRun, lblBranchid, lblruntypeid, lblisdcv As Label, lblRouteID As New Label
            Dim rid As String
            Dim RUNDATE1 As String
            If e.CommandName = "Addcall" Then
                Try
                    Dim drid As String = dgatm.DataKeys(e.Item.ItemIndex)

                    LblIsHistoricalRun = CType(e.Item.FindControl("LblIsHistoricalRun"), Label)
                    lblBranchid = CType(e.Item.FindControl("lblBranchid"), Label)
                    lblruntypeid = CType(e.Item.FindControl("LblRunTypeId"), Label)
                    rid = lblruntypeid.Text.ToString()
                    lblisdcv = CType(e.Item.FindControl("lblisdcv"), Label)
                    obj.dailyrunid = drid
                    ExceptionId = Nothing
                    ExceptionId = obj.GetRSValidation
                    '' Changes Made By Santosh R Dube (Start)
                    If ExceptionId > 0 Then
                        Dim jscript As String
                        jscript = "<script language=JavaScript>alert('  Please Enter all mandatory field like Vehicle/Driver/Gunman etc in the Routesheet Header')<" & "/" & "script>"
                Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                Exit Sub
            Else
                '' Changes Made By Santosh R Dube (End)
                If LblIsHistoricalRun.Text = True Then
                    'Dim jscript As String
                    'jscript = "<script language=JavaScript>window.open(""../hr/edithrdetail.aspx?flg=2&id=" & drid & "&br=" & lblBranchid.Text & """)<" & "/" & "script>"
                    'Me.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                Else
                    Response.Redirect("editrsdetail.aspx?flg=2&id=" & drid & "&rid=" & rid & "&dcv=" & lblisdcv.Text)
                    'Response.Redirect("editrsdetail.aspx?flg=2&id=" & drid & "&rid=" & rid)
                End If

                '' Changes Made By Santosh R Dube (Start)
            End If
            '' Changes Made By Santosh R Dube (End)
            Catch ex As Exception
            TrapError(ex)
            End Try
            End If
            If e.CommandName = "Complete" Then
                Try

                    Dim vehicleid As Integer
                    Dim drdate As String = CType(e.Item.FindControl("Label1"), Label).Text
                    Dim drid As String = dgatm.DataKeys(e.Item.ItemIndex)
                    lblBranchid = CType(e.Item.FindControl("lblBranchid"), Label)
                    lblRouteID = CType(e.Item.FindControl("lblRouteID"), Label)
                    vehicleid = CType(e.Item.FindControl("lblvehicleid"), Label).Text
                    Dim vehicletypeid As Integer = GetVehicleType(vehicleid)

                    'If vehicletypeid <> PublicTransport Then
                    obj.dailyrunid = drid
                    obj.VehicleTypeId = vehicletypeid

                    'Validation and fetching of the stops having no pickup entry in CDP but trying to close the route
                    objDailyRun.dailyrunid = drid
                    objDailyRun.rundate = drdate

                    '''''''''''''''''''''''''''''''''''''''''''chkKmDiff'''''''''''''''''''''''''''''''''''''''''''''
                    Dim dtPer As New DataTable, strSQL As String = ""
                    strSQL = "select IsKmTimeRouteValidationAllowed,* from Tbl_BranchwiseImage where brnachid=" & lblBranchid.Text & ""
                    dtPer = GetDatatable(strSQL)
                    If dtPer.Rows.Count > 0 Then
                        If Not dtPer.Rows(0)("IsKmTimeRouteValidationAllowed").ToString Is DBNull.Value.ToString Then
                            If dtPer.Rows(0)("IsKmTimeRouteValidationAllowed") = True Then
                                RUNDATE1 = oC.GetUSFormatDate(drdate)
                                Dim blKmDiff As Boolean = False
                                blKmDiff = chkForKmdiff(RUNDATE1, lblBranchid.Text, lblRouteID.Text, drid)
                                If blKmDiff = False Then
                                    Response.Redirect("VehiclekilometerChange.aspx?flg=2&brid=" & lblBranchid.Text & "&rid=" & lblRouteID.Text & "&RunDate=" & drdate & "&drid=" & drid)
                                End If
                            End If
                        End If
                    End If

                    '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''


                    Dim ds As New DataSet
                    ds = objDailyRun.GetDailyRunStops_HavingNoPickup()
                    Dim objBr As New BASS.BrinksArya.BusinessLogicLayer.Branch
                    objBr.WhereClause = " where brnachid=" & lblBranchid.Text
                    Dim dsBr As DataSet = New DataSet()
                    dsBr = objBr.GetbranchDetail()

                    If dsBr.Tables(0).Rows.Count > 0 Then
                        If dsBr.Tables(0).Rows(0).Item("CashRetToVault").ToString() = "True" Then

                            Dim CashRepVault As Double
                            CashRepVault = objDailyRun.GetDailyRunInOutAmt()
                            If CashRepVault < 0 Then
                                'Dim jscript As String
                                'jscript = "<script language=JavaScript>alert('Based on the Route Sheet Amount entries, you are returning / reporting \n               " & Convert.ToString(CashRepVault / 100000.0) & "Lakhs \nto your Vault Officer. You cannot report any negative balance to anybody.\n Please check the following :-\n   a.  Ensure that all the required amounts are entered in the Liability Amount\n   b.  Ensure that you have not missed any stop entries of Cash Withdrawals or Cash Pickups\n   c.   Ensure that entered amounts in In and Out is recorded properly and accurately.')<" & "/" & "script>"
                                'Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                                Label2.Text = Convert.ToString(CashRepVault / 100000.0) & " Lakhs"
                                AlertMessagebox.Show()
                                Exit Sub
                            End If
                        End If
                    End If

                    'if validation fails redirects to stops list page having no pickup entry in CDP

                    'If ds.Tables.Count > 0 Then
                    '    If ds.Tables(0).Rows.Count > 0 Then
                    '        Session("Dataset_StopsHavingNoPickup") = ds
                    '        Response.Redirect("./rsStopEntryNotDone.aspx")
                    '    End If
                    'End If


                    '''''''''''''''''''''''CHECK ROUTE CVL LIMIT CONDITION'''''''''''''''''''''''''''''''''''''''''''
                    Dim retval As String, Message As String, isCVLLimitExceedPerVisit As String
                    Dim sqlParams(4) As SqlParameter
                    Dim dsCVL As New DataSet
                    sqlParams(0) = New SqlParameter("@dailyrunid", dgatm.DataKeys(e.Item.ItemIndex))
                    sqlParams(1) = New SqlParameter("@branchid", lblBranchid.Text)
                    sqlParams(2) = New SqlParameter("@retval", SqlDbType.NVarChar, 100, ParameterDirection.Output, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
                    sqlParams(3) = New SqlParameter("@isCVLLimitExceedPerVisit", SqlDbType.NVarChar, 100, ParameterDirection.Output, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
                    sqlParams(4) = New SqlParameter("@message", SqlDbType.NVarChar, 500, ParameterDirection.Output, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
                    dsCVL = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "FWCVL_ValidateRouteLiablityOnRouteClose", sqlParams)

                    retval = sqlParams(2).Value
                    isCVLLimitExceedPerVisit = sqlParams(3).Value
                    Message = sqlParams(4).Value


                    If retval = "Failed" Or isCVLLimitExceedPerVisit = "1" Then
                        Session("dsCVL") = dsCVL
                        Session("Messaage") = Message
                        Response.Redirect("./rsFourWheelerCVLLimitCheck.aspx")
                        Return
                    End If
                    '''''''''''''''''''''''''''''''''''''''''''''''''END'''''''''''''''''''''''''''''''''''''''''''''

                    ExceptionId = Nothing
                    ExceptionId = obj.CheckRSWhileClose
                    'ExceptionId = 1

                    '----------------------------------
                    'Dim drid As String = dgatm.DataKeys(e.Item.ItemIndex)
                    'obj.dailyrunid = drid
                    ' '' New Changes Made By Santosh as on 21-12-2008 (Start)
                    'ExceptionId = Nothing
                    'ExceptionId = obj.CheckRSWhileClose
                    '--------------------------------------

                    '-1 -- Header entries are not done
                    '-2 -- Route sheet atm or stop data entry is 
                    '-3 -- Close seal and audit count 

                    If ExceptionId = -1 Then
                        Dim jscript As String
                        jscript = "<script language=JavaScript>alert('Routesheet Header Information is not Entered')<" & "/" & "script>"
                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        Exit Sub
                    End If

                    If ExceptionId = -2 Then
                        Dim jscript As String
                        jscript = "<script language=JavaScript>alert('Routesheet Header ATM Or Stop Data Entry is not Entered')<" & "/" & "script>"
                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        Exit Sub
                    End If

                    'Dim drid As String
                    If ExceptionId = -3 Then
                        'Dim jscript As String
                        'jscript = "<script language=JavaScript>alert(' " & ExceptionId & " Cencon Lock Opened, /n You have to Enter Close Seal and Audit Count in respective entry')<" & "/" & "script>"
                        'Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        drid = dgatm.DataKeys(e.Item.ItemIndex)
                        obj.dailyrunid = drid
                        Response.Redirect("rsauditcloseseallist.aspx?flg=2&id=" & drid)
                        Exit Sub
                    End If

                    If ExceptionId = -4 Then
                        'Dim jscript As String
                        ViewState("dailyrunatmid") = dgatm.DataKeys(e.Item.ItemIndex)
                        'jscript = "<script language=JavaScript>alert('No ATM or Stops are Assigned.')<" & "/" & "script>"
                        'Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        ConfirmationMessageBox.Show()

                        Exit Sub
                    End If

                    If ExceptionId = -5 Then
                        Dim jscript As String
                        drid = dgatm.DataKeys(e.Item.ItemIndex)
                        obj.dailyrunid = drid

                        obj.rundate = drdate
                        Response.Redirect("rsDataNotExist.aspx?flg=2&id=" & drid & "&rundate=" & drdate)

                        'Response.Redirect("test.aspx")
                        'Response.Redirect("rsauditcloseseallist.aspx?flg=2&id=" & drid)
                        Exit Sub
                    End If

                    If ExceptionId = -6 Then
                        'Dim jscript As String

                        ViewState("dailyrunatmid") = dgatm.DataKeys(e.Item.ItemIndex)
                        'jscript = "<script language=JavaScript>alert('No ATM or Stops are Assigned.')<" & "/" & "script>"
                        'Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        Label1.Text = " All ATMs or Stops are in this Route Canceled .<br/> Do You want to cancel this Route ?"
                        ConfirmationMessageBox.Show()


                        Exit Sub
                    End If

                    '' New Changes Made By Santosh as on 21-12-2008 (End)

                    ''''''''''''''''Comments Made By Santos as on 21-12-2008 (Start)
                    '' '' '' ''ExceptionId = Nothing
                    '' '' '' ''ExceptionId = obj.GetRSValidation
                    '' '' '' ''If ExceptionId > 0 Then
                    '' '' '' ''    Dim jscript As String
                    '' '' '' ''    jscript = "<script language=JavaScript>alert('  Please Enter all mandatory field like Vehicle/Driver/Gunman etc in the Routesheet Header')<" & "/" & "script>"
                    '' '' '' ''    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    '' '' '' ''    Exit Sub
                    '' '' '' ''End If
                    '' '' '' ''ExceptionId = Nothing
                    ''''''''''''''''Comments Made By Santos as on 21-12-2008 (eND)

                    '''''''''' Changes Made By Santosh as on 12-12-2008 (Start)
                    ' '' '' ''ExceptionId = Nothing
                    ' '' '' ''ExceptionId = obj.CheckRSHeaderWhileClose
                    ' '' '' ''If ExceptionId > 0 Then
                    ' '' '' ''    Dim jscript As String
                    ' '' '' ''    jscript = "<script language=JavaScript>alert('Routesheet will not be closed because Route end date & Time and KM In not entered ')<" & "/" & "script>"
                    ' '' '' ''    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    ' '' '' ''    Exit Sub
                    ' '' '' ''End If
                    '''''''''' Changes Made By Santosh as on 12-12-2008 (End)

                    ' '' '' ''ExceptionId = Nothing
                    ' '' '' ''ExceptionId = obj.GetRSCountCenCon
                    ' '' '' ''If ExceptionId > 0 Then
                    ' '' '' ''    Dim jscript As String
                    ' '' '' ''    jscript = "<script language=JavaScript>alert(' " & ExceptionId & " Cencon Lock Opened, /n You have to Enter Close Seal and Audit Count in respective entry')<" & "/" & "script>"
                    ' '' '' ''    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    ' '' '' ''    Exit Sub
                    ' '' '' ''End If

                    ''''''''''''''''Comments Made By Santos as on 21-12-2008 (Start)
                    ' '' '' ''ExceptionId = Nothing
                    ' '' '' ''ExceptionId = obj.CheckRSHeader
                    ' '' '' ''If ExceptionId > 0 Then
                    ' '' '' ''    Dim jscript As String
                    ' '' '' ''    jscript = "<script language=JavaScript>alert('You have not entered Rote Header stop time and km reading')<" & "/" & "script>"
                    ' '' '' ''    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    ' '' '' ''    Exit Sub
                    ' '' '' ''End If
                    ''''''''''''''''Comments Made By Santos as on 21-12-2008 (End)
                    '' '' '' ''ExceptionId = Nothing
                    '' '' '' ''ExceptionId = CloseLockSNG(drid)
                    '' '' '' ''If ExceptionId = -1 Then
                    '' '' '' ''    Dim jscript As String
                    '' '' '' ''    jscript = "<script language=JavaScript>alert('SNG Server Time Out!/ SNG Server Not Found')<" & "/" & "script>"
                    '' '' '' ''    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    '' '' '' ''    Exit Sub
                    '' '' '' ''End If

                    '' '' '' ''ExceptionId = Nothing
                    '' '' '' ''ExceptionId = CloseLockCenCon(drid)
                    '' '' '' ''If ExceptionId = -1 Then
                    '' '' '' ''    Dim jscript As String
                    '' '' '' ''    jscript = "<script language=JavaScript>alert('CENCON Server Timeout /Cencon server not found')<" & "/" & "script>"
                    '' '' '' ''    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    '' '' '' ''    Exit Sub
                    '' '' '' ''End If

                    Dim GetImeiMismatchFlag As Integer
                    Dim GetRemarkRetValue As Integer
                    Dim dsBranchName As DataSet = New DataSet()
                    Dim GetBranchName As String = ""
                    Dim GetImeiNo As String = ""

                    GetImeiMismatchFlag = objDailyRun.GetBranchWiseImeiMismatchFlag(Convert.ToInt32(lblBranchid.Text))


                    If GetImeiMismatchFlag = 1 Then
                        ' Tbl_BranchwiseImage imei_mismatch_fun flag is active
                        GetRemarkRetValue = objDailyRun.GetDevicetransfer(Convert.ToInt32(lblBranchid.Text), drdate, Convert.ToInt32(lblRouteID.Text))
                        If GetRemarkRetValue = -1 Then
                            ' Branch is Different
                            dsBranchName = objDailyRun.GetDeviceBranchName(Convert.ToInt32(lblBranchid.Text), drdate, Convert.ToInt32(lblRouteID.Text))
                            GetBranchName = dsBranchName.Tables(0).Rows(0).Item("branchName").ToString()
                            GetImeiNo = dsBranchName.Tables(0).Rows(0).Item("pdaImeiNo").ToString()
                            Response.Redirect("pdaUsedBranchRemarkEntry.aspx?&id=" & drid & "&brname=" & GetBranchName & "&imeino=" & GetImeiNo)
                            Exit Sub
                        End If
                    End If

                    'If Session("username") = "vaghelacn" Or Session("username") = "jagdalejy" Or Session("username") = "sawantsr" Then
                    Dim DSCheckVerifyVideoRouteStatus As New DataSet
                    DSCheckVerifyVideoRouteStatus = objDailyRun.CheckVideoVerifiedOnRoute(Convert.ToInt32(lblBranchid.Text), dgatm.DataKeys(e.Item.ItemIndex))

                    If Convert.ToInt32(DSCheckVerifyVideoRouteStatus.Tables(0).Rows(0)("retVal").ToString()) < 0 Then
                        Response.Redirect("rsCheckVerifyVideoOnRoute.aspx?&routeAtmCount=" & DSCheckVerifyVideoRouteStatus.Tables(0).Rows(0)("routeAtmCount").ToString() & "&noofVideo=" & DSCheckVerifyVideoRouteStatus.Tables(0).Rows(0)("noofVideo").ToString() & "&verifyVideoCount=" & DSCheckVerifyVideoRouteStatus.Tables(0).Rows(0)("verifyVideoCount").ToString() & "&minimumVideoCount=" & DSCheckVerifyVideoRouteStatus.Tables(0).Rows(0)("minimumVideoCount").ToString())
                        Exit Sub
                    End If
                    'End If

                    obj.dailyrunid = drid
                    obj.ModifiedBy = Session("UserId")
                    ExceptionId = obj.CloseRouteSheet
                    'ExceptionId = 1
                    ExceptionId = -2
                    If ExceptionId = -2 Then
                        ' oC.UpdateLockNotCloseXml()
                        Dim jscript As String
                        jscript = "<script language=JavaScript>alert('All Atm of Lock in this route is not close.')<" & "/" & "script>"
                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    End If
                    oC.UpdateLockOpenXml()
                    oC.UpdateLockCloseXml()
                    oC.UpdateLockReasignXml()
                    oC.UpdateLockNotCloseXml()
                    Me.BindRSList("runno")
                    oC.Dispose()

                Catch ex As Exception
                    TrapError(ex)
                End Try

            End If
        End Sub
        Function CloseLockSNG(ByVal dailyrunid As String) As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim objsng As New BrinksArya.BusinessLogicLayer.OpenCloseSNG
            Dim ds As DataSet
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.RouteSheetATMColloection
            Dim i As New Collection
            obj.WhereClause = "where (upperlockid=3 or lowerlockid=3) and statusid=17 and dailyrunid='" & dailyrunid & "'"
            objsng.dispid = Session("UserName")
            objsng.dailyrunid = dailyrunid
            objsng.statusid = 17
            itm = obj.GetRouteSheetAtm()
            If itm.Count > 0 Then
                ds = objsng.dsItmClose(itm)
                Return objsng.GetCloseLockWithTouchKey(ds)
            End If
        End Function
        Function CloseLockCenCon(ByVal dailyrunid As String) As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim objcen As New BrinksArya.BusinessLogicLayer.OpenCloseCencon
            objcen.dispid = Session("UserName")
            objcen.dailyrunid = dailyrunid
            objcen.statusid = 17
            Dim ds As DataSet
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.RouteSheetATMColloection
            obj.WhereClause = "where (upperlockid=2 or lowerlockid=2) and statusid=17 and dailyrunid='" & dailyrunid & "'"
            itm = obj.GetRouteSheetAtm()
            If itm.Count > 0 Then
                objcen.dsItmClose(itm)
            End If
        End Function

        Protected Sub dgatm_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgatm.PageIndexChanged
            dgatm.CurrentPageIndex = e.NewPageIndex
            Call BindRSList(Nothing)
        End Sub

        Public Function ConvertFormatTime(ByVal Dte As DateTime) As String
            Return Format(Dte, "HH:mm")
        End Function

        Public Function ConvertFormatDate(ByVal Dte As DateTime) As String
            Return Format(Dte, "dd/MM/yyyy")
        End Function

        Private Function GetVehicleType(ByVal vehicleid As Integer) As Integer
            Dim sql As String = "select vehicleoptionid from v_getvehicletype where vehicleid=" & vehicleid
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, sql)
        End Function
        Protected Sub btnOK_Click(sender As Object, e As System.Web.UI.ImageClickEventArgs) Handles btnYes.Click
            If ViewState("dailyrunatmid") <> Nothing Then
                Dim ExceptionId As Integer
                Dim obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
                Dim oC As New BrinksArya.BusinessLogicLayer.Common
                obj.dailyrunid = ViewState("dailyrunatmid")
                obj.ModifiedBy = Session("UserId")
                ExceptionId = obj.CloseRouteSheetNoATM
                If ExceptionId = -2 Then
                    oC.UpdateLockNotCloseXml()
                    Dim jscript As String
                    jscript = "<script language=JavaScript>alert('All Atm of Lock in this route is not close.')<" & "/" & "script>"
                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                End If
                oC.UpdateLockOpenXml()
                oC.UpdateLockCloseXml()
                oC.UpdateLockReasignXml()
                oC.UpdateLockNotCloseXml()
                Me.BindRSList("runno")
                oC.Dispose()
                'Dim jscript1 As String
                'jscript1 = "<script language=JavaScript>alert('" & ExceptionId & "')<" & "/" & "script>"
                'Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript1)
            End If
            ViewState("dailyrunatmid") = Nothing
            ConfirmationMessageBox.Hide()
        End Sub

        Protected Sub btnCancel_Click(sender As Object, e As System.Web.UI.ImageClickEventArgs) Handles btnNo.Click
            ViewState("dailyrunatmid") = Nothing
            ConfirmationMessageBox.Hide()
        End Sub
        Protected Sub imgbtnOk_Click(sender As Object, e As System.Web.UI.ImageClickEventArgs) Handles imgbtnOk.Click
            AlertMessagebox.Hide()
        End Sub


        Private Function chkForKmdiff(Rundate As Date, BrId As String, RoootId As String, drid As String) As Boolean
            Dim Objbranchemployees As New BrinksArya.BusinessLogicLayer.branchemployees
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim Ds As DataSet, Dtnew As New DataTable
            Ds = Objbranchemployees.kiloEdit1(Rundate, BrId, RoootId)
            Dtnew = Ds.Tables(0)

            Dim dt As New DataTable, strQuery As String = ""

            strQuery = "select isnull(atmofficer1empid,0)atmofficer1empid,isnull(atmofficer2empid,0)atmofficer2empid,isnull(driver,0)driver,convert(varchar(5), T_DAILYRUN.starttime, 108)as starttime1,convert(varchar(5), T_DAILYRUN.endtime, 108)as endtime1, "
            strQuery += "isnull(gunman1,0)gunman1,isnull(gunman2,0)gunman2,isnull(loader1id,0)loader1id,isnull(loader2id,0)loader2id,CONVERT(VARCHAR(10), T_DAILYRUN.starttime, 103)starttime,CONVERT(VARCHAR(10), T_DAILYRUN.endtime, 103)endtime from T_DailyRun where dailyrunid='" & drid & "'"
            dt = GetDatatable(strQuery)

            Dim i As Integer
            i = 0
            Dim minutes As Double, km1 As Double = 0, kmDiff As Double = 0

            For Each dr As DataRow In Dtnew.Rows

                If i = 0 Then

                    If dr("Km") < dr("Kmin") Or dr("Km") > dr("Kmout") Then

                        Return False

                    End If
                    If Convert.ToDateTime(dr("departuretime")) < Convert.ToDateTime(dr("arrivaltime")) Then
                        Return False
                    End If

                    If Convert.ToDateTime(dr("arrivaltime")) < Convert.ToDateTime(dt.Rows(0)("starttime1")) Then
                        Return False
                    End If

                    If Convert.ToDateTime(dr("arrivaltime")) > Convert.ToDateTime(dt.Rows(0)("endtime1")) Then
                        Return False
                    End If

                    If Convert.ToDateTime(dr("departuretime")) < Convert.ToDateTime(dt.Rows(0)("starttime1")) Then
                        Return False
                    End If

                    If Convert.ToDateTime(dr("departuretime")) > Convert.ToDateTime(dt.Rows(0)("endtime1")) Then
                        Return False
                    End If

                Else

                    If dr("km") < Dtnew.Rows(i - 1)(2).ToString() Or dr("Km") < dr("Kmin") Or dr("Km") > dr("Kmout") Then
                        Return False
                    End If

                    If Convert.ToDateTime(dr("departuretime")) < Convert.ToDateTime(dr("arrivaltime")) Then
                        Return False
                    End If

                    If Convert.ToDateTime(dr("arrivaltime")) < Convert.ToDateTime(dt.Rows(0)("starttime1")) Then
                        Return False
                    End If

                    If Convert.ToDateTime(dr("arrivaltime")) > Convert.ToDateTime(dt.Rows(0)("endtime1")) Then
                        Return False
                    End If

                    If Convert.ToDateTime(dr("departuretime")) < Convert.ToDateTime(dt.Rows(0)("starttime1")) Then
                        Return False
                    End If

                    If Convert.ToDateTime(dr("departuretime")) > Convert.ToDateTime(dt.Rows(0)("endtime1")) Then
                        Return False
                    End If

                    minutes = DateDiff("n", Convert.ToDateTime(Dtnew.Rows(i - 1)(11).ToString()), Convert.ToDateTime(dr("arrivaltime")))
                    km1 = minutes * 2

                    kmDiff = (dr("km") - Dtnew.Rows(i - 1)(2).ToString())

                    If kmDiff > km1 Then
                        Return False

                    End If


                End If
                i = i + 1
            Next
            Return True
        End Function
        Public Function GetDatatable(ByVal strQuery As String) As DataTable

            Dim dt As New DataTable
            Dim connStr As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
            'Dim connStr As String = ConfigurationManager.AppSettings("connectionString")

            Dim con As New SqlConnection(connStr)
            con.Open()
            Dim cmd As New SqlCommand(strQuery, con)
            Dim da As New SqlDataAdapter(cmd)
            da.Fill(dt)

            Return dt
        End Function
    End Class
End Namespace
