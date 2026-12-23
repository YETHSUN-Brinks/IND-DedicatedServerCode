Imports System.Data
Imports System.Data.SqlClient
Namespace BASS
    Public Class mraddadhocrun
        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean
        Private imgpath As String
        Private imagebtn As String = "ibBranchid"
        Public atmids As String = ""
        Public ChkdItems As String = ""
        Public SortField As String = ""
        Public ChkBxIndex As String = ""
        Public BxChkd As Boolean = False
        Public CheckedItems As ArrayList
        Public Results() As String
        Protected dgItem As DataGridItem
        Protected WithEvents Button2 As System.Web.UI.WebControls.Button
        Protected CheckBox As System.Web.UI.WebControls.CheckBox
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents vsholdcode As System.Web.UI.WebControls.ValidationSummary
        Protected WithEvents lblmessage As System.Web.UI.WebControls.Label
        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub
#End Region
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            If Not Page.IsPostBack Then
                Try
                    Master.Page.Title = "Assinging Ad Hoc Atm to Master Run"
                    lbltitle.Text = "You are assinging Ad Hoc Atm to Master Run"
                    btnsubmit.Attributes.Add("OnClick", " return CheckB('cbatm','Please select atleast one ATM');")
                    Dim mrid As Integer = Request.QueryString("msid")
                    lblsearch.Text = "where 1=2"
                    GetMasterRunInfo(mrid)
                    bindcustomername(lblbranchid.Text.Trim)
                    BindAtmForMasterRun("atmnumber")
                Catch ex As Exception
                    Call TrapError(ex)
                End Try
            End If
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
            lblatmoff1.Text = itm(0).atmofficer1empname
            lblatmoff2.Text = itm(0).atmofficer2empname
            If itm(0).ismhlock1 = True Then
                CBMH1.Checked = True
            Else
                CBMH1.Checked = False
            End If
            If itm(0).ismhlock2 = True Then
                CBMH2.Checked = True
            Else
                CBMH2.Checked = False
            End If
            If itm(0).issnglock1 = True Then
                CBSNG1.Checked = True
            Else
                CBSNG1.Checked = False
            End If
            If itm(0).issnglock2 = True Then
                CBSNG2.Checked = True
            Else
                CBSNG2.Checked = False
            End If
            If itm(0).manual1 = True Then
                CBMANUAL1.Checked = True
            Else
                CBMANUAL1.Checked = False
            End If
            If itm(0).manual2 = True Then
                CBMANUAL2.Checked = True
            Else
                CBMANUAL2.Checked = False
            End If
            If lblatmoff2.Text = "" Then
                CBMH2.Visible = False
                CBSNG2.Visible = False
                CBMANUAL2.Visible = False
            End If
            obj.Dispose()
        End Sub
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call BindAtmForMasterRun(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call BindAtmForMasterRun(imgbtn.CommandName)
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
        Private Overloads Sub BindAtmForMasterRun(ByVal ComandName As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.AtmForMasterRun
            'buildquery()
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
            Dim GetArray As ArrayList = Obj.GetAtmForMasterRun
            dgatm.DataSource = GetArray
            dgatm.DataBind()
            Obj.Dispose()
        End Sub 'BindAtmForMasterRun


        '********************************************************************
        'dgdepartment_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgatm_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgatm.PageIndexChanged
            dgatm.CurrentPageIndex = e.NewPageIndex
            Call BindAtmForMasterRun(Nothing)
        End Sub 'dgtm_PageIndexChanged

        Private Sub dgatm_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemDataBound

            Dim ibsort As ImageButton
            Dim upper As String
            Dim lower As String
            Dim cb As CheckBox


            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If
                Case ListItemType.Item
                    Dim itemcol As String
                    upper = CType(e.Item.FindControl("lblupper"), Label).Text
                    lower = CType(e.Item.FindControl("lbllower"), Label).Text
                    cb = CType(e.Item.FindControl("cbatm"), CheckBox)
                    CheckLock(upper, lower, cb)
                    If cb.Visible = False Then
                        e.Item.BackColor = System.Drawing.Color.Cyan
                        itemcol = "#33ffff"
                    Else
                        itemcol = "White"
                    End If
                    e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                    e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='" & itemcol.Trim & "';")

                Case (ListItemType.AlternatingItem)
                    Dim altcol As String
                    upper = CType(e.Item.FindControl("lblupper"), Label).Text
                    lower = CType(e.Item.FindControl("lbllower"), Label).Text
                    cb = CType(e.Item.FindControl("cbatm"), CheckBox)
                    CheckLock(upper, lower, cb)
                    If cb.Visible = False Then
                        e.Item.BackColor = System.Drawing.Color.Cyan
                        altcol = "#33ffff"
                    Else
                        altcol = "#eeeeee"
                    End If
                    e.Item.Attributes.Add("onmouseover", "this.style.backgroundColor='" & MOUSEOVERCOLOUR & "';")
                    e.Item.Attributes.Add("onmouseout", "this.style.backgroundColor='" & altcol.Trim & "';")
            End Select

        End Sub 'dgatm_ItemDataBound
        Function CheckLock(ByVal Ulock As String, ByVal Llock As String, ByVal cb As CheckBox)
            If Ulock = "MH" Or Llock = "MH" Then
                If CBMH1.Checked = True Then
                    cb.Visible = True
                Else
                    cb.Visible = False
                    Exit Function
                End If
            End If
            If Ulock = "SG" Or Llock = "SG" Then
                If CBSNG1.Checked = True Then
                    cb.Visible = True
                Else
                    cb.Visible = False
                    Exit Function
                End If
            End If
            If Ulock = "Fixed" Or Llock = "Fixed" Then
                If CBMANUAL1.Checked = True Then
                    cb.Visible = True
                Else
                    cb.Visible = False
                    Exit Function
                End If
            End If
        End Function
        Function GetCheckBoxValues() As String
            CheckedItems = New ArrayList
            For Each dgItem In dgatm.Items
                ChkBxIndex = dgatm.DataKeys(dgItem.ItemIndex)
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

        Private Sub dgatm_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgatm.ItemCreated

        End Sub
        Private Sub btnsubmit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsubmit.Click
            Dim atmids As String
            Try
                atmids = GetCheckBoxValues()
                Response.Redirect("mrupdateatm.aspx?flg=1&mid=" & Request.QueryString("msid") & "&atmids=" & atmids)
                ' Server.Transfer("mrupdateatm.aspx?flg=1&mid=64 &atmids=" & atmids)
            Catch ex As Exception
            Finally
                atmids = Nothing
            End Try
        End Sub
        'Private Sub btnsubmit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsubmit.Click
        '    Dim obj As New BrinksArya.BusinessLogicLayer.MasterRun
        '    Dim i As Integer
        '    obj.masterrunid = Request.QueryString("mid")
        '    obj.atmids = GetCheckBoxValues()
        '    i = obj.UpdateMRATM()
        '    obj.Dispose()
        '    If i = 0 Then
        '        Server.Transfer("mrupdateatm.aspx?flg=1&mid=" & Request.QueryString("mid"))
        '    End If
        'End Sub
        Sub bindcustomername(ByVal branchid As Integer)
            Dim Objcustomername As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
            Objcustomername.WhereClause = " where branchid=" & branchid
            ddlcustomer.DataSource = Objcustomername.GetBranchCustomer(True)
            ddlcustomer.DataBind()
            Objcustomername.Dispose()
        End Sub

        Protected Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Try
                Dim strQuery As New StringBuilder
                Dim Objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
                'strQuery.Append(" where atmid not in (select atmid from t_masterrunatm where masterrunid=" & Request.QueryString("msid") & " and updated=1)")

                If Convert.ToInt32(ddlcustomer.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE customerid = " & Objcommon.StringHandler(ddlcustomer.SelectedItem.Value)) Else strQuery.Append(" and customerid = " & Objcommon.StringHandler(ddlcustomer.SelectedItem.Value))
                End If

                If Not txtatmid.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE atmnumber like '%" & Objcommon.StringHandler(txtatmid.Text.Trim) & "%'") Else strQuery.Append(" and atmnumber like '%" & Objcommon.StringHandler(txtatmid.Text.Trim) & "%'")
                End If
                If Not txtroute.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE routeno like '%" & Objcommon.StringHandler(txtroute.Text.Trim) & "%'") Else strQuery.Append(" and routeno like '%" & Objcommon.StringHandler(txtroute.Text.Trim) & "%'")
                End If

                If Not lblbranchid.Text.Trim.Equals("") Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid like '%" & Objcommon.StringHandler(lblbranchid.Text.Trim) & "%' ") Else strQuery.Append(" and branchid like '%" & Objcommon.StringHandler(lblbranchid.Text.Trim) & "%'")
                End If
                '   Obj.WhereClause = "where branchid='" & lblbranchid.Text.Trim & "' and routeid='" & lblrouteid.Text.Trim & "' and atmid not in (select atmid from t_dailyrun where dailyrunid=" & drid & " and updated=1)"
                lblsearch.Text = strQuery.ToString
                BindAtmForMasterRun("atmnumber")
            Catch ex As Exception
                Call TrapError(ex)
            End Try

        End Sub
        Sub buildquery()
            Dim strQuery As New StringBuilder
            Dim Objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common

            If Convert.ToInt32(ddlcustomer.SelectedItem.Value) > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE customerid = " & Objcommon.StringHandler(ddlcustomer.SelectedItem.Value)) Else strQuery.Append(" and customerid = " & Objcommon.StringHandler(ddlcustomer.SelectedItem.Value))
            End If

            If Not txtatmid.Text.Trim.Equals("") Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE atmnumber like '%" & Objcommon.StringHandler(txtatmid.Text.Trim) & "%'") Else strQuery.Append(" and atmnumber like '%" & Objcommon.StringHandler(txtatmid.Text.Trim) & "%'")
            End If
            If Not txtroute.Text.Trim.Equals("") Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE routeno like '%" & Objcommon.StringHandler(txtroute.Text.Trim) & "%'") Else strQuery.Append(" and routeno like '%" & Objcommon.StringHandler(txtroute.Text.Trim) & "%'")
            End If

            If Not lblbranchid.Text.Trim.Equals("") Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE branchid like '%" & Objcommon.StringHandler(lblbranchid.Text.Trim) & "%' ") Else strQuery.Append(" and branchid like '%" & Objcommon.StringHandler(lblbranchid.Text.Trim) & "%'")
            End If
            '   Obj.WhereClause = "where branchid='" & lblbranchid.Text.Trim & "' and routeid='" & lblrouteid.Text.Trim & "' and atmid not in (select atmid from t_dailyrun where dailyrunid=" & drid & " and updated=1)"
            lblsearch.Text = strQuery.ToString
        End Sub

        Protected Sub btnsubmit_DataBinding(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmit.DataBinding

        End Sub
    End Class

End Namespace
