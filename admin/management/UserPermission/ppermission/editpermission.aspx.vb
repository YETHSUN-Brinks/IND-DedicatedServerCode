Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports Admin.BrinksArya
Imports Admin.BrinksArya.BusinessLogicLayer


Namespace Admin

    Public Class EditPermission
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean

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
                Me.ddlinterfacename.Focus()
                Master.Page.Title = " Edit Permission"
                If Not Page.IsPostBack Then
                    ObjAuthorize.PageName = "permission.aspx"
                    ObjAuthorize.UserName = Session("UserName")
                    ObjAuthorize.GroupId = Session("GroupId")
                    RetValue = ObjAuthorize.GetPermission
                    'RetValue = 15
                    If RetValue >= 0 Then
                        If Request.QueryString("flg") = 1 Then
                            If (RetValue And 2) / 2 Then
                                lbltitle.Text = "You are adding permission detail"
                                Call BindInterface()
                                Me.txtaccessid.Text = 0
                            Else
                                ViewFlag = False
                            End If
                        ElseIf Request.QueryString("flg") = 2 Then
                            If (RetValue And 4) / 4 Then
                                lbltitle.Text = "You are editing permission details"
                                Me.ddlinterfacename.Enabled = False
                                Call BindInterface()
                                Call getvalues()
                            Else
                                ViewFlag = False
                            End If
                        End If
                    Else
                        ViewFlag = False
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        Private Sub BindInterface()
            Dim Obj As New Admin.BrinksArya.BusinessLogicLayer.Interface1
            Me.ddlinterfacename.DataSource = Obj.GetInterface(True)
            Me.ddlinterfacename.DataBind()
            Obj.Dispose()
        End Sub
        Private Sub getvalues()
            Dim obj As New BrinksArya.BusinessLogicLayer.PagePermission
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.PagePermissionCollection
            obj.WhereClause = " where pagepermissionid= " & Request.QueryString("id")
            itm = obj.GetPagePermission(False)
            Me.txtaccessname.Text = itm(0).accessname
            Me.txtaccessid.Text = Convert.ToInt32(itm(0).accessid)
            Me.ddlinterfacename.Items.FindByValue(Convert.ToInt32(itm(0).interfaceid)).Selected = True
            Me.txtremarks.Text = itm(0).remarks
            obj.Dispose()
            itm = Nothing
        End Sub
        Private Function GetMaxAccessID(ByVal interfaceid As Integer) As Integer

            Dim Obj As New Admin.BrinksArya.BusinessLogicLayer.PagePermission
            Dim Myreader As SqlDataReader
            Dim MaxAccessId As Integer
            Try
                Dim Query As String = "select max(accessid) as maxaccessid from T_TableAccessOption where interfaceid=" & interfaceid
                Myreader = Obj.GetDataReader(Query)
                If Myreader.HasRows Then
                    While Myreader.Read
                        MaxAccessId = IIf(IsDBNull(Myreader("maxaccessid")), 1, Myreader("maxaccessid"))
                    End While
                End If
                Return MaxAccessId * 2
            Finally
                Myreader.Close()
                Obj.Dispose()
                Obj = Nothing
            End Try

        End Function
        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim obj As New BrinksArya.BusinessLogicLayer.PagePermission
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim dval As Integer
            If Page.IsValid = True Then
                Try
                    If objcommon.ValidateControl(Page.Validators) = True Then
                        obj.AccessId = Convert.ToInt32(Me.txtaccessid.Text)
                        obj.InterfaceId = Me.ddlinterfacename.SelectedItem.Value
                        obj.PagePermissionId = Request.QueryString("id")
                        obj.AccessName = Me.txtaccessname.Text
                        obj.Remarks = Me.txtremarks.Text
                        obj.AddedBy = Session("UserId")
                        obj.ModifiedBy = Session("UserId")
                        If Request.QueryString("flg") = 1 Then
                            dval = obj.Save
                            If dval >= 0 Then
                                lblmessage.Text = REC_ADDED
                            ElseIf dval = -1 Then
                                lblmessage.Text = REC_EXISTS
                            Else
                                lblmessage.Text = CONTACT_ADMIN
                            End If

                        ElseIf Request.QueryString("flg") = 2 Then
                            dval = obj.Edit
                            If dval >= 0 Then
                                lblmessage.Text = REC_MODIDIED
                            ElseIf dval = -2 Then
                                lblmessage.Text = REC_EXISTS
                            Else
                                lblmessage.Text = CONTACT_ADMIN
                            End If

                        End If
                    End If
                Catch ex As Exception
                    Call TrapError(ex)
                Finally
                    If dval >= 0 Then
                        If Request.QueryString("flg") = 3 Then
                            Response.Redirect(str1)
                        Else
                            'Response.Redirect("pageinfo.aspx")
                        End If
                    End If

                End Try
            End If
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
        Protected Sub ddlinterfacename_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlinterfacename.SelectedIndexChanged
            Me.txtaccessid.Text = "0"
            If Not Me.ddlinterfacename.SelectedItem.Value.Equals("0") Then Me.txtaccessid.Text = GetMaxAccessID(Me.ddlinterfacename.SelectedItem.Value)
        End Sub
    End Class

End Namespace
