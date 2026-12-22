Imports System.Data.SqlClient
Imports Admin.GlobalValues
Imports Admin

Namespace BASS
    Public Class UsersPermission


        Inherits System.Web.UI.Page

        Private viewflag As Boolean = True
        Private countflg As String

        'Protected WithEvents runsubmit As System.Web.UI.HtmlControls.HtmlInputButton
        'Protected WithEvents runsubex As System.Web.UI.HtmlControls.HtmlInputButton
        'Protected WithEvents runclose As System.Web.UI.HtmlControls.HtmlInputButton
        'Protected WithEvents branchtype As System.Web.UI.WebControls.CheckBox
        'Protected WithEvents routetype As System.Web.UI.WebControls.CheckBox
        'Protected WithEvents rwtype As System.Web.UI.WebControls.CheckBox
        'Protected WithEvents atmtype As System.Web.UI.WebControls.CheckBox
        Private dVal As Integer
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents ckshift1 As System.Web.UI.WebControls.CheckBox
        Protected WithEvents ckshift2 As System.Web.UI.WebControls.CheckBox


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here

            If Not Page.IsPostBack Then
                Dim retval As Integer
                Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                Dim ObjAuthorize As New BrinksArya.BusinessLogicLayer.Authorize
                Try
                    If Not Page.IsPostBack Then
                        Dim BassMst As MPAdminMain = Me.Master
                        ObjAuthorize.PageName = "UsersPermission.aspx"
                        ObjAuthorize.GroupId = Session("GroupId")
                        ObjAuthorize.UserName = Session("UserName")
                        retval = ObjAuthorize.GetPermission

                        If retval > 0 Then
                            lbltitle.Text = "Select Criteria to view the report"
                            Call bindbranch()
                            Call bindGroup()
                            viewflag = True
                        Else
                            viewflag = False
                        End If
                    End If
                Catch er As Exception
                    Call TrapError(er)
                Finally
                    If (viewflag = False) Then Server.Transfer("../../blankpage.aspx")
                End Try
            End If
        End Sub

        Sub bindGroup()
            Dim Objbranch As New Group1
            Objbranch.OrderBy = " Order by groupname "
            Dim GetVeh As ArrayList = Objbranch.GetGroupInfo()
            CheckGroupBoxList.DataSource = GetVeh
            CheckGroupBoxList.DataBind()
            Objbranch.Dispose()
        End Sub
        Sub bindbranch()
            Dim Objbranch As New BrinksArya.BusinessLogicLayer.Branch
            Objbranch.OrderBy = " Order by branchname "
            Dim GetVeh As ArrayList = Objbranch.Getbranch
            routebranch.DataSource = GetVeh
            routebranch.DataBind()
            Objbranch.Dispose()
        End Sub

        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub

        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim branchid = ObjCommon.GetControlValue(Me.routebranch)
            Dim GroupId = ObjCommon.GetControlValue(Me.CheckGroupBoxList)
            Dim radio = Me.radio1.SelectedItem.Value
            Dim style = Me.ddlstyle.SelectedItem.Text

            If style = "EXCEL" Then
                Response.Redirect("ViewReport.aspx?GroupId=" & GroupId & "&style=" & style & "&branchid=" & branchid & "&radio=" & radio)
            Else
                Dim jscript As String
                jscript = "<script language=JavaScript>window.open(""ViewReport.aspx?GroupId=" & GroupId & "&style=" & style & "&branchid=" & branchid & "&radio=" & radio & """)<" & "/" & "script>"
                Me.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            End If

            ObjCommon.Dispose()
        End Sub

    End Class
End Namespace
