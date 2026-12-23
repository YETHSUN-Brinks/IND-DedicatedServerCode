Imports System.Data
Imports System.Data.SqlClient
Namespace BASS

    Partial Class edithrdetail
        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private SecurityVan As Integer = ConfigurationManager.AppSettings("SecurityVanId")
        Private PublicTransport As Integer = ConfigurationManager.AppSettings("PublicTransportId")


        ''
        Public currpage As Integer
        Public ReadOnly PAGE_SIZE As Int16 = 10
        ''
        Dim Isallowed As Integer
        Dim Ishoilday As Integer
     

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page heres
            Dim retval As Integer
            Dim PassFlg As String
            Me.ddlBilltoCust.Focus()
           
            'shakti 26.04.2017
            HdnBranchid.Value = Convert.ToString(Session("branchid"))
            getpermationforbranchhoildayroute()
            'end

            If Not Page.IsPostBack Then

                retval = 123
                lbltitle.Text = "You are Adding Historical Ad Hoc Run"
                Try
                    

                    GetDailyRunInfo(Request.QueryString("id"))
                    BindRouteSheet(Request.QueryString("id"))
                    LblQuery.Text = "where atmid = -1"
                    BindRouteSheetAtm(("atmnumber"), "where atmid = -1")
                    lblbranchid.Text = Request.QueryString("br")
                    Call bindbillcust(lblbranchid.Text)
                    Call bindSite(lblbranchid.Text)

                    Me.ibsearch.Attributes.Add("onClick", "return GetSearach();")

                    'Me.TxtBillCust.Attributes("onkeyup") = "SendAtmQuery(this.value, '" & Me.DivAutoCompleteCategory1.ClientID & "', 'LookUp.aspx?Mode=Category&flag=BillingCustomer&TB=" & Me.TxtBillCust.ClientID & "','hidBillCustid')"
                    'Me.TxtBillCust.Attributes.Add("onFocus", "HideAllDiv();")

                    Dim attr As String




                    'PassFlg = ",'&br=" & lblbranchid.Text & "'"
                    PassFlg = ",'&br=" & lblbranchid.Text & "&rid=" & Me.hidruntypeid.Value.Trim & "'"
                    'attr = "SendQuery(this.value, '" & Me.DivStopName.ClientID & "', 'LookUp.aspx?Mode=Category&flag=Stop&TB=" & Me.TxtStopName.ClientID & "','" & Me.HidStopId.ClientID & "'" & PassFlg.Trim.ToString & ")"
                    'Me.TxtStopName.Attributes("onkeyup") = attr
                    'Me.TxtStopName.Attributes.Add("onFocus", "HideAllDiv();")

                    PassFlg = ",'&br=" & lblbranchid.Text & "'"

                    'attr = "SendQuery(this.value, '" & Me.DivCustomer.ClientID & "', 'LookUp.aspx?Mode=Category&flag=Customer&TB=" & Me.TxtBillCust.ClientID & "','" & Me.hidCustid.ClientID & "'" & PassFlg.Trim.ToString & ")"
                    'Me.TxtCustomer.Attributes("onkeyup") = attr
                    'Me.TxtCustomer.Attributes.Add("onFocus", "HideAllDiv();")



                    'PassFlg = ",'&br=" & lblbranchid.Text & "'"
                    PassFlg = ",'&br=" & lblbranchid.Text & "&rid=" & Me.hidruntypeid.Value.Trim & "'"
                    'attr = "SendQuery(this.value, '" & Me.DivAtm.ClientID & "', 'LookUp.aspx?Mode=Category&flag=Atm&TB=" & Me.TxtAtm.ClientID & "','" & Me.HidAtmid.ClientID & "'" & PassFlg.Trim.ToString & ")"
                    'Me.TxtAtm.Attributes("onkeyup") = attr
                    'Me.TxtAtm.Attributes.Add("onFocus", "HideAllDiv();")

                    PassFlg = ",'&br=" & lblbranchid.Text & "'"
                    'PassFlg = ",'&br=" & lblbranchid.Text & "',&rid='" & Me.lblruntypeid.Text.Trim & "'"
                    'attr = "SendQuery(this.value, '" & Me.DivSiteName.ClientID & "', 'LookUp.aspx?Mode=Category&flag=AtmSite&TB=" & Me.TxtSiteName.ClientID & "','" & Me.HidSiteName.ClientID & "'" & PassFlg.Trim.ToString & ")"
                    'Me.TxtSiteName.Attributes("onkeyup") = attr
                    'Me.TxtSiteName.Attributes.Add("onFocus", "HideAllDiv();")

                    If Me.hidruntypeid.Value.Trim = "5" Then
                        Me.ddlatmnumber.Enabled = False
                    Else
                        Me.ddlatmnumber.Enabled = True
                    End If

                Catch ex As Exception
                    Call TrapError(ex)
                End Try



            End If


            If Isallowed = 1 Then
                Getisholiday(Request.QueryString("id"))
            ElseIf Isallowed = 0 Then

            End If

        End Sub

        Public Function getpermationforbranchhoildayroute() As DataTable
            Dim SqlConn As [String] = ConfigurationManager.AppSettings("connectionString")
            Dim conn As New SqlConnection(SqlConn)
            conn.Open()
            Dim sqlquery As String = "SELECT *  from Tbl_BranchwiseImage where  IsallowedHoildayRoute=1 and brnachid = " + HdnBranchid.Value + ""
            Dim cmd As New SqlCommand(sqlquery, conn)
            cmd.CommandType = CommandType.Text
            Dim dr As SqlDataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection)
            Dim dt As New DataTable()
            dt.Load(dr)
            If dt.Rows.Count > 0 Then

                Isallowed = 1
            Else
                Isallowed = 0
            End If
            Return dt


        End Function

        Sub Getisholiday(ByVal dailyrunid As String)
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun
            Dim ds As DataSet
            obj.dailyrunid = dailyrunid
            ds = obj.ishoilday()

            If ds.Tables.Count > 0 Then
                If ds.Tables(0).Rows(0)("ishoilday") = 1 Then

                    'btnaddatm.Visible = False
                    Ishoilday = 1

                ElseIf ds.Tables(0).Rows(0)("ishoilday") = 0 Then

                    ' btnaddatm.Visible = True
                    Ishoilday = 0

                End If

            End If

        End Sub
        Sub bindcustomername(ByVal branchid As Integer)
            Dim Objcustomername As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
            Objcustomername.WhereClause = " where branchid=" & branchid
            Objcustomername.OrderBy = " order by customername"
            Objcustomername.Dispose()
        End Sub

        Sub GetDailyRunInfo(ByVal drid As String)
            ''''' THIS WILL GET ALL ROUTE HEADER INFORMATION IN A PAGE
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            Dim objc As New BrinksArya.BusinessLogicLayer.Common
            Dim str, st, rundt As Date
            obj.WhereClause = " where dailyrunid='" & drid & "'"
            itm = obj.GetDailyRun(False)
            lblbranch.Text = itm(0).branchname
            Me.lblruno.Text = itm(0).runno & " - " & itm(0).runtype
            Me.lblroute.Text = itm(0).routeid
            rundt = itm(0).rundate
            Me.lblrundate.Text = Format(rundt, "dd/MM/yyyy")

            str = itm(0).starttime()
            Me.lblDailyrunid.Text = drid
            Me.lblStartTime.Text = str
            Me.LblAtm1.Text = itm(0).atmofficer1empid
            Me.LblAtm2.Text = itm(0).atmofficer2empid
            Me.hidruntypeid.Value = itm(0).runtypeid



            Me.txtstartdate.Text = Format(str, "dd/MM/yyyy")
            Me.txtstarttime.Text = Format(str, "HH:mm")
            st = itm(0).endtime()
            Me.txtstoptime.Text = Format(st, "HH:mm")
            Me.txtstopdate.Text = Format(st, "dd/MM/yyyy")
            If String.Concat(Me.txtstopdate.Text, Me.txtstoptime.Text) = "01/01/1900 00:00" Then
                Me.txtstoptime.Text = ""
                Me.txtstopdate.Text = ""
            End If
            Me.lblstartkm.Text = itm(0).kmout
            Me.lblstopkm.Text = itm(0).kmin

            Me.lblvehicleno.Text = itm(0).vehicleno
            Me.lblvehicleid.Text = itm(0).vehicleid
            Me.lblbranchid.Text = itm(0).branchid
            Me.lblvehicletype.Text = GetVehicleType(itm(0).vehicleid)
            If GetVehicleTypeId(itm(0).vehicleid) = PublicTransport Then
                Me.lblstartkm.Text = "N/A"
                Me.lblstopkm.Text = "N/A"
            End If
            If Me.lblvehicletype.Text = "Hired" Then
                Session("ishiredvehicle") = "Yes"
            Else
                Session("ishiredvehicle") = "No"
            End If

            obj.Dispose()
            itm = Nothing
        End Sub

        Public Overloads Sub BindRouteSheetAtm(ByVal ComandName As String, ByVal Qury As String)

            Dim objPds As New PagedDataSource

            If Not ComandName Is Nothing Then SortOrder = ComandName
            'If Not SortAscending Then
            '    Obj.OrderBy = "Order by " & SortOrder & " desc "
            '    Image = IMAGE_DOWN
            'Else
            '    Obj.OrderBy = "Order by " & SortOrder
            '    Image = IMAGE_UP
            'End If

            If (ViewState("currpage") = 0) Then
                currpage = 1
                ViewState("currpage") = 1
            Else
                currpage = ViewState("currpage")
            End If

            Dim ds As DataSet
            If Session("UserName").ToString.ToUpper() = "khatavkarrb".ToUpper Then
                ds = GetDataSetAtmStopWithBNACRM(LblQuery.Text, lblrundate.Text)
            Else
                ds = GetDataSetAtmStop(LblQuery.Text, lblrundate.Text)
            End If

            objPds.DataSource = ds.Tables(0).DefaultView
            objPds.AllowPaging = True
            objPds.PageSize = PAGE_SIZE


            objPds.CurrentPageIndex = currpage - 1
            If (objPds.DataSourceCount <= ((currpage - 1) * PAGE_SIZE)) Then
                currpage = 1
                objPds.CurrentPageIndex = currpage - 1
            End If

            rptrrsatm.DataSource = objPds
            rptrrsatm.DataBind()
            ViewState("pagecount") = objPds.PageCount 'Gets no.of pages neccessary to display all items in datagrid  '
            If ViewState("page") = "True" Then
                ddlpages.Items.Clear()
                ViewState("page") = "False"
                FillPages()
            End If

            If (ViewState("currpage") = 1) Then
                ddlpages.Items.Clear()
                FillPages() 'call fillPages() function'
            End If
            'FillPages() 'call fillPages() function'
            lblpagecount.Text = "Total Count = " & objPds.DataSourceCount & "&nbsp;Page&nbsp;&nbsp;" & currpage & "&nbsp;Of&nbsp;" & objPds.PageCount

        End Sub

        Public Overloads Sub BindRouteSheetStop(ByVal ComandName As String, ByVal Qury As String)

            Dim objPds As New PagedDataSource

            If Not ComandName Is Nothing Then SortOrder = ComandName
            'If Not SortAscending Then
            '    Obj.OrderBy = "Order by " & SortOrder & " desc "
            '    Image = IMAGE_DOWN
            'Else
            '    Obj.OrderBy = "Order by " & SortOrder
            '    Image = IMAGE_UP
            'End If

            If (ViewState("currpage") = 0) Then
                currpage = 1
                ViewState("currpage") = 1
            Else
                currpage = ViewState("currpage")
            End If

            Dim ds As DataSet
            ds = GetDataSetStop(LblQuery.Text)
            objPds.DataSource = ds.Tables(0).DefaultView
            objPds.AllowPaging = True
            objPds.PageSize = PAGE_SIZE


            objPds.CurrentPageIndex = currpage - 1
            If (objPds.DataSourceCount <= ((currpage - 1) * PAGE_SIZE)) Then
                currpage = 1
                objPds.CurrentPageIndex = currpage - 1
            End If

            rptrrsatm.DataSource = objPds
            rptrrsatm.DataBind()
            ViewState("pagecount") = objPds.PageCount 'Gets no.of pages neccessary to display all items in datagrid  '
            If ViewState("page") = "True" Then
                ddlpages.Items.Clear()
                ViewState("page") = "False"
                FillPages()
            End If

            If (ViewState("currpage") = 1) Then
                ddlpages.Items.Clear()
                FillPages() 'call fillPages() function'
            End If
            'FillPages() 'call fillPages() function'
            lblpagecount.Text = "Total Count = " & objPds.DataSourceCount & "&nbsp;Page&nbsp;&nbsp;" & currpage & "&nbsp;Of&nbsp;" & objPds.PageCount

        End Sub

        Private Sub FillPages()
            'Dim i As Integer
            'ddlpages.Items.Clear()

            'If ViewState("pagecount") > 0 Then
            '    ddlpages.Visible = True
            '    For i = 1 To ViewState("pagecount")
            '        ddlpages.Items.Add(i)
            '    Next
            'Else
            '    ddlpages.Visible = False
            'End If

            ddlpages.Visible = True
            Dim i As Integer
            ddlpages.Items.Clear()
            For i = 1 To ViewState("pagecount")
                ddlpages.Items.Add(i)
            Next

        End Sub

        Private Sub ddlpages_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlpages.SelectedIndexChanged
            ViewState("currpage") = ddlpages.SelectedItem.Text
            If Me.hidruntypeid.Value = "5" Then
                BindRouteSheetStop(Nothing, Nothing)
            Else
                BindRouteSheetAtm(Nothing, Nothing)
            End If

        End Sub


        Public Function GetDataSetAtmStop(ByVal whereclause As String, ByVal rundate As String) As DataSet
            Dim sqlParams(1) As SqlParameter
            sqlParams(0) = New SqlParameter("@WhereClause", whereclause)
            sqlParams(1) = New SqlParameter("@Rundate", rundate)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_AdHocAtmStop", sqlParams)
        End Function
        Public Function GetDataSetAtmStopWithBNACRM(ByVal whereclause As String, ByVal rundate As String) As DataSet
            Dim sqlParams(1) As SqlParameter
            sqlParams(0) = New SqlParameter("@WhereClause", whereclause)
            sqlParams(1) = New SqlParameter("@Rundate", rundate)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_AdHocAtmStopWithBNACRM", sqlParams)
        End Function
        Public Function GetDataSetStop(ByVal whereclause As String) As DataSet
            Dim sqlParams(0) As SqlParameter
            sqlParams(0) = New SqlParameter("@WhereClause", whereclause)
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_AdHocStop", sqlParams)
        End Function


        Public Overloads Sub BindRouteSheet(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            Obj.WhereClause = "where dailyrunid='" & Request.QueryString("id") & "'"
            'Obj.WhereClause = "where dailyrunid='B2B8D6A7-46D0-42E3-B440-69FCE060DC7A'"
            Obj.OrderBy = " order by  km,arrivaltime"
            RptAtms.DataSource = Obj.GetRouteSheet(False)
            RptAtms.DataBind()
            'dgrs.DataSource = Obj.GetRouteSheet(False)
            'dgrs.DataBind()
            Obj.Dispose()
        End Sub 'Bindbranchemployees

        'Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
        '    Dim imgbtn As ImageButton = CType(sender, ImageButton)
        '    Image_Name = imgbtn.CommandArgument
        '    Call BindRouteSheetAtm(imgbtn.CommandName)
        'End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        'Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
        '    Dim imgbtn As LinkButton = CType(sender, LinkButton)
        '    Image_Name = imgbtn.CommandArgument
        '    Call BindRouteSheetAtm(imgbtn.CommandName)
        'End Sub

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



        Public Function GetTime(ByVal Date1 As DateTime) As String
            Return Format(Date1, "HH:mm")
        End Function
        Public Function GetDate(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy")
        End Function
        Public Function GetDateTime(ByVal Date1 As DateTime) As String
            If Date1.Date = "01/01/1900 00:00" Then
                Return "- -"
            Else
                Return Format(Date1, "dd/MM/yyyy HH:mm")
            End If

        End Function
        Public Function DivedByLacs(amt As Double) As Double
            Return amt / 100000
        End Function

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
        'Private Sub btnaddatm_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnaddatm.Click
        '    Server.Transfer("../tr/traddatm.aspx?flg=1&drid=" & Request.QueryString("id"))
        'End Sub
        'Private Sub btnaddstop_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnaddstop.Click
        '    Server.Transfer("../tr/traddstop.aspx?flg=1&drid=" & Request.QueryString("id"))
        'End Sub

        Public Sub header_dateTime()
            'dgrsatm txtstopdate txtstoptime
            'If dgrsatm.Items.Count > 0 Then
            '    txtstopdate.Visible = False
            '    txtstoptime.Visible = False
            'Else
            '    txtstopdate.Visible = True
            '    txtstoptime.Visible = True
            'End If

        End Sub
        Private Function GetVehicleType(ByVal vehicleid As Integer) As String
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select vehicleoption as vehicletype from v_getvehicletype where vehicleid=" & vehicleid)
        End Function
        Private Function GetVehicleTypeId(ByVal vehicleid As Integer) As String
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select vehicleoptionid as vehicletypeid from v_getvehicletype where vehicleid=" & vehicleid)
        End Function

        Private Function GetAtmStatus(ByVal dailyrunatmid As Integer) As String
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select fname   from v_user where userid = (select modifiedby  from t_dailyrunatm where statusid = 18  and dailyrunatmid = " & dailyrunatmid & ")")
        End Function

        Private Function GetStopStatus(ByVal dailyrunstopid As Integer) As String
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select fname   from v_user where userid = (select modifiedby  from t_dailyrunstop where statusid = 18  and dailyrunstopid = " & dailyrunstopid & ")")
            'Return BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select count(stopid) from t_dailyrunstop where statusid = 16  and dailyrunstopid  = " & dailyrunstopid)
        End Function

        Protected Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Try
                Dim strQuery As New StringBuilder

                If Me.ddlBilltoCust.SelectedItemIndex > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" where billtocustomerid = " & Me.ddlBilltoCust.SelectedValue) Else strQuery.Append(" and billtocustomerid = " & Me.ddlBilltoCust.SelectedValue)
                End If

                If Me.hidruntypeid.Value = "5" Then
                    If Me.ddlCustomer.SelectedValue = 30 Then
                        If strQuery.Length = 0 Then strQuery.Append(" where customerid = " & Me.ddlCustomer.SelectedValue) Else strQuery.Append(" and customerid = " & Me.ddlCustomer.SelectedValue)
                    Else
                        If strQuery.Length = 0 Then strQuery.Append(" where customerid = 30") Else strQuery.Append(" and customerid = 30")
                    End If

                Else
                    If Me.ddlCustomer.SelectedItemIndex > 0 Then
                        If strQuery.Length = 0 Then strQuery.Append(" where customerid = " & Me.ddlCustomer.SelectedValue) Else strQuery.Append(" and customerid = " & Me.ddlCustomer.SelectedValue)
                    End If
                End If

                If Me.ddlstop.SelectedItemIndex > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" where atmid = " & Me.ddlstop.SelectedValue & " ") Else strQuery.Append(" and atmid = " & Me.ddlstop.SelectedValue & "")
                End If

                If Me.ddlatmnumber.SelectedItemIndex > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" where atmid = " & Me.ddlatmnumber.SelectedValue & "") Else strQuery.Append(" and atmid = " & Me.ddlatmnumber.SelectedValue & " ")
                End If

                If Me.ddlsite.SelectedItemIndex > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" where atmsiteid = " & Me.ddlsite.SelectedValue) Else strQuery.Append(" and atmsiteid = " & Me.ddlsite.SelectedValue)
                End If

                LblQuery.Text = strQuery.ToString

                If strQuery.Length = 0 Then
                    Dim jscript As String
                    jscript = "<script language=JavaScript>alert('Please Select atleast 1 criteria ')<" & "/" & "script>"
                    Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    Exit Sub
                Else
                    'ddlpages.Items.Clear()
                    strQuery.Append(" and branchid = " & Me.lblbranchid.Text)
                    LblQuery.Text = strQuery.ToString
                    ViewState("page") = "True"
                    If Me.hidruntypeid.Value = "5" Then
                        BindRouteSheetStop("atmnumber", LblQuery.Text)
                    Else
                        BindRouteSheetAtm("atmnumber", LblQuery.Text)
                    End If

                End If

            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        Private Overloads Sub BindAtmForDailyRun(ByVal ComandName As String)
            'Dim Obj As New BrinksArya.BusinessLogicLayer.AtmForMasterRun
            'Dim GetArray As ArrayList
            'Obj.WhereClause = buildquery()
            'If Not ComandName Is Nothing Then SortOrder = ComandName
            '' Toggle sort order
            'If Not SortAscending Then
            '    Obj.OrderBy = "Order by " & SortOrder & " desc "
            '    Image = IMAGE_DOWN1
            'Else
            '    Obj.OrderBy = "Order by " & SortOrder
            '    Image = IMAGE_UP1
            'End If

            ''If DDlType.SelectedItem.Text = "" Then
            'GetArray = Obj.GetAtmForMasterRun
            ''Else
            ''End If

            'dgrsatm.DataSource = GetArray
            'dgrsatm.DataBind()
            'Obj.Dispose()
        End Sub 'BindAtmForDailyRun

        Function buildquery() As String
            Dim strQuery As New StringBuilder
            Dim Objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common

            'If Convert.ToInt32(ddlcustomer.SelectedItem.Value) > 0 Then
            '    If strQuery.Length = 0 Then strQuery.Append(" WHERE customerid = " & Objcommon.StringHandler(ddlcustomer.SelectedItem.Value)) Else strQuery.Append(" and customerid = " & Objcommon.StringHandler(ddlcustomer.SelectedItem.Value))
            'End If

            'If Not txtatmid.Text.Trim.Equals("") Then
            '    If strQuery.Length = 0 Then strQuery.Append(" WHERE atmnumber like '%" & Objcommon.StringHandler(txtatmid.Text.Trim) & "%'") Else strQuery.Append(" and atmnumber like '%" & Objcommon.StringHandler(txtatmid.Text.Trim) & "%'")
            'End If

            'If Not txtroute.Text.Trim.Equals("") Then
            '    If strQuery.Length = 0 Then strQuery.Append(" WHERE routeno like '%" & Objcommon.StringHandler(txtroute.Text.Trim) & "%'") Else strQuery.Append(" and routeno like '%" & Objcommon.StringHandler(txtroute.Text.Trim) & "%'")
            'End If

            'If Not txtlocation.Text.Trim.Equals("") Then
            '    If strQuery.Length = 0 Then strQuery.Append(" WHERE locationname like '%" & Objcommon.StringHandler(txtlocation.Text.Trim) & "%'") Else strQuery.Append(" and locationname like '%" & Objcommon.StringHandler(txtlocation.Text.Trim) & "%'")
            'End If

            'If Not txtlandmark.Text.Trim.Equals("") Then
            '    If strQuery.Length = 0 Then strQuery.Append(" WHERE landmarkname like '%" & Objcommon.StringHandler(txtlandmark.Text.Trim) & "%'") Else strQuery.Append(" and landmarkname like '%" & Objcommon.StringHandler(txtlandmark.Text.Trim) & "%'")
            'End If

            'If Not lblbranchid.Text.Trim.Equals("") Then
            'Else
            '    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid like '%" & Objcommon.StringHandler(lblbranchid.Text.Trim) & "%' ") Else strQuery.Append(" and branchid like '%" & Objcommon.StringHandler(lblbranchid.Text.Trim) & "%'")
            'End If
            If Not lblbranchid.Text.Trim.Equals("") Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid like '%" & Objcommon.StringHandler(lblbranchid.Text.Trim) & "%' ") Else strQuery.Append(" and branchid like '%" & Objcommon.StringHandler(lblbranchid.Text.Trim) & "%'")
            End If
            '''''Obj.WhereClause = "where branchid='" & lblbranchid.Text.Trim & "' and routeid='" & lblroute.Text.Trim & "' and atmid not in (select atmid from t_dailyrun where dailyrunid=" & drid & " and updated=1)"
            Return strQuery.ToString
        End Function

        Protected Sub rptrrsatm_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.RepeaterCommandEventArgs) Handles rptrrsatm.ItemCommand
            Dim Obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim objconvert As New BrinksArya.BusinessLogicLayer.Common

            Try

                Dim val, otcval As String
                'val = CType(e.Item.FindControl("lblisamtrequired"), Label).Text
                If e.CommandName = "Add" Then

                    'bala
                    Dim where As String = "where atmid=" & CType(e.Item.FindControl("LblDBAtmStopID"), Label).Text & " and " & "transdate >" & "'" & objconvert.GetUSFormatDate(lblrundate.Text) & "'"
                    Obj.WhereClause = where
                    Dim data As SqlDataReader = Obj.GetCBRDataadhoc()
                    Dim count As Boolean = data.HasRows()

                    'end


                    Dim AtmStopId, Stoptypeid, operatorType As String
                    AtmStopId = CType(e.Item.FindControl("LblAtmStopId"), Label).Text
                    operatorType = CType(e.Item.FindControl("lbloperator"), Label).Text
                    Stoptypeid = CType(e.Item.FindControl("LblStoptypeid"), Label).Text
                    If AtmStopId = 1 And (Stoptypeid = 1) Then
                        'Call BindAtmForDailyRun("atmnumber")
                        HrStop.Visible = False
                        ATM.Visible = True
                        IAC.Visible = False
                        IACPickup.Visible = False
                        BNA.Visible = False
                        Burial.Visible = False
                        CRM.Visible = False


                        If count = True Then

                            'ATM.Servicetype = "True"  

                        Else
                            'ATM.Servicetype = "False"
                        End If
                        If e.Item.ItemType = ListItemType.Item Then
                            ATM.stoptypeid = Stoptypeid
                            ATM.isupdate = "F"
                            ATM.atmnumber = CType(e.Item.FindControl("Atmnumber"), Label).Text

                            ATM.dailyrunid = lblDailyrunid.Text
                            ATM.routeDep = lblStartTime.Text
                            ATM.RouteKm = IIf(lblstartkm.Text = "N/A", 0, lblstartkm.Text)
                            ATM.GetStopEntryDetails(0)

                            ATM.sitename = CType(e.Item.FindControl("AtmSite"), Label).Text
                            ATM.groupid = CType(e.Item.FindControl("LblServiceGroupId"), Label).Text
                            ATM.atmid = CType(e.Item.FindControl("LblDBAtmStopID"), Label).Text
                            ATM.arrivaldate = Me.txtstartdate.Text.Replace("-", "/")
                            ATM.arrivaltime = Me.txtstarttime.Text
                            ATM.deptdate = Me.txtstopdate.Text.Replace("-", "/")
                            ATM.depttime = Me.txtstoptime.Text

                            ATM.Startdate = Me.txtstartdate.Text
                            ATM.Starttime = Me.txtstarttime.Text
                            ATM.Stopdate = Me.txtstopdate.Text
                            ATM.Stoptime = Me.txtstoptime.Text

                            ATM.km = "0"
                            ATM.atmoff1 = Me.LblAtm1.Text
                            ATM.atmoff2 = Me.LblAtm2.Text
                            ATM.Branchid = Me.lblbranchid.Text
                            ATM.VehicleType = Me.lblvehicletype.Text
                            ATM.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                            ATM.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                            ATM.locktypeid = CType(e.Item.FindControl("Lbllocktypeid"), Label).Text
                            ATM.RepAmt = 0
                            ATM.SwpAmt = 0
                            ATM.Check = "True"

                        End If


                        If e.Item.ItemType = ListItemType.AlternatingItem Then
                            ATM.stoptypeid = Stoptypeid
                            ATM.isupdate = "F"
                            ATM.atmnumber = CType(e.Item.FindControl("Atmnumber"), Label).Text

                            ATM.dailyrunid = lblDailyrunid.Text
                            ATM.routeDep = lblStartTime.Text
                            ATM.RouteKm = IIf(lblstartkm.Text = "N/A", 0, lblstartkm.Text)
                            ATM.GetStopEntryDetails(0)

                            ATM.sitename = CType(e.Item.FindControl("AtmSite"), Label).Text
                            ATM.groupid = CType(e.Item.FindControl("LblServiceGroupId"), Label).Text
                            ATM.locktypeid = CType(e.Item.FindControl("Lbllocktypeid"), Label).Text
                            ATM.atmid = CType(e.Item.FindControl("LblDBAtmStopID"), Label).Text

                            ATM.arrivaldate = Me.txtstartdate.Text.Replace("-", "/")
                            ATM.arrivaltime = Me.txtstarttime.Text
                            ATM.deptdate = Me.txtstopdate.Text.Replace("-", "/")
                            ATM.depttime = Me.txtstoptime.Text

                            ATM.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                            ATM.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)
                            ATM.Stopdate = Me.txtstopdate.Text
                            ATM.Stoptime = Me.txtstoptime.Text

                            ATM.km = "0"
                            ATM.atmoff1 = Me.LblAtm1.Text
                            ATM.atmoff2 = Me.LblAtm2.Text
                            ATM.Branchid = Me.lblbranchid.Text
                            ATM.VehicleType = Me.lblvehicletype.Text
                            ATM.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                            ATM.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                            ATM.locktypeid = CType(e.Item.FindControl("Lbllocktypeid"), Label).Text
                            ATM.RepAmt = 0
                            ATM.SwpAmt = 0
                            ATM.Check = "True"

                        End If
                        'For CRM
                        'changed by kiran chede 13/07/2016
                    ElseIf AtmStopId = 1 And (Stoptypeid = 6) Then
                        'Call BindAtmForDailyRun("atmnumber")
                        HrStop.Visible = False
                        ATM.Visible = False
                        IAC.Visible = False
                        IACPickup.Visible = False
                        BNA.Visible = False
                        Burial.Visible = False
                        CRM.Visible = True


                        If count = True Then

                            'ATM.Servicetype = "True"  

                        Else
                            'ATM.Servicetype = "False"
                        End If
                        If e.Item.ItemType = ListItemType.Item Then
                            CRM.Visible = True
                            CRM.stoptypeid = Stoptypeid
                            CRM.isupdate = "F"
                            CRM.atmnumber = CType(e.Item.FindControl("Atmnumber"), Label).Text

                            CRM.dailyrunid = lblDailyrunid.Text
                            CRM.routeDep = lblStartTime.Text
                            CRM.RouteKm = IIf(lblstartkm.Text = "N/A", 0, lblstartkm.Text)
                            CRM.GetStopEntryDetails(0)

                            CRM.sitename = CType(e.Item.FindControl("AtmSite"), Label).Text
                            CRM.groupid = CType(e.Item.FindControl("LblServiceGroupId"), Label).Text
                            CRM.atmid = CType(e.Item.FindControl("LblDBAtmStopID"), Label).Text
                            CRM.arrivaldate = Me.txtstartdate.Text.Replace("-", "/")
                            CRM.arrivaltime = Me.txtstarttime.Text
                            CRM.deptdate = Me.txtstopdate.Text.Replace("-", "/")
                            CRM.depttime = Me.txtstoptime.Text

                            CRM.Startdate = Me.txtstartdate.Text
                            CRM.Starttime = Me.txtstarttime.Text
                            CRM.Stopdate = Me.txtstopdate.Text
                            CRM.Stoptime = Me.txtstoptime.Text

                            CRM.km = "0"
                            CRM.atmoff1 = Me.LblAtm1.Text
                            CRM.atmoff2 = Me.LblAtm2.Text
                            CRM.Branchid = Me.lblbranchid.Text
                            CRM.VehicleType = Me.lblvehicletype.Text
                            CRM.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                            CRM.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                            CRM.locktypeid = CType(e.Item.FindControl("Lbllocktypeid"), Label).Text
                            CRM.RepAmt = 0
                            CRM.SwpAmt = 0
                            CRM.Check = "True"

                        End If


                        If e.Item.ItemType = ListItemType.AlternatingItem Then
                            CRM.Visible = True
                            CRM.stoptypeid = Stoptypeid
                            CRM.isupdate = "F"
                            CRM.atmnumber = CType(e.Item.FindControl("Atmnumber"), Label).Text

                            CRM.dailyrunid = lblDailyrunid.Text
                            CRM.routeDep = lblStartTime.Text
                            CRM.RouteKm = IIf(lblstartkm.Text = "N/A", 0, lblstartkm.Text)
                            CRM.GetStopEntryDetails(0)

                            CRM.sitename = CType(e.Item.FindControl("AtmSite"), Label).Text
                            CRM.groupid = CType(e.Item.FindControl("LblServiceGroupId"), Label).Text
                            CRM.locktypeid = CType(e.Item.FindControl("Lbllocktypeid"), Label).Text
                            CRM.atmid = CType(e.Item.FindControl("LblDBAtmStopID"), Label).Text

                            CRM.arrivaldate = Me.txtstartdate.Text.Replace("-", "/")
                            CRM.arrivaltime = Me.txtstarttime.Text
                            CRM.deptdate = Me.txtstopdate.Text.Replace("-", "/")
                            CRM.depttime = Me.txtstoptime.Text

                            CRM.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                            CRM.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)
                            CRM.Stopdate = Me.txtstopdate.Text
                            CRM.Stoptime = Me.txtstoptime.Text

                            CRM.km = "0"
                            CRM.atmoff1 = Me.LblAtm1.Text
                            CRM.atmoff2 = Me.LblAtm2.Text
                            CRM.Branchid = Me.lblbranchid.Text
                            CRM.VehicleType = Me.lblvehicletype.Text
                            CRM.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                            CRM.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                            CRM.locktypeid = CType(e.Item.FindControl("Lbllocktypeid"), Label).Text
                            CRM.RepAmt = 0
                            CRM.SwpAmt = 0
                            CRM.Check = "True"

                        End If
                        'FOR BNA
                    ElseIf AtmStopId = 1 And (Stoptypeid = 5) Then
                        'Call BindAtmForDailyRun("atmnumber")
                        HrStop.Visible = False
                        ATM.Visible = False
                        IAC.Visible = False
                        IACPickup.Visible = False
                        BNA.Visible = True
                        Burial.Visible = False
                        CRM.Visible = False

                        If count = True Then

                            'ATM.Servicetype = "True"  

                        Else
                            'ATM.Servicetype = "False"
                        End If
                        If e.Item.ItemType = ListItemType.Item Then
                            BNA.stoptypeid = Stoptypeid
                            BNA.isupdate = "F"
                            BNA.atmnumber = CType(e.Item.FindControl("Atmnumber"), Label).Text

                            BNA.dailyrunid = lblDailyrunid.Text
                            BNA.routeDep = lblStartTime.Text
                            BNA.RouteKm = IIf(lblstartkm.Text = "N/A", 0, lblstartkm.Text)
                            BNA.GetStopEntryDetails(0)

                            BNA.sitename = CType(e.Item.FindControl("AtmSite"), Label).Text
                            BNA.groupid = CType(e.Item.FindControl("LblServiceGroupId"), Label).Text
                            BNA.atmid = CType(e.Item.FindControl("LblDBAtmStopID"), Label).Text
                            BNA.arrivaldate = Me.txtstartdate.Text.Replace("-", "/")
                            BNA.arrivaltime = Me.txtstarttime.Text
                            BNA.deptdate = Me.txtstopdate.Text.Replace("-", "/")
                            BNA.depttime = Me.txtstoptime.Text

                            BNA.Startdate = Me.txtstartdate.Text
                            BNA.Starttime = Me.txtstarttime.Text
                            BNA.Stopdate = Me.txtstopdate.Text
                            BNA.Stoptime = Me.txtstoptime.Text

                            BNA.km = "0"
                            BNA.atmoff1 = Me.LblAtm1.Text
                            BNA.atmoff2 = Me.LblAtm2.Text
                            BNA.Branchid = Me.lblbranchid.Text
                            BNA.VehicleType = Me.lblvehicletype.Text
                            BNA.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                            BNA.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                            BNA.locktypeid = CType(e.Item.FindControl("Lbllocktypeid"), Label).Text
                            ' BNA.RepAmt = 0
                            BNA.SwpAmt = 0
                            BNA.Check = "True"

                        End If


                        If e.Item.ItemType = ListItemType.AlternatingItem Then
                            BNA.stoptypeid = Stoptypeid
                            BNA.isupdate = "F"
                            BNA.atmnumber = CType(e.Item.FindControl("Atmnumber"), Label).Text

                            BNA.dailyrunid = lblDailyrunid.Text
                            BNA.routeDep = lblStartTime.Text
                            BNA.RouteKm = IIf(lblstartkm.Text = "N/A", 0, lblstartkm.Text)
                            BNA.GetStopEntryDetails(0)

                            BNA.sitename = CType(e.Item.FindControl("AtmSite"), Label).Text
                            BNA.groupid = CType(e.Item.FindControl("LblServiceGroupId"), Label).Text
                            BNA.locktypeid = CType(e.Item.FindControl("Lbllocktypeid"), Label).Text
                            BNA.atmid = CType(e.Item.FindControl("LblDBAtmStopID"), Label).Text

                            BNA.arrivaldate = Me.txtstartdate.Text.Replace("-", "/")
                            BNA.arrivaltime = Me.txtstarttime.Text
                            BNA.deptdate = Me.txtstopdate.Text.Replace("-", "/")
                            BNA.depttime = Me.txtstoptime.Text

                            BNA.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                            BNA.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)
                            BNA.Stopdate = Me.txtstopdate.Text
                            BNA.Stoptime = Me.txtstoptime.Text

                            BNA.km = "0"
                            BNA.atmoff1 = Me.LblAtm1.Text
                            BNA.atmoff2 = Me.LblAtm2.Text
                            BNA.Branchid = Me.lblbranchid.Text
                            BNA.VehicleType = Me.lblvehicletype.Text
                            BNA.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                            BNA.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                            BNA.locktypeid = CType(e.Item.FindControl("Lbllocktypeid"), Label).Text
                            'BNA.RepAmt = 0
                            BNA.SwpAmt = 0
                            BNA.Check = "True"

                        End If






                    ElseIf AtmStopId = 0 And Stoptypeid = 4 And operatorType = True Then
                        ATM.Visible = False
                        HrStop.Visible = False
                        IAC.Visible = False
                        IACPickup.Visible = True
                        BNA.Visible = False
                        Burial.Visible = False
                        CRM.Visible = False
                        'If count = True Then

                        '    HrStop.Servicetype = "True"

                        'Else
                        '    HrStop.Servicetype = "False"
                        'End If

                        If e.Item.ItemType = ListItemType.Item Then
                            IACPickup.Visible = True
                            IACPickup.atmnumber = CType(e.Item.FindControl("Atmnumber"), Label).Text

                            IACPickup.dailyrunid = lblDailyrunid.Text
                            IACPickup.routeDep = lblStartTime.Text
                            IACPickup.RouteKm = IIf(lblstartkm.Text = "N/A", 0, lblstartkm.Text)
                            IACPickup.GetStopEntryDetails(0)

                            IACPickup.atmid = CType(e.Item.FindControl("LblDBAtmStopID"), Label).Text
                            IACPickup.VehicleType = Me.lblvehicletype.Text
                            IACPickup.atmoff1 = Me.LblAtm1.Text
                            IACPickup.atmoff2 = Me.LblAtm2.Text
                            IACPickup.Branchid = Me.lblbranchid.Text
                            IACPickup.arrivaldate = Me.txtstartdate.Text.Replace("-", "/")
                            IACPickup.arrivaltime = Me.txtstarttime.Text
                            IACPickup.deptdate = Me.txtstopdate.Text
                            IACPickup.depttime = Me.txtstoptime.Text
                            IACPickup.RunTypeID = Me.hidruntypeid.Value
                            IACPickup.RunDate = CType(Page.FindControl("lblrundate"), Label).Text
                            IACPickup.km = "0"
                            IACPickup.pieces = "0"
                            IACPickup.DomesticAWB = ""
                            IACPickup.qty = "0"
                            IACPickup.Parcelval = "0"
                            IACPickup.Pagename = "hr"
                            IACPickup.deptdate = Me.txtstopdate.Text
                            IACPickup.Branchid = Me.lblbranchid.Text
                            IACPickup.billtocustomer = CType(e.Item.FindControl("billtocustomer"), Label).Text
                            IACPickup.groupid = CType(e.Item.FindControl("LblServiceGroupId"), Label).Text
                            IACPickup.VehicleTypeId = Me.lblvehicletype.Text 'CType(e.Item.FindControl("lblvehicletypeid"), Label).Text
                            IACPickup.dailyrunid = Request.QueryString("id") 'CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text

                            If val = "False" Then
                                IACPickup.SetRequiredfield(False)
                            Else
                                IACPickup.SetRequiredfield(True)
                            End If

                            IACPickup.isupdate = "F"
                            IACPickup.Check = "True"
                            IACPickup.service = "You are Adding  IAC Pickup Stop Information"
                            IACPickup.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                            IACPickup.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)
                            IACPickup.Startdate = Me.txtstartdate.Text
                            IACPickup.Starttime = Me.txtstarttime.Text
                            IACPickup.Stopdate = Me.txtstopdate.Text
                            IACPickup.Stoptime = Me.txtstoptime.Text
                            IACPickup.Getvalid()
                        End If


                        If e.Item.ItemType = ListItemType.AlternatingItem Then
                            IACPickup.Visible = True
                            IACPickup.atmnumber = CType(e.Item.FindControl("Atmnumber"), Label).Text

                            IACPickup.dailyrunid = lblDailyrunid.Text
                            IACPickup.routeDep = lblStartTime.Text
                            IACPickup.RouteKm = IIf(lblstartkm.Text = "N/A", 0, lblstartkm.Text)
                            IACPickup.GetStopEntryDetails(0)

                            IACPickup.atmid = CType(e.Item.FindControl("LblDBAtmStopID"), Label).Text
                            IACPickup.VehicleType = Me.lblvehicletype.Text
                            IACPickup.atmoff1 = Me.LblAtm1.Text
                            IACPickup.atmoff2 = Me.LblAtm2.Text
                            IACPickup.Branchid = Me.lblbranchid.Text
                            IACPickup.arrivaldate = Me.txtstartdate.Text.Replace("-", "/")
                            IACPickup.arrivaltime = Me.txtstarttime.Text
                            IACPickup.deptdate = Me.txtstopdate.Text
                            IACPickup.depttime = Me.txtstoptime.Text
                            IACPickup.RunTypeID = Me.hidruntypeid.Value
                            IACPickup.RunDate = CType(Page.FindControl("lblrundate"), Label).Text
                            IACPickup.km = "0"
                            IACPickup.pieces = "0"
                            IACPickup.DomesticAWB = ""
                            IACPickup.qty = "0"
                            IACPickup.Parcelval = "0"
                            IACPickup.Pagename = "hr"
                            IACPickup.deptdate = Me.txtstopdate.Text
                            IACPickup.billtocustomer = CType(e.Item.FindControl("billtocustomer"), Label).Text
                            IACPickup.groupid = CType(e.Item.FindControl("LblServiceGroupId"), Label).Text
                            IACPickup.VehicleTypeId = Me.lblvehicletype.Text 'CType(e.Item.FindControl("lblvehicletypeid"), Label).Text
                            IACPickup.dailyrunid = Request.QueryString("id") 'CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text                            
                            If val = "False" Then
                                IACPickup.SetRequiredfield(False)
                            Else
                                IACPickup.SetRequiredfield(True)
                            End If
                            IACPickup.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                            IACPickup.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)
                            IACPickup.isupdate = "F"
                            IACPickup.Check = "True"
                            IACPickup.Startdate = Me.txtstartdate.Text
                            IACPickup.Starttime = Me.txtstarttime.Text
                            IACPickup.Stopdate = Me.txtstopdate.Text
                            IACPickup.Stoptime = Me.txtstoptime.Text
                            IACPickup.service = "You are Adding  IAC Pickup Stop Information"
                            IACPickup.Getvalid()
                        End If

                    ElseIf AtmStopId = 0 And Stoptypeid = 4 And operatorType = False Then
                        ATM.Visible = False
                        HrStop.Visible = False
                        IAC.Visible = True
                        IACPickup.Visible = False
                        BNA.Visible = False
                        Burial.Visible = False
                        CRM.Visible = False
                        'If count = True Then

                        '    HrStop.Servicetype = "True"

                        'Else
                        '    HrStop.Servicetype = "False"
                        'End If

                        If e.Item.ItemType = ListItemType.Item Then
                            IAC.Visible = True
                            IAC.atmnumber = CType(e.Item.FindControl("Atmnumber"), Label).Text

                            IAC.dailyrunid = lblDailyrunid.Text
                            IAC.routeDep = lblStartTime.Text
                            IAC.RouteKm = IIf(lblstartkm.Text = "N/A", 0, lblstartkm.Text)
                            IAC.GetStopEntryDetails(0)

                            IAC.atmid = CType(e.Item.FindControl("LblDBAtmStopID"), Label).Text
                            IAC.VehicleType = Me.lblvehicletype.Text
                            IAC.atmoff1 = Me.LblAtm1.Text
                            IAC.atmoff2 = Me.LblAtm2.Text
                            IAC.Branchid = Me.lblbranchid.Text
                            IAC.arrivaldate = Me.txtstartdate.Text.Replace("-", "/")
                            IAC.arrivaltime = Me.txtstarttime.Text
                            IAC.deptdate = Me.txtstopdate.Text
                            IAC.depttime = Me.txtstoptime.Text
                            IAC.RunTypeID = Me.hidruntypeid.Value
                            IAC.RunDate = CType(Page.FindControl("lblrundate"), Label).Text
                            IAC.km = "0"
                            IAC.pieces = "0"
                            IAC.DomesticAWB = ""
                            IAC.qty = "0"
                            IAC.Parcelval = "0"
                            IAC.Pagename = "hr"
                            IAC.deptdate = Me.txtstopdate.Text
                            IAC.Branchid = Me.lblbranchid.Text
                            IAC.billtocustomer = CType(e.Item.FindControl("billtocustomer"), Label).Text
                            IAC.groupid = CType(e.Item.FindControl("LblServiceGroupId"), Label).Text
                            IAC.VehicleTypeId = Me.lblvehicletype.Text 'CType(e.Item.FindControl("lblvehicletypeid"), Label).Text
                            IAC.dailyrunid = Request.QueryString("id") 'CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text

                            If val = "False" Then
                                IAC.SetRequiredfield(False)
                            Else
                                IAC.SetRequiredfield(True)
                            End If

                            IAC.isupdate = "F"
                            IAC.Check = "True"
                            IAC.service = "You are Adding  IAC Stop Information"
                            IAC.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                            IAC.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)
                            IAC.Startdate = Me.txtstartdate.Text
                            IAC.Starttime = Me.txtstarttime.Text
                            IAC.Stopdate = Me.txtstopdate.Text
                            IAC.Stoptime = Me.txtstoptime.Text
                            IAC.Getvalid()
                        End If


                        If e.Item.ItemType = ListItemType.AlternatingItem Then
                            IAC.Visible = True
                            IAC.atmnumber = CType(e.Item.FindControl("Atmnumber"), Label).Text
                            IAC.atmid = CType(e.Item.FindControl("LblDBAtmStopID"), Label).Text
                            IAC.VehicleType = Me.lblvehicletype.Text

                            IAC.dailyrunid = lblDailyrunid.Text
                            IAC.routeDep = lblStartTime.Text
                            IAC.RouteKm = IIf(lblstartkm.Text = "N/A", 0, lblstartkm.Text)
                            IAC.GetStopEntryDetails(0)

                            IAC.atmoff1 = Me.LblAtm1.Text
                            IAC.atmoff2 = Me.LblAtm2.Text
                            IAC.Branchid = Me.lblbranchid.Text
                            IAC.arrivaldate = Me.txtstartdate.Text.Replace("-", "/")
                            IAC.arrivaltime = Me.txtstarttime.Text
                            IAC.deptdate = Me.txtstopdate.Text
                            IAC.depttime = Me.txtstoptime.Text
                            IAC.RunTypeID = Me.hidruntypeid.Value
                            IAC.RunDate = CType(Page.FindControl("lblrundate"), Label).Text
                            IAC.km = "0"
                            IAC.pieces = "0"
                            IAC.DomesticAWB = ""
                            IAC.qty = "0"
                            IAC.Parcelval = "0"
                            IAC.Pagename = "hr"
                            IAC.deptdate = Me.txtstopdate.Text
                            IAC.billtocustomer = CType(e.Item.FindControl("billtocustomer"), Label).Text
                            IAC.groupid = CType(e.Item.FindControl("LblServiceGroupId"), Label).Text
                            IAC.VehicleTypeId = Me.lblvehicletype.Text 'CType(e.Item.FindControl("lblvehicletypeid"), Label).Text
                            IAC.dailyrunid = Request.QueryString("id") 'CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text                            
                            If val = "False" Then
                                IAC.SetRequiredfield(False)
                            Else
                                IAC.SetRequiredfield(True)
                            End If
                            IAC.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                            IAC.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)
                            IAC.isupdate = "F"
                            IAC.Check = "True"
                            IAC.Startdate = Me.txtstartdate.Text
                            IAC.Starttime = Me.txtstarttime.Text
                            IAC.Stopdate = Me.txtstopdate.Text
                            IAC.Stoptime = Me.txtstoptime.Text
                            IAC.service = "You are Adding  IAC Stop Information"
                            IAC.Getvalid()
                        End If


                    ElseIf AtmStopId = 0 And Stoptypeid = 7 Then
                        ATM.Visible = False
                        HrStop.Visible = False
                        IAC.Visible = False
                        IACPickup.Visible = False
                        BNA.Visible = False
                        Burial.Visible = True
                        CRM.Visible = False



                        If e.Item.ItemType = ListItemType.Item Then

                            Burial.isupdate = "F"
                            Burial.atmnumber = CType(e.Item.FindControl("Atmnumber"), Label).Text

                            Burial.sitename = CType(e.Item.FindControl("AtmSite"), Label).Text
                            Burial.groupid = CType(e.Item.FindControl("LblServiceGroupId"), Label).Text
                            Burial.locktypeid = CType(e.Item.FindControl("Lbllocktypeid"), Label).Text
                            Burial.atmid = CType(e.Item.FindControl("LblDBAtmStopID"), Label).Text

                            Burial.dailyrunid = lblDailyrunid.Text
                            Burial.routeDep = lblStartTime.Text
                            Burial.RouteKm = IIf(lblstartkm.Text = "N/A", 0, lblstartkm.Text)
                            Burial.GetStopEntryDetails(0)

                            Burial.arrivaldate = Me.txtstartdate.Text.Replace("-", "/")
                            Burial.arrivaltime = Me.txtstarttime.Text
                            Burial.deptdate = Me.txtstopdate.Text
                            Burial.depttime = Me.txtstoptime.Text

                            Burial.Startdate = Me.txtstartdate.Text.Replace("-", "/")
                            Burial.Starttime = Me.txtstarttime.Text
                            Burial.Stopdate = Me.txtstopdate.Text
                            Burial.Stoptime = Me.txtstoptime.Text

                            Burial.km = "0"
                            Burial.atmoff1 = Me.LblAtm1.Text
                            Burial.atmoff2 = Me.LblAtm2.Text

                            Burial.Branchid = Me.lblbranchid.Text
                            Burial.VehicleType = Me.lblvehicletype.Text
                            Burial.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                            Burial.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                            Burial.Stoptypeid = CType(e.Item.FindControl("LblStopTypeId"), Label).Text
                            Burial.Check = "True"
                            Burial.qty = 0
                            Burial.pv = 0
                            Burial.LibAmt = 0
                            Burial.vehicleid = lblvehicleid.Text

                            If Burial.groupid = 35 Then
                                Burial.SetVisibleForRefuel(True)

                                Burial.PaymentModeId = 0
                                Burial.Branchid = lblbranchid.Text
                                Burial.VendorId = 0



                                Dim obj1 As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
                                obj1.vehicleid = lblvehicleid.Text
                                Dim dsveh As DataSet = obj1.GetFuelDataByVehicle()
                                If dsveh.Tables(0).Rows.Count > 0 Then
                                    Burial.FuelTypeId = dsveh.Tables(0).Rows(0)("fuelid").ToString()
                                    Burial.FuelUnitId = dsveh.Tables(0).Rows(0)("unitid").ToString()
                                End If
                                Burial.FuelAmt = "0"
                                Burial.FuelRate = "1"
                                Burial.FuelQty = "1"
                                Burial.CouponNo = ""
                                ' CIT.FuelTypeId = 0
                                Burial.FuelSubTypeId = 0
                                ' CIT.FuelUnitId = 0
                                Burial.GetFuelRate(lblbranchid.Text, lblStartTime.Text, Burial.FuelSubTypeId)
                            Else
                                Burial.SetVisibleForRefuel(False)
                            End If

                        End If


                        If e.Item.ItemType = ListItemType.AlternatingItem Then
                            Burial.isupdate = "F"
                            Burial.atmnumber = CType(e.Item.FindControl("Atmnumber"), Label).Text
                            Burial.sitename = CType(e.Item.FindControl("AtmSite"), Label).Text
                            Burial.groupid = CType(e.Item.FindControl("LblServiceGroupId"), Label).Text
                            Burial.locktypeid = CType(e.Item.FindControl("Lbllocktypeid"), Label).Text
                            Burial.atmid = CType(e.Item.FindControl("LblDBAtmStopID"), Label).Text

                            Burial.dailyrunid = lblDailyrunid.Text
                            Burial.routeDep = lblStartTime.Text
                            Burial.RouteKm = IIf(lblstartkm.Text = "N/A", 0, lblstartkm.Text)
                            Burial.GetStopEntryDetails(0)

                            Burial.arrivaldate = Me.txtstartdate.Text.Replace("-", "/")
                            Burial.arrivaltime = Me.txtstarttime.Text
                            Burial.deptdate = Me.txtstopdate.Text.Replace("-", "/")
                            Burial.depttime = Me.txtstoptime.Text

                            Burial.Startdate = Me.txtstartdate.Text
                            Burial.Starttime = Me.txtstarttime.Text
                            Burial.Stopdate = Me.txtstopdate.Text
                            Burial.Stoptime = Me.txtstoptime.Text

                            Burial.km = "0"
                            Burial.atmoff1 = Me.LblAtm1.Text
                            Burial.atmoff2 = Me.LblAtm2.Text
                            Burial.Branchid = Me.lblbranchid.Text
                            Burial.VehicleType = Me.lblvehicletype.Text
                            Burial.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                            Burial.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                            Burial.Stoptypeid = CType(e.Item.FindControl("LblStopTypeId"), Label).Text
                            Burial.Check = "True"
                            Burial.qty = 0
                            Burial.pv = 0
                            Burial.LibAmt = 0
                            Burial.vehicleid = lblvehicleid.Text
                            If Burial.groupid = 35 Then
                                Burial.SetVisibleForRefuel(True)

                                Burial.PaymentModeId = 0
                                Burial.Branchid = lblbranchid.Text
                                Burial.VendorId = 0

                                Dim obj1 As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
                                obj1.vehicleid = lblvehicleid.Text
                                Dim dsveh As DataSet = obj1.GetFuelDataByVehicle()
                                If dsveh.Tables(0).Rows.Count > 0 Then
                                    Burial.FuelTypeId = dsveh.Tables(0).Rows(0)("fuelid").ToString()
                                    Burial.FuelUnitId = dsveh.Tables(0).Rows(0)("unitid").ToString()
                                End If
                                Burial.FuelAmt = "0"
                                Burial.FuelRate = "1"
                                Burial.FuelQty = "1"
                                Burial.CouponNo = ""
                                ' CIT.FuelTypeId = 0
                                Burial.FuelSubTypeId = 0
                                ' CIT.FuelUnitId = 0
                                Burial.GetFuelRate(lblbranchid.Text, lblStartTime.Text, Burial.FuelSubTypeId)
                            Else
                                Burial.SetVisibleForRefuel(False)
                            End If

                        End If









                    Else
                        ATM.Visible = False
                        HrStop.Visible = True
                        IAC.Visible = False
                        IACPickup.Visible = False
                        BNA.Visible = False
                        Burial.Visible = False
                        CRM.Visible = False

                        If e.Item.ItemType = ListItemType.Item Then

                            HrStop.isupdate = "F"
                            HrStop.atmnumber = CType(e.Item.FindControl("Atmnumber"), Label).Text

                            HrStop.sitename = CType(e.Item.FindControl("AtmSite"), Label).Text
                            HrStop.groupid = CType(e.Item.FindControl("LblServiceGroupId"), Label).Text
                            HrStop.locktypeid = CType(e.Item.FindControl("Lbllocktypeid"), Label).Text
                            HrStop.atmid = CType(e.Item.FindControl("LblDBAtmStopID"), Label).Text

                            HrStop.dailyrunid = lblDailyrunid.Text
                            HrStop.routeDep = lblStartTime.Text
                            HrStop.RouteKm = IIf(lblstartkm.Text = "N/A", 0, lblstartkm.Text)
                            HrStop.GetStopEntryDetails(0)

                            HrStop.arrivaldate = Me.txtstartdate.Text.Replace("-", "/")
                            HrStop.arrivaltime = Me.txtstarttime.Text
                            HrStop.deptdate = Me.txtstopdate.Text
                            HrStop.depttime = Me.txtstoptime.Text

                            HrStop.Startdate = Me.txtstartdate.Text.Replace("-", "/")
                            HrStop.Starttime = Me.txtstarttime.Text
                            HrStop.Stopdate = Me.txtstopdate.Text
                            HrStop.Stoptime = Me.txtstoptime.Text

                            HrStop.km = "0"
                            HrStop.atmoff1 = Me.LblAtm1.Text
                            HrStop.atmoff2 = Me.LblAtm2.Text

                            HrStop.Branchid = Me.lblbranchid.Text
                            HrStop.VehicleType = Me.lblvehicletype.Text
                            HrStop.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                            HrStop.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                            HrStop.Stoptypeid = CType(e.Item.FindControl("LblStopTypeId"), Label).Text
                            HrStop.Check = "True"
                            HrStop.qty = 0
                            HrStop.pv = 0
                            HrStop.LibAmt = 0
                            HrStop.vehicleid = lblvehicleid.Text

                            If HrStop.groupid = 35 Then
                                HrStop.SetVisibleForRefuel(True)

                                HrStop.PaymentModeId = 0
                                HrStop.Branchid = lblbranchid.Text
                                HrStop.VendorId = 0



                                Dim obj1 As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
                                obj1.vehicleid = lblvehicleid.Text
                                Dim dsveh As DataSet = obj1.GetFuelDataByVehicle()
                                If dsveh.Tables(0).Rows.Count > 0 Then
                                    HrStop.FuelTypeId = dsveh.Tables(0).Rows(0)("fuelid").ToString()
                                    HrStop.FuelUnitId = dsveh.Tables(0).Rows(0)("unitid").ToString()
                                End If
                                HrStop.FuelAmt = "0"
                                HrStop.FuelRate = "1"
                                HrStop.FuelQty = "1"
                                HrStop.CouponNo = ""
                                ' CIT.FuelTypeId = 0
                                HrStop.FuelSubTypeId = 0
                                ' CIT.FuelUnitId = 0
                                HrStop.GetFuelRate(lblbranchid.Text, lblStartTime.Text, HrStop.FuelSubTypeId)
                            Else
                                HrStop.SetVisibleForRefuel(False)
                            End If

                        End If


                        If e.Item.ItemType = ListItemType.AlternatingItem Then
                            HrStop.isupdate = "F"
                            HrStop.atmnumber = CType(e.Item.FindControl("Atmnumber"), Label).Text
                            HrStop.sitename = CType(e.Item.FindControl("AtmSite"), Label).Text
                            HrStop.groupid = CType(e.Item.FindControl("LblServiceGroupId"), Label).Text
                            HrStop.locktypeid = CType(e.Item.FindControl("Lbllocktypeid"), Label).Text
                            HrStop.atmid = CType(e.Item.FindControl("LblDBAtmStopID"), Label).Text

                            HrStop.dailyrunid = lblDailyrunid.Text
                            HrStop.routeDep = lblStartTime.Text
                            HrStop.RouteKm = IIf(lblstartkm.Text = "N/A", 0, lblstartkm.Text)
                            HrStop.GetStopEntryDetails(0)

                            HrStop.arrivaldate = Me.txtstartdate.Text.Replace("-", "/")
                            HrStop.arrivaltime = Me.txtstarttime.Text
                            HrStop.deptdate = Me.txtstopdate.Text.Replace("-", "/")
                            HrStop.depttime = Me.txtstoptime.Text

                            HrStop.Startdate = Me.txtstartdate.Text
                            HrStop.Starttime = Me.txtstarttime.Text
                            HrStop.Stopdate = Me.txtstopdate.Text
                            HrStop.Stoptime = Me.txtstoptime.Text

                            HrStop.km = "0"
                            HrStop.atmoff1 = Me.LblAtm1.Text
                            HrStop.atmoff2 = Me.LblAtm2.Text
                            HrStop.Branchid = Me.lblbranchid.Text
                            HrStop.VehicleType = Me.lblvehicletype.Text
                            HrStop.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                            HrStop.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                            HrStop.Stoptypeid = CType(e.Item.FindControl("LblStopTypeId"), Label).Text
                            HrStop.Check = "True"
                            HrStop.qty = 0
                            HrStop.pv = 0
                            HrStop.LibAmt = 0
                            HrStop.vehicleid = lblvehicleid.Text
                            If HrStop.groupid = 35 Then
                                HrStop.SetVisibleForRefuel(True)

                                HrStop.PaymentModeId = 0
                                HrStop.Branchid = lblbranchid.Text
                                HrStop.VendorId = 0

                                Dim obj1 As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
                                obj1.vehicleid = lblvehicleid.Text
                                Dim dsveh As DataSet = obj1.GetFuelDataByVehicle()
                                If dsveh.Tables(0).Rows.Count > 0 Then
                                    HrStop.FuelTypeId = dsveh.Tables(0).Rows(0)("fuelid").ToString()
                                    HrStop.FuelUnitId = dsveh.Tables(0).Rows(0)("unitid").ToString()
                                End If
                                HrStop.FuelAmt = "0"
                                HrStop.FuelRate = "1"
                                HrStop.FuelQty = "1"
                                HrStop.CouponNo = ""
                                ' CIT.FuelTypeId = 0
                                HrStop.FuelSubTypeId = 0
                                ' CIT.FuelUnitId = 0
                                HrStop.GetFuelRate(lblbranchid.Text, lblStartTime.Text, HrStop.FuelSubTypeId)
                            Else
                                HrStop.SetVisibleForRefuel(False)
                            End If

                        End If




                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        Private Sub HrStop_BindDataAtm() Handles HrStop.BindDataAtm
            'BindRouteSheet(Nothing)
            BindRouteSheet(Request.QueryString("id"))
        End Sub

        Private Sub Burial_BindDataAtm() Handles Burial.BindDataAtm
            'BindRouteSheet(Nothing)
            BindRouteSheet(Request.QueryString("id"))
        End Sub


        Private Sub ATM_BindDataAtm() Handles ATM.BindDataAtm
            'BindRouteSheet(Nothing)
            BindRouteSheet(Request.QueryString("id"))
        End Sub

        Private Sub BNA_BindDataAtm() Handles BNA.BindDataAtm
            'BindRouteSheet(Nothing)
            BindRouteSheet(Request.QueryString("id"))
        End Sub

        Private Sub CRM_BindDataAtm() Handles CRM.BindDataAtm
            'BindRouteSheet(Nothing)
            BindRouteSheet(Request.QueryString("id"))
        End Sub
        Private Sub IAC_BindDataAtm() Handles IAC.BindDataAtm
            BindRouteSheet(Request.QueryString("id"))
        End Sub
        Private Function CheckCbrType(dailyrunatmid As Integer) As String
            Dim o As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim CbrType As String = Nothing
            Dim sdr As SqlDataReader
            o.dailyrunatmid = dailyrunatmid
            sdr = o.CheckCbrType()
            If sdr.HasRows Then
                While sdr.Read
                    CbrType = sdr.GetString(0)
                End While
            End If
            o.Dispose()
            sdr = Nothing
            Return CbrType
        End Function
        Private Function CheckentryType(dailyrunatmid As Integer) As String
            Dim o As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim CdpType As String
            Dim sdr As SqlDataReader
            o.dailyrunatmid = dailyrunatmid
            sdr = o.CheckCDPType()
            If sdr.HasRows Then
                While sdr.Read
                    CdpType = sdr.GetValue(0)
                End While
            End If
            o.Dispose()
            sdr = Nothing
            Return CdpType
        End Function
        Protected Sub RptAtms_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.RepeaterCommandEventArgs) Handles RptAtms.ItemCommand

            Dim str, str1 As Date


            Try
                Dim val, otcval As String
                'val = CType(e.Item.FindControl("lblisamtrequired"), Label).Text
                If e.CommandName = "Edit" Then

                    Dim StopTypeId As Integer
                    Dim operatorType As String
                    Dim cdptype As String
                    StopTypeId = CType(e.Item.FindControl("LblStoptypeid"), Label).Text
                    operatorType = CType(e.Item.FindControl("lbloperator"), Label).Text

                    If StopTypeId = 1 Then ' ATM
                        ATM.Visible = True
                        HrStop.Visible = False
                        IAC.Visible = False
                        IACPickup.Visible = False
                        BNA.Visible = False
                        Burial.Visible = False


                        If e.Item.ItemType = ListItemType.Item Then

                            ATM.isupdate = "T"
                            ATM.dailyrunatmid = CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text

                            ATM.dailyrunid = lblDailyrunid.Text
                            ATM.routeDep = lblStartTime.Text
                            ATM.RouteKm = lblstartkm.Text
                            ATM.GetStopEntryDetails(1)

                            ATM.cbrType = CheckCbrType(CType(e.Item.FindControl("lbldailyrunatmid"), Label).Text)
                            ATM.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                            ATM.sitename = CType(e.Item.FindControl("Lblatmsite"), Label).Text
                            'ATM.groupid = CType(e.Item.FindControl("lblgroupid"), Label).Text
                            ATM.serviceid = CType(e.Item.FindControl("lblserid"), Label).Text

                            str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                            ATM.arrivaltime = GetTime(str)
                            ATM.arrivaldate = GetDate(str)
                            str1 = CType(e.Item.FindControl("lblDeptTime"), Label).Text
                            ATM.deptdate = GetDate(str1)
                            ATM.depttime = GetTime(str1)

                            ATM.Startdate = Me.txtstartdate.Text
                            ATM.Starttime = Me.txtstarttime.Text
                            ATM.Stopdate = Me.txtstopdate.Text
                            ATM.Stoptime = Me.txtstoptime.Text

                            ATM.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                            ATM.atmoff1 = CType(e.Item.FindControl("lblatmoffid"), Label).Text
                            ATM.atmoff2 = CType(e.Item.FindControl("Lblatmofficer2id"), Label).Text
                            ATM.Branchid = Me.lblbranchid.Text
                            ATM.VehicleType = Me.lblvehicletype.Text
                            ATM.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                            ATM.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                            ATM.locktypeid = CType(e.Item.FindControl("lblu"), Label).Text
                            ATM.LibAmt = CType(e.Item.FindControl("lbldramtWithLacs"), Label).Text
                            ATM.RepAmt = CType(e.Item.FindControl("lblRepAmtWithLacs"), Label).Text
                            ATM.SwpAmt = CType(e.Item.FindControl("lblSwpAmtWithLacs"), Label).Text

                            ATM.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked


                        End If

                        If e.Item.ItemType = ListItemType.AlternatingItem Then

                            ATM.isupdate = "T"
                            ATM.dailyrunatmid = CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text

                            ATM.dailyrunid = lblDailyrunid.Text
                            ATM.routeDep = lblStartTime.Text
                            ATM.RouteKm = lblstartkm.Text
                            ATM.GetStopEntryDetails(1)

                            ATM.cbrType = CheckCbrType(CType(e.Item.FindControl("lbldailyrunatmid"), Label).Text)
                            ATM.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                            ATM.sitename = CType(e.Item.FindControl("Lblatmsite"), Label).Text
                            ATM.serviceid = CType(e.Item.FindControl("lblserid"), Label).Text

                            str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                            ATM.arrivaltime = GetTime(str)
                            ATM.arrivaldate = GetDate(str)
                            str1 = CType(e.Item.FindControl("lblDeptTime"), Label).Text
                            ATM.deptdate = GetDate(str1)
                            ATM.depttime = GetTime(str1)

                            ATM.Startdate = Me.txtstartdate.Text
                            ATM.Starttime = Me.txtstarttime.Text
                            ATM.Stopdate = Me.txtstopdate.Text
                            ATM.Stoptime = Me.txtstoptime.Text

                            ATM.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                            ATM.atmoff1 = CType(e.Item.FindControl("lblatmoffid"), Label).Text
                            ATM.atmoff2 = CType(e.Item.FindControl("Lblatmofficer2id"), Label).Text
                            ATM.Branchid = Me.lblbranchid.Text
                            ATM.VehicleType = Me.lblvehicletype.Text
                            ATM.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                            ATM.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                            ATM.locktypeid = CType(e.Item.FindControl("lblu"), Label).Text
                            ATM.LibAmt = CType(e.Item.FindControl("lbldramtWithLacs"), Label).Text
                            ATM.RepAmt = CType(e.Item.FindControl("lblRepAmtWithLacs"), Label).Text
                            ATM.SwpAmt = CType(e.Item.FindControl("lblSwpAmtWithLacs"), Label).Text

                            ATM.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked

                        End If
                        'kiran chede on 13/07/2016
                        'For CRM
                    ElseIf StopTypeId = 6 Then
                        ATM.Visible = False
                        HrStop.Visible = False
                        IAC.Visible = False
                        IACPickup.Visible = False
                        BNA.Visible = False
                        Burial.Visible = False
                        CRM.Visible = True

                        If e.Item.ItemType = ListItemType.Item Then

                            CRM.isupdate = "T"
                            CRM.dailyrunatmid = CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text

                            CRM.dailyrunid = lblDailyrunid.Text
                            CRM.routeDep = lblStartTime.Text
                            CRM.RouteKm = lblstartkm.Text
                            CRM.GetStopEntryDetails(1)

                            CRM.cbrType = CheckCbrType(CType(e.Item.FindControl("lbldailyrunatmid"), Label).Text)
                            CRM.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                            CRM.sitename = CType(e.Item.FindControl("Lblatmsite"), Label).Text
                            'ATM.groupid = CType(e.Item.FindControl("lblgroupid"), Label).Text
                            CRM.serviceid = CType(e.Item.FindControl("lblserid"), Label).Text

                            str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                            CRM.arrivaltime = GetTime(str)
                            CRM.arrivaldate = GetDate(str)
                            str1 = CType(e.Item.FindControl("lblDeptTime"), Label).Text
                            CRM.deptdate = GetDate(str1)
                            CRM.depttime = GetTime(str1)

                            CRM.Startdate = Me.txtstartdate.Text
                            CRM.Starttime = Me.txtstarttime.Text
                            CRM.Stopdate = Me.txtstopdate.Text
                            CRM.Stoptime = Me.txtstoptime.Text

                            CRM.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                            CRM.atmoff1 = CType(e.Item.FindControl("lblatmoffid"), Label).Text
                            CRM.atmoff2 = CType(e.Item.FindControl("Lblatmofficer2id"), Label).Text
                            CRM.Branchid = Me.lblbranchid.Text
                            CRM.VehicleType = Me.lblvehicletype.Text
                            CRM.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                            CRM.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                            CRM.locktypeid = CType(e.Item.FindControl("lblu"), Label).Text
                            CRM.LibAmt = CType(e.Item.FindControl("lbldramtWithLacs"), Label).Text
                            CRM.RepAmt = CType(e.Item.FindControl("lblRepAmtWithLacs"), Label).Text
                            CRM.SwpAmt = CType(e.Item.FindControl("lblSwpAmtWithLacs"), Label).Text

                            CRM.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked


                        End If

                        If e.Item.ItemType = ListItemType.AlternatingItem Then

                            CRM.isupdate = "T"
                            CRM.dailyrunatmid = CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text

                            CRM.dailyrunid = lblDailyrunid.Text
                            CRM.routeDep = lblStartTime.Text
                            CRM.RouteKm = lblstartkm.Text
                            CRM.GetStopEntryDetails(1)

                            CRM.cbrType = CheckCbrType(CType(e.Item.FindControl("lbldailyrunatmid"), Label).Text)
                            CRM.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                            CRM.sitename = CType(e.Item.FindControl("Lblatmsite"), Label).Text
                            CRM.serviceid = CType(e.Item.FindControl("lblserid"), Label).Text

                            str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                            CRM.arrivaltime = GetTime(str)
                            CRM.arrivaldate = GetDate(str)
                            str1 = CType(e.Item.FindControl("lblDeptTime"), Label).Text
                            CRM.deptdate = GetDate(str1)
                            CRM.depttime = GetTime(str1)

                            CRM.Startdate = Me.txtstartdate.Text
                            CRM.Starttime = Me.txtstarttime.Text
                            CRM.Stopdate = Me.txtstopdate.Text
                            CRM.Stoptime = Me.txtstoptime.Text

                            CRM.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                            CRM.atmoff1 = CType(e.Item.FindControl("lblatmoffid"), Label).Text
                            CRM.atmoff2 = CType(e.Item.FindControl("Lblatmofficer2id"), Label).Text
                            CRM.Branchid = Me.lblbranchid.Text
                            CRM.VehicleType = Me.lblvehicletype.Text
                            CRM.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                            CRM.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                            CRM.locktypeid = CType(e.Item.FindControl("lblu"), Label).Text
                            CRM.LibAmt = CType(e.Item.FindControl("lbldramtWithLacs"), Label).Text
                            CRM.RepAmt = CType(e.Item.FindControl("lblRepAmtWithLacs"), Label).Text
                            CRM.SwpAmt = CType(e.Item.FindControl("lblSwpAmtWithLacs"), Label).Text

                            CRM.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked

                        End If
                    ElseIf StopTypeId = 5 Then
                        ATM.Visible = False
                        HrStop.Visible = False
                        IAC.Visible = False
                        IACPickup.Visible = False
                        BNA.Visible = True
                        Burial.Visible = False


                        If e.Item.ItemType = ListItemType.Item Then

                            BNA.isupdate = "T"
                            BNA.dailyrunatmid = CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text

                            BNA.dailyrunid = lblDailyrunid.Text
                            BNA.routeDep = lblStartTime.Text
                            BNA.RouteKm = lblstartkm.Text
                            BNA.GetStopEntryDetails(1)

                            BNA.cbrType = CheckCbrType(CType(e.Item.FindControl("lbldailyrunatmid"), Label).Text)
                            BNA.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                            BNA.sitename = CType(e.Item.FindControl("Lblatmsite"), Label).Text
                            'ATM.groupid = CType(e.Item.FindControl("lblgroupid"), Label).Text
                            BNA.serviceid = CType(e.Item.FindControl("lblserid"), Label).Text

                            str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                            BNA.arrivaltime = GetTime(str)
                            BNA.arrivaldate = GetDate(str)
                            str1 = CType(e.Item.FindControl("lblDeptTime"), Label).Text
                            BNA.deptdate = GetDate(str1)
                            BNA.depttime = GetTime(str1)

                            BNA.Startdate = Me.txtstartdate.Text
                            BNA.Starttime = Me.txtstarttime.Text
                            BNA.Stopdate = Me.txtstopdate.Text
                            BNA.Stoptime = Me.txtstoptime.Text

                            BNA.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                            BNA.atmoff1 = CType(e.Item.FindControl("lblatmoffid"), Label).Text
                            BNA.atmoff2 = CType(e.Item.FindControl("Lblatmofficer2id"), Label).Text
                            BNA.Branchid = Me.lblbranchid.Text
                            BNA.VehicleType = Me.lblvehicletype.Text
                            BNA.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                            BNA.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                            BNA.locktypeid = CType(e.Item.FindControl("lblu"), Label).Text
                            BNA.LibAmt = CType(e.Item.FindControl("lbldramtWithLacs"), Label).Text
                            'BNA.RepAmt = CType(e.Item.FindControl("lblRepAmtWithLacs"), Label).Text
                            BNA.SwpAmt = CType(e.Item.FindControl("lblSwpAmtWithLacs"), Label).Text

                            BNA.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked


                        End If

                        If e.Item.ItemType = ListItemType.AlternatingItem Then

                            BNA.isupdate = "T"
                            BNA.dailyrunatmid = CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text

                            BNA.dailyrunid = lblDailyrunid.Text
                            BNA.routeDep = lblStartTime.Text
                            BNA.RouteKm = lblstartkm.Text
                            BNA.GetStopEntryDetails(1)

                            BNA.cbrType = CheckCbrType(CType(e.Item.FindControl("lbldailyrunatmid"), Label).Text)
                            BNA.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                            BNA.sitename = CType(e.Item.FindControl("Lblatmsite"), Label).Text
                            BNA.serviceid = CType(e.Item.FindControl("lblserid"), Label).Text

                            str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                            BNA.arrivaltime = GetTime(str)
                            BNA.arrivaldate = GetDate(str)
                            str1 = CType(e.Item.FindControl("lblDeptTime"), Label).Text
                            BNA.deptdate = GetDate(str1)
                            BNA.depttime = GetTime(str1)

                            BNA.Startdate = Me.txtstartdate.Text
                            BNA.Starttime = Me.txtstarttime.Text
                            BNA.Stopdate = Me.txtstopdate.Text
                            BNA.Stoptime = Me.txtstoptime.Text

                            BNA.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                            BNA.atmoff1 = CType(e.Item.FindControl("lblatmoffid"), Label).Text
                            BNA.atmoff2 = CType(e.Item.FindControl("Lblatmofficer2id"), Label).Text
                            BNA.Branchid = Me.lblbranchid.Text
                            BNA.VehicleType = Me.lblvehicletype.Text
                            BNA.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                            BNA.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                            BNA.locktypeid = CType(e.Item.FindControl("lblu"), Label).Text
                            BNA.LibAmt = CType(e.Item.FindControl("lbldramtWithLacs"), Label).Text
                            ' BNA.RepAmt = CType(e.Item.FindControl("lblRepAmtWithLacs"), Label).Text
                            BNA.SwpAmt = CType(e.Item.FindControl("lblSwpAmtWithLacs"), Label).Text

                            BNA.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked

                        End If





                    ElseIf StopTypeId = 2 Or StopTypeId = 3 Then ' STOP 
                        ATM.Visible = False
                        HrStop.Visible = True

                        IAC.Visible = False
                        IACPickup.Visible = False
                        BNA.Visible = False
                        Burial.Visible = False

                        If e.Item.ItemType = ListItemType.Item Then

                            If CType(e.Item.FindControl("lblserid"), Label).Text = "35" Then

                                HrStop.vehicleid = lblvehicleid.Text
                                HrStop.isupdate = "T"
                                str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                                HrStop.arrivaltime = GetTime(str)
                                HrStop.arrivaldate = GetDate(str)
                                str1 = CType(e.Item.FindControl("lblDeptTime"), Label).Text
                                HrStop.deptdate = GetDate(str1)
                                HrStop.depttime = GetTime(str1)
                                HrStop.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                                HrStop.PaymentModeId = CType(e.Item.FindControl("lblpaymentmodeid"), Label).Text

                                HrStop.dailyrunatmid = CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text
                                HrStop.dailyrunid = lblDailyrunid.Text

                                cdptype = CheckentryType(CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text)
                                HrStop.CdpType = cdptype
                                HrStop.sitename = CType(e.Item.FindControl("Lblatmsite"), Label).Text
                                HrStop.groupid = CType(e.Item.FindControl("lblserid"), Label).Text

                                HrStop.locktypeid = CType(e.Item.FindControl("lblu"), Label).Text



                                HrStop.Startdate = Me.txtstartdate.Text
                                HrStop.Starttime = Me.txtstarttime.Text
                                HrStop.Stopdate = Me.txtstopdate.Text
                                HrStop.Stoptime = Me.txtstoptime.Text

                                'Dim lblupamt As Label = CType(HrStop.FindControl("lblioclamt"), Label)

                                'lblupamt.Text = (Getstramout(lblvehicleid.Text, Me.txtstartdate.Text))


                                HrStop.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                                HrStop.atmoff1 = CType(e.Item.FindControl("lblatmoffid"), Label).Text
                                HrStop.atmoff2 = CType(e.Item.FindControl("Lblatmofficer2id"), Label).Text
                                HrStop.Branchid = Me.lblbranchid.Text
                                HrStop.VehicleType = Me.lblvehicletype.Text
                                HrStop.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                                HrStop.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                                HrStop.LibAmt = CType(e.Item.FindControl("lbldramtWithLacs"), Label).Text



                                HrStop.routeDep = lblStartTime.Text
                                HrStop.RouteKm = lblstartkm.Text
                                HrStop.GetStopEntryDetails(1)

                                HrStop.comodityid = CType(e.Item.FindControl("lblcomodity"), Label).Text
                                HrStop.pv = CType(e.Item.FindControl("lblpvalueWithLacs"), Label).Text
                                HrStop.qty = CType(e.Item.FindControl("lblqty"), Label).Text
                                HrStop.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked
                                HrStop.Stoptypeid = CType(e.Item.FindControl("LblStoptypeid"), Label).Text



                                Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun

                                Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
                                obj.WhereClause = " where dailyrunid='" & HrStop.dailyrunid & "'"
                                itm = obj.GetDailyRun(False)
                                HrStop.Branchid = itm(0).branchid


                                HrStop.VendorId = CType(e.Item.FindControl("lblvendorid"), Label).Text
                                HrStop.CouponNo = CType(e.Item.FindControl("lblcouponno"), Label).Text
                                HrStop.FuelTypeId = CType(e.Item.FindControl("lblfueltypeid"), Label).Text
                                HrStop.FuelSubTypeId = CType(e.Item.FindControl("lblfuelsubtypeid"), Label).Text
                                HrStop.FuelUnitId = CType(e.Item.FindControl("lblfuelunitid"), Label).Text
                                HrStop.FuelRate = CType(e.Item.FindControl("lblfuelrate"), Label).Text

                                HrStop.FuelQty = CType(e.Item.FindControl("lblqty"), Label).Text
                                HrStop.FuelAmt = CType(e.Item.FindControl("lblparcelvalue"), Label).Text

                                HrStop.GetFuelRate(lblbranchid.Text, lblStartTime.Text, HrStop.FuelSubTypeId)
                                HrStop.SetVisibleForRefuel(True)

                            Else
                                HrStop.vehicleid = lblvehicleid.Text
                                ViewState("isupdate") = "T"
                                HrStop.isupdate = "T"
                                HrStop.dailyrunatmid = CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text
                                HrStop.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text

                                HrStop.SetVisibleForRefuel(False)
                                cdptype = CheckentryType(CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text)
                                HrStop.CdpType = cdptype
                                HrStop.sitename = CType(e.Item.FindControl("Lblatmsite"), Label).Text
                                HrStop.groupid = CType(e.Item.FindControl("lblserid"), Label).Text

                                HrStop.locktypeid = CType(e.Item.FindControl("lblu"), Label).Text

                                str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                                HrStop.arrivaltime = GetTime(str)
                                HrStop.arrivaldate = GetDate(str)
                                str1 = CType(e.Item.FindControl("lblDeptTime"), Label).Text
                                HrStop.deptdate = GetDate(str1)
                                HrStop.depttime = GetTime(str1)

                                HrStop.Startdate = Me.txtstartdate.Text
                                HrStop.Starttime = Me.txtstarttime.Text
                                HrStop.Stopdate = Me.txtstopdate.Text
                                HrStop.Stoptime = Me.txtstoptime.Text

                                HrStop.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                                HrStop.atmoff1 = CType(e.Item.FindControl("lblatmoffid"), Label).Text
                                HrStop.atmoff2 = CType(e.Item.FindControl("Lblatmofficer2id"), Label).Text
                                HrStop.Branchid = Me.lblbranchid.Text
                                HrStop.VehicleType = Me.lblvehicletype.Text
                                HrStop.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                                HrStop.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                                HrStop.LibAmt = CType(e.Item.FindControl("lbldramtWithLacs"), Label).Text


                                HrStop.dailyrunid = lblDailyrunid.Text
                                HrStop.routeDep = lblStartTime.Text
                                HrStop.RouteKm = lblstartkm.Text
                                HrStop.GetStopEntryDetails(1)

                                HrStop.comodityid = CType(e.Item.FindControl("lblcomodity"), Label).Text
                                HrStop.pv = CType(e.Item.FindControl("lblpvalueWithLacs"), Label).Text
                                HrStop.qty = CType(e.Item.FindControl("lblqty"), Label).Text
                                HrStop.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked
                                HrStop.Stoptypeid = CType(e.Item.FindControl("LblStoptypeid"), Label).Text


                            End If




                        End If


                        If e.Item.ItemType = ListItemType.AlternatingItem Then

                            If CType(e.Item.FindControl("lblserid"), Label).Text = 35 Then
                                HrStop.vehicleid = lblvehicleid.Text
                                str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                                HrStop.arrivaltime = GetTime(str)
                                HrStop.arrivaldate = GetDate(str)
                                str1 = CType(e.Item.FindControl("lblDeptTime"), Label).Text
                                HrStop.deptdate = GetDate(str1)
                                HrStop.depttime = GetTime(str1)
                                HrStop.PaymentModeId = CType(e.Item.FindControl("lblpaymentmodeid"), Label).Text


                                HrStop.isupdate = "T"
                                HrStop.dailyrunatmid = CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text

                                cdptype = CheckentryType(CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text)
                                HrStop.CdpType = cdptype
                                HrStop.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                                HrStop.sitename = CType(e.Item.FindControl("Lblatmsite"), Label).Text
                                HrStop.groupid = CType(e.Item.FindControl("lblserid"), Label).Text

                                HrStop.locktypeid = CType(e.Item.FindControl("lblu"), Label).Text



                                HrStop.Startdate = Me.txtstartdate.Text
                                HrStop.Starttime = Me.txtstarttime.Text
                                HrStop.Stopdate = Me.txtstopdate.Text
                                HrStop.Stoptime = Me.txtstoptime.Text

                                HrStop.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                                HrStop.atmoff1 = CType(e.Item.FindControl("lblatmoffid"), Label).Text
                                HrStop.atmoff2 = CType(e.Item.FindControl("Lblatmofficer2id"), Label).Text
                                HrStop.Branchid = Me.lblbranchid.Text
                                HrStop.VehicleType = Me.lblvehicletype.Text
                                HrStop.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                                HrStop.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                                HrStop.LibAmt = CType(e.Item.FindControl("lbldramt"), Label).Text

                                'Dim lblupamt As Label = CType(HrStop.FindControl("lblioclamt"), Label)

                                'lblupamt.Text = (Getstramout(lblvehicleid.Text, Me.txtstartdate.Text))

                                HrStop.dailyrunid = lblDailyrunid.Text
                                HrStop.routeDep = lblStartTime.Text
                                HrStop.RouteKm = lblstartkm.Text
                                HrStop.GetStopEntryDetails(1)

                                HrStop.comodityid = CType(e.Item.FindControl("lblcomodity"), Label).Text
                                HrStop.pv = CType(e.Item.FindControl("lblpvalueWithLacs"), Label).Text
                                HrStop.qty = CType(e.Item.FindControl("lblqty"), Label).Text
                                HrStop.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked
                                HrStop.Stoptypeid = CType(e.Item.FindControl("LblStoptypeid"), Label).Text


                                Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun

                                Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
                                obj.WhereClause = " where dailyrunid='" & HrStop.dailyrunid & "'"
                                itm = obj.GetDailyRun(False)
                                HrStop.Branchid = itm(0).branchid


                                HrStop.VendorId = CType(e.Item.FindControl("lblvendorid"), Label).Text
                                HrStop.CouponNo = CType(e.Item.FindControl("lblcouponno"), Label).Text
                                HrStop.FuelTypeId = CType(e.Item.FindControl("lblfueltypeid"), Label).Text
                                HrStop.FuelSubTypeId = CType(e.Item.FindControl("lblfuelsubtypeid"), Label).Text
                                HrStop.FuelUnitId = CType(e.Item.FindControl("lblfuelunitid"), Label).Text
                                HrStop.FuelRate = CType(e.Item.FindControl("lblfuelrate"), Label).Text

                                HrStop.FuelQty = CType(e.Item.FindControl("lblqty"), Label).Text
                                HrStop.FuelAmt = CType(e.Item.FindControl("lblparcelvalue"), Label).Text
                                HrStop.GetFuelRate(lblbranchid.Text, lblStartTime.Text, HrStop.FuelSubTypeId)
                                HrStop.SetVisibleForRefuel(True)
                            Else
                                HrStop.vehicleid = lblvehicleid.Text
                                HrStop.isupdate = "T"
                                HrStop.dailyrunatmid = CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text
                                HrStop.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                                HrStop.sitename = CType(e.Item.FindControl("Lblatmsite"), Label).Text
                                HrStop.groupid = CType(e.Item.FindControl("lblserid"), Label).Text

                                HrStop.SetVisibleForRefuel(False)
                                cdptype = CheckentryType(CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text)
                                HrStop.CdpType = cdptype
                                HrStop.locktypeid = CType(e.Item.FindControl("lblu"), Label).Text

                                str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                                HrStop.arrivaltime = GetTime(str)
                                HrStop.arrivaldate = GetDate(str)
                                str1 = CType(e.Item.FindControl("lblDeptTime"), Label).Text
                                HrStop.deptdate = GetDate(str1)
                                HrStop.depttime = GetTime(str1)

                                HrStop.Startdate = Me.txtstartdate.Text
                                HrStop.Starttime = Me.txtstarttime.Text
                                HrStop.Stopdate = Me.txtstopdate.Text
                                HrStop.Stoptime = Me.txtstoptime.Text

                                HrStop.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                                HrStop.atmoff1 = CType(e.Item.FindControl("lblatmoffid"), Label).Text
                                HrStop.atmoff2 = CType(e.Item.FindControl("Lblatmofficer2id"), Label).Text
                                HrStop.Branchid = Me.lblbranchid.Text
                                HrStop.VehicleType = Me.lblvehicletype.Text
                                HrStop.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                                HrStop.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                                HrStop.LibAmt = CType(e.Item.FindControl("lbldramt"), Label).Text


                                HrStop.dailyrunid = lblDailyrunid.Text
                                HrStop.routeDep = lblStartTime.Text
                                HrStop.RouteKm = lblstartkm.Text
                                HrStop.GetStopEntryDetails(1)

                                HrStop.comodityid = CType(e.Item.FindControl("lblcomodity"), Label).Text
                                HrStop.pv = CType(e.Item.FindControl("lblpvalueWithLacs"), Label).Text
                                HrStop.qty = CType(e.Item.FindControl("lblqty"), Label).Text
                                HrStop.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked
                                HrStop.Stoptypeid = CType(e.Item.FindControl("LblStoptypeid"), Label).Text

                            End If

                        End If


                        'Burial


                    ElseIf StopTypeId = 7 Then ' Burial 
                        ATM.Visible = False
                        HrStop.Visible = False

                        IAC.Visible = False
                        IACPickup.Visible = False
                        BNA.Visible = False
                        Burial.Visible = True



                        If e.Item.ItemType = ListItemType.Item Then

                            If CType(e.Item.FindControl("lblserid"), Label).Text = "35" Then

                                Burial.vehicleid = lblvehicleid.Text
                                Burial.isupdate = "T"
                                str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                                Burial.arrivaltime = GetTime(str)
                                Burial.arrivaldate = GetDate(str)
                                str1 = CType(e.Item.FindControl("lblDeptTime"), Label).Text
                                Burial.deptdate = GetDate(str1)
                                Burial.depttime = GetTime(str1)
                                Burial.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                                Burial.PaymentModeId = CType(e.Item.FindControl("lblpaymentmodeid"), Label).Text

                                Burial.dailyrunatmid = CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text
                                Burial.dailyrunid = lblDailyrunid.Text


                                cdptype = CheckentryType(CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text)
                                Burial.CdpType = cdptype
                                Burial.sitename = CType(e.Item.FindControl("Lblatmsite"), Label).Text
                                Burial.groupid = CType(e.Item.FindControl("lblserid"), Label).Text

                                Burial.locktypeid = CType(e.Item.FindControl("lblu"), Label).Text



                                Burial.Startdate = Me.txtstartdate.Text
                                Burial.Starttime = Me.txtstarttime.Text
                                Burial.Stopdate = Me.txtstopdate.Text
                                Burial.Stoptime = Me.txtstoptime.Text

                                'Dim lblupamt As Label = CType(HrStop.FindControl("lblioclamt"), Label)

                                'lblupamt.Text = (Getstramout(lblvehicleid.Text, Me.txtstartdate.Text))


                                Burial.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                                Burial.atmoff1 = CType(e.Item.FindControl("lblatmoffid"), Label).Text
                                Burial.atmoff2 = CType(e.Item.FindControl("Lblatmofficer2id"), Label).Text
                                Burial.Branchid = Me.lblbranchid.Text
                                Burial.VehicleType = Me.lblvehicletype.Text
                                Burial.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                                Burial.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                                Burial.LibAmt = CType(e.Item.FindControl("lbldramtWithLacs"), Label).Text



                                Burial.routeDep = lblStartTime.Text
                                Burial.RouteKm = lblstartkm.Text
                                Burial.GetStopEntryDetails(1)

                                Burial.comodityid = CType(e.Item.FindControl("lblcomodity"), Label).Text
                                Burial.pv = CType(e.Item.FindControl("lblpvalueWithLacs"), Label).Text
                                Burial.qty = CType(e.Item.FindControl("lblqty"), Label).Text
                                Burial.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked
                                Burial.Stoptypeid = CType(e.Item.FindControl("LblStoptypeid"), Label).Text



                                Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun

                                Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
                                obj.WhereClause = " where dailyrunid='" & Burial.dailyrunid & "'"
                                itm = obj.GetDailyRun(False)
                                Burial.Branchid = itm(0).branchid


                                Burial.VendorId = CType(e.Item.FindControl("lblvendorid"), Label).Text
                                Burial.CouponNo = CType(e.Item.FindControl("lblcouponno"), Label).Text
                                Burial.FuelTypeId = CType(e.Item.FindControl("lblfueltypeid"), Label).Text
                                Burial.FuelSubTypeId = CType(e.Item.FindControl("lblfuelsubtypeid"), Label).Text
                                Burial.FuelUnitId = CType(e.Item.FindControl("lblfuelunitid"), Label).Text
                                Burial.FuelRate = CType(e.Item.FindControl("lblfuelrate"), Label).Text

                                Burial.FuelQty = CType(e.Item.FindControl("lblqty"), Label).Text
                                Burial.FuelAmt = CType(e.Item.FindControl("lblparcelvalue"), Label).Text

                                Burial.GetFuelRate(lblbranchid.Text, lblStartTime.Text, Burial.FuelSubTypeId)
                                Burial.SetVisibleForRefuel(True)

                            Else
                                Burial.vehicleid = lblvehicleid.Text
                                ViewState("isupdate") = "T"
                                Burial.isupdate = "T"
                                Burial.dailyrunatmid = CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text
                                Burial.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text

                                Burial.SetVisibleForRefuel(False)

                                cdptype = CheckentryType(CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text)
                                Burial.CdpType = cdptype
                                Burial.sitename = CType(e.Item.FindControl("Lblatmsite"), Label).Text
                                Burial.groupid = CType(e.Item.FindControl("lblserid"), Label).Text

                                Burial.locktypeid = CType(e.Item.FindControl("lblu"), Label).Text

                                str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                                Burial.arrivaltime = GetTime(str)
                                Burial.arrivaldate = GetDate(str)
                                str1 = CType(e.Item.FindControl("lblDeptTime"), Label).Text
                                Burial.deptdate = GetDate(str1)
                                Burial.depttime = GetTime(str1)

                                Burial.Startdate = Me.txtstartdate.Text
                                Burial.Starttime = Me.txtstarttime.Text
                                Burial.Stopdate = Me.txtstopdate.Text
                                Burial.Stoptime = Me.txtstoptime.Text

                                Burial.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                                Burial.atmoff1 = CType(e.Item.FindControl("lblatmoffid"), Label).Text
                                Burial.atmoff2 = CType(e.Item.FindControl("Lblatmofficer2id"), Label).Text
                                Burial.Branchid = Me.lblbranchid.Text
                                Burial.VehicleType = Me.lblvehicletype.Text
                                Burial.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                                Burial.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                                Burial.LibAmt = CType(e.Item.FindControl("lbldramtWithLacs"), Label).Text


                                Burial.dailyrunid = lblDailyrunid.Text
                                Burial.routeDep = lblStartTime.Text
                                Burial.RouteKm = lblstartkm.Text
                                Burial.GetStopEntryDetails(1)

                                Burial.comodityid = CType(e.Item.FindControl("lblcomodity"), Label).Text
                                Burial.pv = CType(e.Item.FindControl("lblpvalueWithLacs"), Label).Text
                                Burial.qty = CType(e.Item.FindControl("lblqty"), Label).Text
                                Burial.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked
                                Burial.Stoptypeid = CType(e.Item.FindControl("LblStoptypeid"), Label).Text


                            End If




                        End If


                        If e.Item.ItemType = ListItemType.AlternatingItem Then

                            If CType(e.Item.FindControl("lblserid"), Label).Text = 35 Then
                                Burial.vehicleid = lblvehicleid.Text
                                str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                                Burial.arrivaltime = GetTime(str)
                                Burial.arrivaldate = GetDate(str)
                                str1 = CType(e.Item.FindControl("lblDeptTime"), Label).Text
                                Burial.deptdate = GetDate(str1)
                                Burial.depttime = GetTime(str1)
                                Burial.PaymentModeId = CType(e.Item.FindControl("lblpaymentmodeid"), Label).Text


                                Burial.isupdate = "T"
                                Burial.dailyrunatmid = CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text
                                cdptype = CheckentryType(CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text)
                                Burial.CdpType = cdptype
                                Burial.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                                Burial.sitename = CType(e.Item.FindControl("Lblatmsite"), Label).Text
                                Burial.groupid = CType(e.Item.FindControl("lblserid"), Label).Text

                                Burial.locktypeid = CType(e.Item.FindControl("lblu"), Label).Text



                                Burial.Startdate = Me.txtstartdate.Text
                                Burial.Starttime = Me.txtstarttime.Text
                                Burial.Stopdate = Me.txtstopdate.Text
                                Burial.Stoptime = Me.txtstoptime.Text

                                Burial.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                                Burial.atmoff1 = CType(e.Item.FindControl("lblatmoffid"), Label).Text
                                Burial.atmoff2 = CType(e.Item.FindControl("Lblatmofficer2id"), Label).Text
                                Burial.Branchid = Me.lblbranchid.Text
                                Burial.VehicleType = Me.lblvehicletype.Text
                                Burial.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                                Burial.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                                Burial.LibAmt = CType(e.Item.FindControl("lbldramt"), Label).Text

                                'Dim lblupamt As Label = CType(HrStop.FindControl("lblioclamt"), Label)

                                'lblupamt.Text = (Getstramout(lblvehicleid.Text, Me.txtstartdate.Text))

                                Burial.dailyrunid = lblDailyrunid.Text
                                Burial.routeDep = lblStartTime.Text
                                Burial.RouteKm = lblstartkm.Text
                                Burial.GetStopEntryDetails(1)

                                Burial.comodityid = CType(e.Item.FindControl("lblcomodity"), Label).Text
                                Burial.pv = CType(e.Item.FindControl("lblpvalueWithLacs"), Label).Text
                                Burial.qty = CType(e.Item.FindControl("lblqty"), Label).Text
                                Burial.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked
                                Burial.Stoptypeid = CType(e.Item.FindControl("LblStoptypeid"), Label).Text


                                Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun

                                Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
                                obj.WhereClause = " where dailyrunid='" & Burial.dailyrunid & "'"
                                itm = obj.GetDailyRun(False)
                                Burial.Branchid = itm(0).branchid


                                Burial.VendorId = CType(e.Item.FindControl("lblvendorid"), Label).Text
                                Burial.CouponNo = CType(e.Item.FindControl("lblcouponno"), Label).Text
                                Burial.FuelTypeId = CType(e.Item.FindControl("lblfueltypeid"), Label).Text
                                Burial.FuelSubTypeId = CType(e.Item.FindControl("lblfuelsubtypeid"), Label).Text
                                Burial.FuelUnitId = CType(e.Item.FindControl("lblfuelunitid"), Label).Text
                                Burial.FuelRate = CType(e.Item.FindControl("lblfuelrate"), Label).Text

                                Burial.FuelQty = CType(e.Item.FindControl("lblqty"), Label).Text
                                Burial.FuelAmt = CType(e.Item.FindControl("lblparcelvalue"), Label).Text
                                Burial.GetFuelRate(lblbranchid.Text, lblStartTime.Text, Burial.FuelSubTypeId)
                                Burial.SetVisibleForRefuel(True)
                            Else
                                Burial.vehicleid = lblvehicleid.Text
                                Burial.isupdate = "T"
                                Burial.dailyrunatmid = CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text
                                cdptype = CheckentryType(CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text)
                                Burial.CdpType = cdptype
                                Burial.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                                Burial.sitename = CType(e.Item.FindControl("Lblatmsite"), Label).Text
                                Burial.groupid = CType(e.Item.FindControl("lblserid"), Label).Text

                                Burial.SetVisibleForRefuel(False)

                                Burial.locktypeid = CType(e.Item.FindControl("lblu"), Label).Text

                                str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                                Burial.arrivaltime = GetTime(str)
                                Burial.arrivaldate = GetDate(str)
                                str1 = CType(e.Item.FindControl("lblDeptTime"), Label).Text
                                Burial.deptdate = GetDate(str1)
                                Burial.depttime = GetTime(str1)

                                Burial.Startdate = Me.txtstartdate.Text
                                Burial.Starttime = Me.txtstarttime.Text
                                Burial.Stopdate = Me.txtstopdate.Text
                                Burial.Stoptime = Me.txtstoptime.Text

                                Burial.km = CType(e.Item.FindControl("lblkilom"), Label).Text
                                Burial.atmoff1 = CType(e.Item.FindControl("lblatmoffid"), Label).Text
                                Burial.atmoff2 = CType(e.Item.FindControl("Lblatmofficer2id"), Label).Text
                                Burial.Branchid = Me.lblbranchid.Text
                                Burial.VehicleType = Me.lblvehicletype.Text
                                Burial.startkm = IIf(Me.lblstartkm.Text = "N/A", 0, Me.lblstartkm.Text)
                                Burial.stopkm = IIf(Me.lblstopkm.Text = "N/A", 0, Me.lblstopkm.Text)

                                Burial.LibAmt = CType(e.Item.FindControl("lbldramt"), Label).Text


                                Burial.dailyrunid = lblDailyrunid.Text
                                Burial.routeDep = lblStartTime.Text
                                Burial.RouteKm = lblstartkm.Text
                                Burial.GetStopEntryDetails(1)

                                Burial.comodityid = CType(e.Item.FindControl("lblcomodity"), Label).Text
                                Burial.pv = CType(e.Item.FindControl("lblpvalueWithLacs"), Label).Text
                                Burial.qty = CType(e.Item.FindControl("lblqty"), Label).Text
                                Burial.counted = CType(e.Item.FindControl("cbcounted"), CheckBox).Checked
                                Burial.Stoptypeid = CType(e.Item.FindControl("LblStoptypeid"), Label).Text

                            End If

                        End If








                    ElseIf StopTypeId = 4 And operatorType = True Then
                        ATM.Visible = False
                        HrStop.Visible = False
                        IAC.Visible = True
                        IACPickup.Visible = False
                        BNA.Visible = False
                        Burial.Visible = False

                        If e.Item.ItemType = ListItemType.Item Then
                            IAC.Visible = True
                            IAC.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text



                            str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                            IAC.arrivaltime = GetTime(str)
                            IAC.arrivaldate = GetDate(str)
                            str1 = CType(e.Item.FindControl("lblDeptTime"), Label).Text
                            IAC.deptdate = GetDate(str1)
                            IAC.depttime = GetTime(str1)

                            IAC.RunDate = CType(Page.FindControl("lblrundate"), Label).Text
                            IAC.km = ""
                            IAC.pieces = ""
                            IAC.DomesticAWB = ""
                            IAC.qty = ""
                            IAC.Parcelval = ""
                            IAC.Pagename = "hr"

                            IAC.atmoff1 = CType(e.Item.FindControl("lblatmoffid"), Label).Text
                            IAC.atmoff2 = CType(e.Item.FindControl("Lblatmofficer2id"), Label).Text
                            IAC.shipmentTypeId = CType(e.Item.FindControl("lblshipmenttypeid"), Label).Text
                            IAC.comodityid = CType(e.Item.FindControl("lblcomodityid"), Label).Text
                            IAC.Branchid = Me.lblbranchid.Text
                            IAC.billtocustomer = CType(e.Item.FindControl("lblbilltocustomer"), Label).Text
                            IAC.groupid = CType(e.Item.FindControl("lblserid"), Label).Text
                            IAC.VehicleTypeId = Me.lblvehicletype.Text 'CType(e.Item.FindControl("lblvehicletypeid"), Label).Text
                            IAC.dailyrunid = Request.QueryString("id") ' CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text


                            IAC.dailyrunatmid = CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text

                            IAC.dailyrunid = lblDailyrunid.Text
                            IAC.routeDep = lblStartTime.Text
                            IAC.RouteKm = lblstartkm.Text
                            IAC.GetStopEntryDetails(1)

                            IAC.GetIACStopData()

                            If val = "False" Then
                                IAC.SetRequiredfield(False)
                            Else
                                IAC.SetRequiredfield(True)
                            End If

                            IAC.isupdate = "T"
                            IAC.service = "You are Updating  IAC Stop Information"


                        End If


                        If e.Item.ItemType = ListItemType.AlternatingItem Then
                            IAC.Visible = True
                            IAC.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                            str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                            IAC.arrivaltime = GetTime(str)
                            IAC.arrivaldate = GetDate(str)
                            str1 = CType(e.Item.FindControl("lblDeptTime"), Label).Text
                            IAC.deptdate = GetDate(str1)
                            IAC.depttime = GetTime(str1)

                            IAC.RunDate = CType(Page.FindControl("lblrundate"), Label).Text
                            IAC.km = ""
                            IAC.pieces = ""
                            IAC.DomesticAWB = ""
                            IAC.qty = ""
                            IAC.Parcelval = ""
                            IAC.Pagename = "hr"

                            IAC.atmoff1 = CType(e.Item.FindControl("lblatmoffid"), Label).Text
                            IAC.atmoff2 = CType(e.Item.FindControl("Lblatmofficer2id"), Label).Text
                            IAC.Branchid = Me.lblbranchid.Text
                            IAC.billtocustomer = CType(e.Item.FindControl("lblbilltocustomer"), Label).Text
                            IAC.groupid = CType(e.Item.FindControl("lblserid"), Label).Text
                            IAC.shipmentTypeId = CType(e.Item.FindControl("lblshipmenttypeid"), Label).Text
                            IAC.comodityid = CType(e.Item.FindControl("lblcomodityid"), Label).Text
                            IAC.VehicleTypeId = Me.lblvehicletype.Text 'CType(e.Item.FindControl("lblvehicletypeid"), Label).Text
                            IAC.dailyrunid = Request.QueryString("id") ' CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text

                            IAC.dailyrunatmid = CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text

                            IAC.dailyrunid = lblDailyrunid.Text
                            IAC.routeDep = lblStartTime.Text
                            IAC.RouteKm = lblstartkm.Text
                            IAC.GetStopEntryDetails(1)

                            IAC.GetIACStopData()

                            ' IAC.qty = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                            If val = "False" Then
                                IAC.SetRequiredfield(False)
                            Else
                                IAC.SetRequiredfield(True)
                            End If
                            'Dim StatusCnt As String
                            'StatusCnt = GetStopStatus(IAC.dailyrunatmid)

                            'If Not StatusCnt Is Nothing Then
                            '    IAC.Visible = False
                            '    LblStopStatus.Visible = True
                            '    '   LblStopStatus.Text = "Scheduled Call " & IAC.serviceid & " is Cancelled By " & StatusCnt
                            'Else
                            '    IAC.Visible = True
                            '    LblStopStatus.Visible = False
                            'End If
                            ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (END)
                            IAC.isupdate = "T"
                            IAC.service = "You are updating  IAC Stop Information"
                        End If


                    ElseIf StopTypeId = 4 And operatorType = False Then
                        ATM.Visible = False
                        HrStop.Visible = False
                        IACPickup.Visible = True
                        IAC.Visible = False
                        BNA.Visible = False
                        Burial.Visible = False

                        If e.Item.ItemType = ListItemType.Item Then
                            IACPickup.Visible = True
                            IACPickup.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                            str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                            IACPickup.arrivaltime = GetTime(str)
                            IACPickup.arrivaldate = GetDate(str)
                            str1 = CType(e.Item.FindControl("lblDeptTime"), Label).Text
                            IACPickup.deptdate = GetDate(str1)
                            IACPickup.depttime = GetTime(str1)

                            IACPickup.RunDate = CType(Page.FindControl("lblrundate"), Label).Text
                            IACPickup.km = ""
                            IACPickup.pieces = ""
                            IACPickup.DomesticAWB = ""
                            IACPickup.qty = ""
                            IACPickup.Parcelval = ""
                            IACPickup.Pagename = "hr"

                            IACPickup.atmoff1 = CType(e.Item.FindControl("lblatmoffid"), Label).Text
                            IACPickup.atmoff2 = CType(e.Item.FindControl("Lblatmofficer2id"), Label).Text
                            IACPickup.shipmentTypeId = CType(e.Item.FindControl("lblshipmenttypeid"), Label).Text
                            IACPickup.comodityid = CType(e.Item.FindControl("lblcomodityid"), Label).Text
                            IACPickup.Branchid = Me.lblbranchid.Text
                            IACPickup.billtocustomer = CType(e.Item.FindControl("lblbilltocustomer"), Label).Text
                            IACPickup.groupid = CType(e.Item.FindControl("lblserid"), Label).Text
                            IACPickup.VehicleTypeId = Me.lblvehicletype.Text 'CType(e.Item.FindControl("lblvehicletypeid"), Label).Text
                            IACPickup.dailyrunid = Request.QueryString("id") ' CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text


                            IACPickup.dailyrunatmid = CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text


                            IACPickup.dailyrunid = lblDailyrunid.Text
                            IACPickup.routeDep = lblStartTime.Text
                            IACPickup.RouteKm = lblstartkm.Text
                            IACPickup.GetStopEntryDetails(1)

                            IACPickup.GetIACStopData()

                            If val = "False" Then
                                IACPickup.SetRequiredfield(False)
                            Else
                                IACPickup.SetRequiredfield(True)
                            End If

                            IACPickup.isupdate = "T"
                            IACPickup.service = "You are updating  IACPickup Stop Information"


                        End If


                        If e.Item.ItemType = ListItemType.AlternatingItem Then
                            IACPickup.Visible = True
                            IACPickup.atmnumber = CType(e.Item.FindControl("lblatmno"), Label).Text
                            str = CType(e.Item.FindControl("lblarivaltime"), Label).Text
                            IACPickup.arrivaltime = GetTime(str)
                            IACPickup.arrivaldate = GetDate(str)
                            str1 = CType(e.Item.FindControl("lblDeptTime"), Label).Text
                            IACPickup.deptdate = GetDate(str1)
                            IACPickup.depttime = GetTime(str1)

                            IACPickup.RunDate = CType(Page.FindControl("lblrundate"), Label).Text
                            IACPickup.km = ""
                            IACPickup.pieces = ""
                            IACPickup.DomesticAWB = ""
                            IACPickup.qty = ""
                            IACPickup.Parcelval = ""
                            IACPickup.Pagename = "hr"

                            IACPickup.atmoff1 = CType(e.Item.FindControl("lblatmoffid"), Label).Text
                            IACPickup.atmoff2 = CType(e.Item.FindControl("Lblatmofficer2id"), Label).Text
                            IACPickup.Branchid = Me.lblbranchid.Text
                            IACPickup.billtocustomer = CType(e.Item.FindControl("lblbilltocustomer"), Label).Text
                            IACPickup.groupid = CType(e.Item.FindControl("lblserid"), Label).Text
                            IACPickup.shipmentTypeId = CType(e.Item.FindControl("lblshipmenttypeid"), Label).Text
                            IACPickup.comodityid = CType(e.Item.FindControl("lblcomodityid"), Label).Text
                            IACPickup.VehicleTypeId = Me.lblvehicletype.Text 'CType(e.Item.FindControl("lblvehicletypeid"), Label).Text
                            IACPickup.dailyrunid = Request.QueryString("id") ' CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text

                            IACPickup.dailyrunatmid = CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text

                            IACPickup.dailyrunid = lblDailyrunid.Text
                            IACPickup.routeDep = lblStartTime.Text
                            IACPickup.RouteKm = lblstartkm.Text
                            IACPickup.GetStopEntryDetails(1)

                            IACPickup.GetIACStopData()

                            ' IACPickup.qty = CType(e.Item.FindControl("lblbilltocust"), Label).Text
                            If val = "False" Then
                                IACPickup.SetRequiredfield(False)
                            Else
                                IACPickup.SetRequiredfield(True)
                            End If
                            'Dim StatusCnt As String
                            'StatusCnt = GetStopStatus(IACPickup.dailyrunatmid)

                            'If Not StatusCnt Is Nothing Then
                            '    IACPickup.Visible = False
                            '    LblStopStatus.Visible = True
                            '    '   LblStopStatus.Text = "Scheduled Call " & IACPickup.serviceid & " is Cancelled By " & StatusCnt
                            'Else
                            '    IACPickup.Visible = True
                            '    LblStopStatus.Visible = False
                            'End If
                            ''''''''''''''' CHECK THE STATUSID OF PARTICULAR ATM (END)
                            IACPickup.isupdate = "T"
                            IACPickup.service = "You are updating  IAC Pickup Stop Information"
                        End If

                    End If
                ElseIf e.CommandName = "Delete" Then
                    Dim Obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm

                    Dim dailyrunid As String = Request.QueryString("id")
                    Dim result As Integer
                    Dim lblatmno As String = Nothing

                    If e.Item.ItemType = ListItemType.Item Then

                        Dim dailyeunatmid As Integer = CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text
                        Dim AtmStopId As Integer = CType(e.Item.FindControl("LblAtmStopId"), Label).Text
                        lblatmno = CType(e.Item.FindControl("lblatmno"), Label).Text

                        Obj.atmid = AtmStopId
                        Obj.dailyrunatmid = dailyeunatmid
                        Obj.dailyrunid = dailyrunid
                        result = Obj.DeleteAd_HocStop()

                    End If

                    If e.Item.ItemType = ListItemType.AlternatingItem Then
                        Dim dailyeunatmid As Integer = CType(e.Item.FindControl("Lbldailyrunatmid"), Label).Text
                        Dim AtmStopId As Integer = CType(e.Item.FindControl("LblAtmStopId"), Label).Text
                        lblatmno = CType(e.Item.FindControl("lblatmno"), Label).Text

                        Obj.atmid = AtmStopId
                        Obj.dailyrunatmid = dailyeunatmid
                        Obj.dailyrunid = dailyrunid
                        result = Obj.DeleteAd_HocStop()
                    End If

                    If result = 0 Then
                        BindRouteSheet(Request.QueryString("id"))
                        Dim jscript As String
                        'jscript = "<script language=JavaScript>alert('Stop deleted sucessully' )<" & "/" & "script>"
                        jscript = "<script language=JavaScript>alert(' " & lblatmno.ToString & " Stop deleted sucessully' )<" & "/" & "script>"
                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        Exit Sub
                    Else
                        Dim jscript As String
                        'jscript = "<script language=JavaScript>alert('Stop deleted sucessully' )<" & "/" & "script>"
                        jscript = "<script language=JavaScript>alert(' " & lblatmno.ToString & " Stop deleted sucessully' )<" & "/" & "script>"
                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                        Exit Sub
                    End If

                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        Protected Sub RptAtms_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles RptAtms.ItemDataBound
            Dim lblRepAmt, lblpvalue, lblstatusid As Label
            Dim RepAmt, PvAmt, lbloperator As String
            Dim ImgDelete, ibedit As ImageButton
            Dim lblatmno As String

            Select Case e.Item.ItemType

                Case ListItemType.Item
                    lblatmno = CType(e.Item.FindControl("lblatmno"), Label).Text
                    lblRepAmt = CType(e.Item.FindControl("lblRepAmt"), Label)
                    lblstatusid = CType(e.Item.FindControl("lblstatusid"), Label)
                    If lblRepAmt.Text > 0 Then lblRepAmt.ForeColor = Color.Red

                    lbloperator = CType(e.Item.FindControl("lbloperator"), Label).Text
                    lblpvalue = CType(e.Item.FindControl("lblpvalue"), Label)

                    If lbloperator = Nothing Then
                        If lbloperator = 0 Then lblpvalue.ForeColor = Color.Red Else lblpvalue.ForeColor = Color.Black
                    End If

                    ImgDelete = CType(e.Item.FindControl("ImgDelete"), ImageButton)
                    ibedit = CType(e.Item.FindControl("ibedit"), ImageButton)

                    If lblstatusid.Text = 18 Or lblstatusid.Text = 20 Or lblstatusid.Text = 21 Then
                        ibedit.Visible = False
                    End If

                    Dim chg As String = Request.QueryString("chg")
                    ImgDelete = CType(e.Item.FindControl("ImgDelete"), ImageButton)

                    If chg.ToString = 1 Then
                        ImgDelete.Visible = False
                    ElseIf chg.ToString = 0 Then
                        ImgDelete.Visible = True
                    End If

                    'ImgDelete.Attributes.Add("onClick", "return getconfirmDelete();")
                    ImgDelete.Attributes.Add("onClick", "return getconfirmDelete('" & lblatmno.ToString & "');")


                Case ListItemType.AlternatingItem
                    lblatmno = CType(e.Item.FindControl("lblatmno"), Label).Text
                    lblRepAmt = CType(e.Item.FindControl("lblRepAmt"), Label)
                    lblstatusid = CType(e.Item.FindControl("lblstatusid"), Label)
                    If lblRepAmt.Text > 0 Then lblRepAmt.ForeColor = Color.Red

                    lbloperator = CType(e.Item.FindControl("lbloperator"), Label).Text
                    lblpvalue = CType(e.Item.FindControl("lblpvalue"), Label)

                    If lbloperator = Nothing Then
                        If lbloperator = 0 Then lblpvalue.ForeColor = Color.Red Else lblpvalue.ForeColor = Color.Black
                    End If

                    ImgDelete = CType(e.Item.FindControl("ImgDelete"), ImageButton)
                    ibedit = CType(e.Item.FindControl("ibedit"), ImageButton)

                    If lblstatusid.Text = 18 Or lblstatusid.Text = 20 Or lblstatusid.Text = 21 Then
                        ibedit.Visible = False
                    End If


                    Dim chg As String = Request.QueryString("chg")
                    ImgDelete = CType(e.Item.FindControl("ImgDelete"), ImageButton)

                    If chg.ToString = 1 Then
                        ImgDelete.Visible = False
                    ElseIf chg.ToString = 0 Then
                        ImgDelete.Visible = True
                    End If
                    'ImgDelete.Attributes.Add("onClick", "return getconfirmDelete();")
                    ImgDelete.Attributes.Add("onClick", "return getconfirmDelete('" & lblatmno.ToString & "');")

            End Select

        End Sub

        Protected Sub ddlBilltoCust_SelectionChanged(sender As Object, e As Infragistics.Web.UI.ListControls.DropDownSelectionChangedEventArgs) Handles ddlBilltoCust.SelectionChanged
            If (ddlBilltoCust.SelectedItemIndex >= 0) Then
                Call bindAtmNumber(ddlBilltoCust.SelectedValue, "", lblbranchid.Text)
                Call bindStop(ddlBilltoCust.SelectedValue, lblbranchid.Text)
                Call bindCust(ddlBilltoCust.SelectedValue, lblbranchid.Text)

            Else
                Call bindAtmNumber(-1, -1, -1)
                Call bindCust(-1, -1)
                Call bindStop(-1, -1)
            End If
            ddlBilltoCust.Focus()
        End Sub

        Protected Sub ddlCustomer_SelectionChanged(sender As Object, e As Infragistics.Web.UI.ListControls.DropDownSelectionChangedEventArgs) Handles ddlCustomer.SelectionChanged
            If (ddlCustomer.SelectedItemIndex >= 0 And ddlBilltoCust.SelectedItemIndex >= 0) Then
                Call bindAtmNumber(ddlBilltoCust.SelectedValue, ddlCustomer.SelectedValue, lblbranchid.Text)
                Call bindStop(ddlBilltoCust.SelectedValue, lblbranchid.Text)
            Else
                Call bindAtmNumber(-1, -1, -1)
                Call bindStop(-1, -1)
            End If
            ddlBilltoCust.Focus()
        End Sub

        Sub bindbillcust(ByVal branchid As String)

            Dim ObjBiilToCust As New BrinksArya.BusinessLogicLayer.BiilToCust
            ObjBiilToCust.branchid = lblbranchid.Text
            ddlBilltoCust.DataSource = ObjBiilToCust.GetBillToCustomerForBranch()
            ddlBilltoCust.DataBind()
            ddlBilltoCust.Items.Insert(0, New Infragistics.Web.UI.ListControls.DropDownItem("--Select--", 0))
            ObjBiilToCust.Dispose()

        End Sub

        Public Sub bindCust(ByVal billtocustomerid As String, ByVal branchid As String)
            'Dim obj As New BrinksArya.BusinessLogicLayer.Customer
            'obj.OrderBy = " order by customername"
            'If branchid <> "" Then
            '    obj.WhereClause = " where billtocustomerid in(" & billtocustomerid & ") and branchid  in (" & branchid & ") "
            'Else
            '    obj.WhereClause = " where billtocustomerid in(" & billtocustomerid & ")"
            'End If

            'ddlCustomer.DataSource = obj.GetCustomerForMasterRun()
            'ddlCustomer.DataBind()
            'ddlCustomer.Items.Insert(0, New Infragistics.Web.UI.ListControls.DropDownItem("-----Select------", ""))
            'obj.Dispose()

            Dim obj As New BrinksArya.BusinessLogicLayer.Customer

            obj.BillToCustomerId = billtocustomerid
            obj.BranchId = branchid
            ddlCustomer.DataSource = obj.GetCustomerForBillToCustAndBranch()
            ddlCustomer.DataBind()
            ddlCustomer.Items.Insert(0, New Infragistics.Web.UI.ListControls.DropDownItem("-----Select------", 0))
            obj.Dispose()

        End Sub

        Public Sub bindStop(ByVal customerid As String, ByVal branchid As String)
            Dim obj As New BrinksArya.BusinessLogicLayer.Stops
            obj.OrderBy = " order by stopname"
            If branchid <> "" Then
                obj.WhereClause = " where customerid in(" & customerid & ") and branchid  in (" & branchid & ") "
            Else
                obj.WhereClause = " where customerid in(" & customerid & ")"
            End If

            ddlstop.DataSource = obj.GetStops(True)
            ddlstop.DataBind()
            obj.Dispose()

        End Sub
        Public Sub bindAtmNumber(ByVal billtoustomerid As String, ByVal customerid As String, ByVal branchid As String)
            Dim obj As New BrinksArya.BusinessLogicLayer.Atm
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            obj.OrderBy = " order by atmnumber"
            If branchid <> "" And customerid <> "" And billtoustomerid <> "" Then
                obj.WhereClause = " where  billtocustomerid =" & billtoustomerid & " and customerid=" & customerid & " and branchid=" & branchid & " and '" & objcommon.GetUSFormatDate(Me.lblrundate.Text) & "' between takeoverdate and isnull(handoverdate,cast(GETDATE() as date))"
            ElseIf branchid <> "" And billtoustomerid <> "" Then
                obj.WhereClause = " where  billtocustomerid =" & billtoustomerid & " and branchid=" & branchid & " and '" & objcommon.GetUSFormatDate(Me.lblrundate.Text) & "' between takeoverdate and isnull(handoverdate,cast(GETDATE() as date))"
            End If

            ddlatmnumber.DataSource = obj.GetAtmforSearch()
            ddlatmnumber.DataBind()
            ddlatmnumber.Items.Insert(0, New Infragistics.Web.UI.ListControls.DropDownItem("-----Select------", ""))
            obj.Dispose()

        End Sub

        Public Sub bindSite(ByVal branchid As String)
            Dim obj As New BrinksArya.BusinessLogicLayer.atmsite
            obj.OrderBy = " order by atmsite"
            If branchid <> "" Then
                obj.WhereClause = " where  branchid=" & branchid & ""
            End If

            ddlsite.DataSource = obj.Getatmsite(True)
            ddlsite.DataBind()
            obj.Dispose()

        End Sub

        Private Function Getioclamount(ByVal vehicleid As Integer, ByVal arrdate As String) As DataTable
            Dim sqlparams(1) As SqlParameter

            sqlparams(0) = New SqlParameter("@arrivaldate", arrdate)
            sqlparams(1) = New SqlParameter("@vehicleid", vehicleid)
            Dim ds As DataSet = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "sp_vehicleioclamount", sqlparams)

            Return ds.Tables(0)

        End Function


        Private Function Getstramout(ByVal vehicleid As Integer, ByVal arrdate As String) As String
            Dim dtamount As DataTable = Getioclamount(vehicleid, arrdate)
            Dim stramt As String = ""

            If dtamount.Rows.Count > 0 Then

                For Each dr As DataRow In dtamount.Rows

                    stramt = stramt & "," & dr("amount")

                Next

                stramt.Remove(0)


            End If

            Return stramt
        End Function

        Protected Sub rptrrsatm_ItemDataBound(sender As Object, e As System.Web.UI.WebControls.RepeaterItemEventArgs) Handles rptrrsatm.ItemDataBound

            If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then

                Dim BtnAdd As Button = DirectCast(e.Item.FindControl("BtnAdd"), Button)
                Dim LblStopTypeId As Label = DirectCast(e.Item.FindControl("LblStopTypeId"), Label)

                If Isallowed = 1 Then

                    If Ishoilday = 1 Then

                        If LblStopTypeId.Text = "1" Or LblStopTypeId.Text = "5" Or LblStopTypeId.Text = "6" Then

                            BtnAdd.Visible = true
                        Else

                            BtnAdd.Visible = True

                        End If


                    ElseIf Ishoilday = 0 Then


                    End If


                ElseIf Isallowed = 0 Then

                    BtnAdd.Visible = True

                End If


              


            End If


        End Sub
    End Class

End Namespace

