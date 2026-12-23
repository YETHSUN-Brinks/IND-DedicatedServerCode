Imports System
Imports BASS
Imports System.Text
Namespace BASS
    Public Class editempsubdesg
        Inherits System.Web.UI.Page
        Private dVal As Integer
        Private viewflag As Boolean

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Private Editflg As String
        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtbranchcode As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtbranchname As System.Web.UI.WebControls.TextBox
        Protected WithEvents rfvcity As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtaddress As System.Web.UI.WebControls.TextBox
        Protected WithEvents ddlcity As System.Web.UI.WebControls.DropDownList
        Protected WithEvents ddlstate As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator4 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator5 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtfaxno As System.Web.UI.WebControls.TextBox
        Protected WithEvents Requiredfieldvalidator6 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator7 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator8 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtsalesrepresentative As System.Web.UI.WebControls.TextBox
        Protected WithEvents Requiredfieldvalidator9 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator10 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator11 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator12 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator13 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlnetworkco As System.Web.UI.WebControls.DropDownList
        Protected WithEvents txtcostctr As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtatmcode As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtatmname As System.Web.UI.WebControls.TextBox
        Protected WithEvents rfvatm As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlcustomer As System.Web.UI.WebControls.DropDownList
        Protected WithEvents ddlflmarea As System.Web.UI.WebControls.DropDownList
        Protected WithEvents ddlcachbranch As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator15 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlatmmodel As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator16 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator17 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlcompany As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator18 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlalarmcompany As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator19 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Radiobutton4 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Radiobutton5 As System.Web.UI.WebControls.RadioButton
        Protected WithEvents txtkeypad As System.Web.UI.WebControls.TextBox
        Protected WithEvents Requiredfieldvalidator20 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtmhlocknumber As System.Web.UI.WebControls.TextBox
        Protected WithEvents Requiredfieldvalidator21 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlnetwork As System.Web.UI.WebControls.DropDownList
        Protected WithEvents ddlsecurity As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator22 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlservice As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator23 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddltimezone As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator24 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtdisplaygrp As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtflmrun As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtAlertMonitoredCall As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtwithindays As System.Web.UI.WebControls.TextBox

        Protected WithEvents ddlnetworkqueue As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator25 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlstatus1 As System.Web.UI.WebControls.DropDownList
        Protected WithEvents txtstatusdate As System.Web.UI.WebControls.TextBox
        Protected WithEvents Requiredfieldvalidator26 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents lblstatusdate As System.Web.UI.WebControls.Label
        Protected WithEvents ddlbilltocustomer As System.Web.UI.WebControls.DropDownList


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            Try

                Master.Page.Title = " Edit Employee Sub Designation"
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    ' Adding new record
                    txtmodifiedby.Text = Session("UserName")
                    txtmodifiedon.Text = CREATED_DATETIME

                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    If Editflg = "1" Or Editflg = "3" Then
                        lbltitle.Text = "You are adding Employee Sub Designation Information"
                        lblmodifiedby.Text = "Added by"
                        lblmodifiedon.Text = "Added on"

                    ElseIf Editflg = "2" Then
                        lbltitle.Text = "You are modifying Employee Sub Designation Information"
                        Call GetValues()
                    End If
                    txtmodifiedon.Text = Now
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally

                If viewflag Then Server.Transfer("../../../Blankpage.aspx")

            End Try

        End Sub

        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.EmpSubDesg
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.EmpSubDesgCollection
            Try
                obj.WhereClause = " where subdesgid = " & Request.QueryString("id")
                itm = obj.GetEmpSubDesg(False)

                txtsubdesg.Text = itm(0).subdesg
                txtremarks.Text = itm(0).remarks

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj = Nothing
                itm = Nothing
            End Try

        End Sub


        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub

        Private Sub lbSave_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim Obj As New BrinksArya.BusinessLogicLayer.EmpSubDesg
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                If Page.IsValid = True Then
                    Obj.subdesgid = Request.QueryString("id")
                    Obj.subdesg = txtsubdesg.Text
                    Obj.Remarks = txtremarks.Text
                    Obj.AddedBy = Session("UserId")
                    Obj.ModifiedBy = Session("UserId")
                    lblmessage.Text = ""
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dVal = Obj.Save()
                        If dVal >= 0 Then
                            lblmessage.Text = REC_ADDED
                        ElseIf dVal = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dVal = Obj.Edit()
                        If dVal >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                        ElseIf dVal = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dVal >= 0 Then
                    If VReturn = True Then
                        Obj.Dispose()
                        objcommon.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("EmpSubDesg.aspx")
                        End If
                    End If
                End If
            End Try

        End Sub

        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('EmpSubDesg.aspx');")
            End If
        End Sub

    End Class
End Namespace
