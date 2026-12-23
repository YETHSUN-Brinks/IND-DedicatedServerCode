Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Namespace BASS
    Public Class editagencymas
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean = True
        Private UpdateFlag As Boolean = True
        Private dVal As Integer
        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Dim ObjAuthorize As New BrinksArya.BusinessLogicLayer.Authorize
            Dim RetVal As Integer
            Try
                Master.Page.Title = " Edit Agency Information"
                If Not IsPostBack Then
                    If Request.QueryString("flg") = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        lbltitle.Text = "You are adding the agency details"
                        ObjAuthorize.PageName = "agencydetails.aspx"
                        ObjAuthorize.GroupId = Session("GroupId")
                        ObjAuthorize.UserName = Session("UserName")
                        RetVal = ObjAuthorize.GetPermission
                        If RetVal <= 0 Then
                            ViewFlag = False
                        Else
                            If (RetVal And 2) / 2 Then
                            Else
                                ViewFlag = False
                            End If
                        End If
                        RetVal = ObjAuthorize.GetPermission
                    ElseIf Request.QueryString("flg") = 2 Then
                        lbltitle.Text = "You are editing the agency details"
                        ObjAuthorize.PageName = "agencydetails.aspx"
                        ObjAuthorize.GroupId = Session("GroupId")
                        ObjAuthorize.UserName = Session("UserName")
                        RetVal = ObjAuthorize.GetPermission
                        If RetVal <= 0 Then
                            ViewFlag = False
                        Else
                            If (RetVal And 4) / 4 Then
                                Call getValues()
                            Else
                                ViewFlag = False
                            End If
                        End If
                    End If
                    RegisterCloseScript()
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                ObjAuthorize.Dispose()
                If ViewFlag = False Then

                    Server.Transfer("../../Blankpage.aspx")
                End If
            End Try
        End Sub
        Private Sub getValues()
            Dim obj As New Agency
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common


            obj.WhereClause = " WHERE isdeleted = 0 and agencyid =" & Request.QueryString("id")
            Dim dt As New DataTable
            dt = obj.GetAgency()
            txtagency.Text = dt.Rows(0)("agencyname").ToString()
            txtCode.Text = dt.Rows(0)("agencycode").ToString()
            If Not ddltype.Items.FindByText(dt.Rows(0)("agencytype")) Is Nothing Then
                ddltype.SelectedItem.Text = ddltype.Items.FindByText(dt.Rows(0)("agencytype")).Text
                Select Case ddltype.SelectedItem.Text
                    Case "InHouse"
                        ddltype.SelectedItem.Value = 1
                    Case "OutSource"
                        ddltype.SelectedItem.Value = 2
                    Case Else
                        ddltype.SelectedItem.Value = 0
                End Select
            End If
            txtAddress.Text = dt.Rows(0)("address").ToString()
            txtpin.Text = dt.Rows(0)("pincode").ToString()
            txtphone.Text = dt.Rows(0)("phoneno").ToString()
            ddltype.Enabled = False
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then

                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('agencydetails.aspx');")
            End If
        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim obj As New Agency
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            If Page.IsValid = True Then
                Try
                    If objcommon.ValidateControl(Page.Validators) = True Then
                        If Request.QueryString("flg") = 1 Then
                            obj.AgencyName = Trim(txtagency.Text)
                            obj.AgencyCode = Trim(txtCode.Text)
                            obj.AgencyType = ddltype.SelectedItem.Text
                            obj.Address = Trim(txtAddress.Text)
                            If (Trim(txtpin.Text.ToString())) <> "" Then
                                obj.Pincode = Trim(txtpin.Text.ToString())
                            Else
                                obj.Pincode = Nothing
                            End If
                            obj.Phone = Trim(txtphone.Text)
                            obj.AddedBy = Session("UserId")

                            If UpdateFlag = True Then
                                dVal = obj.Save()
                                If dVal >= 0 Then
                                    lblmessage.Text = REC_ADDED
                                ElseIf dVal = -1 Then
                                    lblmessage.Text = REC_EXISTS
                                Else
                                    lblmessage.Text = CONTACT_ADMIN
                                End If
                            End If


                        ElseIf Request.QueryString("flg") = 2 Then
                            obj.AgencyId = Request.QueryString("id")
                            obj.AgencyName = Trim(txtagency.Text)
                            obj.AgencyCode = Trim(txtCode.Text)
                            obj.AgencyType = ddltype.SelectedItem.Text
                            obj.Address = Trim(txtAddress.Text)
                            If (Trim(txtpin.Text.ToString())) <> "" Then
                                obj.Pincode = Trim(txtpin.Text.ToString())
                            Else
                                obj.Pincode = Nothing
                            End If
                            obj.Phone = Trim(txtphone.Text)
                            obj.AddedBy = Session("UserId")
                            If UpdateFlag = True Then
                                dVal = obj.Edit()
                                If dVal >= 0 Then
                                    lblmessage.Text = REC_MODIDIED
                                ElseIf dVal = -2 Then
                                    lblmessage.Text = REC_EXISTS
                                Else
                                    lblmessage.Text = CONTACT_ADMIN
                                End If
                            End If
                        End If
                    End If
                Catch ex As Exception
                    Call TrapError(ex)
                End Try
            End If
        End Sub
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
