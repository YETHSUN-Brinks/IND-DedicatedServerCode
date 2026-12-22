Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports Admin.BrinksArya
Imports Admin.BrinksArya.BusinessLogicLayer


Namespace Admin

    Public Class editpage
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
                txtpage.Focus()
                Master.Page.Title = " Edit Page Information"
                If Not Page.IsPostBack Then
                    ObjAuthorize.PageName = "pageinfo.aspx"
                    ObjAuthorize.UserName = Session("UserName")
                    ObjAuthorize.GroupId = Session("GroupId")
                    RetValue = ObjAuthorize.GetPermission
                    If RetValue >= 0 Then
                        If Request.QueryString("flg") = 1 Then
                            If (RetValue And 2) / 2 Then
                                lbltitle.Text = "You are adding page details"
                                Call BindInterface()
                                Call BindAccessRights(Me.ddlinterface.SelectedItem.Value)
                            Else
                                ViewFlag = False
                            End If

                        ElseIf Request.QueryString("flg") = 2 Then
                            If (RetValue And 4) / 4 Then
                                lbltitle.Text = "You are editing page details"
                                Call BindInterface()

                                Call getvalues()
                            Else
                                ViewFlag = False
                            End If
                        End If
                        Me.lbsubmit.Attributes.Add("OnClick", "return checkpastall('" & Me.chkaccessrights.ClientID & "','" & Me.status.ClientID & "');")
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
            Me.ddlinterface.DataSource = Obj.GetInterface()
            Me.ddlinterface.DataBind()
            Obj.Dispose()
        End Sub
        Private Sub BindAccessRights(ByVal Interfaceid As Integer)
            Dim Obj As New Admin.BrinksArya.BusinessLogicLayer.PagePermission
            Obj.Interfaceid = Interfaceid
            Me.chkaccessrights.DataSource = Obj.GetPagePermission()
            Me.chkaccessrights.DataBind()
            Me.status.Value = chkaccessrights.Items.Count()
            Obj.Dispose()
        End Sub
        Private Function GetAccessIdSum(ByVal obj As CheckBoxList) As Long
            Dim i As Integer
            Dim AccessId As Long
            For i = 0 To obj.Items.Count - 1
                If obj.Items(i).Selected = True Then AccessId = AccessId + Convert.ToInt64(obj.Items(i).Value)
            Next
            Return AccessId
        End Function
        Private Sub getvalues()
            Dim obj As New BrinksArya.BusinessLogicLayer.Page
            obj.WhereClause = " where pageid= " & Request.QueryString("id")
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.PageCollection
            itm = obj.GetPageInfo()
            Me.ddlinterface.ClearSelection()
            Me.ddlinterface.Items.FindByValue(itm(0).interfaceid).Selected = True
            txtpage.Text = itm(0).pagename
            txturl.Text = itm(0).pageurl
            txtdesc.Text = itm(0).pagedesc
            Call BindAccessRights(Me.ddlinterface.SelectedItem.Value)
            Call SetCBLValue(Me.chkaccessrights, itm(0).accessid)
            obj.Dispose()
            itm = Nothing
        End Sub
        Private Sub SetCBLValue(ByVal obj As CheckBoxList, ByVal PageAccessId As Long)
            Dim ObjCommon As New Admin.BrinksArya.BusinessLogicLayer.Common
            'Dim AccessId As Integer
            Dim i As Integer
            'For i = 0 To obj.Items.Count - 1
            'AccessId = AccessId + Convert.ToInt32(obj.Items(i).Value)
            'Next

            For i = 0 To obj.Items.Count - 1
                If ObjCommon.GetListValue(PageAccessId, Convert.ToInt64(obj.Items(i).Value)) > 0 Then
                    obj.Items(i).Selected = True
                End If
            Next

        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim obj As New BrinksArya.BusinessLogicLayer.Page
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim dval As Integer
            If Page.IsValid = True Then
                Try
                    If objcommon.ValidateControl(Page.Validators) = True Then
                        obj.AccessId = GetAccessIdSum(Me.chkaccessrights)
                        obj.InterfaceId = Me.ddlinterface.SelectedItem.Value
                        obj.PageId = Request.QueryString("id")
                        obj.PageName = txtpage.Text
                        obj.PageUrl = txturl.Text
                        obj.PageDesc = txtdesc.Text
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
                            Response.Redirect("pageinfo.aspx")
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

        Protected Sub ddlinterface_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlinterface.SelectedIndexChanged
            Call BindAccessRights(Me.ddlinterface.SelectedItem.Value)
        End Sub
    End Class

End Namespace
