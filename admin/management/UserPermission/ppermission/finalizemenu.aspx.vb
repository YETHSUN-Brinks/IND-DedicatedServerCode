Imports System.IO
Imports System.Data.SqlClient
Imports System
Imports System.Collections
Imports System.Text
Imports System.Web.UI.WebControls
Imports Admin.BrinksArya.BusinessLogicLayer
Imports Admin.BrinksArya.BusinessLogicLayer.Collections
Namespace Admin
    Public Class finalizemenu
        Inherits System.Web.UI.Page
        'Protected WithEvents dlGroupPage As DataList
        Protected lblGroupId As Label
        'Protected lblSearch As Label
        Protected txtGroupID As TextBox
        Protected txtGroupName As TextBox
        Protected txtPageName As TextBox
        Protected txtAccessName As TextBox
        ' Protected WithEvents pagename As New System.Web.UI.WebControls.Panel
        Private Image As String
        Protected WithEvents vsmessage As System.Web.UI.WebControls.ValidationSummary
        Private Image_Name As String = Nothing
        'Protected WithEvents btnAdd As System.Web.UI.WebControls.Button
        Private ViewFlag As Boolean
        Protected WithEvents lbPrint As System.Web.UI.WebControls.LinkButton
        Protected WithEvents hdnQuery As System.Web.UI.HtmlControls.HtmlInputHidden
        Protected WithEvents hdnEmailId As System.Web.UI.HtmlControls.HtmlInputHidden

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
            Dim ObjAuthorize As New BrinksArya.BusinessLogicLayer.Authorize
            Try
                Master.Page.Title = "Group Page"
                If Not Page.IsPostBack Then
                    
                    RetValue = 15
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            Session("IsAddAllowed") = (RetValue And 2) / 2
                            Session("IsEditAllowed") = (RetValue And 4) / 4
                            Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            Me.dgGroup.CurrentPageIndex = 0
                            Me.dgGroup.PagerStyle.Mode = PagerMode.NumericPages
                            Me.dgGroup.PageSize = PAGE_SIZE
                            Me.dgGroup.PagerStyle.HorizontalAlign = HorizontalAlign.Right
                            Call BindGroup()
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                ObjAuthorize.Dispose()
                If ViewFlag Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub 'Page_Load
        Private Sub BindGroup()
            Dim ObjGroup As New BrinksArya.BusinessLogicLayer.Group
            Dim GetVeh As ArrayList = ObjGroup.GetGroup(False)
            Me.dgGroup.DataSource = GetVeh
            Me.dgGroup.DataBind()
            'Me.dgGroup.DataSource = ObjGroup.GetGroup(False)
            'Me.dgGroup.DataBind()
            Call PagePosition.PageInfo(Me.dgGroup.PageCount, Me.dgGroup.CurrentPageIndex, GetVeh.Count)
            ObjGroup.Dispose()
        End Sub
        Private Sub dggroup_UpdateCommand(ByVal source As System.Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgGroup.UpdateCommand
            ''Dim servername As String = ConfigurationManager.AppSettings("WebServerName") & Request.ApplicationPath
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
            Dim lblmessage As Label
            Dim GroupId As Integer = dgGroup.DataKeys(e.Item.ItemIndex)
            'Dim groupid As Integer = ddlgroupname.SelectedItem.Value
            'Dim groupid As Integer = CType(e.Item.FindControl("hdngroupid"), Label).Text
            'Dim gpid As Integer = CType(e.Item.FindControl("hdngpid"), Label).Text
            'Dim pageid As Integer = CType(e.Item.FindControl("lblpageid"), Label).Text
            'Dim at As Integer = CType(e.Item.FindControl("ucAccessType"), AccessTypeControl).AccessTypeValue
            'Dim objGP As New BrinksArya.BusinessLogicLayer.GroupPages
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim mnobj As New BrinksArya.BusinessLogicLayer.MenuWriter
            'Dim ExceptionId As Integer
            Dim Exception As Integer
            Dim ErrMsg As String = ""
            Try

                SetDirectoryToNormal("Js")
                SetDirectoryToNormal("Includes")

                'objGP.GroupId = groupid
                'objGP.PageId = pageid
                'objGP.AccessId = at
                'objGP.grouppageid = gpid
                'objGP.modifiedby = Session("UserId")
                'objGP.ConnectionString = ConfigurationManager.AppSettings("ConnectionString")
                'ExceptionId = objGP.Modify()
                'If ExceptionId >= 0 Then
                Exception = mnobj.GeneratejsMenu(groupid)
                If Exception = "-11" Then
                    lblmsg.Text = "Menu Generation Interrupted, Please Contact Administrator"
                Else
                    mnobj.GetMenuInc(servername)
                    lblmessage = CType(e.Item.FindControl("lblmessage"), Label)
                    lblmessage.Text = "Menu Has Been Sucessfully Generated"
                End If
                'End If

            Catch er As Exception
                Call TrapError(er)
            Finally
                'objGP.Dispose()
                dr.Close()
                dr = Nothing
                obj.Dispose()
                ObjCommon.Dispose()
                mnobj.Dispose()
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
        Private Sub dggroup_ItemDataBound(ByVal sender As System.Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgGroup.ItemDataBound
            Dim ibsort As ImageButton
            Try
                Select Case e.Item.ItemType
                    Case ListItemType.Header
                        If Not Image_Name Is Nothing Then
                            ibsort = CType(e.Item.FindControl(Image_Name), ImageButton)
                            ibsort.ImageUrl = ".." & Image
                            ibsort.Visible = True
                        End If

                    Case ListItemType.Item

                    Case (ListItemType.AlternatingItem)
                        
                End Select
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        '********************************************************************
        'dgGroup_PageIndexChanged()  when user navigates the data
        '********************************************************************
        Private Sub dgGroup_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgGroup.PageIndexChanged
            Try
                dgGroup.CurrentPageIndex = e.NewPageIndex
                Call BindGroup()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub 'dgtm_PageIndexChanged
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
        Private Sub dgGroup_ItemCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgGroup.ItemCreated
            GlobelFunction.SetGridColour(e)
        End Sub

        Protected Sub btngenerateall_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btngenerateall.Click
            Dim ObjGroup As New BrinksArya.BusinessLogicLayer.Group
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim mnobj As New BrinksArya.BusinessLogicLayer.MenuWriter
            Dim obj As New GroupPages
            Try



                Dim servername As String = Nothing

                Dim dr As SqlDataReader
                dr = obj.GetWebServerIP()
                While dr.Read()
                    If ConfigurationManager.AppSettings("ServerType") = "CSC" Then
                        servername = "http://" & dr("localname").ToString & Request.ApplicationPath
                    ElseIf ConfigurationManager.AppSettings("ServerType") = "Live" Then
                        servername = "http://" & dr("serverip").ToString & Request.ApplicationPath
                    End If
                End While

                SetDirectoryToNormal("Js")
                SetDirectoryToNormal("Includes")

                Dim GetVeh As ArrayList = ObjGroup.GetGroup(False)
                'Dim iii As Integer = 0
                Dim count As Integer = GetVeh.Count()
                For iii As Integer = 0 To count - 1
                    mnobj.GeneratejsMenu(GetVeh.Item(iii).groupid)
                Next

                mnobj.GetMenuInc(servername)

                Me.lblmessagemain.Text = "Menu Has Been Sucessfully Generated"

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                ObjGroup.Dispose()
                ObjCommon.Dispose()
                mnobj.Dispose()
                obj.Dispose()
            End Try
        End Sub
    End Class
End Namespace
