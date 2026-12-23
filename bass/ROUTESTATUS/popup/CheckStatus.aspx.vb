Imports System
Imports System.Data.SqlClient
Imports CENCON5API

Namespace BASS
    Partial Class lockstatus
        'On Live Server Remove Comment 10.195.20.166
        Inherits System.Web.UI.Page
        Private dval As Integer
        Private RetValue As Integer
        Private ViewFlag As Boolean
        Private CABYNAME As String
        Private CABYID As String
        Private closestatus, callstatus, opstatus As String
        'Private IBKH As String
        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If Not Page.IsPostBack Then
                Try
                    'Dim id = Request.QueryString("did")
                    ' getvalues()
                    getvaluesxmlcencon()
                    txtauditcencon.Text = audit.Value
                    txtclosesealcencon.Text = closeseal.Value
                    lblatm.Text = atmno.Value
                    checkstatus()
                    CheckCenconServer()
                Catch ex As Exception
                    TrapError(ex.Message())
                Finally

                End Try
            End If
        End Sub

        Private Function CheckCloselockStatus() As String
            Dim str, status As String
            str = "select transCode from T_CenconTransaction where rc = 0 and transCode = 2  and COL_1 =" & Request.QueryString("did")
            status = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, str)
            Return status
        End Function
        Private Function CheckCallStatus() As String
            Dim str, status As String
            str = "select statusid from T_Dailyrunatm where dailyrunatmid =" & Request.QueryString("did")
            status = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, str)
            Return status
        End Function
        Private Function CheckopenlockStatus() As String
            Dim str, status As String
            str = "select transCode from T_CenconTransaction where rc = 0 and transCode = 1  and COL_1 =" & Request.QueryString("did")
            status = BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, str)
            Return status
        End Function
#Region "old method getvalues()"
        'Public Sub getvalues()
        '    Dim obj As New BASS.BrinksArya.BusinessLogicLayer.RouteLockstatus
        '    Dim itmlist As New BASS.BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
        '    obj.WhereClause = " where dailyrunatmid = " & Request.QueryString("did")
        '    itmlist = obj.GetDailyRun()
        '    lock.Value = itmlist(0).isclose
        '    opid.Value = itmlist(0).openinterfaceid
        '    clid.Value = itmlist(0).closeinterfaceid
        '    resp.Value = itmlist(0).rsp1
        '    atmoff.Value = itmlist(0).atmofficer1id
        '    rundate.Value = itmlist(0).rundate
        '    atmid.Value = itmlist(0).atmids
        '    atmno.Value = itmlist(0).atmnumber
        '    closeseal.Value = itmlist(0).closeseal
        '    audit.Value = itmlist(0).auditcount
        '    flmcallid.Value = itmlist(0).flmcallid
        '    obj.Dispose()
        '    itmlist = Nothing
        'End Sub
#End Region

        ' new  method GetDailyRunxmlcencon

        Public Sub getvaluesxmlcencon()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.RouteLockstatus
            Dim itmlist As New BASS.BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            obj.WhereClause = " where dailyrunatmid = " & Request.QueryString("did")
            itmlist = obj.GetDailyRunxmlcencon()
            lock.Value = itmlist(0).isclose
            opid.Value = itmlist(0).openinterfaceid
            clid.Value = itmlist(0).closeinterfaceid
            resp.Value = itmlist(0).rsp1
            atmoff.Value = itmlist(0).atmofficer1id
            rundate.Value = itmlist(0).rundate
            atmid.Value = itmlist(0).atmids
            atmno.Value = itmlist(0).atmnumber
            closeseal.Value = itmlist(0).closeseal
            audit.Value = itmlist(0).auditcount
            flmcallid.Value = itmlist(0).flmcallid
            obj.Dispose()
            itmlist = Nothing
        End Sub

        Private Sub checkstatus()
            'Dim drid As String = dgatm.DataKeys(e.Item.ItemIndex)
            'Dim ExceptionId As Integer
            'Dim obj As New BASS.BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim o As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Dim oC As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim open As String = ""
            Dim close As String = ""
            Try
                If opid.Value = 1 Then
                    open = "eRouting"
                ElseIf opid.Value = 2 Then
                    open = "eCall"
                ElseIf opid.Value = 0 Then
                    open = "-"
                End If
                If clid.Value = 1 Then
                    close = "eRouting"
                ElseIf clid.Value = 2 Then
                    close = "eCall"
                ElseIf clid.Value = 0 Then
                    close = "-"
                End If
                lblopen.Text = open
                lblclose.Text = close
                'ExceptionId = Nothing
                'ExceptionId = obj.GetRSCount
                If opid.Value = 1 And lock.Value = 0 Then
                    open = "eRouting"
                    panelcencon.Visible = True
                    lbcencon.Visible = True
                    iscloseeroute.Text = 0
                    'lblerouting.ForeColor = Color.Red
                    'lblerouting.Text = Session("atmnumber") & " Lock is open from erouting
                    lblmessage.Text = "Close lock from eRouting"
                    lblopen.Text = open

                    ' shakti 06.02.2017 
                    Dim ds2 As DataSet
                    Dim lockgenration As String
                    o.dailyrunatmid = Request.QueryString("did")
                    ds2 = o.GetLockGenration()
                    If ds2.Tables(0).Rows.Count > 0 Then

                        lockgenration = ds2.Tables(0).Rows(0)("Genration").ToString()


                        If lockgenration = "1" Then

                            txtclosesealcencon.MaxLength = "2"
                            regexpcloseseal.Visible = True
                            regexpcloseseal2.Visible = False

                        ElseIf lockgenration = "2" Then

                            txtclosesealcencon.MaxLength = "4"
                            regexpcloseseal2.Visible = True
                            regexpcloseseal.Visible = False

                        End If
                    End If

                    ' end


                ElseIf opid.Value = 2 And lock.Value = 0 Then
                    open = "eCall"
                    lbcencon.Visible = True
                    iscloseeroute.Text = 0
                    'lblerouting.ForeColor = Color.Red
                    'lblerouting.Text = Session("atmnumber") & " Lock is open from erouting
                    lblmessage.Text = "Close lock from  eCall"
                    lblopen.Text = open
                End If
                'lblopen.Text = open
                If lock.Value = -1 Then
                    lock.Value = 1
                End If
                'Dim close As String = ""
                If clid.Value = 1 And lock.Value = 1 Then
                    close = "eRouting"
                    'panelcencon.Visible = True
                    lbcencon.Visible = False
                    iscloseeroute.Text = 1
                    'lblerouting.ForeColor = Color.Red
                    'lblerouting.Text = Session("atmnumber") & " Lock is open from erouting
                    'lblmessage.Text = "Lock should close from erouting"
                    lblclose.Text = close
                ElseIf clid.Value = 2 And lock.Value = 1 Then
                    close = "eCall"
                    lbcencon.Visible = False
                    iscloseeroute.Text = 1
                    'lblerouting.ForeColor = Color.Red
                    'lblerouting.Text = Session("atmnumber") & " Lock is open from erouting
                    'lblmessage.Text = "Lock should close from ecall"
                    lblclose.Text = close
                End If
                oC.Dispose()
            Catch ex As Exception
                TrapError(ex.Message())
            End Try
        End Sub
        Function CloseLockCencon() As Integer
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.DailyRunAtmForClose
            Dim objcen As New BASS.BrinksArya.BusinessLogicLayer.OpenCloseCencon
            Try
                Dim ret As Integer
                'txtauditcencon.Text = Session("auditcount")
                'txtclosesealcencon.Text = Session("closeseal")
                ret = objcen.closelockNew(txtauditcencon.Text, atmno.Value, Session("UserName"), resp.Value, txtclosesealcencon.Text, Request.QueryString("did"))
                Return ret
            Catch ex As Exception
                TrapError(ex.Message())
            Finally
                obj.Dispose()
            End Try
            
        End Function
        Function CloseLockCenconXML() As String
            Dim ObjCencon5ReadLock As New CloseLock
            Dim strmessage As String
            Try
                strmessage = ObjCencon5ReadLock.GET_TRANSACTION_CLOSE_LOCK_EROUTING(atmno.Value, "R", resp.Value, "", Session("UserName"), txtclosesealcencon.Text, "\\10.195.20.166\atm\CENCON_5\IN\", "\\10.195.20.166\atm\CENCON_5\IN\", Request.QueryString("did"), txtauditcencon.Text, "E-Route")
                Return strmessage

            Catch ex As Exception
                TrapError(ex.Message())
            Finally
                ObjCencon5ReadLock = Nothing
            End Try
        End Function
#Region "Lock Open Check Form Cencon Server"
        'Private Sub CheckCenconServer()
        '    Dim objCenCon As New BASS.BrinksArya.BusinessLogicLayer.OpenCloseCencon
        '    Dim oC As New BASS.BrinksArya.BusinessLogicLayer.Common
        '    If lblclose.Text.Trim = "eCall" Then
        '        closestatus = 2
        '    Else
        '        closestatus = CheckCloselockStatus()
        '    End If

        '    callstatus = CheckCallStatus()
        '    opstatus = CheckopenlockStatus()

        '    If closestatus = 2 Then
        '        If Convert.ToInt32(iscloseeroute.Text) = 0 Then
        '            lbcencon.Visible = True
        '        Else
        '            lbcencon.Visible = False
        '        End If
        '        lblcencon.Text = "Close"
        '        isclosecencon.Text = 1

        '    ElseIf opstatus = 1 Then

        '        panelcencon.Visible = True
        '        lblcencon.Text = "open"
        '        lbcencon.Visible = True
        '        isclosecencon.Text = 0
        '        If lblmessage.Text.Length > 1 Then
        '            lblmessage.Text = lblmessage.Text & " and Cencon Server "
        '        Else
        '            lblmessage.Text = "Close lock from Cencon Server "
        '        End If
        '    Else ' If Lock Status Is Close then
        '        If Convert.ToInt32(iscloseeroute.Text) = 0 Then
        '            lbcencon.Visible = True
        '        Else
        '            lbcencon.Visible = False
        '        End If
        '        lblcencon.Text = "Lock has not opened"
        '        isclosecencon.Text = 1
        '    End If

        'End Sub

        Private Sub CheckCenconServer()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.RouteLockstatus
            Dim objCenCon As New BASS.BrinksArya.BusinessLogicLayer.OpenCloseCencon
            Dim oC As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim o As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            objCenCon.atmid = atmid.Value 'Request.QueryString("atmid") 'atmid  'obj("atmid")
            objCenCon.rundate = rundate.Value
            objCenCon.atmoffid = atmoff.Value
            objCenCon.locktypeid = 2 'upperlockid 'obj("upperlockid")
            objCenCon.AtmNumber = atmno.Value
            objCenCon.dispid = Session("UserName")
            objCenCon.Rsp1 = resp.Value ' Mh Lock
            objCenCon.DailyRunAtmid = Request.QueryString("did")
            ' old code 116.01.2017
            'Dim ds As New DataSet
            'ds = objCenCon.dsItmLastCombo()
            'Dim objretval As Integer = objCenCon.GetLastComboNew(ds)  ' If Lock Is Open then Check Cencon Server Lock Status
            'end

            Dim ObjCencon5ReadLock As New ReadLock
            Dim StrMessage As String
            StrMessage = ObjCencon5ReadLock.GET_TRANSACTION_READ_LOCK(Trim(atmno.Value), "R", resp.Value, "", Session("UserName"), "\\10.195.20.166\atm\CENCON_5\IN\", "\\10.195.20.166\atm\CENCON_5\OUT\", Request.QueryString("did"), "COMBINATION", "E-Route")

            Dim ds As New DataSet
            ds = obj.GetReadLockData(Request.QueryString("did"), StrMessage)
            Dim strmessage1 As String
            Dim islockopen As String
            Dim OpenTries1 As Integer
            Dim error_discription As String
            Dim auditcount As String
            Dim fmt As String = "0000"

            If ds.Tables(0).Rows.Count > 0 Then

                strmessage1 = ds.Tables(0).Rows(0).Item(0).ToString()
                islockopen = ds.Tables(0).Rows(0).Item(1).ToString()
                error_discription = ds.Tables(0).Rows(0).Item(2).ToString()
                OpenTries1 = ds.Tables(0).Rows(0).Item(3).ToString()
                auditcount = ds.Tables(0).Rows(0).Item(4).ToString().PadLeft(4, "0")

                If OpenTries1 <= 2 Then
                    If (strmessage1.Contains("Success")) And lock.Value = 0 And islockopen = "true" Then  ' If Lock Status Is Open Then Display Massage Lock Is Open From Cencon Server.

                        panelcencon.Visible = True

                        ' shakti 06.02.2017 
                        Dim ds2 As DataSet
                        Dim lockgenration As String
                        o.dailyrunatmid = Request.QueryString("did")
                        ds2 = o.GetLockGenration()
                        If ds2.Tables(0).Rows.Count > 0 Then

                            lockgenration = ds2.Tables(0).Rows(0)("Genration").ToString()


                            If lockgenration = "1" Then

                                txtclosesealcencon.MaxLength = "2"
                                regexpcloseseal.Visible = True
                                regexpcloseseal2.Visible = False

                            ElseIf lockgenration = "2" Then

                                txtclosesealcencon.MaxLength = "4"
                                regexpcloseseal2.Visible = True
                                regexpcloseseal.Visible = False

                            End If
                            'end

                        End If


                        ' end


                        lblcencon.Text = "open"
                        lbcencon.Visible = True
                        isclosecencon.Text = 0
                        If lblmessage.Text.Length > 1 Then
                            lblmessage.Text = lblmessage.Text & " and Cencon Server "
                        Else
                            lblmessage.Text = "Close lock from Cencon Server "
                        End If

                        If OpenTries1 <= 1 Then
                            lblthreeattemptmessage.Text = (2 - OpenTries1) & " Attempt Remaining. " & IIf(OpenTries1 >= 1, OpenTries1 & " unsuccessfully attempt has been already done by User for Lock Close.", "")
                        Else
                            If Session("groupid") = "41" Then
                                Me.lbcencon.Visible = True
                                Me.lblthreeattemptmessage.Text = "You have only one attempt to close a lock.<br/> Last audit count is : " & auditcount
                            Else
                                Me.lbcencon.Visible = False
                                Me.lblthreeattemptmessage.Text = "You have used all your attempt to close a lock. Please contact to your administartor to close a lock.  "
                            End If

                        End If
                    ElseIf strmessage1.Contains("Success") And lock.Value = 1 And islockopen = "true" Then
                        lbcencon.Visible = False
                        lblcencon.Text = "Lock is open from different Route. Please close the lock from different Rundate or Route"
                        isclosecencon.Text = 1
                    ElseIf strmessage1.Contains("Success") And islockopen = "false" Then
                        If Convert.ToInt32(iscloseeroute.Text) = 0 Then
                            lbcencon.Visible = True
                        Else
                            lbcencon.Visible = False
                        End If
                        lblcencon.Text = "Close"
                        isclosecencon.Text = 1
                    ElseIf (strmessage1.Contains("Failure")) Then
                        lbcencon.Visible = False
                        lblcencon.Text = error_discription
                        isclosecencon.Text = 1
                    End If

                Else

                    'lblthreeattemptmessage.Text = (2 - OpenTries1) & " Attempt Remaining. " & IIf(OpenTries1 >= 1, OpenTries1 & " unsuccessfully attempt has been already done by User for Lock Close.", "")
                    lblthreeattemptmessage.Text = "Close lock:  Lock has been attempted to be closed more than the authorized number of times.  Insufficient authority for further attempts. <br /><br /> Please Contact to Lock Team to close lock from CENCON server"
                    lbcencon.Visible = False
                    lblcencon.Text = "Open"

                End If

            Else
                isclosecencon.Text = 0
            End If

        End Sub

#End Region

        Protected Sub lbcencon_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbcencon.ServerClick

           
            'OLD CODE 16-JAN-2017*************START*****************************************************************************************************


            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.RouteLockstatus
            Dim val As Integer
            Dim Ret As String
            Dim where As String = ""
            Try
                If Convert.ToInt32(isclosecencon.Text = 0) Then
                    'val = CloseLockCencon()
                    Ret = CloseLockCenconXML()

                    If Not Ret.Contains(": Success") Then
                        lblsubmit.Text = Ret
                        val = -1
                    Else
                        val = 0
                    End If



                    If val = 0 Then
                        isclosecencon.Text = 1
                        closelock()
                    Else
                        Dim ObjCencon5ReadLock As New ReadLock
                        Dim StrMessage As String
                        StrMessage = ObjCencon5ReadLock.GET_TRANSACTION_READ_LOCK(Trim(atmno.Value), "R", resp.Value, "", Session("UserName"), "\\10.195.20.166\atm\CENCON_5\IN\", "\\10.195.20.166\atm\CENCON_5\OUT\", Request.QueryString("did"), "COMBINATION", "E-Route")

                        Dim ds As New DataSet
                        ds = obj.GetReadLockData(Request.QueryString("did"), StrMessage)
                        Dim strmessage1 As String
                        Dim islockopen As String
                        Dim OpenTries1 As Integer
                        Dim error_discription As String
                        Dim auditcount As String


                        If ds.Tables(0).Rows.Count > 0 Then

                            strmessage1 = ds.Tables(0).Rows(0).Item(0).ToString()
                            islockopen = ds.Tables(0).Rows(0).Item(1).ToString()
                            error_discription = ds.Tables(0).Rows(0).Item(2).ToString()
                            OpenTries1 = ds.Tables(0).Rows(0).Item(3).ToString()
                            auditcount = ds.Tables(0).Rows(0).Item(4).ToString().PadLeft(4, "0")
                            If strmessage1.Contains("Success") Then
                                If OpenTries1 <= 2 Then
                                    If (strmessage1.Contains("Success")) And islockopen = "true" Then
                                        If OpenTries1 <= 1 Then
                                            lblthreeattemptmessage.Text = (2 - OpenTries1) & " Attempt Remaining. " & IIf(OpenTries1 >= 1, OpenTries1 & " unsuccessfully attempt has been already done by User for Lock Close.", "")
                                        Else
                                            If Session("groupid") = "41" Then
                                                Me.lbcencon.Visible = True
                                                Me.lblthreeattemptmessage.Text = "You have only one attempt to close a lock. <br/> Last Audit Count is : " & auditcount
                                            Else
                                                Me.lbcencon.Visible = False
                                                Me.lblthreeattemptmessage.Text = "You have used all your attempt to close a lock. Please contact to your administartor to close a lock.  "
                                            End If

                                        End If
                                    End If
                                Else
                                    lblthreeattemptmessage.Text = "Close lock:  Lock has been attempted to be closed more than the authorized number of times.  Insufficient authority for further attempts. <br /><br /> Contact to Lock Team to close lock from CENCON server"
                                    lbcencon.Visible = False
                                    lblcencon.Text = "Open"
                                End If 'ppppppp
                            Else
                                lblcencon.Text = error_discription
                                Me.lbcencon.Visible = False
                            End If
                        End If
                    End If
                ElseIf Convert.ToInt32(isclosecencon.Text = 1) And Convert.ToInt32(iscloseeroute.Text = 0) Then
                        closelock()
                End If
            Catch ex As Exception
                TrapError(ex.Message())
            Finally
                obj.Dispose()
            End Try
            'OLD CODE 16-JAN-2017*************END*****************************************************************************************************
        End Sub

        Public Sub closelock()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.RouteLockstatus
            Dim val As Integer
            Dim interf As String = ""
            If opid.Value = 1 Then
                interf = "eRouting"
            ElseIf opid.Value = 2 Then
                interf = "eCall"
            End If
            obj.flmcallid = flmcallid.Value
            obj.dailyrunatmid = Request.QueryString("did")
            obj.openinterfaceid = opid.Value
            obj.auditcount = txtauditcencon.Text
            obj.closeseal = txtclosesealcencon.Text
            val = obj.Closelock()
            If val = 0 Then
                iscloseeroute.Text = 1
                lblsubmit.Text = "Lock has closed successfuly from " & interf
                'Dim jscript = "<script language=JavaScript>window.opener.location.reload(true);</script>"
                'Page.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
                lbcencon.Visible = False
            ElseIf val = -4 Then
                lblsubmit.Text = "Error While Updating Close Detail In eRouting System"
            ElseIf val = -3 Then
                lblsubmit.Text = " Error While Updating Close Detail In eCall System"
            ElseIf val = -2 Then
                lblsubmit.Text = " Lock already close in eCall System"
                iscloseeroute.Text = 1
                lbcencon.Visible = False
            ElseIf val = -1 Then
                lblsubmit.Text = " Lock already close in eRouting System"
                iscloseeroute.Text = 1
                lbcencon.Visible = False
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
            Server.Transfer("ErrMessage.aspx")
            traperror.Dispose()
        End Sub
    End Class
End Namespace
