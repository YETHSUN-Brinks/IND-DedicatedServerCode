Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Namespace BASS
    Partial Class EditHO
        Inherits System.Web.UI.Page
        'Private isSessionTimeout As Boolean
        Private ViewFlag As Boolean
        Private _statusid As Integer
        Private _isapproved As Boolean
        Private _ishandoverrequest As Boolean
        Private _newstatusid As Integer
        Private _statusactive As Integer
        Private _OLDishandoverrequest As Boolean
        Private _OLDisrejected As Boolean
        Private _OLDisapproved As Boolean
        Private _OLDstatusid As Integer
        Private Property OLDisapproved() As Boolean
            Get
                Return _OLDisapproved
            End Get
            Set(ByVal value As Boolean)
                _OLDisapproved = value
            End Set
        End Property
        Private Property OLDisrejected() As Boolean
            Get
                Return _OLDisrejected
            End Get
            Set(ByVal value As Boolean)
                _OLDisrejected = value
            End Set
        End Property
        Private Property OLDishandoverrequest() As Boolean
            Get
                Return _OLDishandoverrequest
            End Get
            Set(ByVal value As Boolean)
                _OLDishandoverrequest = value
            End Set
        End Property
        Private Property OLDStatusId() As Integer
            Get
                Return _OLDstatusid
            End Get
            Set(ByVal value As Integer)
                _OLDstatusid = value
            End Set
        End Property
        Private Property StatusActive() As Integer
            Get
                Return _statusactive
            End Get
            Set(ByVal value As Integer)
                _statusactive = value
            End Set
        End Property
        Private Property NewStatusID() As Integer
            Get
                Return _newstatusid
            End Get
            Set(ByVal value As Integer)
                _newstatusid = value
            End Set
        End Property
        Private Property isApproved() As Boolean
            Get
                Return _isapproved
            End Get
            Set(ByVal value As Boolean)
                _isapproved = value
            End Set
        End Property
        Private Property isHandoverRequest() As Boolean
            Get
                Return _ishandoverrequest
            End Get
            Set(ByVal value As Boolean)
                _ishandoverrequest = value
            End Set
        End Property
        Private Property StatusID() As Integer
            Get
                Return _statusid
            End Get
            Set(ByVal value As Integer)
                _statusid = value
            End Set
        End Property
        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Dim RetValue As Integer
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                'If Not Session("userid") Is Nothing Then
                'isSessionTimeout = False
                If Page.IsPostBack = False Then
                    RetValue = objcommon.GetPermission("approveHO.aspx", Session("GroupId"))
                    Me.btnapprove.Visible = Session("IsApproveAllowed")
                    Me.btnapproveexit.Visible = Session("IsApproveAllowed")
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            If Request.QueryString("flg") = 2 Then Me.lbltitle.Text = "Edit Hand Over Stop Detail." Else Me.lbltitle.Text = "Add Hand Over Stop Detail."
                            Call bindrejectreason()
                            Call GetValue()
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
                'Else
                'isSessionTimeout = True
                'End If

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                'If isSessionTimeout = True Then
                'Server.Transfer(SessionTimeOutPage & "?flg=1")
                'Else
                If ViewFlag Then
                    Server.Transfer("errormsg.aspx?flg=3")
                End If
                'End If
                objcommon.Dispose()
            End Try
        End Sub
        Private Sub GetValue()
            Dim obj As New BrinksArya.BusinessLogicLayer.StopDetail
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.StopsCollection
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Try
                obj.WhereClause = " where stopid = " & Request.QueryString("id")
                itm = obj.GetStopDetail(False)

                Me.lblstopid.Text = itm(0).stopname
                Me.lblstopname.Text = itm(0).stopdesc

                If Request.QueryString("flg") = 2 Then
                    Me.txthandoverdate.Text = objcommon.getBritishFormatDate(itm(0).handoverdate)
                    Me.ddlreason.Items.FindByValue(itm(0).HOreasonid).Selected = True
                    OldStatusId = itm(0).statusid
                    OLDishandoverrequest = itm(0).ishandoverrequest
                    OLDisapproved = itm(0).isapproved
                    OLDisrejected = itm(0).isrejected
                End If
                
                
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                itm = Nothing
                obj.Dispose()
                objcommon.Dispose()
            End Try
        End Sub
        Private Sub GetEditData()
            Dim obj As New BrinksArya.BusinessLogicLayer.StopDetail
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.StopsCollection
            obj.WhereClause = " where stopid = " & Request.QueryString("id")
            itm = obj.GetStopDetail(False)
            OLDStatusId = itm(0).statusid
            OLDishandoverrequest = itm(0).ishandoverrequest
            OLDisapproved = itm(0).isapproved
            OLDisrejected = itm(0).isrejected
            itm = Nothing
            obj.Dispose()
        End Sub
        Sub bindrejectreason()
            Dim objrejreason As New BASS.BrinksArya.BusinessLogicLayer.RejectedReason
            objrejreason.WhereClause = "where parentid =  " & ConfigurationManager.AppSettings("StopHOreasonId")
            Me.ddlreason.DataSource = objrejreason.Get_atmrejectedreason(True)
            Me.ddlreason.DataBind()
            objrejreason.Dispose()
        End Sub

        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(DEL_ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(DEL_ERROR_PAGE)
            traperror.Dispose()
        End Sub

        Private Sub SubmitValue(ByVal BtnType As String)
            Dim obj As New BrinksArya.BusinessLogicLayer.StopDetail
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.StopsCollection
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim dval As Integer
            Try
                obj.stopid = Request.QueryString("id")
                obj.HOdate = objcommon.GetUSFormatDate(Me.txthandoverdate.Text)
                obj.NewStatusID = ConfigurationManager.AppSettings("StopHOrequest")
                obj.statusid = Request.QueryString("StatusId")
                obj.HOreasonid = Me.ddlreason.SelectedItem.Value
                obj.ModifiedBy = Session("UserId")
                obj.HOaddedby = Session("UserId")
                If isApproved = True Then
                    obj.isApproved = 1
                Else
                    obj.isApproved = 0
                End If

                obj.statusid = StatusID
                obj.NewStatusID = NewStatusID
                obj.StatusActive = StatusActive


                If Request.QueryString("flg") = 1 Then
                    dval = obj.AddHO()
                    If BtnType = "Submit" Or BtnType = "SubmitExit" Then
                        If dval = 0 Then
                            Me.lblmessage.Text = REC_ADDED
                            Me.btnapprove.Disabled = True
                            Me.btnapproveexit.Disabled = True
                            Me.btnsubmit.Disabled = True
                            Me.btnsubmitexit.Disabled = True
                        ElseIf dval = -1 Then
                            Me.lblmessage.Text = "<b><i><font color=black size=2>Stop cannot be handover because stop status is changed. </i></b>"
                        ElseIf dval = -4 Then
                            Me.lblmessage.Text = "<b><i><font color=black size=2>Stop cannot be handover because it has been user after the hand over date. </i></b>"
                        ElseIf dval = -3 Then
                            Me.lblmessage.Text = "<b><i><font color=black size=2>Please contact to system administrator. </i></b>"
                        ElseIf dval = -5 Then
                            Me.lblmessage.Text = "<b><i><font color=black size=2>Hand over date should not be less than Taken over date. </i></b>"
                        ElseIf dval = -6 Then
                            Me.lblmessage.Text = "<b><i><font color=black size=2>Stop data entry still not completed. </i></b>"
                        End If
                    ElseIf BtnType = "Approve" Or BtnType = "ApproveExit" Then
                        If dval = 0 Then
                            Me.lblmessage.Text = "<b><i><font color=black size=2>Stop has been sucessfully saved & approved. </i></b>"
                            Me.btnapprove.Disabled = True
                            Me.btnapproveexit.Disabled = True
                            Me.btnsubmit.Disabled = True
                            Me.btnsubmitexit.Disabled = True
                        ElseIf dval = -1 Then
                            Me.lblmessage.Text = "<b><i><font color=black size=2>Stop cannot be handover because stop status is changed. </i></b>"
                        ElseIf dval = -4 Then
                            Me.lblmessage.Text = "<b><i><font color=black size=2>Stop cannot be handover because it has been user after the hand over date. </i></b>"
                        ElseIf dval = -3 Then
                            Me.lblmessage.Text = "<b><i><font color=black size=2>Please contact to system administrator. </i></b>"
                        ElseIf dval = -5 Then
                            Me.lblmessage.Text = "<b><i><font color=black size=2>Hand over date should not be less than Taken over date. </i></b>"
                        ElseIf dval = -6 Then
                            Me.lblmessage.Text = "<b><i><font color=black size=2>Stop data entry still not completed. </i></b>"
                        End If
                    End If
                ElseIf Request.QueryString("flg") = 2 Then
                    dval = obj.EditHO()
                    If BtnType = "Submit" Or BtnType = "SubmitExit" Then
                        If dval = 0 Then
                            Me.lblmessage.Text = REC_MODIDIED
                            Me.btnapprove.Disabled = True
                            Me.btnapproveexit.Disabled = True
                            Me.btnsubmit.Disabled = True
                            Me.btnsubmitexit.Disabled = True
                        ElseIf dval = -1 Then
                            Me.lblmessage.Text = "<b><i><font color=black size=2>Stop cannot be handover because stop status is changed. </i></b>"
                        ElseIf dval = -4 Then
                            Me.lblmessage.Text = "<b><i><font color=black size=2>Stop cannot be handover because it has been user after the hand over date. </i></b>"
                        ElseIf dval = -3 Then
                            Me.lblmessage.Text = "<b><i><font color=black size=2>Please contact to system administrator. </i></b>"
                        ElseIf dval = -5 Then
                            Me.lblmessage.Text = "<b><i><font color=black size=2>Hand over date should not be less than Taken over date. </i></b>"
                        ElseIf dval = -6 Then
                            Me.lblmessage.Text = "<b><i><font color=black size=2>Stop data entry still not completed. </i></b>"
                        End If
                    ElseIf BtnType = "Approve" Or BtnType = "ApproveExit" Then
                        If dval = 0 Then
                            Me.lblmessage.Text = "<b><i><font color=black size=2>Stop has been sucessfully modified & approved. </i></b>"
                            Me.btnapprove.Disabled = True
                            Me.btnapproveexit.Disabled = True
                            Me.btnsubmit.Disabled = True
                            Me.btnsubmitexit.Disabled = True
                        ElseIf dval = -1 Then
                            Me.lblmessage.Text = "<b><i><font color=black size=2>Stop cannot be handover because stop status is changed. </i></b>"
                        ElseIf dval = -4 Then
                            Me.lblmessage.Text = "<b><i><font color=black size=2>Stop cannot be handover because it has been user after the hand over date. </i></b>"
                        ElseIf dval = -3 Then
                            Me.lblmessage.Text = "<b><i><font color=black size=2>Please contact to system administrator. </i></b>"
                        ElseIf dval = -5 Then
                            Me.lblmessage.Text = "<b><i><font color=black size=2>Hand over date should not be less than Taken over date. </i></b>"
                        ElseIf dval = -6 Then
                            Me.lblmessage.Text = "<b><i><font color=black size=2>Stop data entry still not completed. </i></b>"
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dval = 0 Then
                    objcommon.UpdateStopXml()
                End If

                obj.Dispose()
                itm = Nothing
                objcommon.Dispose()
            End Try
        End Sub
        Protected Sub btnsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmit.ServerClick
            If Request.QueryString("flg") = 1 Then
                StatusID = ConfigurationManager.AppSettings("StopActive")
                NewStatusID = ConfigurationManager.AppSettings("StopHOrequest")
                isApproved = False
                StatusActive = ConfigurationManager.AppSettings("StopActive")
            ElseIf Request.QueryString("flg") = 2 Then
                Call GetEditData()
                If OLDStatusId = ConfigurationManager.AppSettings("StopActive") And OLDishandoverrequest = True And OLDisapproved = False And OLDisrejected = False Then
                    StatusID = ConfigurationManager.AppSettings("StopActive")
                    NewStatusID = ConfigurationManager.AppSettings("StopHOrequest")
                    isApproved = False
                    StatusActive = ConfigurationManager.AppSettings("StopActive")
                ElseIf OLDStatusId = ConfigurationManager.AppSettings("StopActive") And OLDishandoverrequest = True And OLDisapproved = False And OLDisrejected = True Then
                    StatusID = ConfigurationManager.AppSettings("StopActive")
                    NewStatusID = ConfigurationManager.AppSettings("StopHOrequest")
                    isApproved = False
                    StatusActive = ConfigurationManager.AppSettings("StopActive")
                ElseIf OLDStatusId = ConfigurationManager.AppSettings("StopHOrequest") And OLDishandoverrequest = True And OLDisapproved = False And OLDisrejected = False Then
                    StatusID = ConfigurationManager.AppSettings("StopHOrequest")
                    NewStatusID = ConfigurationManager.AppSettings("StopHOrequest")
                    isApproved = False
                    StatusActive = ConfigurationManager.AppSettings("StopActive")
                ElseIf OLDStatusId = ConfigurationManager.AppSettings("StopRejectHO") And OLDishandoverrequest = True And OLDisapproved = False And OLDisrejected = True Then
                    StatusID = ConfigurationManager.AppSettings("StopRejectHO")
                    NewStatusID = ConfigurationManager.AppSettings("StopHOrequest")
                    isApproved = False
                    StatusActive = ConfigurationManager.AppSettings("StopActive")
                End If
            End If
            Call SubmitValue("Submit")
            Dim jscript As String
            jscript = "<script language=JavaScript>window.opener.__doPostBack('ibsearch',''); <" & "/" & "script>"
            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
        End Sub

        Protected Sub btnsubmitexit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmitexit.ServerClick
            If Request.QueryString("flg") = 1 Then
                StatusID = ConfigurationManager.AppSettings("StopActive")
                NewStatusID = ConfigurationManager.AppSettings("StopHOrequest")
                isApproved = False
                StatusActive = ConfigurationManager.AppSettings("StopActive")
            ElseIf Request.QueryString("flg") = 2 Then
                Call GetEditData()
                If OLDStatusId = ConfigurationManager.AppSettings("StopActive") And OLDishandoverrequest = True And OLDisapproved = False And OLDisrejected = False Then
                    StatusID = ConfigurationManager.AppSettings("StopActive")
                    NewStatusID = ConfigurationManager.AppSettings("StopHOrequest")
                    isApproved = False
                    StatusActive = ConfigurationManager.AppSettings("StopActive")
                ElseIf OLDStatusId = ConfigurationManager.AppSettings("StopActive") And OLDishandoverrequest = True And OLDisapproved = False And OLDisrejected = True Then
                    StatusID = ConfigurationManager.AppSettings("StopActive")
                    NewStatusID = ConfigurationManager.AppSettings("StopHOrequest")
                    isApproved = False
                    StatusActive = ConfigurationManager.AppSettings("StopActive")
                ElseIf OLDStatusId = ConfigurationManager.AppSettings("StopHOrequest") And OLDishandoverrequest = True And OLDisapproved = False And OLDisrejected = False Then
                    StatusID = ConfigurationManager.AppSettings("StopHOrequest")
                    NewStatusID = ConfigurationManager.AppSettings("StopHOrequest")
                    isApproved = False
                    StatusActive = ConfigurationManager.AppSettings("StopActive")
                ElseIf OLDStatusId = ConfigurationManager.AppSettings("StopRejectHO") And OLDishandoverrequest = True And OLDisapproved = False And OLDisrejected = True Then
                    StatusID = ConfigurationManager.AppSettings("StopRejectHO")
                    NewStatusID = ConfigurationManager.AppSettings("StopHOrequest")
                    isApproved = False
                    StatusActive = ConfigurationManager.AppSettings("StopActive")
                End If
            End If
            Call SubmitValue("SubmitExit")
            Dim jscript As String
            jscript = "<script language=JavaScript>window.close(); window.opener.__doPostBack('ibsearch',''); <" & "/" & "script>"
            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
        End Sub

        Protected Sub btnapprove_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnapprove.ServerClick
            If Request.QueryString("flg") = 1 Then
                StatusID = ConfigurationManager.AppSettings("StopActive")
                NewStatusID = ConfigurationManager.AppSettings("StopHO")
                isApproved = True
                StatusActive = ConfigurationManager.AppSettings("StopActive")
            ElseIf Request.QueryString("flg") = 2 Then
                Call GetEditData()
                If OLDStatusId = ConfigurationManager.AppSettings("StopActive") And OLDishandoverrequest = True And OLDisapproved = False And OLDisrejected = False Then
                    StatusID = ConfigurationManager.AppSettings("StopActive")
                    NewStatusID = ConfigurationManager.AppSettings("StopHO")
                    isApproved = True
                    StatusActive = ConfigurationManager.AppSettings("StopActive")
                ElseIf OLDStatusId = ConfigurationManager.AppSettings("StopActive") And OLDishandoverrequest = True And OLDisapproved = False And OLDisrejected = True Then
                    StatusID = ConfigurationManager.AppSettings("StopActive")
                    NewStatusID = ConfigurationManager.AppSettings("StopHO")
                    isApproved = True
                    StatusActive = ConfigurationManager.AppSettings("StopActive")
                ElseIf OLDStatusId = ConfigurationManager.AppSettings("StopHOrequest") And OLDishandoverrequest = True And OLDisapproved = False And OLDisrejected = False Then
                    StatusID = ConfigurationManager.AppSettings("StopHOrequest")
                    NewStatusID = ConfigurationManager.AppSettings("StopHO")
                    isApproved = True
                    StatusActive = ConfigurationManager.AppSettings("StopActive")
                ElseIf OLDStatusId = ConfigurationManager.AppSettings("StopRejectHO") And OLDishandoverrequest = True And OLDisapproved = False And OLDisrejected = True Then
                    StatusID = ConfigurationManager.AppSettings("StopRejectHO")
                    NewStatusID = ConfigurationManager.AppSettings("StopHO")
                    isApproved = True
                    StatusActive = ConfigurationManager.AppSettings("StopActive")
                End If
            End If
            Call SubmitValue("Approve")
            Dim jscript As String
            jscript = "<script language=JavaScript>window.opener.__doPostBack('ibsearch',''); <" & "/" & "script>"
            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
        End Sub

        Protected Sub btnapproveexit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnapproveexit.ServerClick
            If Request.QueryString("flg") = 1 Then
                StatusID = ConfigurationManager.AppSettings("StopActive")
                NewStatusID = ConfigurationManager.AppSettings("StopHO")
                isApproved = True
                StatusActive = Nothing
            ElseIf Request.QueryString("flg") = 2 Then
                Call GetEditData()
                If OLDStatusId = ConfigurationManager.AppSettings("StopActive") And OLDishandoverrequest = True And OLDisapproved = False And OLDisrejected = False Then
                    StatusID = ConfigurationManager.AppSettings("StopActive")
                    NewStatusID = ConfigurationManager.AppSettings("StopHO")
                    isApproved = True
                    StatusActive = ConfigurationManager.AppSettings("StopActive")
                ElseIf OLDStatusId = ConfigurationManager.AppSettings("StopActive") And OLDishandoverrequest = True And OLDisapproved = False And OLDisrejected = True Then
                    StatusID = ConfigurationManager.AppSettings("StopActive")
                    NewStatusID = ConfigurationManager.AppSettings("StopHO")
                    isApproved = True
                    StatusActive = ConfigurationManager.AppSettings("StopActive")
                ElseIf OLDStatusId = ConfigurationManager.AppSettings("StopHOrequest") And OLDishandoverrequest = True And OLDisapproved = False And OLDisrejected = False Then
                    StatusID = ConfigurationManager.AppSettings("StopHOrequest")
                    NewStatusID = ConfigurationManager.AppSettings("StopHO")
                    isApproved = True
                    StatusActive = ConfigurationManager.AppSettings("StopActive")
                ElseIf OLDStatusId = ConfigurationManager.AppSettings("StopRejectHO") And OLDishandoverrequest = True And OLDisapproved = False And OLDisrejected = True Then
                    StatusID = ConfigurationManager.AppSettings("StopRejectHO")
                    NewStatusID = ConfigurationManager.AppSettings("StopHO")
                    isApproved = True
                    StatusActive = ConfigurationManager.AppSettings("StopActive")
                End If
            End If
            Call SubmitValue("ApproveExit")
            Dim jscript As String
            jscript = "<script language=JavaScript>window.close(); window.opener.__doPostBack('ibsearch',''); <" & "/" & "script>"
            Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
        End Sub
    End Class
End Namespace
