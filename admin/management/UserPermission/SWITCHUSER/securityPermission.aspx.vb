Imports Admin.BrinksArya.BusinessLogicLayer
Imports System.Data.SqlClient


Namespace Admin

    Public Class securityPermission
        Inherits System.Web.UI.Page

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Private ViewFlag As Boolean = True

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
            bsubmit.Attributes.Add("OnClick", "return CheckB('cblcust','Please select atleast one Customer');")
            Try
                If Not Page.IsPostBack Then
                    ObjAuthorize.PageName = "CustomerList.aspx"
                    ObjAuthorize.UserName = Session("UserName")
                    ObjAuthorize.GroupId = Session("GroupId")
                    RetValue = ObjAuthorize.GetPermission
                    If (RetValue And 1) / 1 Then
                        If Request.QueryString("flg") = 2 Then
                            Call GetValues()
                        Else
                            Call BindNetwork()
                            Call BindCustomer()
                        End If
                    Else
                        ViewFlag = False
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                ObjAuthorize.Dispose()
                If ViewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        Private Sub GetValues()
            Dim objnet As New Switch
            Dim objcomm As New Admin.BrinksArya.BusinessLogicLayer.Common
            objnet.WhereClause = " where userid= " & Request.QueryString("clsid")
            Dim datareader As SqlDataReader = objnet.GetCustomer
            Dim str As String = ""
            Call BindCustomer()
            While datareader.Read
                str = datareader.Item("customerids")
                If Not str.Equals("") Then
                    objcomm.SelectItemInCheckBoxList(cblcust, str)
                End If
            End While
            Call BindNetwork()
            ddlswitch.Items.FindByValue(Request.QueryString("clsid")).Selected = True
        End Sub
        Private Sub BindNetwork()
            Dim objNet As New Switch
            ddlswitch.DataSource = objNet.GetSwitch(True)
            ddlswitch.DataBind()
            objNet.Dispose()
        End Sub
        Private Sub BindCustomer()
            Dim objcust As New Admin.BrinksArya.BusinessLogicLayer.Customer
            cblcust.DataSource = objcust.GetCustomer
            cblcust.DataBind()
            status.Value = cblcust.Items.Count()
            objcust.Dispose()
        End Sub
        Private Sub bsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles bsubmit.ServerClick
            Dim objnet As New Switch
            Dim i As Integer
            Dim str As String = ""
            Dim retValue As Integer
            Try

                For i = 0 To cblcust.Items.Count - 1
                    If (cblcust.Items.Item(i).Selected = True) Then
                        str = str & cblcust.Items.Item(i).Value & ","
                    End If
                Next
                objnet.Customerids = str.Substring(0, str.Length - 1)
                'objnet.Clsid = ddlswitch.SelectedItem.Value
                objnet.Userid = ddlswitch.SelectedItem.Value
                retValue = objnet.Save
                If retValue = 0 Then
                    lblmessage.Text = REC_ADDED
                ElseIf retValue = 1 Then
                    lblmessage.Text = REC_MODIDIED
                Else
                    lblmessage.Text = CONTACT_ADMIN
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                objnet.Dispose()
            End Try
        End Sub

        Private Sub ddlswitch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlswitch.SelectedIndexChanged
            Dim objnet As New Switch
            Dim objcomm As New Admin.BrinksArya.BusinessLogicLayer.Common
            Dim str As String = ""
            Try
                objnet.WhereClause = " where userid= " & ddlswitch.SelectedItem.Value
                Dim datareader As SqlDataReader = objnet.GetCustomer

                Call BindCustomer()
                While datareader.Read
                    str = datareader.Item("customerids")
                    If Not str.Equals("") Then
                        objcomm.SelectItemInCheckBoxList(cblcust, str)
                    End If
                End While
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                objcomm.Dispose()
                objnet.Dispose()
            End Try
        End Sub
        Private Sub TrapError(ByVal ErrException As Exception)
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            ObjCommon.RegisterError(ErrException, Request.Path)
            Dim ErrNo As Integer = Err.Number
            Dim ErrSource As String = ErrException.Source
            Dim ErrMessage As String = ErrException.Message
            Call TrapError(ErrNo, ErrMessage, ErrSource)
            ObjCommon.Dispose()
        End Sub
        '*****************************************************************************
        'TTrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String)
            Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
            Response.Redirect(ERROR_PAGE)
        End Sub 'TrapError
    End Class

End Namespace

