Imports System.Text
Imports System.Data
Imports System.Data.SqlClient
Namespace BASS
    Public Class atmcancel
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
        Dim viewflag As Boolean = True
        Dim Editflg As String
        Dim IsCancelCompleteFlag As Boolean = True
        Dim IsFlag As Boolean = True
        Private dVal As Integer
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            Dim retval As Long
            Dim objAuthorize As New BrinksArya.BusinessLogicLayer.Authorize
            Dim Empname As String = Nothing
            Try
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    IsFlag = False
                    If GetCallStatus(Request.QueryString("id")) <> 0 Then
                        IsCancelCompleteFlag = False
                        Master.Page.Title = "Atm Cancel"

                        Dim BassMst As MPBASSMain = Me.Master
                        retval = BassMst.GetPermission("rslist.aspx")
                        Dim iscatm As Boolean
                        iscatm = Session("IsCancelAtm")


                        If iscatm = True Then
                            Me.ddlreason.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                            txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',500);")
                            txtmodifiedby.Text = Session("UserName")
                            txtmodifiedon.Text = Now()

                            If Editflg = 2 Then
                                Call DailyrunAtm(Request.QueryString("id"))
                                lbltitle.Text = "You are cancelling Atm"

                                If Request.QueryString("lid") = 3 Then
                                    ddloprresult.Visible = True
                                    lbloprresult.Visible = True

                                    If LblSngId.Text = -1 Then
                                        ddloprresult.Visible = False
                                        lbloprresult.Visible = False
                                    Else
                                        ddloprresult.Visible = True
                                        lbloprresult.Visible = True
                                    End If
                                End If
                            Else
                                Call DailyrunStop(Request.QueryString("id"))
                                If Request.QueryString("stoptype") = "BGS" Then
                                    lbltitle.Text = "You are cancelling BGS JOB"
                                Else
                                    lbltitle.Text = "You are cancelling Stop"
                                End If

                            End If
                            If Editflg <> 4 Then
                                ddlreason.Visible = True
                                ddlStopReason.Visible = False
                                Call bindreason()
                            Else
                                ddlreason.Visible = False
                                ddlStopReason.Visible = True
                                Call bindStopreason()
                            End If


                            Call RegisterCloseScript()
                        Else
                            viewflag = False
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If (viewflag = False) Then Server.Transfer("../../blankpage.aspx")
                If (IsCancelCompleteFlag = True) And (IsFlag = False) Then Server.Transfer("msg.aspx?id=" & Request.QueryString("id") & "&flg=" & Request.QueryString("flg"))
            End Try
        End Sub

        Private Function GetCallStatus(ByVal Dailyrunatmid As Integer) As String
            Dim sql As String
            If Request.QueryString("flg") = 2 Then
                sql = "select count(1) from t_dailyrunatm where t_dailyrunatm.statusid = 16 And Dailyrunatmid = " & Dailyrunatmid
            ElseIf Request.QueryString("flg") = 4 Then
                If Request.QueryString("stopType") = "Stop" Then
                    sql = "select count(1) from t_dailyrunstop where t_dailyrunstop.statusid = 16 And Dailyrunstopid = " & Dailyrunatmid
                Else
                    sql = "select count(1) from t_dailyruniac where t_dailyruniac.statusid = 16 And dailyruniacid = " & Dailyrunatmid
                End If
            End If

                Dim retval As Integer = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, Sql)
            Return retval
        End Function
        Sub DailyrunAtm(ByVal dailyrunatmid As Integer)
            Dim objdratm As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            objdratm.WhereClause = " where dailyrunatmid= " & dailyrunatmid
            Dim objreder As SqlDataReader = objdratm.rsDailyRunGetDataReaderSng()
            If objreder.HasRows Then
                Do While objreder.Read()
                    Me.lblbranch.Text = objreder("branchname")
                    Me.lbldate.Text = objcommon.getBritishFormatDate(objreder("rundate"))
                    Me.lblatmid.Text = objreder("atmnumber")
                    Me.lblrunno.Text = objreder("runno")
                    Me.dailyrunid.Value = objreder("dailyrunid")
                    Me.LblSngId.Text = objreder("SngTran")
                Loop
            End If
            objreder.Close()
            objdratm.Dispose()
        End Sub
        Sub DailyrunStop(ByVal dailyrunstopid As Integer)
            Dim objdrstop As New BASS.BrinksArya.BusinessLogicLayer.DailyRunStop
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim objreder As SqlDataReader

            If Request.QueryString("stopType").ToString() = "BGS" Then
                objdrstop.dailyrunstopid = dailyrunstopid
                objreder = objdrstop.GetBGSJobForCancel
            Else
                objdrstop.WhereClause = " where dailyrunstopid= " & dailyrunstopid
                objreder = objdrstop.GetStop
            End If


            If objreder.HasRows Then
                Do While objreder.Read()
                    Me.lblbranch.Text = objreder("branchname")
                    Me.lbldate.Text = objcommon.getBritishFormatDate(objreder("rundate"))
                    Me.lblatmid.Text = objreder("stopname")
                    Me.lblrunno.Text = objreder("runno")
                    Me.dailyrunid.Value = objreder("dailyrunid")
                    Me.Lblactivitycode.Text = objreder("activitycode")
                Loop
            End If
            objreder.Close()
            objdrstop.Dispose()
        End Sub
        Sub bindreason()
            Dim objreason As New BASS.BrinksArya.BusinessLogicLayer.RejectedReason
            'objreason.WhereClause = " where parentid=1"
            objreason.WhereClause = ""
            Me.ddlreason.DataSource = objreason.Get_AtmCancelReasson(True)
            Me.ddlreason.DataBind()
            Me.ddlreason.Dispose()
            objreason.Dispose()
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('editrsdetail.aspx?id=" & Me.dailyrunid.Value & "');")
            End If
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Call SubmitValue(False)
        End Sub

        Private Sub lbSave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            Call SubmitValue(True)
        End Sub

        Sub bindStopreason()
            Dim Obj As New BrinksArya.BusinessLogicLayer.DailyRun
            ' Me.ddlStopReason.DataSource = Obj.BindStopreason()
            If Lblactivitycode.Text = "CIT" Or Lblactivitycode.Text = "DSB" Then
                Me.ddlStopReason.DataSource = Obj.BindStopreasonforDSBorCIT()
            Else
                Me.ddlStopReason.DataSource = Obj.BindStopreason()
            End If

            ddlStopReason.DataTextField = "rejectedreason"
            ddlStopReason.DataValueField = "rejectedreasonid"
            Me.ddlStopReason.DataBind()
            ddlStopReason.Items.Insert(0, New ListItem("Select", 0))
        End Sub

        Private Sub SubmitValue(ByVal VReturn As Boolean)

            Dim objdrrs As New BrinksArya.BusinessLogicLayer.DailyRun
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Page.IsValid = True Then
                    ' objdrrs.atmid = Request.QueryString("id")
                    objdrrs.dailyrunatmid = Request.QueryString("id")
                    If Request.QueryString("flg") <> 4 Then
                        objdrrs.reasonid = Me.ddlreason.SelectedItem.Value
                    Else

                    End If

                    If Request.QueryString("lid") = 3 Then
                        If LblSngId.Text = -1 Then
                        Else
                            objdrrs.oprresult = Me.ddloprresult.SelectedItem.Value
                        End If
                    Else
                        objdrrs.oprresult = ""
                    End If

                    objdrrs.remarks = Me.txtremarks.Text
                    objdrrs.AddedBy = Session("UserId")

                    lblmessage.Text = ""
                    If Request.QueryString("flg") = 1 Then
                        objdrrs.Flag = 1
                        'dVal = objdrrs.Save()
                        'If dVal >= 0 Then
                        '    lblmessage.Text = REC_ADDED
                        'ElseIf dVal = -1 Then
                        '    lblmessage.Text = REC_EXISTS
                        'Else
                        '    lblmessage.Text = CONTACT_ADMIN
                        'End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        objdrrs.Flag = 2
                        dVal = objdrrs.CancelDailRunRS
                        objcommon.UpdateLockOpenXml()
                        objcommon.UpdateLockCloseXml()
                        objcommon.UpdateLockReasignXml()
                        objcommon.UpdateLockNotCloseXml()
                        If dVal >= 0 Then
                            ' dVal = CloseLockSNG(dailyrunid.Value, Request.QueryString("id"))
                            ' dVal = CloseLockCenCon(dailyrunid.Value, Request.QueryString("id"))
                            lblmessage.Text = REC_ADDED

                            Call DailyrunAtm(Request.QueryString("id"))


                        ElseIf dVal = -1 Or dVal = -2 Then
                            lblmessage.Text = CONTACT_ADMIN
                        ElseIf dVal = -3 Then
                            Me.lblmessage.ForeColor = Color.Red
                            Me.lblmessage.Font.Bold = True
                            lblmessage.Text = "Atm cannot be cancelled because Atm status has been changed."
                        ElseIf dVal = -4 Then
                            Me.lblmessage.ForeColor = Color.Red
                            Me.lblmessage.Font.Bold = True
                            lblmessage.Text = "This Atm cannot be cancelled because CBR entry has been made into eCBR software."
                        End If
                    ElseIf Request.QueryString("flg") = 4 Then

                        If Request.QueryString("stopType") = "BGS" Then
                            objdrrs.DailyRunIACID = Request.QueryString("id")

                            dVal = objdrrs.CancelBGSJobInRoute
                            If dVal >= 0 Then
                                lblmessage.Text = REC_MODIDIED
                            ElseIf dVal = -1 Then
                                lblmessage.Text = REC_EXISTS
                            ElseIf dVal = -3 Then
                                Me.lblmessage.ForeColor = Color.Red
                                Me.lblmessage.Font.Bold = True
                                lblmessage.Text = "JOB cannot be cancelled because JOB status has been changed."
                            Else
                                lblmessage.Text = CONTACT_ADMIN
                            End If


                        Else
                            Dim dsstopentru As DataSet = GetStopInformation(Request.QueryString("id"))
                            objdrrs.reasonid = ddlStopReason.SelectedValue
                            objdrrs.Reasonremarks = txtremarks.Text + ". No pickup entry from cancelled stop in route"
                            objdrrs.Flag = 4
                            If dsstopentru.Tables(0).Rows.Count = 0 Then
                                dVal = objdrrs.CancelDailRunStop
                                If dVal >= 0 Then
                                    lblmessage.Text = REC_MODIDIED
                                    Call DailyrunStop(Request.QueryString("id"))
                                ElseIf dVal = -1 Then
                                    lblmessage.Text = REC_EXISTS
                                ElseIf dVal = -3 Then
                                    Me.lblmessage.ForeColor = Color.Red
                                    Me.lblmessage.Font.Bold = True
                                    lblmessage.Text = "Stop cannot be cancelled because Stop status has been changed."
                                Else
                                    lblmessage.Text = CONTACT_ADMIN
                                End If
                            Else
                                lblmessage.Text = "Stop cannot be cancelled because Stop entry has been made into CDP software."
                            End If
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally

                If dVal >= 0 Then
                    If VReturn = True Then
                        objdrrs.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            objdrrs.Flag = 3
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("editrsdetail.aspx?id=" & Me.dailyrunid.Value)
                        End If
                    End If
                End If
            End Try

        End Sub
        Function CloseLockSNG(ByVal dailyrunid As String, ByVal atmids As String) As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            Dim objsng As New BrinksArya.BusinessLogicLayer.OpenCloseSNG
            Dim ds As DataSet
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunAtmForLockColloection

            obj.WhereClause = "where (upperlocktypeid=2 or lowerlocktypeid=2) and statusid=18 and dailyrunid='" & dailyrunid & "' and dailyrunatmid in (" & atmids & ")"
            objsng.dispid = Session("UserName")
            objsng.dailyrunid = dailyrunid
            objsng.statusid = 18
            itm = obj.GetDailyRunAtmForLock
            If itm.Count > 0 Then
                ds = objsng.dsItmClose(itm)
                Return objsng.GetCloseLockNoTouchKey(ds)
            End If
        End Function
        Function CloseLockCenCon(ByVal dailyrunid As String, ByVal atmids As String) As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            Dim objcen As New BrinksArya.BusinessLogicLayer.OpenCloseCencon
            objcen.dispid = Session("UserName")
            objcen.dailyrunid = dailyrunid
            objcen.statusid = 18
            Dim ds As DataSet
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunAtmForLockColloection
            obj.WhereClause = "where (upperlocktypeid=0 or lowerlocktypeid=0) and statusid=18 and dailyrunid='" & dailyrunid & "'  and dailyrunatmid in (" & atmids & ")"
            itm = obj.GetDailyRunAtmForLock()
            If itm.Count > 0 Then
                ds = objcen.dsItm(itm)
                Return objcen.GetCloseLock(ds)
            End If
        End Function


        Private Sub ddloprresult_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddloprresult.SelectedIndexChanged

        End Sub
        Private Function GetStopInformation(ByVal dailyrunstopid As Integer) As DataSet

            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, "select *  from T_CdpStopEntry where  dailyrunstopid = " & dailyrunstopid)

        End Function
    End Class

End Namespace
