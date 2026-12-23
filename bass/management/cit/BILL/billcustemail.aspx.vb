Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS.BrinksArya.BusinessLogicLayer.email


Namespace BASS

    Public Class billcustemail
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean
        Private bSearch As Boolean
        Private Image As String
        Private Image_Name As String = Nothing
        Private drid As String
        Private currpage As Integer
        Protected WithEvents dlbc1 As System.Web.UI.WebControls.DataList
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub

        Protected WithEvents PagePosition As pagecount
        Protected WithEvents lbprev As System.Web.UI.WebControls.HyperLink
        Protected WithEvents lbnext As System.Web.UI.WebControls.HyperLink
        Protected WithEvents cmddel As System.Web.UI.WebControls.ImageButton




        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetValue As Integer
            Master.Page.Title = "Bill To Customer Email ID"
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                ddlbillcust.Focus()
                '000
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("billcustdt.aspx")



                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            Me.ddlbillcust.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                            Call bindbillcust()
                            lblsearch.Text = " where 1=2"
                            'lblsearch.Text = " where branchid = " & Session("branchid") & " and rundate='" & Now.Today & "'"
                            Call bindbillcustdt("BillToCustomer")
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If ViewFlag Then Server.Transfer("../../../blankpage.aspx")
            End Try


        End Sub
        Private Sub bindbillcustdt(ByVal ComandName As String)
            Dim objMr As New BASS.BrinksArya.BusinessLogicLayer.BillToCustDt
            Dim objpds As New PagedDataSource
            If Not ComandName Is Nothing Then SortOrder = ComandName
            ' Toggle sort order
            If Not SortAscending Then
                objMr.OrderBy = "Order by " & SortOrder & " desc "
                Image = IMAGE_DOWN
            Else
                objMr.OrderBy = "Order by " & SortOrder
                Image = IMAGE_UP
            End If

            If (ViewState("currpage") = 0) Then
                currpage = 1
                ViewState("currpage") = 1
            Else
                currpage = ViewState("currpage")
            End If

            objMr.WhereClause = lblsearch.Text
            objpds.DataSource = objMr.GetBillToCustomerEmail(False)
            objpds.AllowPaging = True
            objpds.PageSize = 5
            objpds.CurrentPageIndex = currpage - 1

            If (objpds.DataSourceCount <= ((currpage - 1) * 5)) Then
                currpage = 1
                objpds.CurrentPageIndex = currpage - 1
            End If

            lblpagecount.Text = "Total Count = " & objpds.DataSourceCount & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Page&nbsp;&nbsp;" & currpage & "&nbsp;Of&nbsp;" & objpds.PageCount
            dlbc.DataSource = objpds
            dlbc.DataBind()
            dlbc.Dispose()
            ViewState("pagecount") = objpds.PageCount
            If (ViewState("currpage") = 1) Then
                ddlpages.Items.Clear()
                Fillpages()
            End If
            'lblpagecount.Text = "Total Count = " & objpds.DataSourceCount & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Page&nbsp;&nbsp;" & currpage & "&nbsp;Of&nbsp;" & objpds.PageCount
            'Call bindrunno(Me.ddlbranch.SelectedValue)
        End Sub
        Private Sub Fillpages()
            Dim i As Integer
            For i = 1 To ViewState("pagecount")
                ddlpages.Items.Add(i)
            Next
        End Sub

        Sub bindbillcust()

            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            ' Objbranch.WhereClause = session("BRANCH_IDS")
            Me.ddlbillcust.DataSource = Objbranch.GetCitCustomer(True)
            Me.ddlbillcust.DataBind()


        End Sub

        'Function UpdateEmail() As String
        '    Dim dgItem As DataListItem
        '    'Dim CheckBox As CheckBox

        '    Dim ChkdItems As String = ""
        '    Dim SortField As String = ""
        '    Dim ChkBxIndex As String = ""
        '    Dim BxChkd As Boolean = False
        '    Dim toemailid, ccemailid As TextBox
        '    Dim em As New email


        '    ' CheckedItems = New ArrayList

        '    For Each dgItem In dlbc1.Items
        '        ChkBxIndex = dlbc1.DataKeys(dgItem.ItemIndex)
        '        toemailid = dgItem.FindControl("TextBox1")
        '        ccemailid = dgItem.FindControl("TextBox2")
        '        'CheckBox = dgItem.FindControl("cbcity")
        '        'If CheckBox.Checked Then
        '        If toemailid.Text.Trim <> "" Then
        '            em.billtocustomerid = ddlbillcust.SelectedItem.Value
        '            em.toemailid = toemailid.Text
        '            em.ccemailid = ccemailid.Text
        '            'em.cityid = ChkBxIndex
        '            em.update()
        '        End If
        '        'Else
        '        'End If
        '    Next
        'End Function

        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub

        Public Function bindBillToCustDt(ByVal billtocustomerid As Integer) As SqlDataReader
            Dim objdr As New BASS.BrinksArya.BusinessLogicLayer.BillToCustDt
            objdr.WhereClause = " where  billtocustomerid=" & billtocustomerid
            Return objdr.GetBillToCustEmail
        End Function

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Dim imgbtn As ImageButton = CType(sender, ImageButton)
            Image_Name = imgbtn.CommandArgument
            Call bindbillcustdt(imgbtn.CommandName)
        End Sub

        '*****************************************************************************************
        'SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) sort the datagrid
        '*****************************************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Dim imgbtn As LinkButton = CType(sender, LinkButton)
            Image_Name = imgbtn.CommandArgument
            Call bindbillcustdt(imgbtn.CommandName)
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

        Protected Sub BillSrDelete(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)

            Dim Obj As New BrinksArya.BusinessLogicLayer.BillToCustDt
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Try
                Dim btcdtlid As Integer = CType(sender, ImageButton).CommandName
                Obj.btcdtlid = btcdtlid
                Obj.flag = 1
                ExceptionId = Obj.DeleteEmail
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call bindbillcustdt(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Obj.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub

        Protected Sub BillSrupdate(ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs)


            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            'Dim ChkBxIndex As String = ""
            Dim cityname As String = ""
            Dim bcustmailid As Label

            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.email
            'Dim e1 As System.Web.UI.WebControls.DataListItemEventArgs
            'Dim dVal As Integer
            'Dim dgItem As DataListItem
            Dim toemailid, ccemailid As String
            Try
                bcustmailid = CType(e.Item.FindControl("lblbcustmailid"), Label)
                'Dim btcdtlid As Integer = dlbc1.DataKeys(e.Item.ItemIndex)
                obj.bcustmailid = bcustmailid.Text
                toemailid = CType(e.Item.FindControl("TextBox1"), TextBox).Text
                ccemailid = CType(e.Item.FindControl("TextBox2"), TextBox).Text


                obj.toemailid = toemailid
                obj.ccemailid = ccemailid
                ''em.cityid = ChkBxIndex
                obj.Update()


            Catch er As Exception
                Call TrapError(er)
            Finally
                Obj.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub
        Protected Sub BillToDelete(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs)
            'o
            Dim Obj As New BrinksArya.BusinessLogicLayer.BillToCustDt
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim ExceptionId As Integer
            Dim ErrMsg As String = ""
            Dim bcustmailid As Label

            Try
                'Dim btcdtlid As String = dlbc1.DataKeys(e.Item.ItemIndex)
                'Obj.btcdtlid = btcdtlid
                bcustmailid = CType(e.Item.FindControl("lblbcustmailid"), Label)
                Obj.btcdtlid = bcustmailid.Text
                Obj.flag = 0
                ExceptionId = Obj.DeleteEmail
                If ExceptionId < 0 Then
                    ErrMsg = ObjCommon.GetException(ExceptionId, Session("ConnectionString"))
                Else
                    Call bindbillcustdt(Nothing) ' Binds the datagrid with remainig record
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                Obj.Dispose()
                ObjCommon.Dispose()
                If ExceptionId < 0 And ErrMsg <> Nothing Then Call TrapError(ErrMsg)
            End Try
        End Sub

        Public Sub dlbc1_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dlbc1.ItemCommand
            Try
                If TypeOf e.CommandSource Is ImageButton Then
                    Dim cmd As String = CType(e.CommandSource, ImageButton).AlternateText
                    If cmd = "Delete" Then
                        Call BillToDelete(source, e)
                    End If
                End If
                If TypeOf e.CommandSource Is ImageButton Then
                    Dim cmd As String = CType(e.CommandSource, ImageButton).AlternateText
                    If cmd = "Update" Then
                        Call Me.BillSrupdate(e)

                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try


        End Sub
        Public Sub dlbc1_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dlbc1.ItemDataBound
            Dim cmddel2 As ImageButton

            Select Case e.Item.ItemType

                Case ListItemType.Item
                    cmddel2 = CType(e.Item.FindControl("cmddel2"), ImageButton)
                    cmddel2.Attributes.Add("onclick", "return getconfirm();")
                Case ListItemType.AlternatingItem
                    cmddel2 = CType(e.Item.FindControl("cmddel2"), ImageButton)
                    cmddel2.Attributes.Add("onclick", "return getconfirm();")
            End Select

        End Sub

      
        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Dim strQuery As New StringBuilder
            Dim Objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Try
                ViewState("currpage") = 0
                ViewState("pagecount") = 0
                ddlpages.Items.Clear()
                'Me.dgbill.CurrentPageIndex = 0
                If Convert.ToInt32(Me.ddlbillcust.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE billtocustomerid='" & Objcommon.StringHandler(Me.ddlbillcust.SelectedItem.Value) & "'") Else strQuery.Append(" and billtocustomerid='" & Objcommon.StringHandler(ddlbillcust.SelectedItem.Value) & "'")
                End If
                lblsearch.Text = strQuery.ToString

                Call bindbillcustdt(Nothing)
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                Objcommon.Dispose()
            End Try
        End Sub
        Private Sub dlbc_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles dlbc.ItemDataBound
            Dim cmddel As ImageButton

            Dim ibsort As ImageButton


            Select Case e.Item.ItemType
                Case ListItemType.Header
                    If Not Image_Name Is Nothing Then
                        ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                        ibsort.ImageUrl = ".." & Image
                        ibsort.Visible = True
                    End If

                Case ListItemType.Item

                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")

                Case (ListItemType.AlternatingItem)

                    cmddel = CType(e.Item.FindControl("cmddel"), ImageButton)
                    cmddel.Attributes.Add("onclick", "return getconfirm();")

            End Select

        End Sub
        Private Sub ddlpages_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlpages.SelectedIndexChanged
            ViewState("currpage") = ddlpages.SelectedItem.Text
            bindbillcustdt(Nothing)
        End Sub

       

        'Protected Sub btnupdate_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs)
        '    Call UpdateEmail()
        'End Sub

        'Private Sub dlbc1_UpdateCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dlbc1.UpdateCommand
        '    Dim ddl As DropDownList
        '    Dim serviceid As Label
        '    Dim at As TextBox
        '    Dim mratmid As Integer
        '    Dim ChkBxIndex As String = ""
        '    Dim cityname As String = ""
        '    Dim dVal As Integer
        '    Dim dgItem As DataListItem
        '    Dim toemailid, ccemailid As TextBox
        '    Me.lbapex.Attributes.Add("OnClick", DATE_CHECK & "('txtstatusdate','Handed Over');")
        '    Me.txtstatusdate.Attributes.Add("OnKeyPress", DATE_NUMBER)
        '    Me.txtstatusdate.Attributes.Add("OnBlur", DATE_CHECK & "('txtstatusdate','Handed Over');")

        '    Try

        '        ChkBxIndex = dlbc1.DataKeys(e.Item.ItemIndex)
        '        ddl = CType(e.Item.FindControl("ddlservice"), DropDownList)
        '        serviceid = CType(e.Item.FindControl("lblserviceid"), Label)
        '        at = CType(e.Item.FindControl("txtat"), TextBox)
        '        Dim btcdtlid As Integer = CType(source, ImageButton).CommandName
        '        toemailid = CType(e.Item.FindControl("TextBox1"), TextBox)
        '        ccemailid = CType(e.Item.FindControl("TextBox2"), TextBox)
        '        Dim obj As New email
        '        If toemailid.Text.Trim <> "" Then
        '            obj.bcustmailid = btcdtlid
        '            obj.billtocustomerid = ddlbillcust.SelectedItem.Value.Trim
        '            obj.cityname = CType(e.Item.FindControl("lblsrcust"), Label).Text
        '            obj.toemailid = toemailid.Text
        '            obj.ccemailid = ccemailid.Text
        '            em.cityid = ChkBxIndex
        '            obj.update()
        '        End If
        '        obj.masterrunatmid = mratmid 'Request.QueryString("mraid")
        '        obj.masterrunid = Request.QueryString("mid")
        '        obj.atmid = mratmid
        '        obj.servicetypeid = ddl.SelectedItem.Value.Trim
        '        obj.arrivaltime = at.Text.Trim
        '        obj.AddedBy = Session("UserId")
        '        If Request.QueryString("flg") = 1 Then
        '            dVal = obj.MRAtmSave
        '        Else
        '            dVal = obj.UpdateMRATM
        '        End If

        '        If dVal >= 0 Then
        '            lblmessage.Text = REC_ADDED
        '        ElseIf dVal = -2 Then
        '            lblmessage.Text = REC_EXISTS
        '        Else
        '            lblmessage.Text = CONTACT_ADMIN
        '        End If
        '        dgatm.EditItemIndex = -1

        '        BindAtmForMasterRun(Nothing)
        '    Catch er As Exception
        '        Call TrapError(er)
        '    End Try
        'End Sub

        'Public Sub dlbc1_UpdateCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dlbc1.UpdateCommand

        'End Sub
    End Class

End Namespace
