Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Namespace BASS
    Partial Class approveTO
        Inherits System.Web.UI.Page
        Private Image_Name As String = Nothing
        Private Image As String
        Private stopids As String
        'Private isSessionTimeout As Boolean
        Private ViewFlag As Boolean
        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Dim RetValue As Integer
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                'If Not Session("userid") Is Nothing Then
                'isSessionTimeout = False
                If Page.IsPostBack = False Then
                    RetValue = objcommon.GetPermission("approveHO.aspx", Session("GroupId"))
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            Me.dgapprovestop.CurrentPageIndex = 0
                            Me.dgapprovestop.PagerStyle.Mode = PagerMode.NumericPages
                            Me.dgapprovestop.PageSize = 10
                            Me.dgapprovestop.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            Me.lbltitle.Text = "Approve Multiple Taken Over Stops"
                            'Me.lblsearch.Text = Session("BRANCH_IDS") & " and statusid=" & ConfigurationManager.AppSettings("StopTO")
                            Me.lblsearch.Text = " where statusid =-1"
                            Call bindBranch()
                            Call BindCity()
                            Call BindBillingCust()
                            Call BindCustomer(-1, -1)
                            Call BindStopTO("customername")
                            Me.btnsubmit.Attributes.Add("OnClick", "return Validation('" & Me.dgapprovestop.ClientID & "','Please select atleast one stop.');")
                            Me.btnSubmitexit.Attributes.Add("OnClick", "return Validation('" & Me.dgapprovestop.ClientID & "','Please select atleast one stop.');")
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
                'Else
                'isSessionTimeout = True
                'End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                'If isSessionTimeout = True Then
                'Server.Transfer(SessionTimeOutPage & "?flg=1")
                'Else
                If ViewFlag Then
                    Server.Transfer("errormsg.aspx?flg=3")
                End If
                'End If
                objcommon.Dispose()
            End Try
        End Sub

#Region "Old Code"
        'Private Sub BindBranch()
        '    Dim branchid As New DataColumn("branchid", System.Type.GetType("System.Int32"))
        '    Dim branchname As New DataColumn("branchname", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(branchid)
        '    dt.Columns.Add(branchname)
        '    dr = dt.NewRow()
        '    dr("branchid") = 0
        '    dr("branchname") = "--Select--"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("branchid") = 1
        '    dr1("branchname") = "Mumbai"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("branchid") = 2
        '    dr2("branchname") = "Ahmedabad"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.ddlbranch.DataSource = ds.Tables(0).DefaultView
        '    Me.ddlbranch.DataBind()

        '    ds.Dispose()

        'End Sub
        'Private Sub BindCity()
        '    Dim cityid As New DataColumn("cityid", System.Type.GetType("System.Int32"))
        '    Dim cityname As New DataColumn("cityname", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(cityid)
        '    dt.Columns.Add(cityname)
        '    dr = dt.NewRow()
        '    dr("cityid") = 0
        '    dr("cityname") = "--Select--"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("cityid") = 1
        '    dr1("cityname") = "Andheri"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("cityid") = 2
        '    dr2("cityname") = "Maninagar"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.ddlcityname.DataSource = ds.Tables(0).DefaultView
        '    Me.ddlcityname.DataBind()
        '    ds.Dispose()
        'End Sub
        'Private Sub BindState()
        '    Dim stateid As New DataColumn("stateid", System.Type.GetType("System.Int32"))
        '    Dim statename As New DataColumn("statename", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(stateid)
        '    dt.Columns.Add(statename)
        '    dr = dt.NewRow()
        '    dr("stateid") = 0
        '    dr("statename") = "--Select--"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("stateid") = 1
        '    dr1("statename") = "Maharashtra"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("stateid") = 2
        '    dr2("statename") = "Gujrat"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.ddlstatename.DataSource = ds.Tables(0).DefaultView
        '    Me.ddlstatename.DataBind()
        '    ds.Dispose()
        'End Sub
        'Private Sub BindStatus()
        '    Dim statusid As New DataColumn("statusid", System.Type.GetType("System.Int32"))
        '    Dim statusname As New DataColumn("statusname", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(statusid)
        '    dt.Columns.Add(statusname)
        '    dr = dt.NewRow()
        '    dr("statusid") = 0
        '    dr("statusname") = "--Select--"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("statusid") = 1
        '    dr1("statusname") = "ACTIVE"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("statusid") = 2
        '    dr2("statusname") = "TO"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.ddlstatus.DataSource = ds.Tables(0).DefaultView
        '    Me.ddlstatus.DataBind()
        '    ds.Dispose()
        'End Sub

        'Private Sub BindDG()
        '    Dim stopid As New DataColumn("stopid", System.Type.GetType("System.Int32"))
        '    Dim branchname As New DataColumn("branchname", System.Type.GetType("System.String"))
        '    Dim stopname As New DataColumn("stopname", System.Type.GetType("System.String"))
        '    Dim stopdesc As New DataColumn("stopdesc", System.Type.GetType("System.String"))
        '    Dim locationname As New DataColumn("locationname", System.Type.GetType("System.String"))
        '    Dim cityname As New DataColumn("cityname", System.Type.GetType("System.String"))
        '    Dim statusname As New DataColumn("statusname", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(stopid)
        '    dt.Columns.Add(branchname)
        '    dt.Columns.Add(stopname)
        '    dt.Columns.Add(stopdesc)
        '    dt.Columns.Add(locationname)
        '    dt.Columns.Add(cityname)
        '    dt.Columns.Add(statusname)
        '    dr = dt.NewRow()
        '    dr("stopid") = 0
        '    dr("branchname") = "Mumbai"
        '    dr("stopname") = "CIT0001"
        '    dr("stopdesc") = "MUMBAI-CIT0001"
        '    dr("locationname") = "J.B.Nager"
        '    dr("cityname") = "Andheri"
        '    dr("statusname") = "Active"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("stopid") = 1
        '    dr1("branchname") = "Ahmedabad"
        '    dr1("stopname") = "CIT0002"
        '    dr1("stopdesc") = "AHMEDABAD-CIT0002"
        '    dr1("locationname") = "Kamla Nagar"
        '    dr1("cityname") = "Gandhi Nagar"
        '    dr1("statusname") = "TO"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("stopid") = 2
        '    dr2("branchname") = "Chennai"
        '    dr2("stopname") = "CIT0003"
        '    dr2("stopdesc") = "CHENNAI-CIT0003"
        '    dr2("locationname") = "JCT"
        '    dr2("cityname") = "Kodur"
        '    dr2("statusname") = "HO"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.dgapprovestop.DataSource = ds.Tables(0).DefaultView
        '    Me.dgapprovestop.DataBind()
        '    ds.Dispose()
        'End Sub
#End Region

        Public Function SetDate(ByVal DT As Date) As String
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Return objcommon.getBritishFormatDate(DT)
            objcommon.Dispose()
        End Function
        Private Overloads Sub BindStopTO(ByVal ComandName As String)
            Dim Objcit As New BrinksArya.BusinessLogicLayer.StopDetail
            'Try
            Objcit.WhereClause = lblsearch.Text

            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Objcit.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                Objcit.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If

            Dim GetArrya As ArrayList = Objcit.GetStopDetail(False)
            Me.dgapprovestop.DataSource = GetArrya
            Me.dgapprovestop.DataBind()
            ' Get and Sets the record count and page defenition
            Call PagePosition.PageInfo(Me.dgapprovestop.PageCount, Me.dgapprovestop.CurrentPageIndex, GetArrya.Count)

            If Me.dgapprovestop.Items.Count >= 1 Then
                Me.btnsubmit.Disabled = False
                Me.btnSubmitexit.Disabled = False
            Else
                Me.btnsubmit.Disabled = True
                Me.btnSubmitexit.Disabled = True
            End If

            Objcit.Dispose()

        End Sub 'Bind DG TO Stop

        Private Sub bindBranch()
            Dim obj As New BrinksArya.BusinessLogicLayer.Branch
            obj.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = obj.Getbranch(True)
            ddlbranch.DataBind()
            obj.Dispose()
        End Sub
        Sub BindBillingCust()
            Dim objbillingcust As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            'objbillingcust.WhereClause = " where branchid=" & branchid
            ddlbillingcust.DataSource = objbillingcust.GetCitCustomer(True)
            ddlbillingcust.DataBind()
            objbillingcust.Dispose()
        End Sub
        Sub BindCustomer(ByVal branchid As Integer, ByVal billtocustomerid As Integer)
            Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
            objcust.WhereClause = " where branchid=" & branchid & "  and  billtocustomerid = " & billtocustomerid
            ddlcustomer.DataSource = objcust.GetBranchCustomer(True) 'Gets Customers Collection
            ddlcustomer.DataBind()
            objcust.Dispose()
        End Sub
        Sub BindCity()
            Dim Objcityname As New BASS.BrinksArya.BusinessLogicLayer.City
            ddlcityname.DataSource = Objcityname.Getcity(True)
            ddlcityname.DataBind()
            Objcityname.Dispose()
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

#Region "Old Code"
        'Private Sub BindBranch()
        '    Dim branchid As New DataColumn("branchid", System.Type.GetType("System.Int32"))
        '    Dim branchname As New DataColumn("branchname", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(branchid)
        '    dt.Columns.Add(branchname)
        '    dr = dt.NewRow()
        '    dr("branchid") = 0
        '    dr("branchname") = "--Select--"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("branchid") = 1
        '    dr1("branchname") = "Mumbai"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("branchid") = 2
        '    dr2("branchname") = "Ahmedabad"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.ddlbranch.DataSource = ds.Tables(0).DefaultView
        '    Me.ddlbranch.DataBind()

        '    ds.Dispose()

        'End Sub
        'Private Sub BindBillingCustomer()
        '    Dim billtocustomerid As New DataColumn("billtocustomerid", System.Type.GetType("System.Int32"))
        '    Dim billtocustomer As New DataColumn("billtocustomer", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(billtocustomerid)
        '    dt.Columns.Add(billtocustomer)
        '    dr = dt.NewRow()
        '    dr("billtocustomerid") = 0
        '    dr("billtocustomer") = "--Select--"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("billtocustomerid") = 1
        '    dr1("billtocustomer") = "Shopper Stop"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("billtocustomerid") = 2
        '    dr2("billtocustomer") = "Big Bazar"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.ddlbillingcust.DataSource = ds.Tables(0).DefaultView
        '    Me.ddlbillingcust.DataBind()

        '    ds.Dispose()

        'End Sub
        'Private Sub BindCustomer()
        '    Dim customerid As New DataColumn("customerid", System.Type.GetType("System.Int32"))
        '    Dim customername As New DataColumn("customername", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(customerid)
        '    dt.Columns.Add(customername)
        '    dr = dt.NewRow()
        '    dr("customerid") = 0
        '    dr("customername") = "--Select--"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("customerid") = 1
        '    dr1("customername") = "ICICI BANK"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("customerid") = 2
        '    dr2("customername") = "HDFC BANK"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.ddlcitcustomer.DataSource = ds.Tables(0).DefaultView
        '    Me.ddlcitcustomer.DataBind()

        '    ds.Dispose()

        'End Sub
        'Private Sub BindCity()
        '    Dim cityid As New DataColumn("cityid", System.Type.GetType("System.Int32"))
        '    Dim cityname As New DataColumn("cityname", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(cityid)
        '    dt.Columns.Add(cityname)
        '    dr = dt.NewRow()
        '    dr("cityid") = 0
        '    dr("cityname") = "--Select--"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("cityid") = 1
        '    dr1("cityname") = "Andheri"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("cityid") = 2
        '    dr2("cityname") = "Maninagar"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.ddlcityname.DataSource = ds.Tables(0).DefaultView
        '    Me.ddlcityname.DataBind()
        '    ds.Dispose()
        'End Sub
        'Private Sub BindState()
        '    Dim stateid As New DataColumn("stateid", System.Type.GetType("System.Int32"))
        '    Dim statename As New DataColumn("statename", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(stateid)
        '    dt.Columns.Add(statename)
        '    dr = dt.NewRow()
        '    dr("stateid") = 0
        '    dr("statename") = "--Select--"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("stateid") = 1
        '    dr1("statename") = "Maharashtra"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("stateid") = 2
        '    dr2("statename") = "Gujrat"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.ddlstatename.DataSource = ds.Tables(0).DefaultView
        '    Me.ddlstatename.DataBind()
        '    ds.Dispose()
        'End Sub
        'Private Sub BindStatus()
        '    Dim statusid As New DataColumn("statusid", System.Type.GetType("System.Int32"))
        '    Dim statusname As New DataColumn("statusname", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(statusid)
        '    dt.Columns.Add(statusname)
        '    dr = dt.NewRow()
        '    dr("statusid") = 0
        '    dr("statusname") = "--Select--"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("statusid") = 1
        '    dr1("statusname") = "ACTIVE"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("statusid") = 2
        '    dr2("statusname") = "TO"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.ddlstatus.DataSource = ds.Tables(0).DefaultView
        '    Me.ddlstatus.DataBind()
        '    ds.Dispose()
        'End Sub

        'Private Sub BindDG()
        '    Dim stopid As New DataColumn("stopid", System.Type.GetType("System.Int32"))
        '    Dim branchname As New DataColumn("branchname", System.Type.GetType("System.String"))
        '    Dim stopname As New DataColumn("stopname", System.Type.GetType("System.String"))
        '    Dim stopdesc As New DataColumn("stopdesc", System.Type.GetType("System.String"))
        '    Dim locationname As New DataColumn("locationname", System.Type.GetType("System.String"))
        '    Dim cityname As New DataColumn("cityname", System.Type.GetType("System.String"))
        '    Dim statusname As New DataColumn("statusname", System.Type.GetType("System.String"))
        '    Dim dt As New DataTable("dt", "dtable")
        '    Dim ds As New DataSet()
        '    Dim dr, dr1, dr2 As DataRow
        '    dt.Columns.Add(stopid)
        '    dt.Columns.Add(branchname)
        '    dt.Columns.Add(stopname)
        '    dt.Columns.Add(stopdesc)
        '    dt.Columns.Add(locationname)
        '    dt.Columns.Add(cityname)
        '    dt.Columns.Add(statusname)
        '    dr = dt.NewRow()
        '    dr("stopid") = 0
        '    dr("branchname") = "Mumbai"
        '    dr("stopname") = "CIT0001"
        '    dr("stopdesc") = "MUMBAI-CIT0001"
        '    dr("locationname") = "J.B.Nager"
        '    dr("cityname") = "Andheri"
        '    dr("statusname") = "Active"
        '    dt.Rows.Add(dr)
        '    dr1 = dt.NewRow()
        '    dr1("stopid") = 1
        '    dr1("branchname") = "Ahmedabad"
        '    dr1("stopname") = "CIT0002"
        '    dr1("stopdesc") = "AHMEDABAD-CIT0002"
        '    dr1("locationname") = "Kamla Nagar"
        '    dr1("cityname") = "Gandhi Nagar"
        '    dr1("statusname") = "TO"
        '    dt.Rows.Add(dr1)
        '    dr2 = dt.NewRow()
        '    dr2("stopid") = 2
        '    dr2("branchname") = "Chennai"
        '    dr2("stopname") = "CIT0003"
        '    dr2("stopdesc") = "CHENNAI-CIT0003"
        '    dr2("locationname") = "JCT"
        '    dr2("cityname") = "Kodur"
        '    dr2("statusname") = "HO"
        '    dt.Rows.Add(dr2)
        '    ds.Tables.Add(dt)
        '    Me.dgcitloc.DataSource = ds.Tables(0).DefaultView
        '    Me.dgcitloc.DataBind()
        '    ds.Dispose()
        'End Sub
#End Region

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindStopTO(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindStopTO(imgbtn.CommandName)
        End Sub



        Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Try
                Call BindCustomer(ddlbranch.SelectedItem.Value, ddlbillingcust.SelectedItem.Value)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(DEL_ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(DEL_ERROR_PAGE)
            traperror.Dispose()
        End Sub

        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                Me.dgapprovestop.CurrentPageIndex = 0

                If Convert.ToInt32(ddlbillingcust.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE billtocustomerid=" & ObjCommon.StringHandler(ddlbillingcust.SelectedItem.Value)) Else strQuery.Append(" and billtocustomerid =" & ObjCommon.StringHandler(ddlbillingcust.SelectedItem.Value))
                End If
                If Convert.ToInt32(Me.ddlcustomer.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE customerid=" & ObjCommon.StringHandler(ddlcustomer.SelectedItem.Value)) Else strQuery.Append(" and customerid =" & ObjCommon.StringHandler(Me.ddlcustomer.SelectedItem.Value))
                End If
                If Convert.ToInt32(ddlcityname.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE cityid=" & ObjCommon.StringHandler(ddlcityname.SelectedItem.Value)) Else strQuery.Append(" and cityid =" & ObjCommon.StringHandler(ddlcityname.SelectedItem.Value))
                End If

                If txtstopid.Text <> "" Then
                    If strQuery.Length = 0 Then
                        strQuery.Append("where stopname like '%" & txtstopid.Text & "%'")
                    Else
                        strQuery.Append("and stopname like '%" & txtstopid.Text & "%'")
                    End If
                End If

                If txtstopname.Text <> "" Then
                    If strQuery.Length = 0 Then
                        strQuery.Append("where stopdesc like '%" & txtstopname.Text & "%'")
                    Else
                        strQuery.Append("and stopdesc like '%" & txtstopname.Text & "%'")
                    End If
                End If

                If ddlbranch.SelectedValue <> 0 Then
                    If strQuery.Length = 0 Then strQuery.Append("where branchid = " & ddlbranch.SelectedValue) Else strQuery.Append("and branchid = " & ddlbranch.SelectedValue)
                Else
                    If strQuery.Length = 0 Then strQuery.Append("where branchid in ( " & Session("branchids") & ")") Else strQuery.Append("and branchid in( " & Session("branchids") & ")")
                End If

                strQuery.Append(" and isapproved=0 and isrejected=0 and statusid=" & ConfigurationManager.AppSettings("StopTO"))

                lblsearch.Text = strQuery.ToString

                Call BindStopTO(Nothing)
            Catch er As Exception
                TrapError(er)
            Finally
                ObjCommon.Dispose()
            End Try
        End Sub

        Private Function GetDataGridCount() As Integer
            Dim Cnt As Integer = 0
            For Each itm As DataGridItem In Me.dgapprovestop.Items
                Select Case itm.ItemType
                    Case ListItemType.Item
                        Dim chk As CheckBox
                        chk = CType(itm.FindControl("chk"), CheckBox)
                        If chk.Checked = True Then
                            Cnt = Cnt + 1
                            Exit For
                        End If
                    Case ListItemType.AlternatingItem
                        Dim chk As CheckBox
                        chk = CType(itm.FindControl("chk"), CheckBox)
                        If chk.Checked = True Then
                            Cnt = Cnt + 1
                            Exit For
                        End If
                End Select
            Next
            Return Cnt
        End Function


        Private Function GetDataGridDataSet() As DataTable
            Dim t_stop As New DataTable
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim dgr As DataGridItem
            t_stop.TableName = "t_stop"
            Dim stopid As New DataColumn("stopid", System.Type.GetType("System.Int64"))
            Dim newstatusid As New DataColumn("newstatusid", System.Type.GetType("System.Int64"))
            Dim statusid As New DataColumn("statusid", System.Type.GetType("System.Int64"))
            Dim TOapprovedby As New DataColumn("TOapprovedby", System.Type.GetType("System.Int64"))
            Dim RetVal As New DataColumn("retval", System.Type.GetType("System.Int64"))
            Dim StopName As New DataColumn("StopName", System.Type.GetType("System.String"))
            Dim StopDesc As New DataColumn("StopDesc", System.Type.GetType("System.String"))
            Dim Message As New DataColumn("Message", System.Type.GetType("System.String"))

            t_stop.Columns.Add(stopid)
            t_stop.Columns.Add(newstatusid)
            t_stop.Columns.Add(statusid)
            t_stop.Columns.Add(TOapprovedby)
            t_stop.Columns.Add(RetVal)
            t_stop.Columns.Add(StopName)
            t_stop.Columns.Add(StopDesc)
            t_stop.Columns.Add(Message)


            Dim dr As DataRow
            For Each dgr In Me.dgapprovestop.Items
                Dim chk As CheckBox
                chk = CType(dgr.FindControl("chk"), CheckBox)
                If chk.Checked = True Then
                    Dim lblstopname, lblstopdesc As Label
                    lblstopname = CType(dgr.FindControl("lblstopname"), Label)
                    lblstopdesc = CType(dgr.FindControl("lblstopdesc"), Label)

                    dr = t_stop.NewRow()
                    dr("stopid") = Me.dgapprovestop.DataKeys(dgr.ItemIndex)
                    dr("statusid") = ConfigurationManager.AppSettings("StopTO")
                    dr("newstatusid") = ConfigurationManager.AppSettings("StopActive")
                    dr("TOapprovedby") = Session("userid")
                    dr("StopName") = lblstopname.Text
                    dr("StopDesc") = lblstopdesc.Text
                    t_stop.Rows.Add(dr)
                End If
            Next
            objcommon.Dispose()
            Return t_stop
        End Function

        Private Sub SubmitValues(ByVal VReturn As Boolean)
            Dim ds As New DataSet
            Dim dt As New DataTable
            Dim RetVal As Integer
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.StopDetail
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim jscript As String
            Dim MessageFlag As Boolean = False
            Try
                dt = GetDataGridDataSet()
                If dt.Rows.Count >= 1 Then
                    For Each itm As DataRow In dt.Rows
                        obj.stopid = itm("stopid")
                        obj.NewStatusID = itm("newstatusid")
                        obj.statusid = itm("statusid")
                        obj.TOapprovedby = itm("TOapprovedby")
                        RetVal = obj.ApproveTO()
                        itm("retval") = RetVal
                        itm("message") = GetMessage(RetVal)
                    Next
                    ds.Tables.Add(dt)
                    Session("stopds") = ds
                    MessageFlag = True

                Else
                    Me.lblmessage.Text = "Please select atleast one stop."
                End If

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
                If MessageFlag = True Then
                    objcommon.UpdateStopXml()
                    objcommon.Dispose()
                    If VReturn = True Then
                        jscript = "<script language=JavaScript>window.opener.location.reload(true); window.close(); <" & "/" & "script>"
                        Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                    Else
                        Server.Transfer("Message.aspx?flg=TOA")
                    End If
                Else
                    Me.lblmessage.Text = "Please contact to System Administrator"
                End If
                
            End Try

        End Sub
        Private Function GetMessage(ByVal RetVal As Integer) As String
            Dim msg As String = Nothing
            Select Case RetVal
                Case 0
                    msg = "Stop has been successfully taken over approved."
                Case -1
                    msg = "Stop cannot be taken over approve beacause Stop status is changed."
                Case -2
                    msg = "Contact to system administrator."
            End Select
            Return msg
        End Function
        Protected Sub btnsubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmit.ServerClick
            SubmitValues(False)
        End Sub

        Protected Sub btnSubmitexit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmitexit.ServerClick
            SubmitValues(True)
        End Sub

#Region "Old Functionality Code"

        'Private Function GetDataGridDataSet() As DataTable
        '    Dim t_stopdetail As New DataTable
        '    Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
        '    Dim dgr As DataGridItem
        '    t_stopdetail.TableName = "t_stopdetail"
        '    Dim stopid As New DataColumn("stopid", System.Type.GetType("System.Int64"))
        '    Dim TOapprovedby As New DataColumn("TOapprovedby", System.Type.GetType("System.Int64"))
        '    t_stopdetail.Columns.Add(stopid)
        '    t_stopdetail.Columns.Add(TOapprovedby)
        '    Dim dr As DataRow
        '    For Each dgr In Me.dgapprovestop.Items
        '        Dim chk As CheckBox
        '        Dim lblhandoverdate As Label
        '        chk = CType(dgr.FindControl("chk"), CheckBox)
        '        lblhandoverdate = CType(dgr.FindControl("lblhandoverdate"), Label)
        '        If chk.Checked = True Then
        '            dr = t_stopdetail.NewRow()
        '            dr("stopid") = Me.dgapprovestop.DataKeys(dgr.ItemIndex)
        '            stopids = Me.dgapprovestop.DataKeys(dgr.ItemIndex) & "," & stopids
        '            'dr("TOapprovedby") = Session("userid")
        '            t_stopdetail.Rows.Add(dr)
        '        End If
        '    Next
        '    objcommon.Dispose()
        '    Return t_stopdetail
        'End Function

        'Private Sub GetChange()
        '    Dim conn As New SqlConnection(ConfigurationManager.AppSettings("ConnectionString"))
        '    Dim dt As New DataTable
        '    dt = GetDataGridDataSet()

        '    Dim where As String = "where statusid=" & ConfigurationManager.AppSettings("StopTO") & " and stopid in (" & stopids.Substring(0, stopids.Length - 1) & ")"
        '    Dim sda As New SqlDataAdapter("select stopid,statusid as newstatusid,statusid,TOapprovedby from T_Stop " & where, conn)
        '    Dim sc As New SqlCommand()
        '    sda.UpdateCommand = sc
        '    sc.Connection = conn
        '    sc.CommandText = "SP_ApproveStopTakenOver"
        '    sc.CommandType = CommandType.StoredProcedure
        '    Dim sqlparam(4) As SqlParameter

        '    sqlparam(0) = New SqlParameter("@stopid", SqlDbType.Int)
        '    sqlparam(0).SourceColumn = "stopid"
        '    sqlparam(0).SourceVersion = DataRowVersion.Current
        '    sc.Parameters.Add(sqlparam(0))

        '    sqlparam(1) = New SqlParameter("@newstatusid", SqlDbType.Int)
        '    sqlparam(1).SourceColumn = "newstatusid"
        '    sqlparam(1).SourceVersion = DataRowVersion.Current
        '    sc.Parameters.Add(sqlparam(1))

        '    sqlparam(2) = New SqlParameter("@statusid", SqlDbType.Int)
        '    sqlparam(2).SourceColumn = "statusid"
        '    sqlparam(2).SourceVersion = DataRowVersion.Current
        '    sc.Parameters.Add(sqlparam(2))

        '    sqlparam(3) = New SqlParameter("@TOapprovedby", SqlDbType.Int)
        '    sqlparam(3).SourceColumn = "TOapprovedby"
        '    sqlparam(3).SourceVersion = DataRowVersion.Current
        '    sc.Parameters.Add(sqlparam(3))


        '    Dim ds As New DataSet()
        '    sda.Fill(ds, "T_StopDetail")

        '    For Each itm As DataRow In ds.Tables("T_StopDetail").Rows
        '        itm("newstatusid") = ConfigurationManager.AppSettings("StopActive")
        '        itm("statusid") = ConfigurationManager.AppSettings("StopTO")
        '        itm("TOapprovedby") = Session("userid")
        '    Next

        '    sda.Update(ds, "T_StopDetail")
        '    ds.AcceptChanges()
        '    sda.Dispose()
        '    sc.Dispose()
        '    conn.Close()
        'End Sub

        'Protected Sub btnsubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmit.ServerClick
        '    Try
        '        If GetDataGridCount() >= 1 Then
        '            Call GetChange()
        '            Call BindStopTO(Nothing)
        '            Me.lblmessage.Text = "Taken Over Stops has been rejected successfully."
        '            Dim jscript As String
        '            jscript = "<script language=JavaScript>window.opener.location.reload(); <" & "/" & "script>"
        '            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
        '        Else
        '            Me.lblmessage.Text = "Please select atleast one stop."
        '        End If
        '    Catch ex As Exception
        '        Call TrapError(ex)
        '    Finally
        '        Dim obj As New BrinksArya.BusinessLogicLayer.Common
        '        obj.UpdateStopXml()
        '        obj.Dispose()
        '    End Try
        'End Sub

        'Protected Sub btnSubmitexit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmitexit.ServerClick
        '    Try
        '        If GetDataGridCount() >= 1 Then
        '            Call GetChange()
        '            Dim jscript As String
        '            jscript = "<script language=JavaScript>window.close(); window.opener.location.reload(); <" & "/" & "script>"
        '            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
        '        Else
        '            Me.lblmessage.Text = "Please select atleast one stop."
        '        End If
        '    Catch ex As Exception
        '        Call TrapError(ex)
        '    Finally
        '        Dim obj As New BrinksArya.BusinessLogicLayer.Common
        '        obj.UpdateStopXml()
        '        obj.Dispose()
        '    End Try
        'End Sub
#End Region

        Protected Sub dgapprovestop_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgapprovestop.ItemDataBound
            Dim chkall As CheckBox
            Select Case e.Item.ItemType
                Case ListItemType.Header
                    chkall = CType(e.Item.FindControl("chkall"), CheckBox)
                    chkall.Attributes.Add("OnClick", "SelectAll(this,'" & Me.dgapprovestop.ClientID & "');")


            End Select
        End Sub

        Protected Sub dgapprovestop_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgapprovestop.PageIndexChanged
            Me.dgapprovestop.CurrentPageIndex = e.NewPageIndex
            Call BindStopTO(Nothing)
        End Sub
    End Class
End Namespace
