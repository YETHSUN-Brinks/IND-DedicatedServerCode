'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/14/2005
'Modified By    : VishalSingh
'Modified On    : 09/13/2005
'Path           : /masters/branch.aspx
'Version        : 1.0
'Description    : This is a source code file of UI branch.aspx.
'Copyright      : Binks Arya India Pvt. Ltd..
'*******************************************************************Imports System
Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS


Namespace BASS

    Public Class editstate
        Inherits System.Web.UI.Page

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
        Private Editflg As String
        Private Viewflag As Boolean = True
        Private dVal As Integer
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetVal As Integer

            Master.Page.Title = " Edit State"
            Try
                txtstatecode.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("state.aspx")

                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    If RetVal > 0 Then
                        Me.ddlcountry.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlzonename.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Call bindcountry()
                        ddlcountry.ClearSelection()
                        ddlcountry.Items.FindByValue(Session("countryid")).Selected = True
                        If Editflg = 1 Or Editflg = 3 Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding State information"
                                txtmodifiedby.Text = Session("UserName")
                                Call bindzone()
                                Viewflag = True
                            Else
                                Viewflag = False
                            End If
                        ElseIf Editflg = 2 Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are modifying State information"
                                txtmodifiedby.Text = Session("UserName")
                                lblmodifiedby.Text = "Modified By"
                                lblmodifiedon.Text = "Modified On"
                                Call GetValues()
                                Viewflag = True
                            Else
                                Viewflag = False
                            End If
                        End If
                        txtmodifiedon.Text = Now
                    Else
                        Viewflag = False
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If (Viewflag = False) Then Server.Transfer("../../../Blankpage.aspx")
            End Try

        End Sub

        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('state.aspx');")
            End If
        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.state
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.stateCollection

            obj.WhereClause = " where stateid = " & Request.QueryString("id")
            itm = obj.Getstate()

            If Not ddlcountry.Items.FindByValue(itm(0).countryid) Is Nothing Then
                ddlcountry.Items.FindByValue(itm(0).countryid).Selected = True
                If ddlcountry.Items.Count > 1 Then
                    bindzone()
                    ddlzonename.SelectedValue = itm(0).zoneid
                End If
            End If
            txtstatecode.Text = itm(0).statecode
            txtstatename.Text = itm(0).statename
            txtremarks.Text = itm(0).remarks
            obj.Dispose()
            itm = Nothing
            
        End Sub
        Sub bindcountry()

            Dim Objcountry As New BASS.BrinksArya.BusinessLogicLayer.country
            Objcountry.OrderBy = " Order by countryname"
            ddlcountry.DataSource = Objcountry.Getcountry(True)
            ddlcountry.DataBind()
            Objcountry.Dispose()
           
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.state

            Try
                If Page.IsValid = True Then
                    Objstate.stateId = Request.QueryString("id")
                    Objstate.statecode = txtstatecode.Text
                    Objstate.statename = txtstatename.Text
                    Objstate.zoneid = ddlzonename.SelectedItem.Value.ToString
                    Objstate.countryid = ddlcountry.SelectedItem.Value.ToString
                    Objstate.Remarks = txtremarks.Text
                    Objstate.AddedBy = Session("UserId")
                    Objstate.ModifiedBy = Session("UserId")
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dVal = Objstate.Save()
                        If dVal >= 0 Then
                            lblmessage.Text = REC_ADDED
                        ElseIf dVal = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dVal = Objstate.Edit()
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
                        Objstate.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("state.aspx")
                        End If
                    End If
                End If
            End Try

        End Sub
        Private Sub ddlcountry_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlcountry.SelectedIndexChanged
            bindzone()
        End Sub
        Private Sub bindzone()
            Try
                ddlzonename.Items.Clear()

                Dim strQuery As New StringBuilder
                Dim Objzonename As New BASS.BrinksArya.BusinessLogicLayer.zone
                Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common

                If Convert.ToInt32(ddlcountry.SelectedItem.Value) > 0 Then
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE countryid=" & ObjCommon.StringHandler(ddlcountry.SelectedValue.ToString)) Else strQuery.Append(" and countryid =" & ObjCommon.StringHandler(ddlcountry.SelectedValue.ToString))
                Else
                    If strQuery.Length = 0 Then strQuery.Append(" WHERE countryid=  " & -1) Else strQuery.Append(" and countryid =" & -1)
                End If
                Objzonename.OrderBy = " Order by zonename"
                Objzonename.WhereClause = strQuery.ToString
                ddlzonename.DataSource = Objzonename.Get_zone(True)
                ddlzonename.DataBind()
                Objzonename.Dispose()
                ObjCommon.Dispose()

            Catch ex As Exception
                Call TrapError(ex)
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
    End Class

End Namespace
