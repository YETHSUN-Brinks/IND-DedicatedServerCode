Imports System.Data
Imports System.Data.SqlClient
Imports admin.BrinksArya.BusinessLogicLayer.Collections
Imports System.Collections
Namespace Admin
    Public Class configsetting
        Inherits System.Web.UI.Page
        Private viewFlag As Boolean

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
            Dim objauthorize As New BrinksArya.BusinessLogicLayer.Authorize
            Dim RetValue As Integer
            Try
                Master.Page.Title = "Changing Configuration Setting"
                Me.txtexpiry.Focus()
                If Not Page.IsPostBack Then
                    lbltitle.Text = "You are changing the Configuration Setting"
                    objauthorize.PageName = "configsetting.aspx"
                    objauthorize.UserName = Session("UserName")
                    objauthorize.GroupId = Session("GroupId")
                    'RetValue = objauthorize.GetPermission
                    RetValue = 15
                    If RetValue <= 0 Then
                        viewFlag = True
                    Else
                        If (RetValue And 1) / 1 Or (RetValue And 2) / 2 Then
                            Call GetValue()
                        Else
                            viewFlag = True
                        End If
                    End If
                    Me.txtasking.Attributes.Add("OnKeyPress", ONLY_NUMBER)
                    Me.txtexpiry.Attributes.Add("OnKeyPress", ONLY_NUMBER)
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If viewFlag Then Server.Transfer("../Blankpage.aspx")
            End Try
        End Sub
        Private Sub GetValue()
            Dim obj As New Admin.BrinksArya.BusinessLogicLayer.ConfigSettings
            Dim itmList As Admin.BrinksArya.BusinessLogicLayer.Collections.ConfigSettingCollection
            obj.WhereClause = " where code in (10,11)"
            itmList = obj.GetConfigSettings(False)
            Me.txtexpiry.Text = itmList(0).pvalue
            Me.lblexpiry.Text = itmList(0).paramid
            Me.txtasking.Text = itmList(1).pvalue
            Me.lblasking.Text = itmList(1).paramid
            itmList.Clear()
            itmList = Nothing
            obj.Dispose()
            obj = Nothing
        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim obj As New Admin.BrinksArya.BusinessLogicLayer.ConfigSettings
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                obj.ExpiryParamId = Me.lblexpiry.Text
                obj.AskingParamId = Me.lblasking.Text
                obj.expiryDuration = Me.txtexpiry.Text
                obj.askingDuration = Me.txtasking.Text
                obj.ModifiedBy = Session("UserId")

                If obj.Update() = 1 Then
                    lblmessage.Text = REC_MODIDIED
                Else
                    lblmessage.Text = CONTACT_ADMIN
                End If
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
