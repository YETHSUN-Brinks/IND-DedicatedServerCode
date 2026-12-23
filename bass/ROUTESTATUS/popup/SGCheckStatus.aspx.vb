Imports System
Imports System.Data.SqlClient
Namespace BASS
    Partial Class lockstatus
        'On Live Server Remove Comment 10.195.22.150
        Inherits System.Web.UI.Page
        Private dval As Integer
        Private RetValue As Integer
        Private ViewFlag As Boolean
        Private CABYNAME As String
        Private CABYID As String
        'Private IBKH As String
        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If Not Page.IsPostBack Then
                Try
                    'Dim id = Request.QueryString("did")
                    getvalues()
                    lblatm.Text = atmno.Value
                    checkstatus()
                    'CheckCenconServer()
                Catch ex As Exception
                    TrapError(ex.Message())
                Finally

                End Try
            End If
        End Sub
        Public Sub getvalues()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.RouteLockstatus
            Dim itmlist As New BASS.BrinksArya.BusinessLogicLayer.Collections.DailyRunColloection
            obj.WhereClause = " where dailyrunatmid = " & Request.QueryString("did")
            itmlist = obj.GetDailyRun()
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
                If opid.Value = 1 And lock.Value = 1 Then
                    close = "eRouting"
                    'panelcencon.Visible = True
                    lbcencon.Visible = False
                    iscloseeroute.Text = 1
                    'lblerouting.ForeColor = Color.Red
                    'lblerouting.Text = Session("atmnumber") & " Lock is open from erouting
                    'lblmessage.Text = "Lock should close from erouting"
                    lblclose.Text = close
                ElseIf opid.Value = 2 And lock.Value = 1 Then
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
        Function CloseLockSngServer() As Integer
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.DailyRunAtmForClose
            Dim objsng As New BASS.BrinksArya.BusinessLogicLayer.OpenCloseSNG
            Try
                Dim ret As Integer
                Dim ds As DataSet
                Dim dtatmcust As DataTable = Getbilltocustomer()
                Dim billtocustid As Integer = dtatmcust.Rows(0).Item("billtocustomerid")
                objsng.billtocustid = billtocustid
                If billtocustid = 174 Then
                    Dim NCRsngatmAvilable As Integer = objsng.GetNCRSngATm(dtatmcust.Rows(0).Item("custatmnumber"))
                    If NCRsngatmAvilable = 1 Then
                        objsng.atmid = Trim(dtatmcust.Rows(0).Item("custatmnumber"))
                    Else
                        objsng.atmid = atmno.Value

                    End If
                Else
                    objsng.atmid = atmno.Value
                End If



                objsng.rsp1id = resp.Value
                objsng.dispid = Session("UserName")

                objsng.HRLIM = ddlhrlimit.SelectedItem.Value
                objsng.DailyRunAtmid = Request.QueryString("did")
                'ret = objcen.closelockNew(txtauditcencon.Text, atmno.Value, Session("UserName"), resp.Value, txtclosesealcencon.Text, Request.QueryString("did")
                ds = objsng.dsItmCloseSingle()
                ret = objsng.GetCloseLockNoTouchKeySingle(ds, opid.Value)

                Return ret
            Catch ex As Exception
                TrapError(ex.Message())
            Finally
                obj.Dispose()
            End Try
        End Function
        Function closelocksng() As Integer
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.RouteLockstatus
            Dim val As Integer
            obj.dailyrunatmid = Request.QueryString("did")
            obj.flmcallid = flmcallid.Value
            obj.opresult = ddloprresult.SelectedItem.Value
            obj.openinterfaceid = opid.Value
            val = obj.CloselockSNG()
            obj.Dispose()
            Return val
        End Function
       
        Protected Sub lbcencon_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbcencon.ServerClick
            Dim itm As SqlDataReader
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.RouteLockstatus
            Dim val, val1 As Integer
            Dim where As String = ""
            Try

                val = CloseLockSngServer()
                where = "select * from T_LockReturnCodes where transcode = 17 and parentid = 1 and returncode = " & val & ""
                itm = obj.GetDataReader(where)
                Do While itm.Read
                    lblsubmit.Text = itm(4)
                Loop
                If val = 0 Then
                    Call UpdateOp()
                End If
                If val = 15 And lock.Value = 0 Then
                    val1 = closelocksng()
                    If val1 = 0 Then
                        lblsubmit.Text = "Lock has Closed Successfully"
                    Else
                        lblsubmit.Text = "Lock can not be closed......"
                    End If
                End If
            Catch ex As Exception
                TrapError(ex.Message())
            Finally
                obj.Dispose()
            End Try
        End Sub

        Private Sub UpdateOp()
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.RouteLockstatus
            Dim retval As Integer
            obj.dailyrunatmid = Convert.ToInt64(Request.QueryString("did"))
            obj.opresult = ddloprresult.SelectedItem.Value
            obj.ModifiedBy = Session("UserId")
            retval = obj.UpdateopResult()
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

        Public Function Getbilltocustomer() As DataTable

            Dim str As String = "select * from T_Atm where atmid=" & atmid.Value

            Dim dr As SqlDataReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, str)
            Dim dt As DataTable = New DataTable()
            dt.Load(dr)

            Return dt

        End Function
    End Class
End Namespace
