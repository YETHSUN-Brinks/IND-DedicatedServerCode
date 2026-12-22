Imports System.IO
Imports System
Imports System.Collections
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls
Imports Admin.BrinksArya.BusinessLogicLayer
Imports Admin.BrinksArya.BusinessLogicLayer.Collections
Namespace Admin
    Public Class editgrouppage
        Inherits System.Web.UI.Page
        Protected WithEvents rfvGroup As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents rfvPage As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents lbsubmit As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents cblPermission As System.Web.UI.WebControls.CheckBoxList
        'Protected WithEvents rfvPermission As System.Web.UI.WebControls.RequiredFieldValidator
        Private Editflg As String
        Private GroupId As Integer
        Private Image_Name As String = Nothing
        Private Image As String
        Private ViewFlag As Boolean = True
        Protected WithEvents atype As AccessTypeControl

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
            Dim RetValue As Integer
            Dim ObjAuthorize As New Admin.BrinksArya.BusinessLogicLayer.Authorize
            Try
                ddlGroup.Focus()
                Master.Page.Title = " Edit Group Page"
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    ObjAuthorize.PageName = "grouppage.aspx"
                    ObjAuthorize.UserName = Session("UserName")
                    ObjAuthorize.GroupId = Session("GroupId")
                    RetValue = ObjAuthorize.GetPermission
                    'RetValue = 15
                    If RetValue >= 0 Then
                        If Editflg = "1" Then
                            If (RetValue And 1) / 1 Then
                                Session("IsAddAllowed") = (RetValue And 2) / 2
                                Session("IsEditAllowed") = (RetValue And 4) / 4
                                Session("IsDeleteAllowed") = (RetValue And 8) / 8
                                Call BindGroup()
                                GroupId = Session("GroupId")
                                ddlGroup.Items.FindByValue(GroupId).Selected = True
                                ' Populate Page list box
                                dgPage.CurrentPageIndex = 0
                                dgPage.PagerStyle.Mode = PagerMode.NumericPages
                                dgPage.PageSize = PAGE_SIZE
                                dgPage.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                                'Ading new record
                                lbltitle.Text = "You are adding new Group Permission"
                                Call BindPage(Session("GroupId"), "PageId")
                                ViewFlag = True
                            Else
                                ViewFlag = False
                            End If
                        ElseIf Editflg = "2" Then
                            If (RetValue And 4) / 4 Then
                                Dim PageId As Integer = Request.QueryString("Pid")
                                GroupId = Request.QueryString("id")
                                ddlGroup.Enabled = False
                                Call BindPage(GroupId, "PageId")
                                lbltitle.Text = "You are modifying Group Permission information"
                                Call GetGroupPage(GroupId, PageId)
                                ViewFlag = True
                            Else
                                ViewFlag = False
                            End If
                        End If
                    Else
                        ViewFlag = False
                    End If
                    ibsearch.Attributes.Add("onclick", "return getListSelectedValues();")
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                ObjAuthorize.Dispose()
                If ViewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        '*************************************************************
        'BindGroup() binds data to drop down box
        '*************************************************************
        Private Sub BindGroup()
            Dim ObjGroup As New BrinksArya.BusinessLogicLayer.Group
            Try
                ddlGroup.DataSource = ObjGroup.GetGroup(True)
                ddlGroup.DataBind()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        '*************************************************************
        'BindPage() binds data to drop down box
        '*************************************************************
        Private Sub BindPage(ByVal nGId As Integer, ByVal ComandName As String)
            Dim ObjPage As New BrinksArya.BusinessLogicLayer.Page
            Try
                If Not ComandName Is Nothing Then SortOrder = ComandName
                ' Toggle Sort Order
                If Not SortAscending Then
                    ObjPage.OrderBy = " Order by " & SortOrder & " desc "
                    ObjPage.OrderBy = " Order by " & SortOrder & " desc "
                    Image = IMAGE_DOWN
                Else
                    ObjPage.OrderBy = " Order by " & SortOrder
                    ObjPage.OrderBy = " Order by " & SortOrder
                    Image = IMAGE_UP
                End If
                dgPage.DataSource = ObjPage.GetPage(nGId, False)
                dgPage.DataBind()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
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
        '*********************************************************************
        ' SortMe() subroutine sorts the record on sort key values
        '*********************************************************************
        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs)
            Try
                Dim imgbtn As ImageButton = CType(sender, ImageButton)
                Image_Name = imgbtn.CommandArgument
                Call BindPage(ddlGroup.SelectedItem.Value, imgbtn.CommandName)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub 'SortMe

        Protected Sub SortMe(ByVal sender As Object, ByVal e As System.EventArgs)
            Try
                Dim imgbtn As LinkButton = CType(sender, LinkButton)
                Image_Name = imgbtn.CommandArgument
                Call BindPage(ddlGroup.SelectedItem.Value, imgbtn.CommandName)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub 'SortMe

        '**********************************************************************
        ' GetGroupPage(ByVal GroupId As Integer, ByVal PageId As Integer) subroutin fetches GroupPage record
        ' and displays into textfields
        '**********************************************************************
        Private Sub GetGroupPage(ByVal GroupId As Integer, ByVal PageId As Integer)
            Dim ObjGP As New BrinksArya.BusinessLogicLayer.GroupPages
            Try
                ddlGroup.Items.FindByValue(GroupId).Selected = True
                ObjGP.Dispose()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub 'GetGroupPage

        Private Sub dgPage_ItemDataBound(ByVal sender As System.Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgPage.ItemDataBound
            Dim ucAOType As AccessTypeControl
            Dim ibsort As ImageButton
            Dim ibHrdSrt1 As ImageButton
            Dim ibHrdSrt2 As ImageButton
            Dim lbHdr1 As LinkButton
            Dim lbHdr2 As LinkButton
            Try
                Select Case e.Item.ItemType
                    Case ListItemType.Header
                        If Not Image_Name Is Nothing Then
                            ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                            ibsort.ImageUrl = ".." & Image
                            ibsort.Visible = True
                            ibsort.Attributes.Add("onclick", "return getListSelectedValues();")
                        End If

                        lbHdr1 = CType(e.Item.FindControl("lbPageId"), LinkButton)
                        lbHdr1.Attributes.Add("onclick", "return getListSelectedValues();")

                        lbHdr2 = CType(e.Item.FindControl("lbPage"), LinkButton)
                        lbHdr2.Attributes.Add("onclick", "return getListSelectedValues();")

                        ibHrdSrt1 = CType(e.Item.FindControl("ibPageId"), ImageButton)
                        ibHrdSrt1.Attributes.Add("onclick", "return getListSelectedValues();")

                        ibHrdSrt2 = CType(e.Item.FindControl("ibpage"), ImageButton)
                        ibHrdSrt2.Attributes.Add("onclick", "return getListSelectedValues();")

                    Case ListItemType.Item
                        ucAOType = CType(e.Item.FindControl("ucAccessType"), AccessTypeControl)

                        ucAOType.LoadPermission()

                    Case (ListItemType.AlternatingItem)
                        ucAOType = CType(e.Item.FindControl("ucAccessType"), AccessTypeControl)
                        ucAOType.LoadPermission()
                End Select
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        Private Sub dgPage_UpdateCommand(ByVal source As System.Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgPage.UpdateCommand
            'Dim servername As String = ConfigurationManager.AppSettings("WebServerName") & Request.ApplicationPath
            Dim servername As String = Nothing
            Dim obj As New GroupPages
            Dim dr As SqlDataReader
            dr = obj.GetWebServerIP()
            While dr.Read()
                If ConfigurationManager.AppSettings("ServerType") = "CSC" Then
                    servername = "http://" & dr("localname").ToString & Request.ApplicationPath
                ElseIf ConfigurationManager.AppSettings("ServerType") = "Live" Then
                    servername = "http://" & dr("serverip").ToString & Request.ApplicationPath
                End If
            End While

            lblmsg.Text = ""
            Dim gpid As Integer = dgPage.DataKeys(e.Item.ItemIndex)
            Dim groupid As Integer = ddlGroup.SelectedItem.Value
            Dim at As Integer = CType(e.Item.FindControl("ucAccessType"), AccessTypeControl).AccessTypeValue
            'Dim gpid As Integer = CType(e.Item.FindControl("hdngpid"), Label).Text
            Dim objGP As New BrinksArya.BusinessLogicLayer.GroupPages
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim mnobj As New BrinksArya.BusinessLogicLayer.MenuWriter
            Dim pageid As Integer = CType(e.Item.FindControl("lblpageid"), Label).Text
            Dim ExceptionId As Integer
            Dim Exception As Integer
            Dim ErrMsg As String = ""
            Try
                SetDirectoryToNormal("Js")
                SetDirectoryToNormal("Includes")

                objGP.GroupId = groupid
                objGP.PageId = pageid
                objGP.AccessId = at
                objGP.ConnectionString = ConfigurationManager.AppSettings("ConnectionString")
                objGP.AddedBy = Session("UserId")
                If at = 0 Then
                    lblmsg.Text = "Please Select atleast one Permission"
                Else
                    ExceptionId = objGP.Save()
                    If ExceptionId >= 0 Then

                        Exception = mnobj.GeneratejsMenu(groupid)
                        If Exception = "-11" Then
                            lblmsg.Text = "Menu Generation Interrupted, Please Contact Administrator"
                        Else
                            mnobj.GetMenuInc(servername)
                            Call BindPage(groupid, "PageId")
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                dr.Close()
                dr = Nothing
                objGP.Dispose()
                ObjCommon.Dispose()
                mnobj.Dispose()
                obj.Dispose()
            End Try

        End Sub
        Private Sub SetDirectoryToNormal(ByVal DicName As String)
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & DicName
            Dim lngDirSize As Long = 0
            Dim objDirInfo As DirectoryInfo = New DirectoryInfo(path)
            Dim arrChildFiles As Array = objDirInfo.GetFiles()
            Dim objChildFile As FileInfo

            For Each objChildFile In arrChildFiles
                File.SetAttributes(objChildFile.FullName, FileAttributes.Normal)
            Next
        End Sub

        '********************************************************************
        'dgGroup_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgPage_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgPage.PageIndexChanged
            Try
                dgPage.CurrentPageIndex = e.NewPageIndex
                Call BindPage(ddlGroup.SelectedItem.Value, Nothing)
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub 'dgtm_PageIndexChanged

        Private Sub ibsearch_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibsearch.Click
            Try
                GroupId = ddlGroup.SelectedItem.Value
                hdnlblGroupId.Text = GroupId
                dgPage.CurrentPageIndex = 0
                Call BindPage(GroupId, "PageId")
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
            Response.Redirect(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Response.Redirect(ERROR_PAGE)
            traperror.Dispose()
        End Sub
    End Class

End Namespace
