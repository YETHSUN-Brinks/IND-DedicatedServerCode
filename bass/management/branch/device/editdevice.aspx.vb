
'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/30/2005
'Modified By    : VishalSingh
'Modified On    : 10/13/2005
'Path           : /masters/editdevice.aspx
'Version        : 1.0
'Description    : This is a source code file of UI editdevice.aspx.
'Copyright      : Binks Arya India Pvt. Ltd..
'*******************************************************************
Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS


Namespace BASS

    Public Class editdevice
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewFlag As Boolean = True
        Private dval As Integer

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents RfvTxtnetworkaddress As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents RfTxtnetworkaddress As System.Web.UI.WebControls.RequiredFieldValidator


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetVal As Integer

            Try
                txtdevice.Focus()
                Master.Page.Title = "Edit Device"
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("device.aspx")

                   
                    If RetVal > 0 Then
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        If Editflg = "1" Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding Device Information"
                                lblmodifiedby.Text = "Added By"
                                lblmodifiedon.Text = "Added On"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                viewFlag = True
                            Else
                                viewFlag = False
                            End If
                            'Mdifying existing record
                        ElseIf Editflg = "2" Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are modifying Device Information"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                Call GetValues()
                                viewFlag = True
                            Else
                                viewFlag = False
                            End If
                        End If
                        txtmodifiedon.Text = Now
                    Else
                        viewFlag = False
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If viewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub

        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.Device
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DeviceCollection

            obj.WhereClause = " where deviceid = " & Request.QueryString("id")
            itm = obj.Getdevice()
            txtdevice.Text = itm(0).device
            Txtnetworkaddress.Text = itm(0).networkaddress
            txtremarks.Text = itm(0).remarks
            obj.Dispose()
            itm = Nothing
           
        End Sub

        Private Sub submit(ByVal vflag As Boolean)
            Dim Objdevice As New BrinksArya.BusinessLogicLayer.Device
            If Page.IsValid = True Then
                Try
                    Objdevice.deviceid = Request.QueryString("id")
                    Objdevice.networkaddress = Txtnetworkaddress.Text
                    Objdevice.device = txtdevice.Text
                    Objdevice.remarks = txtremarks.Text
                    Objdevice.AddedBy = Session("UserId")
                    Objdevice.ModifiedBy = Session("UserId")
                    If Request.QueryString("flg") = 1 Then
                        dval = Objdevice.Save()
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                            'If vflage Then Server.Transfer("device.aspx")
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = Objdevice.Edit()
                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                            'If vflage Then Server.Transfer("device.aspx")
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    End If
                Catch ex As Exception
                    Call TrapError(ex)
                Finally
                    If dval >= 0 Then
                        If vflag Then
                            Server.Transfer("device.aspx")
                        End If
                    End If
                    Objdevice.Dispose()
                End Try
            End If
        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            submit(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            submit(True)
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            dval = -4
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            dval = -4
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
    End Class

End Namespace

