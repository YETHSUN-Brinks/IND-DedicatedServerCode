'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/28/2005
'Modified By    : VishalSingh
'Modified On    : 10/13/2005
'Path           : /masters/editservice.aspx
'Version        : 1.0
'Description    : This is a source code file of UI editservice.aspx.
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

    Public Class editservicesubgrp
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean = True
        Private dval As Integer
        Protected WithEvents ddlservice As System.Web.UI.WebControls.DropDownList
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents txtservicetype As System.Web.UI.WebControls.TextBox


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetVal As Integer
            Master.Page.Title = " Edit Service Sub Group"
            Try
                txtservicesubgrp.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    BindServiceGroup()
                    RegisterCloseScript()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("servicesubgrp.aspx")

                    ' Adding new record
                    If RetVal > 0 Then
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        ' Adding new record
                        If Editflg = "1" Or Editflg = "3" Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding Service Sub Group Information"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME

                                viewflag = True
                            Else
                                viewflag = False
                            End If
                            'Mdifying existing record
                        ElseIf Editflg = "2" Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are modifying Service Sub Group Information"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                lblmodifiedby.Text = "Modified By"
                                lblmodifiedon.Text = "Modified On"
                                Call GetValues()
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        End If
                        txtmodifiedon.Text = Now
                    Else
                        viewflag = False
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If viewflag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        Sub BindServiceGroup()

            Dim OjbSG As New BASS.BrinksArya.BusinessLogicLayer.ServiceGroup
            OjbSG.OrderBy = " Order by servicegroup"
            ddlservicegrp.DataSource = OjbSG.GetServiceGroup(True)
            ddlservicegrp.DataBind()
            OjbSG.Dispose()

        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.ServiceSubGroup
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.ServiceSubGroupCollection

            obj.WhereClause = " where servicesubgroupid = " & Request.QueryString("id")
            itm = obj.Getservicesubgroup()
            Me.txtservicesubgrp.Text = itm(0).servicesubgroup
            Me.ddlservicegrp.Items.FindByValue(itm(0).servicegroupid).Selected = True
            txtremarks.Text = itm(0).remarks
            obj.Dispose()
            itm = Nothing
           
        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub

        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim ObjServiceSubGrp As New BrinksArya.BusinessLogicLayer.ServiceSubGroup

            Try
                If Page.IsValid = True Then
                    ObjServiceSubGrp.servicesubgroupid = Request.QueryString("id")
                    ObjServiceSubGrp.servicesubgroup = txtservicesubgrp.Text
                    ObjServiceSubGrp.servicegroupid = ddlservicegrp.SelectedItem.Value
                    ObjServiceSubGrp.remarks = txtremarks.Text
                    ObjServiceSubGrp.AddedBy = Session("UserId")
                    ObjServiceSubGrp.ModifiedBy = Session("UserId")
                    lblmessage.Text = ""
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dval = ObjServiceSubGrp.Save()
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED

                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = ObjServiceSubGrp.Edit()
                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                            'If VReturn = True Then
                            '    Server.Transfer("servicesubgrp.aspx")
                            'End If
                        ElseIf dval = -1 Then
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
                    If VReturn = True Then
                        ObjServiceSubGrp.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(Request.QueryString("su"))
                        Else
                            Server.Transfer("servicesubgrp.aspx")
                        End If
                    End If
                End If
            End Try

        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -4
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -4
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & Request.QueryString("su") & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('servicesubgrp.aspx');")
            End If
        End Sub
    End Class

End Namespace


