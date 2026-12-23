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
        Dim dsOldNewPickuEntryIcon_MVC As DataSet

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim RetValue As Integer
            Master.Page.Title = "CDP Stop Entry"
            AddHandler dgcdp.SelectedIndexChanged, AddressOf dgcdp_SelectedIndexChanged
            Try
                If Not Page.IsPostBack Then
                    'bastopid.CpdId = ""
                    ' Me.bastopid.IsEdit = "0"

                    'If (Me.Master.GetType().Equals(GetType(MPBASSMain))) Then
                    '    Dim BassM2st As MPBASSMain = Me.Master 'BassMst is variable of type Master Page  '
                    'End If
                    Dim BassMst As MPBASSMain = Me.Master 'BassMst is variable of type Master Page  '
                    RetValue = BassMst.GetPermission("StopEntry.aspx") 'This function returns value based on rights assigned to that Page'
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then 'check whether user has permission to view this page or not '
                            ' txtfromdate.Attributes.Add("Onchange", "return CheckTodate();")
                            ibsearch.Attributes.Add("onClick", "return CheckTodate(); ")
                            txtfromdate.Attributes.Add("onBlur", "getdateValidationGT" + "('" & txtfromdate.ClientID & "','From ');")
                            txttodate.Attributes.Add("onBlur", "getdateValidationGT" + "('" & txttodate.ClientID & "','To ');")
                            SortOrder = "order by TotalAmtPC"
                            Me.dgcdp.CurrentPageIndex = 0
                            dgcdp.PagerStyle.Mode = PagerMode.NumericPages
                            dgcdp.PageSize = 16 'PAGE_SIZE
                            dgcdp.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            BindBranch()
                            BindCustomer(-1)
                            BindBillCustomer()
                            ddlbranch.ClearSelection()
                            ddlbranch.Items.FindByValue(0).Selected = True
                            'lblsearch.Text = Session("BRANCH_IDS") & " and branchid = " & Session("branchid")
                            lblsearch.Text = " where 1 = 2"
                            BindCDP("branchname")
                            'lbPending.Visible = Session("ISViewPending")
                            lbcomplete.Visible = Session("ISViewCompleted")
                            'lbcomplete.visible = Session("ISViewCompleted")
                            txtfromdate.Text = objcommon.getBritishFormatDate(Now())
                            txttodate.Text = objcommon.getBritishFormatDate(Now())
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
            ddlbilltocust.DataSource = O.GetCitCustomer(True)
            ddlbilltocust.DataBind()
        End Sub
        '******************************
        'Binds a Customer dropdownlist'
        '******************************
        Sub BindCustomer(ByVal branchid As Integer)

            Dim objbank As New BrinksArya.BusinessLogicLayer.BranchCustomer
            objbank.WhereClause = " where branchid =" & branchid
            objbank.OrderBy = " Order by customername"
            ddlcustname.DataSource = objbank.GetBranchCustomer(True) 'Gets Branch Customer collection
            ddlcustname.DataBind()
            objbank.Dispose()
        End Sub
        '******************************
        'Binds a Data Grid '
        '******************************
        ' Private Overloads Sub BindCDP(ByVal ComandName As String)
            ' Dim Obj As New BrinksArya.BusinessLogicLayer.StopListing

            ' If lblsearch.Text.Equals("") Then
                ' Obj.WhereClause = Session("BRANCH_IDS")
            ' Else
                ' Obj.WhereClause = lblsearch.Text
            ' End If
            ' If Not ComandName Is Nothing Then SortOrder = ComandName
            ' ' Toggle sort order
            ' If Not SortAscending Then
                ' Obj.OrderBy = "Order by " & SortOrder & " desc "
                ' Image = IMAGE_DOWN1
            ' Else
                ' Obj.OrderBy = "Order by " & SortOrder
                ' Image = IMAGE_UP1
            ' End If

            ' Dim GetAtm As ArrayList = Obj.GetCdpStopEntry(False)

            ' dgcdp.DataSource = GetAtm
            ' dgcdp.DataBind()
            ' ' Get and Sets the record count and page defenition
            ' Call PagePosition.PageInfo(dgcdp.PageCount, dgcdp.CurrentPageIndex, GetAtm.Count)
            ' Obj.Dispose()

        ' End Sub 'BindATM
		Private Overloads Sub BindCDP(ByVal ComandName As String)

			  dgcdp.CurrentPageIndex = 0

			  Dim Obj As New BrinksArya.BusinessLogicLayer.StopListing
			  If Not String.IsNullOrEmpty(ddlbranch.SelectedValue) AndAlso Convert.ToInt32(ddlbranch.SelectedValue) > 0 Then
				  Obj.branchid = Convert.ToInt32(ddlbranch.SelectedValue)
			  Else
				  Obj.branchid = Session("branchids")

			  End If

			  Obj.customerid = If(String.IsNullOrEmpty(ddlcustname.SelectedValue), 0, Convert.ToInt32(ddlcustname.SelectedValue))
			  Obj.stopname = txtstopid.Text.Trim()
			  Obj.customerunid = txtcuststopid.Text.Trim()
			  Obj.stopdesc = txtstopname.Text.Trim()
			  Dim dt As DateTime

			  If String.IsNullOrEmpty(txtfromdate.Text.Trim()) Then
				  Obj.fromdate = DateTime.Today.ToString("MM/dd/yyyy")
			  Else

				  If DateTime.TryParseExact(txtfromdate.Text.Trim(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, dt) Then
					  Obj.fromdate = dt.ToString("MM/dd/yyyy")
				  Else
					  Throw New Exception("Invalid From Date. Please enter in dd/MM/yyyy format.")
				  End If

			  End If

			  If String.IsNullOrEmpty(txttodate.Text.Trim()) Then
				  Obj.todate = DateTime.Today.ToString("MM/dd/yyyy")
			  Else
				  If DateTime.TryParseExact(txttodate.Text.Trim(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, dt) Then
					  Obj.todate = dt.ToString("MM/dd/yyyy")
				  Else
					  Throw New Exception("Invalid To Date. Please enter in dd/MM/yyyy format.")
				  End If
			  End If

			  'date validation

			  Dim fromDt As DateTime
			  Dim toDt As DateTime

			  If Not DateTime.TryParse(Obj.fromdate, fromDt) Then
				  Throw New Exception("Invalid From Date.")
			  End If

			  If Not DateTime.TryParse(Obj.todate, toDt) Then
				  Throw New Exception("Invalid To Date.")
			  End If

			  '------ Date range validation ------
			  If (toDt - fromDt).TotalDays > 30 Then
				  Throw New Exception("Date range should not be more than 30 days.")
			  End If

			  If toDt < fromDt Then
				  Throw New Exception("To Date cannot be earlier than From Date.")
			  End If


			  '---------- ASSIGN TO OBJECT ----------

			  Obj.sealno = txtsealno.Text.Trim()
			  Obj.depslipno = txtslipno.Text.Trim()

			  Obj.billtocustomerid = If(String.IsNullOrEmpty(ddlbilltocust.SelectedValue), 0, Convert.ToInt32(ddlbilltocust.SelectedValue))

			  Obj.dealercode = txtdealercode.Text.Trim()
			  'status
			  If Me.ddlstatus.SelectedItem.Value = "1" Then
				  Obj.statusid = 1
			  ElseIf Me.ddlstatus.SelectedItem.Value = "2" Then
				  Obj.statusid = 2
			  Else
				  Obj.statusid = 0
			  End If

			  If ddlStopType.SelectedItem.Text.Trim().Equals("Burial") Then
				  Obj.stoptypeID = 7
			  ElseIf ddlStopType.SelectedItem.Text.Trim().Equals("Non Burial") Then
				  Obj.stoptypeID = 2
			  Else
				  Obj.stoptypeID = 0
			  End If

			  Obj.statusid = ddlstatus.SelectedValue
			  If Not ComandName Is Nothing Then
				  SortOrder = ComandName
			  End If

			  If Not SortAscending Then
				  Obj.OrderBy = " ORDER BY " & SortOrder & " DESC "
				  Image = IMAGE_DOWN1
			  Else
				  Obj.OrderBy = " ORDER BY " & SortOrder & " ASC "
				  Image = IMAGE_UP1
			  End If
			  Dim ResultList As ArrayList = Obj.getcdpstopentry(False)

			  dgcdp.DataSource = ResultList
			  dgcdp.DataBind()

			  PagePosition.PageInfo(dgcdp.PageCount, dgcdp.CurrentPageIndex, ResultList.Count)

			  Obj.Dispose()

		  End Sub
        'Private Function BindCDP1(ByVal ComandName As String) As DataTable
        '    Dim Obj As New BrinksArya.BusinessLogicLayer.StopListing

        '    If lblsearch.Text.Equals("") Then
        '        Obj.WhereClause = Session("BRANCH_IDS")
        '    Else
        '        Obj.WhereClause = lblsearch.Text
        '    End If
        '    If Not ComandName Is Nothing Then SortOrder = ComandName
        '    ' Toggle sort order
        '    If Not SortAscending Then
        '        Obj.OrderBy = "Order by " & SortOrder & " desc "
        '        Image = IMAGE_DOWN1
        '    Else
        '        Obj.OrderBy = "Order by " & SortOrder
        '        Image = IMAGE_UP1
        '    End If

        '    Dim ds As DataTable = Obj.GetCdpStopEntrynew(False)
        '    Return ds
        '    'dgcdp.DataSource = GetAtm
        '    'dgcdp.DataBind()
        '    ' Get and Sets the record count and page defenition
        '    'Call PagePosition.PageInfo(dgcdp.PageCount, dgcdp.CurrentPageIndex, GetAtm.Count)
        '    Obj.Dispose()

        'End Function 'BindATM
        '******************************
        'Binds a Branch dropdownlist'
        '******************************
        Sub BindBranch()
            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Obj.WhereClause = Session("BRANCH_IDS")
            Obj.OrderBy = " Order by branchname"
            ddlbranch.DataSource = Obj.Getbranch(True) 'Gets Branch collection
            ddlbranch.DataBind()
            Obj.Dispose()
        End Sub

        Protected Sub dgcdp_DataBinding(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgcdp.DataBinding

        End Sub

        'Protected Sub dgcdp_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgcdp.ItemCommand
        '    If TypeOf e.CommandSource Is ImageButton Then
        '        Dim cmd As String = CType(e.CommandSource, ImageButton).CommandName
        '        If cmd = "Select" Then
        '            bastopid.Dispose()
        '            bastopid.Visible = False
        '            bastopid.Visible = True
        '            Dim lblcdpid As String
        '            lblcdpid = CType(e.Item.FindControl("lblcdpid"), Label).Text.Trim
        '            bastopid.CpdId = lblcdpid
        '            bastopid.IsEdit = 1
        '        End If

        '    End I

        'End Sub
        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgCdp_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgcdp.PageIndexChanged
            dgcdp.CurrentPageIndex = e.NewPageIndex
            Call BindCDP(Nothing)
        End Sub 'dgtm_PageIndexChanged
        '**********************************************************************************
        'dgatm_ItemDataBound called when Item gets bound to a datagrid
        '**********************************************************************************
        Private Sub dgcdp_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcdp.ItemDataBound
            Dim Obj As New BrinksArya.BusinessLogicLayer.StopListing
            Dim cmddel, imgConvertAttended, imgConvertNotAttended, imgAddNotAttended, ImgAddNew, ImageButtonview As ImageButton
            Dim acatm, acatmnew As HtmlAnchor
            Dim ibsort As ImageButton
            Dim hledit, hllock As HyperLink
            Dim hladd As HyperLink
            Dim hldiscrepancy As HyperLink
            Dim h1added As HyperLink
            'Dim h1added As ImageButton
            Dim hlBurialdiscrepancy As HyperLink
            Dim lblcdpid As String
            Dim txtType As String '22122015
            Dim txtoperator As String '22122015
            Dim atmid, statusid As Integer
            Dim lbldslip, lblphy As String
            Dim txtdiff, lblisattended As Label
            Dim branchid As String
            Dim pickupdate As String
            Dim stopidpk As String
            Dim dslipamt As String
            Dim depno As String
            Dim sealno As String
            Dim stopname As String
            Dim customerid As Integer
            Dim biltocustomerid As Integer
            Dim routeid As Integer
            Dim dailyrunstopid As Integer
            Dim sourceid As Integer
            Dim isclose As Integer
            Dim photoid As Integer
            Dim branchdayend As Integer
            Dim stoptypeid As Integer
            Dim nevigateflag As String
            'Dim statusid As Integer
            'hldiscrepancy.ImageUrl = "~/Images/discrepancy.png"

            Dim objCDP As New CDPService()  '18052016
            Dim hlview As HyperLink
            Dim imgdt As HtmlImage
            Dim dsConfig As DataSet

            Select Case e.Item.ItemType
                Case ListItemType.Header
                    acatm = CType(e.Item.FindControl("acatm"), HtmlAnchor)

                    acatmnew = CType(e.Item.FindControl("acatmnew"), HtmlAnchor)

                    ImgAddNew = CType(e.Item.FindControl("ImgAddNew"), ImageButton)  '18052016
                    imgAddNotAttended = CType(e.Item.FindControl("imgAddNotAttended"), ImageButton)
                    'mode, branchid, billtocustomerid, customerid, rundate, stopname, routeid, cdpid, pickupdate, stopid, dslipamt, depno, sealno
                    acatmnew.HRef = "javascript:viewcitNew('Add'," & Session("branchid") & "," & Session("UserId") & ",'','','','','','','','','','','','')"
                    acatm.HRef = "javascript:viewcit(1,1)"

                    'If Session("branchid") = ConfigurationManager.AppSettings("branchid") Then
                    '    acatmnew.Visible = True
                    'Else
                    '    acatmnew.Visible = False

                    'End If

                    'Dim arr As String()
                    'arr = ConfigurationManager.AppSettings("branchid").Split(",")

                    'Dim strval As String = ""
                    'For i As Integer = 0 To arr.Length - 1
                    'strval = arr(i)

                    'If Session("branchid") = strval Then

                    'acatmnew.Visible = True
                    'acatm.Visible = False
                    '18052016
                    dsConfig = objCDP.GET_NEW_ECDP_Config_CSharp(Convert.ToInt32(Session("branchid")))
                    dsOldNewPickuEntryIcon_MVC = Obj.is_OLD_NEW_PickupEntryIconVisible_MVC(Convert.ToInt32(Session("UserId")))

                    If dsConfig.Tables(0).Rows.Count > 0 Then
                        If dsConfig.Tables(0).Rows(0)("new_ecdplink").ToString() = True And dsConfig.Tables(0).Rows(0)("old_cdplink").ToString() = True Then
                            If dsOldNewPickuEntryIcon_MVC.Tables(0).Rows(0)("isMVCPickupEntryModuleAllowed").ToString() = True Then
                                ImgAddNew.Visible = True
                            Else
                                ImgAddNew.Visible = False
                            End If

                            If dsOldNewPickuEntryIcon_MVC.Tables(0).Rows(0)("isSilverLightPickupEntryModuleAllowed").ToString() = True Then
                                acatmnew.Visible = True
                            Else
                                acatmnew.Visible = False
                            End If

                        ElseIf dsConfig.Tables(0).Rows(0)("new_ecdplink").ToString() = False And dsConfig.Tables(0).Rows(0)("old_cdplink").ToString() = True Then

                            ImgAddNew.Visible = False

                            If dsOldNewPickuEntryIcon_MVC.Tables(0).Rows(0)("isSilverLightPickupEntryModuleAllowed").ToString() = True Then
                                acatmnew.Visible = True
                            Else
                                acatmnew.Visible = False
                            End If

                        ElseIf dsConfig.Tables(0).Rows(0)("new_ecdplink").ToString() = True And dsConfig.Tables(0).Rows(0)("old_cdplink").ToString() = False Then

                            acatmnew.Visible = False


                            If dsOldNewPickuEntryIcon_MVC.Tables(0).Rows(0)("isMVCPickupEntryModuleAllowed").ToString() = True Then
                                ImgAddNew.Visible = True
                            Else
                                ImgAddNew.Visible = False
                            End If

                        ElseIf dsConfig.Tables(0).Rows(0)("new_ecdplink").ToString() = False And dsConfig.Tables(0).Rows(0)("old_cdplink").ToString() = False Then
                            acatmnew.Visible = False
                            ImgAddNew.Visible = False
                        Else
                            ImgAddNew.Visible = False
                        End If

                    Else
                        ImgAddNew.Visible = False
                    End If



                    hlBurialdiscrepancy = CType(e.Item.FindControl("hlBurialdiscrepancy"), HyperLink)
                    hlBurialdiscrepancy.ToolTip = "Add Burial Discrepancy"
                    hlBurialdiscrepancy.Attributes.Add("href", "javascript:adddiscrepancydetl_Burial(2);")

                    If Session("isAddNotAttendedAllowed") = 1 Then
                        imgAddNotAttended.Visible = True
                    Else
                        imgAddNotAttended.Visible = False
                    End If


                    Dim Result As Integer
                    Result = 0

                    ' Result = Obj.IsCDPDiscrepEntry(CDPID)



                    If Result = 0 Then
                        hlBurialdiscrepancy.ImageUrl = "~/Images/discrepancy.png"
                        hlBurialdiscrepancy.ToolTip = " Add Burial Discrepancy data"

                    ElseIf Result > 0 Then
                        hlBurialdiscrepancy.ImageUrl = "~/Images/discrepancy.png"
                        hlBurialdiscrepancy.ToolTip = " Edit Burial Discrepancy data"

                    End If
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = Image
                        ibsort.Visible = True
                    End If


                Case ListItemType.Item

                    'FindControl() finds a control in the datagrid'
                    branchid = CType(e.Item.FindControl("lblbranchid"), Label).Text.ToString()
                    pickupdate = CType(e.Item.FindControl("lblpickupdate"), Label).Text.ToString()
                    ' Dim dt As DateTime = Convert.ToDateTime(pickupdate)
                    stopidpk = CType(e.Item.FindControl("lblstopidpk"), Label).Text.ToString()
                    dslipamt = CType(e.Item.FindControl("lbldslip"), Label).Text.ToString()
                    depno = CType(e.Item.FindControl("lbldep"), Label).Text.ToString()
                    sealno = IIf(CType(e.Item.FindControl("lblseal"), Label).Text.ToString().Trim() = "....", "''", CType(e.Item.FindControl("lblseal"), Label).Text.ToString())
                    stopname = CType(e.Item.FindControl("lblstopid"), Label).Text.ToString()
                    biltocustomerid = CType((e.Item.FindControl("Lblbiltocustomerid")), Label).Text.ToString()
                    customerid = CType((e.Item.FindControl("Lblcustomerid")), Label).Text.ToString()
                    routeid = CType((e.Item.FindControl("Lblrouteid")), Label).Text.ToString()
                    dailyrunstopid = CType((e.Item.FindControl("Lbldailyrunstopid")), Label).Text.ToString()
                    sourceid = CType((e.Item.FindControl("Lblsourceid")), Label).Text.ToString()

                    isclose = CType((e.Item.FindControl("lblisclose")), Label).Text.ToString()

                    photoid = CType((e.Item.FindControl("lblphotoid")), Label).Text.ToString()

                    ImageButtonview = CType(e.Item.FindControl("ImageButtonview"), ImageButton)

                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)

                    '  cmddel.Attributes.Add("onclick", "return getconfirm()") 'on click of delete it calls java script function to confirm to delete this record'


                    lbldslip = CType(e.Item.FindControl("lbldslip"), Label).Text
                    lblphy = CType(e.Item.FindControl("lblphy"), Label).Text
                    txtdiff = CType(e.Item.FindControl("txtdiff"), Label)
                    lblcdpid = CType(e.Item.FindControl("lblcdpid"), Label).Text
                    txtType = CType(e.Item.FindControl("txtType"), Label).Text
                    txtoperator = CType(e.Item.FindControl("txtoperator"), Label).Text
                    branchdayend = CType(e.Item.FindControl("txtbranchdayend"), Label).Text
                    statusid = CType(e.Item.FindControl("txtstatusid"), Label).Text
                    stoptypeid = CType(e.Item.FindControl("lblstoptypeid"), Label).Text
                    nevigateflag = "1"
                    Dim CDPID As String
                    CDPID = lblcdpid.ToString()


                    txtdiff.Text = lblphy - lbldslip

                    If (txtdiff.Text < 0) Then
                        Dim diff As Integer = Math.Abs(Convert.ToInt32(txtdiff.Text))
                        txtdiff.Text = diff

                    Else
                        txtdiff.ForeColor = Color.Green
                    End If

                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = "Edit Information"


                    If Session("IsDeleteAllowed") = 1 Then
                        cmddel.Visible = True
                    Else
                        cmddel.Visible = False
                    End If



                    If isclose = 0 Then

                        If txtType = "B" And branchdayend > 0 Then 'And txtoperator = True

                            cmddel.Visible = False
                        Else
                            If Session("IsDeleteAllowed") = 1 And statusid <> 18 Then  'statusid <> 18 cancel pickup
                                'If Session("IsDeleteAllowed") = 1 And statusid <> 18 And Session("groupid") <> 45 Then  'added by sangam
                                cmddel.Visible = True
                            Else

                                cmddel.Visible = False
                            End If
                        End If
                    Else

                        cmddel.Visible = False

                    End If

                    If photoid = 0 Then

                        ImageButtonview.Visible = False

                    Else

                        ImageButtonview.Visible = True

                        ImageButtonview.Attributes.Add("onClick", "return openimagewindow('" & dailyrunstopid & "');")

                    End If

                    If dsOldNewPickuEntryIcon_MVC.Tables(0).Rows(0)("isSilverLightPickupEntryModuleAllowed").ToString() = True Then
                        hledit.Visible = True
                    Else
                        hledit.Visible = False
                    End If


                    Dim arr As String()
                    arr = ConfigurationManager.AppSettings("branchid").Split(",")

                    Dim strval As String = ""
                    For i As Integer = 0 To arr.Length - 1
                        strval = arr(i)

                        If Session("branchid") = strval Then




                            If dailyrunstopid = 0 And sourceid = 0 Then
                                'hledit.Attributes.Add("href", "javascript:viewcit(1,1)")
                                hledit.Attributes.Add("href", "javascript:viewcit(2, '" & lblcdpid & "');")
                            Else
                                hledit.Attributes.Add("href", "javascript:viewcitNew('Add'," & branchid & "," & Session("UserId") & "," & biltocustomerid & "," & customerid & ",'','' ," & routeid & ",'','" & pickupdate & "'," & stopidpk & "," & dslipamt & "," & depno & "," & dailyrunstopid & "," & sealno & ")")
                            End If

                            Exit For

                        Else
                            'acatmnew.Visible = False
                            hledit.Attributes.Add("href", "javascript:viewcit(2, '" & lblcdpid & "');")
                        End If

                    Next



                    hldiscrepancy = CType(e.Item.FindControl("hldiscrepancy"), HyperLink)
                    hldiscrepancy.ToolTip = "Add Discrepancy"
                    hldiscrepancy.Attributes.Add("href", "javascript:adddiscrepancydetl(2, '" & lblcdpid & "','" & stoptypeid & "','" & pickupdate & "','" & stopname & "','" & nevigateflag & "');")
                    'hldiscrepancy.Attributes.Add("href", "javascript:adddiscrepancydetl(2, '" & lblcdpid & "');")

                    Dim Result As Integer

                    Result = Obj.IsCDPDiscrepEntry(CDPID)



                    If Result = 0 Then

                        hldiscrepancy.ImageUrl = "~/Images/discrepancy.png"
                        hldiscrepancy.ToolTip = "Add Discrepancy Data"

                    ElseIf Result > 0 Then

                        hldiscrepancy.ImageUrl = "~/Images/dataentrycomplete.png"
                        hldiscrepancy.ToolTip = "Edit Discrepancy Data"
                    End If


                    h1added = CType(e.Item.FindControl("h1added"), HyperLink)
                    h1added.Attributes.Add("href", "javascript:Addednewfieldnew1(2, '" & lblcdpid & "');")

                    If ((DirectCast(e.Item.DataItem, BASS.BrinksArya.BusinessLogicLayer.StopListing).Active.ToString()) = "1") Then
                        h1added.ImageUrl = "~/Images/new.gif"
                        h1added.ToolTip = "Added DFS Details"
                        h1added.Visible = True
                    Else
                        h1added.ImageUrl = "~/Images/new.gif"
                        h1added.ToolTip = "Added DFS Details"
                        h1added.Visible = False
                    End If



                    imgdt = CType(e.Item.FindControl("imgdt"), HtmlImage)
                    imgdt.Attributes.Add("OnClick", "FillTableNotify('" & lblcdpid & "','oDiv','" & imgdt.ClientID & "','" & AJXPATH_52 & "','" & METHOD & "')")

                    imgConvertAttended = CType(e.Item.FindControl("imgConvertAttended"), ImageButton)
                    imgConvertNotAttended = CType(e.Item.FindControl("imgConvertNotAttended"), ImageButton)
                    lblisattended = CType(e.Item.FindControl("lblisattended"), Label)



                    If lblisattended.Text = "1" Then
                        If Session("isConvertNotAttendedAllowed") = 1 Then
                            imgConvertAttended.Visible = False
                            imgConvertNotAttended.Visible = True
                            imgConvertNotAttended.Attributes.Add("OnClick", "return OpenConvertNotAttendedWindow(2, '" & lblcdpid & "','Do you want to convert this stop to Not Attended Stop ?');")
                        End If
                    Else
                        hledit.Visible = False
                        imgConvertNotAttended.Visible = False
                        If Session("isConvertAttendedAllowed") = 1 Then
                            imgConvertAttended.Visible = True
                            imgConvertAttended.Attributes.Add("OnClick", "return OpenConvertAttendedWindow(4, '" & lblcdpid & "','Do you want to convert this stop to Attended Stop ?');")
                        End If
                    End If




                Case (ListItemType.AlternatingItem)
                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    ' cmddel.Attributes.Add("onclick", "return getconfirm()") 'on click of delete it calls java script function to confirm to delete this record'
                    lbldslip = CType(e.Item.FindControl("lbldslip"), Label).Text
                    lblphy = CType(e.Item.FindControl("lblphy"), Label).Text
                    txtdiff = CType(e.Item.FindControl("txtdiff"), Label)
                    txtdiff.Text = lblphy - lbldslip
                    lblcdpid = CType(e.Item.FindControl("lblcdpid"), Label).Text

                    branchid = CType(e.Item.FindControl("lblbranchid"), Label).Text.ToString()
                    pickupdate = CType(e.Item.FindControl("lblpickupdate"), Label).Text.ToString()
                    stopidpk = CType(e.Item.FindControl("lblstopidpk"), Label).Text.ToString()
                    dslipamt = CType(e.Item.FindControl("lbldslip"), Label).Text.ToString()
                    depno = CType(e.Item.FindControl("lbldep"), Label).Text.ToString()
                    'sealno = CType(e.Item.FindControl("lblseal"), Label).Text.ToString()
                    sealno = IIf(CType(e.Item.FindControl("lblseal"), Label).Text.ToString() = "....", "", CType(e.Item.FindControl("lblseal"), Label).Text.ToString())
                    stopname = CType(e.Item.FindControl("lblstopid"), Label).Text.ToString()
                    biltocustomerid = CType((e.Item.FindControl("Lblbiltocustomerid")), Label).Text.ToString()
                    customerid = CType((e.Item.FindControl("Lblcustomerid")), Label).Text.ToString()
                    routeid = CType((e.Item.FindControl("Lblrouteid")), Label).Text.ToString()
                    dailyrunstopid = CType((e.Item.FindControl("Lbldailyrunstopid")), Label).Text.ToString()
                    sourceid = CType((e.Item.FindControl("Lblsourceid")), Label).Text.ToString()
                    isclose = CType((e.Item.FindControl("lblisclose")), Label).Text.ToString()

                    txtType = CType(e.Item.FindControl("txtType"), Label).Text

                    txtoperator = CType(e.Item.FindControl("txtoperator"), Label).Text
                    branchdayend = CType(e.Item.FindControl("txtbranchdayend"), Label).Text
                    statusid = CType(e.Item.FindControl("txtstatusid"), Label).Text
                    stoptypeid = CType(e.Item.FindControl("lblstoptypeid"), Label).Text
                    nevigateflag = "1"
                    Dim CDPID As String
                    CDPID = lblcdpid.ToString()

                    imgdt = CType(e.Item.FindControl("imgdt"), HtmlImage)
                    imgdt.Attributes.Add("OnClick", "FillTableNotify('" & lblcdpid & "','oDiv','" & imgdt.ClientID & "','" & AJXPATH_52 & "','" & METHOD & "')")
                    imgConvertAttended = CType(e.Item.FindControl("imgConvertAttended"), ImageButton)
                    imgConvertNotAttended = CType(e.Item.FindControl("imgConvertNotAttended"), ImageButton)
                    lblisattended = CType(e.Item.FindControl("lblisattended"), Label)


                    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    hledit.ToolTip = "Edit Information"

                    photoid = CType((e.Item.FindControl("lblphotoid")), Label).Text.ToString()
                    ImageButtonview = CType(e.Item.FindControl("ImageButtonview"), ImageButton)


                    If isclose = 0 Then


                        If txtType = "B" And branchdayend > 0 Then 'And txtoperator = True

                            cmddel.Visible = False
                        Else
                            If Session("IsDeleteAllowed") = 1 And statusid <> 18 Then
                                'If Session("IsDeleteAllowed") = 1 And statusid <> 18 And Session("groupid") <> 45 Then ' Added by sangam
                                cmddel.Visible = True
                            Else

                                cmddel.Visible = False
                            End If
                        End If

                    Else

                        cmddel.Visible = False

                    End If

                    If photoid = 0 Then

                        ImageButtonview.Visible = False

                    Else

                        ImageButtonview.Visible = True

                        ImageButtonview.Attributes.Add("onClick", "return openimagewindow('" & dailyrunstopid & "');")

                    End If

                    If dsOldNewPickuEntryIcon_MVC.Tables(0).Rows(0)("isSilverLightPickupEntryModuleAllowed").ToString() = True Then
                        hledit.Visible = True
                    Else
                        hledit.Visible = False
                    End If

                    Dim arr As String()
                    arr = ConfigurationManager.AppSettings("branchid").Split(",")

                    Dim strval As String = ""
                    For i As Integer = 0 To arr.Length - 1
                        strval = arr(i)

                        If Session("branchid") = strval Then
                            'acatmnew.Visible = True
                            If dailyrunstopid = 0 And sourceid = 0 Then
                                'hledit.Attributes.Add("href", "javascript:viewcit(1,1)")
                                hledit.Attributes.Add("href", "javascript:viewcit(2, '" & lblcdpid & "');")
                            Else
                                hledit.Attributes.Add("href", "javascript:viewcitNew('Add'," & branchid & "," & Session("UserId") & "," & biltocustomerid & "," & customerid & ",'','' ," & routeid & ",'','" & pickupdate & "'," & stopidpk & "," & dslipamt & "," & depno & "," & dailyrunstopid & "," & sealno & ")")
                            End If

                            Exit For

                        Else
                            'acatmnew.Visible = False
                            hledit.Attributes.Add("href", "javascript:viewcit(2, '" & lblcdpid & "');")

                        End If

                    Next



                    hldiscrepancy = CType(e.Item.FindControl("hldiscrepancy"), HyperLink)
                    hldiscrepancy.ToolTip = "Add Discrepancy"
                    hldiscrepancy.Attributes.Add("href", "javascript:adddiscrepancydetl(2, '" & lblcdpid & "','" & stoptypeid & "','" & pickupdate & "','" & stopname & "','" & nevigateflag & "');")
                    'hldiscrepancy.Attributes.Add("href", "javascript:adddiscrepancydetl(2, '" & lblcdpid & "');")

                    Dim Result As Integer

                    Result = Obj.IsCDPDiscrepEntry(CDPID)



                    If Result = 0 Then
                        hldiscrepancy.ImageUrl = "~/Images/discrepancy.png"
                        hldiscrepancy.ToolTip = "Add Discrepancy Data"


                    ElseIf Result > 0 Then

                        hldiscrepancy.ImageUrl = "~/Images/dataentrycomplete.png"
                        hldiscrepancy.ToolTip = "Edit Discrepancy Data"
                    End If





                    h1added = CType(e.Item.FindControl("h1added"), HyperLink)
                    h1added.Attributes.Add("href", "javascript:Addednewfieldnew1(2, '" & lblcdpid & "');")


                    ''  e.Item.Cells("Active")="1"
                    'Dim ds As DataTable
                    'ds = BindCDP1("branchname")

                    'If ds.Rows.Count > 0 Then
                    '    For index = 0 To ds.Rows.Count - 1
                    '        If ds.Rows(index)("Active").ToString() = "1" Then
                    '            'h1added = CType(e.Item.FindControl("h1added"), HyperLink)
                    '            h1added.ImageUrl = "~/Images/new.gif"
                    '            h1added.ToolTip = "Added DFS Details"
                    '            h1added.Visible = True
                    '        Else
                    '            h1added.ImageUrl = "~/Images/new.gif"
                    '            h1added.ToolTip = "Added DFS Details"
                    '            h1added.Visible = False
                    '        End If
                    '    Next
                    'End If

                    If ((DirectCast(e.Item.DataItem, BASS.BrinksArya.BusinessLogicLayer.StopListing).Active.ToString()) = "1") Then
                        h1added.ImageUrl = "~/Images/new.gif"
                        h1added.ToolTip = "Added DFS Details"
                        h1added.Visible = True
                    Else
                        h1added.ImageUrl = "~/Images/new.gif"
                        h1added.ToolTip = "Added DFS Details"
                        h1added.Visible = False
                    End If

                    If lblisattended.Text = "1" Then
                        If Session("isConvertNotAttendedAllowed") = 1 Then
                            imgConvertAttended.Visible = False
                            imgConvertNotAttended.Visible = True
                            imgConvertNotAttended.Attributes.Add("OnClick", "return OpenConvertNotAttendedWindow(2, '" & lblcdpid & "','Do you want to convert this stop to Not Attended Stop ?');")
                        End If
                    Else
                        hledit.Visible = False
                        imgConvertNotAttended.Visible = False
                        If Session("isConvertAttendedAllowed") = 1 Then
                            imgConvertAttended.Visible = True
                            imgConvertAttended.Attributes.Add("OnClick", "return OpenConvertAttendedWindow(4, '" & lblcdpid & "','Do you want to convert this stop to Attended Stop ?');")
                        End If

                    End If

                    'If lblisattended.Text = "1" And Session("isConvertNotAttendedAllowed") = 1 Then
                    '    imgConvertAttended.Visible = False
                    '    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    '    hledit.ToolTip = "Edit Information"
                    '    hledit.Visible = True
                    '    hledit.Attributes.Add("OnClick", "javascript:viewcit(2, '" & lblcdpid & "');")
                    '    imgConvertNotAttended.Visible = True
                    '    imgConvertNotAttended.Attributes.Add("OnClick", "return OpenConvertNotAttendedWindow(2, '" & lblcdpid & "','Do you want to convert this stop to Not Attended Stop ?');")
                    'ElseIf lblisattended.Text = "0" And Session("isConvertAttendedAllowed") = 1 Then
                    '    imgConvertAttended.Visible = True
                    '    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    '    hledit.Visible = False
                    '    imgConvertNotAttended.Visible = False
                    '    imgConvertAttended.Attributes.Add("OnClick", "return OpenConvertAttendedWindow(4, '" & lblcdpid & "','Do you want to convert this stop to Attended Stop ?');")
                    'Else
                    '    hledit = CType(e.Item.FindControl("hledit"), HyperLink)
                    '    hledit.ToolTip = "Edit Information"
                    '    hledit.Visible = True
                    '    hledit.Attributes.Add("OnClick", "javascript:viewcit(2, '" & lblcdpid & "');")
                    '    imgConvertAttended.Visible = False
                    '    imgConvertNotAttended.Visible = False
                    'End If


            End Select
        End Sub
        '**********************************************************************************************************************
        ''Gets key value (i.e.atmid )of Seletecd record from DataGrid and Delete atm from Database 
        '**********************************************************************************************************************
        Public Sub dgcdp_DeleteCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgcdp.DeleteCommand
            Dim cdpid As String
            Dim Obj As New BrinksArya.BusinessLogicLayer.StopListing
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

            cdpid = dgcdp.DataKeys(e.Item.ItemIndex)

            ViewState("cdpid") = cdpid
            mp1.Show()
            BtnReason_Click()

        End Sub
        Sub btnClose_Click() Handles btnClose.Click
            ddlReason.SelectedValue = "0"
        End Sub

        Sub BtnReason_Click() Handles BtnReason.Click

            Dim Obj As New BrinksArya.BusinessLogicLayer.StopListing
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""

            If ddlReason.SelectedValue <> "0" Then
                Try
                    Obj.cdpid = ViewState("cdpid")
                    Obj.Reason = ddlReason.SelectedItem.ToString()
                    ExceptionId = Obj.DeleteCDPStopEntry(Session("UserId"))
                    If ExceptionId < 0 Then
                        ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                    Else
                        Call BindCDP(Nothing) ' Binds the datagrid with remainig record
                    End If
                    ScriptManager.RegisterStartupScript(Page, GetType(Page), "alert", "alert('Record Deleted Successfully')", True)
                    ddlReason.SelectedValue = "0"
                Catch er As Exception
                    Call TrapError(er)
                Finally
                    Dim objc As New BrinksArya.BusinessLogicLayer.Common

                    objc.Dispose()
                    Obj.Dispose()
                    ObjCommon.Dispose()
                    ObjCommon.UpdateAllXml()
                    ObjCommon.Dispose()
                    If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
                End Try
            Else
                ScriptManager.RegisterStartupScript(Page, GetType(Page), "alert", "alert('Please select Reason!')", True)
                mp1.Show()
            End If
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindCDP(imgbtn.CommandName)
        End Sub
        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindCDP(imgbtn.CommandName)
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
        ' SortAscending property is tracked in ViewState
        '*********************************************************************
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

        '***************************************
        'bind datagrid with filtered records
        '***************************************
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                dgcdp.CurrentPageIndex = 0
                If Convert.ToInt32(ddlbranch.SelectedValue) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid=" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value)) Else strQuery.Append(" and branchid =" & ObjCommon.StringHandler(ddlbranch.SelectedItem.Value))
                Else
                    If strQuery.Length = 0 Then strQuery.Append(Session("BRANCH_IDS")) Else strQuery.Append(" and branchid=" & Session("branchid"))
                End If

                If Convert.ToInt32(ddlcustname.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE customerid=" & ObjCommon.StringHandler(ddlcustname.SelectedItem.Value)) Else strQuery.Append(" and customerid =" & ObjCommon.StringHandler(ddlcustname.SelectedItem.Value))
                End If

                If Not txtstopid.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE stopname like '%" & ObjCommon.StringHandler(txtstopid.Text.Trim) & "%'") Else strQuery.Append(" and stopname like '%" & ObjCommon.StringHandler(txtstopid.Text.Trim) & "%'")
                End If
                If Not txtcuststopid.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE customerunid like '%" & ObjCommon.StringHandler(txtcuststopid.Text.Trim) & "%'") Else strQuery.Append(" and customerunid like '%" & ObjCommon.StringHandler(txtcuststopid.Text.Trim) & "%'")
                End If
                If Not txtstopname.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE stopdesc like '%" & ObjCommon.StringHandler(txtstopname.Text.Trim) & "%'") Else strQuery.Append(" and stopdesc like '%" & ObjCommon.StringHandler(txtstopname.Text.Trim) & "%'")
                End If

                If Not txtfromdate.Text.Trim.Equals("") And Not txttodate.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE cast(pickupdate as date) between '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txtfromdate.Text.Trim)) & " ' and '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txttodate.Text.Trim)) & "'") Else strQuery.Append(" and cast(pickupdate as Date) between '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txtfromdate.Text.Trim)) & " ' and '" & ObjCommon.StringHandler(ObjCommon.GetUSFormatDate(txttodate.Text.Trim)) & "'")
                End If
                If Not txtsealno.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE sealno like '%" & ObjCommon.StringHandler(txtsealno.Text.Trim) & "%'") Else strQuery.Append(" and sealno like '%" & ObjCommon.StringHandler(txtsealno.Text.Trim) & "%'")
                End If
                If Not txtslipno.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE depslipno like '%" & ObjCommon.StringHandler(txtslipno.Text.Trim) & "%'") Else strQuery.Append(" and depslipno like '%" & ObjCommon.StringHandler(txtslipno.Text.Trim) & "%'")
                End If
                If Convert.ToInt32(ddlbilltocust.SelectedValue) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE billtocustomerid=" & ObjCommon.StringHandler(ddlbilltocust.SelectedItem.Value)) Else strQuery.Append(" and billtocustomerid =" & ObjCommon.StringHandler(ddlbilltocust.SelectedItem.Value))

                End If
                If Not txtdealercode.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE dealercode like '%" & ObjCommon.StringHandler(txtdealercode.Text.Trim) & "%'") Else strQuery.Append(" and dealercode like '%" & ObjCommon.StringHandler(txtdealercode.Text.Trim) & "%'")
                End If
                '27102015
                If ddlStopType.SelectedItem.Text.Trim.Equals("Burial") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE stoptypeid =7") Else strQuery.Append(" and stoptypeid =7")
                ElseIf ddlStopType.SelectedItem.Text.Trim.Equals("Non Burial") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE stoptypeid <>7") Else strQuery.Append(" and stoptypeid <>7")
                End If

                If ddlDicrepEntry.SelectedItem.Text.Trim.Equals("Pending") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE pending=1") Else strQuery.Append(" and pending=1")
                ElseIf ddlDicrepEntry.SelectedItem.Text.Trim.Equals("Completed") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE pending=0") Else strQuery.Append(" and pending=0")
                End If
                'end 27102015
                If Convert.ToInt32(Me.ddlstatus.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then
                        If Me.ddlstatus.SelectedItem.Value = 1 Then
                            strQuery.Append(" WHERE isattended=1")
                        ElseIf Me.ddlstatus.SelectedItem.Value = 2 Then
                            strQuery.Append(" WHERE isattended=0")
                        End If
                    Else
                        If Me.ddlstatus.SelectedItem.Value = 1 Then
                            strQuery.Append(" and isattended=1")
                        ElseIf Me.ddlstatus.SelectedItem.Value = 2 Then
                            strQuery.Append(" and isattended=0")
                        End If
                    End If
                End If


                lblsearch.Text = strQuery.ToString

                Call BindCDP(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub
        Public Function GetDate(ByVal Date1 As Date) As String
            Return Format(Date1, "dd/MM/yyyy")
        End Function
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
        Private Sub dgcdp_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgcdp.ItemCreated
            GlobelFunction.SetGridColour(e)

        End Sub
        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Call BindCustomer(ddlbranch.SelectedItem.Value)


        End Sub

        'Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
        '    Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
        '    Response.Redirect("PendingStop.aspx?flg=1")
        '    'Response.Redirect("PendingStop.aspx?&fromdate=" & ObjCommon.GetUSFormatDate(txtfromdate.Text) & "&todate=" & ObjCommon.GetUSFormatDate(txttodate.Text))
        'End Sub

        'Protected Sub lbncomplted_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbncomplted.ServerClick
        '    Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
        '    Response.Redirect("CompleteStop.aspx?flg=1")
        'End Sub

        Protected Sub dgcdp_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgcdp.SelectedIndexChanged

            Dim row As Object = dgcdp.SelectedItem
            ' Dim rowselect As ArrayList = dgcdp.SelectedItem as ArrayList

        End Sub

    End Class
End Namespace

