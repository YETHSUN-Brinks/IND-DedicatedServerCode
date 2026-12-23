Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Namespace BASS
    Public Class traddstop
        Inherits System.Web.UI.Page
        Private Image_Name As String
        Private Image As String
        Public CheckedItems As ArrayList
        Protected dgItem As DataGridItem
        Private ChkBxIndex As String
        Protected WithEvents CheckBox As System.Web.UI.WebControls.CheckBox
        Public Results() As String
        Public atmids As String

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

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            Try
                If Not Page.IsPostBack Then
                    Master.Page.Title = "Assinging Stops to Temp/daily Run"
                    lbltitle.Text = "You are assinging Stops to Temp/daily Run"
                    Dim drid As String = Request.QueryString("drid")
                    btnsubmit.Attributes.Add("OnClick", " return CheckB('cbatm','Please select atleast one Stop');")
                    GetMasterRunInfo(drid)
                    Call FillServiceType()
                    If Request.QueryString("rid") = 3 And Request.QueryString("dcv") = 1 Then
                        bindcustomernamedcv()
						 If ddlcustomer.SelectedItem.Value = "" Then
                            ddlcustomer.SelectedItem.Value = "0"
                        End If
                    Else
                        bindcustomername(lblbranchid.Text.Trim)
                    End If
                    'lblsearch.Text = "where routeid ='" & lblrouteid.Text.Trim & "'" & "and statusid=46 & "'))"
                    lblsearch.Text = "where routeid ='" & lblrouteid.Text.Trim & "' and statusid=46"
                    'BindAtmForMasterStop("stopdesc")
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Sub FillServiceType()
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype
            ddlservicetype.DataSource = obj.Getservicetype(True)
            ddlservicetype.DataBind()
            obj.Dispose()
        End Sub
        Sub GetMasterRunInfo(ByVal drid As String)
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRun
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            obj.WhereClause = " where dailyrunid='" & drid & "'"
            itm = obj.GetDailyRun(False)
            lblbranch.Text = itm(0).branchname
            lblbranchid.Text = itm(0).branchid
            lblmrno.Text = itm(0).runno
            lblrouteid.Text = itm(0).routeid
            obj.Dispose()
        End Sub
       
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindAtmForMasterStop(imgbtn.CommandName)
        End Sub
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindAtmForMasterStop(imgbtn.CommandName)
        End Sub
        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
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
        Private Sub TrapError(ByVal ErrException As Exception)
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            ObjCommon.RegisterError(ErrException, Request.Path)
            Dim ErrNo As Integer = Err.Number
            Dim ErrSource As String = ErrException.Source
            Dim ErrMessage As String = ErrException.Message
            ObjCommon.Dispose()
            Call TrapError(ErrNo, ErrMessage, ErrSource)
        End Sub 'TrapError

        '*****************************************************************************
        'TTrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String)
            Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
            Server.Transfer("../../ErrMessage.aspx")
        End Sub 'TrapError
        Private Overloads Sub BindAtmForMasterStop(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.Stops

            Obj.WhereClause = lblsearch.Text

            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Obj.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN1
            Else
                Obj.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP1
            End If

            Dim GetArray As ArrayList = Obj.GetStops(False)
            dgstop.DataSource = GetArray
            dgstop.DataBind()

            ' Get and Sets the record count and page defenition
            '   Call PagePosition.PageInfo(dgatm.PageCount, dgatm.CurrentPageIndex, GetArray.Count)

            Obj.Dispose()

        End Sub 'BindAtmForMasterRun
		
		 Private Overloads Sub BindAtmForMasterStopDCV(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.Stops

            Obj.WhereClause = lblsearch.Text

            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                Obj.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN1
            Else
                Obj.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP1
            End If

            Dim GetArray As ArrayList = Obj.GetStopsDCV(False)
            dgstop.DataSource = GetArray
            dgstop.DataBind()

            ' Get and Sets the record count and page defenition
            '   Call PagePosition.PageInfo(dgatm.PageCount, dgatm.CurrentPageIndex, GetArray.Count)

            Obj.Dispose()

        End Sub 'BindAtmForMasterRun

        Private Sub dgstop_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgstop.ItemDataBound
            Dim ibsort As ImageButton
            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If
            End Select
        End Sub

        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Try
                Dim str As New StringBuilder
                Dim Objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common

                If (Request.QueryString("rid") = 3 Or Request.QueryString("rid") = 2) And Request.QueryString("dcv") = 1 Then
                    If Convert.ToInt32(ddlcustomer.SelectedItem.Value) > 0 Then
                        If str.Length = 0 Then str.Append(" WHERE customerid = " & Objcommon.StringHandler(ddlcustomer.SelectedItem.Value)) Else str.Append(" and customerid = " & Objcommon.StringHandler(ddlcustomer.SelectedItem.Value))
                    End If
                Else

                    If Request.QueryString("rid") = 5 Then
                        If Convert.ToInt32(ddlcustomer.SelectedItem.Value) > 0 Then
                            If str.Length = 0 Then str.Append(" WHERE customerid = " & Objcommon.StringHandler(ddlcustomer.SelectedItem.Value)) Else str.Append(" and customerid = " & Objcommon.StringHandler(ddlcustomer.SelectedItem.Value))
                        Else
                            If str.Length = 0 Then str.Append(" WHERE customerid = 30") Else str.Append(" and customerid = 30")
                        End If
                    Else
                        If Convert.ToInt32(ddlcustomer.SelectedItem.Value) > 0 Then
                            If str.Length = 0 Then str.Append(" WHERE customerid = " & Objcommon.StringHandler(ddlcustomer.SelectedItem.Value)) Else str.Append(" and customerid = " & Objcommon.StringHandler(ddlcustomer.SelectedItem.Value))
                        End If
                    End If
                End If

                If Request.QueryString("dcv") = 1 Then
                    If str.Length = 0 Then
                        str.Append("where stoptypeid = 11 and isnull(substoptypeid,0) not in (2,3) ")
                    Else
                        str.Append(" and  stoptypeid = 11 and isnull(substoptypeid,0) not in (2,3) ")
                    End If
                Else
                    If str.Length = 0 Then
                        str.Append("where stoptypeid <> 11 and isnull(substoptypeid,0) not in (2,3) ")
                    Else
                        str.Append(" and  stoptypeid <> 11 and isnull(substoptypeid,0) not in (2,3) ")
                    End If
                End If

                If str.Length = 0 Then
                    str.Append("where branchid='" & lblbranchid.Text.Trim & "'")
                Else
                    str.Append(" and  branchid='" & lblbranchid.Text.Trim & "'")
                End If

                If str.Length = 0 Then
                    str.Append("where  statusid=46 ")
                Else
                    str.Append(" and statusid=46 ")
                End If

                If Not txtsstopname.Text = "" Then
                    If str.Length = 0 Then
                        str.Append("where stopdesc like '%" & txtsstopname.Text & "%'")
                    Else
                        str.Append("and stopdesc like '%" & txtsstopname.Text & "%'")
                    End If
                End If
                If Not txtstopid.Text = "" Then
                    If str.Length = 0 Then
                        str.Append("where stopname like '%" & txtstopid.Text & "%'")
                    Else
                        str.Append("and stopname like '%" & txtstopid.Text & "%'")
                    End If
                End If
                If Not txtrouteno.Text = "" Then
                    If str.Length = 0 Then
                        str.Append("where routeno ='" & txtrouteno.Text & "'")
                    Else
                        str.Append("and routeno ='" & txtrouteno.Text & "'")
                    End If
                End If

                If Not txtslocation.Text = "" Then
                    If str.Length = 0 Then
                        str.Append("where locationname like '%" & txtslocation.Text & "%'")
                    Else
                        str.Append("and locationname like '%" & txtslocation.Text & "%'")
                    End If
                End If

                If Not txtslandmark.Text = "" Then
                    If str.Length = 0 Then
                        str.Append("where landmarkname like '%" & txtslandmark.Text & "%'")
                    Else
                        str.Append("and landmarkname like '%" & txtslandmark.Text & "%'")
                    End If
                End If

                If Not txtscity.Text = "" Then
                    If str.Length = 0 Then
                        str.Append("where cityname like '%" & txtscity.Text & "%'")
                    Else
                        str.Append("and cityname like '%" & txtscity.Text & "%'")
                    End If
                End If

                If Not txtskm.Text = "" Then
                    If str.Length = 0 Then
                        str.Append("where distencekm like '%" & txtskm.Text & "%'")
                    Else
                        str.Append("and distencekm like '%" & txtskm.Text & "%'")
                    End If
                End If

                If Not ddlservicetype.SelectedValue = 0 Then
                    If str.Length = 0 Then
                        str.Append("where servicetype like '%" & ddlservicetype.SelectedItem.Text & "%'")
                    Else
                        str.Append("and servicetype like '%" & ddlservicetype.SelectedItem.Text & "%'")
                    End If
                End If

                lblsearch.Text = str.ToString
                If Request.QueryString("dcv") = 1 Then
                    BindAtmForMasterStopDCV("stopdesc")
                Else
                    BindAtmForMasterStop("stopdesc")
                End If

            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Function GetCheckBoxValues() As String
            CheckedItems = New ArrayList
            For Each dgItem In dgstop.Items
                ChkBxIndex = dgstop.DataKeys(dgItem.ItemIndex)
                CheckBox = dgItem.FindControl("cbatm")
                If CheckBox.Checked Then
                    CheckedItems.Add(ChkBxIndex.ToString())
                Else
                    CheckedItems.Remove(ChkBxIndex.ToString())
                End If
            Next
            Results = CheckedItems.ToArray(GetType(String))
            atmids = String.Join(",", Results)
            Return atmids
        End Function
        Sub bindcustomername(ByVal branchid As Integer)
            Dim Objcustomername As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
            Dim objcustomerid As String
            objcustomerid = 30

            If Request.QueryString("rid") = 5 Then
                Objcustomername.WhereClause = " where branchid=" & branchid & " and customerid=" & objcustomerid
            Else
                Objcustomername.WhereClause = " where branchid=" & branchid
            End If
            'ddlcustomer.DataSource = Objcustomername.GetBranchCustomer(True)
            Objcustomername.OrderBy = " order by customername"
            ddlcustomer.DataSource = Objcustomername.GetDistinctBranchCustomer(True)
            ddlcustomer.DataBind()
            Objcustomername.Dispose()
        End Sub
        Sub bindcustomernamedcv()
            Dim Objcustomername As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
            'Dim objcustomerid As String
            'objcustomerid = 30
            'Objcustomername.WhereClause = " where branchid=" & branchid
            'ddlcustomer.DataSource = Objcustomername.GetBranchCustomer(True)
            Objcustomername.OrderBy = " order by customername"
            ddlcustomer.DataSource = Objcustomername.GetDistinctBranchCustomerDCV(True)
            ddlcustomer.DataBind()
            Objcustomername.Dispose()
        End Sub
        Private Sub btnsubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmit.Click
            Dim stopids As String
            stopids = GetCheckBoxValues()
            Server.Transfer("trupdatestops.aspx?flg=1&drid=" & Request.QueryString("drid") & "&stopids=" & stopids & "&rid=" & Request.QueryString("rid") & "&dcv=" & Request.QueryString("dcv")) 'Request.QueryString("mid") for 187
        End Sub

    End Class

End Namespace
