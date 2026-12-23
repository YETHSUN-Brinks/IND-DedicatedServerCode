Imports System.Text
Imports System.Data
Imports System.Data.SqlClient
Namespace BASS
    Public Class rsatmtr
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
        Private dVal As Integer
        Dim dailyrunid As String
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            Dim objAuthorize As New BrinksArya.BusinessLogicLayer.Authorize
            Try
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Dim retvalue As Integer
                    Master.Page.Title = "Vehicle Break Down"
                    Dim BassMst As MPBASSMain = Me.Master
                    retvalue = BassMst.GetPermission("rslist.aspx")

                    'objAuthorize.PageName = "rslist.aspx"
                    'objAuthorize.UserName = Session("UserId")
                    'objAuthorize.GroupId = Session("GroupId")
                    'retval = objAuthorize.GetPermission

                    If Editflg = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    'If retval > 0 Then
                    Me.ddlreason.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                    txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',500);")
                    ' Me.lbsubmit.Visible = False
                    txtmodifiedby.Text = Session("UserName")
                    txtmodifiedon.Text = Now()
                    dailyrunid = Request.QueryString("id")
                    Call DailyrunAtm(dailyrunid)
                    Call BindRouteSheetAtm(dailyrunid)
                    Call BindRouteSheetStop(dailyrunid)
                    Call bindReason(0, ddlreasons)
                    Call bindReason(-1, ddlreason)
                    Call bindrunnno(dailyrunid)
                    Call RegisterCloseScript()
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If (viewflag = False) Then Server.Transfer("../../blankpage.aspx")
            End Try
        End Sub
        Sub bindrunnno(ByVal dailyrunid As String)

            Dim objrunno As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            objrunno.WhereClause = " where  rundate ='" & Now.Today & "' and dailyrunid <> '" & dailyrunid & "' "
            Me.ddlrunno.DataSource = objrunno.GetRunForTR(True)
            Me.ddlrunno.DataBind()

            objrunno.Dispose()
        End Sub
        Sub bindReason(ByVal parentid As Integer, ByVal objddl As DropDownList)
            Dim objrej As New BASS.BrinksArya.BusinessLogicLayer.RejectedReason
            objrej.WhereClause = " where parentid =" & parentid
            objrej.OrderBy = " order by rejectedreason"
            objddl.DataSource = objrej.Get_atmrejectedreason(True)
            objddl.DataBind()
            objddl.Dispose()
            objrej.Dispose()
        End Sub
        Public Overloads Sub BindRouteSheetAtm(ByVal dailyrunid As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Obj.dailyrunid = dailyrunid
            Me.cblatmid.DataSource = Obj.GetDataReaderAtmReasign
            Me.cblatmid.DataBind()
            Me.cblatmid.Dispose()
            Me.countatm.Value = Me.cblatmid.Items.Count
            Obj.Dispose()
        End Sub 'Bindbranchemployees
        Public Overloads Sub BindRouteSheetStop(ByVal dailyrunid As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.RouteSheetAtm
            Obj.dailyrunid = dailyrunid
            Me.cblstop.DataSource = Obj.GetDataReaderStopReasign
            Me.cblstop.DataBind()
            Me.hidstop.Value = Me.cblstop.Items.Count
            Obj.Dispose()
        End Sub 'Bindbranchemployees
        Sub DailyrunAtm(ByVal dailyrunid As String)
            Dim objdratm As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            objdratm.WhereClause = " where dailyrunid= '" & dailyrunid & "'"
            Dim objreder As SqlDataReader = objdratm.rsDailyRunGetDataReader()
            If objreder.HasRows Then
                Do While objreder.Read()
                    Me.lblbranch.Text = objreder("branchname")
                    Me.lblrundate.Text = objcommon.getBritishFormatDate(objreder("rundate"))
                    Me.lblrunno.Text = objreder("runno")
                Loop
            End If
            objreder.Close()
            objdratm.Dispose()
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('editrsdetail.aspx?flg=2&id=" & dailyrunid & "');")
            End If
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Private Sub ddlreasons_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlreasons.SelectedIndexChanged
            If Me.ddlreasons.SelectedValue = 0 Then
                Call bindReason(-1, ddlreason)
            Else
                Call bindReason(Me.ddlreasons.SelectedValue, ddlreason)
            End If

        End Sub
        Private Sub lbSave_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            If Page.IsValid = True Then
                Call SubmitValue(True)
            End If

        End Sub
        Sub SubmitValue(ByVal VReturn As Boolean)

            Dim objmarun As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            '  dVal = CloseLockSNG(Request.QueryString("id"), objcommon.GetControlValue(cblatmid))
            '  dVal = CloseLockCenCon(Request.QueryString("id"), objcommon.GetControlValue(cblatmid))

            Try
                If Page.IsValid = True Then
                    objmarun.dailyrunatmids = objcommon.GetControlValue(cblatmid)
                    objmarun.dailyrunstopids = objcommon.GetControlValue(cblstop)
                    objmarun.dailyrunid = Me.ddlrunno.SelectedValue
                    objmarun.reasonid = Me.ddlreason.SelectedValue
                    objmarun.remarks = Me.txtremarks.Text
                    objmarun.AddedBy = Session("UserId")
                    lblmessage.Text = ""
                    If Request.QueryString("flg") = 1 Then
                        If objmarun.dailyrunatmids <> "" Then
                            dVal = objmarun.TRDailyRunRS()
                        End If
                        If objmarun.dailyrunstopids <> "" Then
                            dVal = objmarun.TRDailyRunRSStop
                        End If
                        If dVal >= 0 Then
                            ' dVal = OpenLockSNG(ddlrunno.SelectedValue, objcommon.GetControlTextValue(cblatmid))
                            ' dVal = OpenLockCenCon(ddlrunno.SelectedValue, objcommon.GetControlTextValue(cblatmid))
                            lblmessage.Text = REC_ADDED
                            Call BindRouteSheetAtm(dailyrunid)
                            Call BindRouteSheetStop(dailyrunid)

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
                        dailyrunid = Request.QueryString("id")
                        Server.Transfer("editrsdetail.aspx?flg=2&id=" & dailyrunid)
                    End If
                End If
            End Try
        End Sub
        Function CloseLockSNG(ByVal dailyrunid As String, ByVal atmids As String) As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            Dim objsng As New BrinksArya.BusinessLogicLayer.OpenCloseSNG
            Dim ds As DataSet
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunAtmForLockColloection

            obj.WhereClause = "where (upperlocktypeid=1 or lowerlocktypeid=1) and statusid=16 and dailyrunid='" & dailyrunid & "' and dailyrunatmid in (" & atmids & ")"
            objsng.dispid = Session("UserName")
            objsng.dailyrunid = dailyrunid
            objsng.statusid = 16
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
            objcen.statusid = 16
            Dim ds As DataSet
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunAtmForLockColloection
            obj.WhereClause = "where (upperlocktypeid=0 or lowerlocktypeid=0) and statusid=16 and dailyrunid='" & dailyrunid & "'  and dailyrunatmid in (" & atmids & ")"
            itm = obj.GetDailyRunAtmForLock()
            If itm.Count > 0 Then
                ds = objcen.dsItm(itm)
                Return objcen.GetCloseLock(ds)
            End If
        End Function
        Function OpenLockSNG(ByVal dailyrunid As String, ByVal atmids As String) As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            Dim objsng As New BrinksArya.BusinessLogicLayer.OpenCloseSNG
            objsng.dailyrunid = dailyrunid
            Dim ds As DataSet
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunAtmForLockColloection
            obj.WhereClause = "where (upperlocktypeid=1 or lowerlocktypeid=1) and statusid=16 and dailyrunid='" & dailyrunid & "' and atmnumber in (" & atmids & ")"
            objsng.dispid = Session("UserName")

            itm = obj.GetDailyRunAtmForLock()
            If itm.Count > 0 Then
                'ds = objsng.dsItmOpen(itm)
                Return objsng.GetOpenLockNoTouchKey(ds)
            End If

        End Function
        Function OpenLockCenCon(ByVal dailyrunid As String, ByVal atmids As String) As Integer
            Dim obj As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            Dim objcen As New BrinksArya.BusinessLogicLayer.OpenCloseCencon
            objcen.dailyrunid = dailyrunid

            Dim ds As DataSet
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.DailyRunAtmForLockColloection
            obj.WhereClause = "where (upperlocktypeid=0 or lowerlocktypeid=0) and statusid=16 and dailyrunid='" & dailyrunid & "' and atmnumber in (" & atmids & ")"
            objcen.dispid = Session("UserName")
            itm = obj.GetDailyRunAtmForLock()
            If itm.Count > 0 Then
                ds = objcen.dsItm(itm)
                Return objcen.GetOpenLock(ds)
            End If
        End Function
        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Call SubmitValue(False)
        End Sub
    End Class

End Namespace
