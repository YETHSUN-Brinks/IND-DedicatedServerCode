Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Namespace BASS
    Public Class mraddstop
        Inherits System.Web.UI.Page
        Private Image_Name As String
        Private Image As String
        Public CheckedItems As ArrayList
        Protected dgItem As DataGridItem
        Private ChkBxIndex As String
        Protected WithEvents CheckBox As System.Web.UI.WebControls.CheckBox
        Public Results() As String
        Public atmids As String
        Private BranchID As Integer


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
                    Master.Page.Title = "Assinging Stops to Master Run"
                    lbltitle.Text = "You are assinging Stops to Master Run"
                    Dim mrid As Integer = Request.QueryString("msid")
                    btnsubmit.Attributes.Add("OnClick", " return CheckB('cbatm','Please select atleast one Stop');")
                    GetMasterRunInfo(mrid)
                    Call FillServiceType()

                    If Me.hdnisDCVRoute.Value = 1 Then
                        lblsearch.Text = "where routeid ='" & lblrouteid.Text.Trim & "'" & "and statusid=46 and branchid= " & lblbranchid.Text & " and stoptypeid = 11 "
                    Else
                        lblsearch.Text = "where routeid ='" & lblrouteid.Text.Trim & "'" & "and statusid=46 and branchid= " & lblbranchid.Text
                    End If

                    BindAtmForMasterStop("routeid,stopdesc")
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try

        End Sub
        Private Sub FillServiceType()
            Dim obj As New BrinksArya.BusinessLogicLayer.servicetype

            If Me.hdnisDCVRoute.Value = 1 Then
                obj.WhereClause = " where servicetypeid = 229"
            End If

            ddlservicetype.DataSource = obj.Getservicetype(True)
            ddlservicetype.DataBind()
            obj.Dispose()
        End Sub
        Sub GetMasterRunInfo(ByVal mrid As Integer)
            Dim obj As New BrinksArya.BusinessLogicLayer.MasterRun
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.MasterRunColloection
            obj.WhereClause = " where masterrunid=" & mrid
            itm = obj.GetMasterRun
            lblbranch.Text = itm(0).branchname
            lblbranchid.Text = itm(0).branchid
            lblmrno.Text = itm(0).runno
            lblrouteid.Text = itm(0).routeid
            BranchID = itm(0).branchid
            Me.hdnisDCVRoute.Value = itm(0).isdcvroute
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
            'Obj.WhereClause = "where branchid='" & lblbranchid.Text.Trim & "' and routeid='" & lblrouteid.Text.Trim & "' and atmid not in (select atmid from t_masterrunatm where masterrunid=" & 187 & " and updated=1)"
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
                If str.Length = 0 Then
                    'str.Append("where  statusid=46  and  (stopid not in(select stopid from V_masterrunstop where masterrunid ='" & Request.QueryString("msid") & "'))")
                    str.Append("where  statusid=46 ")
                Else
                    'str.Append(" and statusid=46 and (stopid not in(select stopid from V_masterrunstop where masterrunid ='" & Request.QueryString("msid") & "'))")
                    str.Append(" and statusid=46 ")
                End If

                If Not txtrouteno.Text = "" Then
                    If str.Length = 0 Then
                        str.Append("where routeno like '%" & txtrouteno.Text & "%'")
                    Else
                        str.Append("and routeno like '%" & txtrouteno.Text & "%'")
                    End If
                End If

                If Not txtsstopname.Text = "" Then
                    If str.Length = 0 Then
                        str.Append("where stopname like '%" & txtsstopname.Text & "%'")
                    Else
                        str.Append("and stopname like '%" & txtsstopname.Text & "%'")
                    End If
                End If

                If Not txtstopdesc.Text = "" Then
                    If str.Length = 0 Then
                        str.Append("where stopdesc like '%" & txtstopdesc.Text & "%'")
                    Else
                        str.Append("and stopdesc like '%" & txtstopdesc.Text & "%'")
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

                If Me.hdnisDCVRoute.Value = 1 Then
                    If str.Length = 0 Then
                        str.Append(" where stoptypeid = 11 ")
                    Else
                        str.Append("and stoptypeid = 11 ")
                    End If
                Else
                    str.Append("and stoptypeid <> 11 ")
                End If

                If str.Length = 0 Then
                    str.Append("where branchid = " & lblbranchid.Text)
                Else
                    str.Append("and branchid = " & lblbranchid.Text)
                End If

                lblsearch.Text = str.ToString
                BindAtmForMasterStop("routeid,stopdesc")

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
        Private Sub btnsubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmit.Click
            Dim stopids As String
            stopids = GetCheckBoxValues()
            Server.Transfer("mrupdatestops.aspx?flg=1&msid=" & Request.QueryString("msid") & "&stopids=" & stopids) 'Request.QueryString("mid") for 187
        End Sub

    End Class

End Namespace
