Imports System.Data.SqlClient
Imports System.Text
Namespace BASS
    Public Class OpenLock
        Inherits System.Web.UI.Page
        Protected WithEvents CheckAll As System.Web.UI.WebControls.CheckBox
        Protected WithEvents cbroute As System.Web.UI.WebControls.CheckBox
        Protected WithEvents txtrundate As System.Web.UI.WebControls.TextBox
        Protected WithEvents lblErrMsgVendor As System.Web.UI.WebControls.Label
        Protected WithEvents lblErrMsgProduct As System.Web.UI.WebControls.Label
        Protected WithEvents divroute As System.Web.UI.HtmlControls.HtmlGenericControl
        Protected WithEvents Checkbox2 As System.Web.UI.WebControls.CheckBox
        Protected WithEvents Checkboxlist1 As System.Web.UI.WebControls.CheckBoxList
        Protected WithEvents cbatm As System.Web.UI.WebControls.CheckBox
        Protected WithEvents cblatm As System.Web.UI.WebControls.CheckBoxList
        Protected WithEvents Div1 As System.Web.UI.HtmlControls.HtmlGenericControl
        Protected WithEvents ddlemp As System.Web.UI.WebControls.DropDownList
        Dim viewflag As Boolean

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

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetValue As Integer
            lbltitle.Text = "You are Closing SNG LocK - "

            Try


                If Not Page.IsPostBack Then
                    Master.Page.Title = "Open Route Lock"
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("OpenLock.aspx")



                    If RetValue <= 0 Then
                        viewflag = True
                    Else
                        If (RetValue And 1) / 1 And (RetValue And 2) / 2 And (RetValue And 4) / 4 And (RetValue And 8) / 8 Then
                            ' Session("IsAddAllowed") = (RetValue And 2) / 2
                            ' Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8




                            Dim obj As New BrinksArya.BusinessLogicLayer.Common
                            Me.lblrundate.Text = obj.getBritishFormatDate(Now.Date)
                            bindbranch(-1)
                            GetDataRoute(-1)
                            GetATMData(-1, -1)
                        Else
                            viewflag = True
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                If viewflag Then Server.Transfer("../Blankpage.aspx")
            End Try


        End Sub

                      
        Sub bindbranch(ByVal SHIFT As String)
            Dim Objbranch As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            Objbranch.WhereClause = "where shiftid in (" & SHIFT & ")"
            ddlbranch.DataSource = Objbranch.GetBranch()
            ddlbranch.DataBind()

            Objbranch.Dispose()
        End Sub
        Function CountControlValue(ByVal cblname As CheckBoxList) As Integer
            Dim item As ListItem
            Dim mcount As Integer = 0
            For Each item In cblname.Items
                If item.Selected = True Then
                    mcount = mcount + 1
                End If
            Next
            Return mcount
        End Function


        Sub GetDataRoute(ByVal BRANCHID As String)
            Dim ob As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            ob.WhereClause = "WHERE branchid='" & BRANCHID & "' and runno like '" & GetDayWeek() & "/0%' and rundate='" & GetRunDate() & "'"

            Try
                ddlroute.DataSource = ob.GetRunNo
                ddlroute.DataBind()
            Catch ex As Exception
                ' TrapError(ex)
            Finally
                ob.Dispose()
            End Try
        End Sub
        Function controlvalue(ByVal contname As CheckBoxList) As String
            Dim obj As New BrinksArya.BusinessLogicLayer.Common
            Dim conval As String
            conval = obj.GetControlValue(contname)
            Return conval
        End Function
        Sub GetATMData(ByVal RUNID As String, ByVal BRANCHID As String)
            Dim ob As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            ob.WhereClause = "WHERE runno='" & RUNID & "' and branchid='" & BRANCHID & "'"
            Try
                Me.ddlatm.DataSource = ob.GetAtm()
                Me.ddlatm.DataBind()
            Catch ex As Exception
                TrapError(ex)
            Finally
                ob.Dispose()
            End Try
        End Sub
        Sub GetEMPData(ByVal atmid As String)

            Dim ob As New BrinksArya.BusinessLogicLayer.DailyRunAtmForOpen
            ob.WhereClause = "WHERE atmid='" & atmid & "' and runno='" & ddlroute.SelectedItem.Text.Trim & "' and branchid=" & ddlbranch.SelectedItem.Value
            Try
                Dim dr As SqlDataReader
                dr = ob.GetAtm
                While dr.Read
                    lblemptxt.Text = dr("rsp1")
                End While

                ' Me.ddlemp.DataSource = ob.GetSGLockInfoEmpClose(True)
                ' Me.ddlemp.DataBind()
            Catch ex As Exception
                '  TrapError(ex)
            Finally
                ob.Dispose()
            End Try
        End Sub
        Function DateToString(ByVal tdate As Date) As String
            Dim idate As String
            If tdate.Day > 9 Then
                idate = tdate.Day
            Else
                idate = "0" & tdate.Day
            End If
            If Now.Month > 9 Then
                idate = idate & tdate.Month
            Else
                idate = idate & "0" & tdate.Month
            End If
            idate = idate & tdate.Year
            Return idate
        End Function
        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            ' lblquery.Text = WhereClause()
            ' lblquery.Visible = True
            Server.Transfer("sglock.aspx?flg=3&atmid=" & Me.ddlatm.SelectedItem.Text.Trim & "&sglockid=" & Me.ddlatm.SelectedItem.Value.Trim & "&emp=" & Me.lblemptxt.Text.Trim)
        End Sub

        Private Sub cblshift_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cblshift.SelectedIndexChanged
            bindbranch(controlvalue(cblshift))
        End Sub
        Private Sub ddlroute_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlroute.SelectedIndexChanged
            GetATMData(ddlroute.SelectedItem.Text.Trim, ddlbranch.SelectedItem.Value.Trim)
        End Sub
        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            GetDataRoute(ddlbranch.SelectedItem.Value.Trim)
        End Sub

        Private Sub TrapError(ByVal ErrException As Exception)
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            ObjCommon.RegisterError(ErrException, Request.Path)
            Dim ErrNo As Integer = Err.Number
            Dim ErrSource As String = ErrException.Source
            Dim ErrMessage As String = ErrException.Message
            ObjCommon.Dispose()
            Call TrapError(ErrNo, ErrMessage, ErrSource)
        End Sub 'TrapError

        '*****************************************************************************
        'TTrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String)
            Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
            Server.Transfer("../ErrMessage.aspx")
        End Sub 'TrapError

        '*****************************************************************************
        'rapError(ByVal ErrorMessage As String) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Sub TrapError(ByVal ErrorMessage As String)
            Session("Message") = ErrorMessage
            Server.Transfer("../ErrMessage.aspx")
        End Sub 'TrapError

        Private Sub ddlatm_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlatm.SelectedIndexChanged
            GetEMPData(ddlatm.SelectedItem.Value.Trim)
        End Sub
        Function GetRunDate() As String
            Dim rundate As String
            Dim o As New BrinksArya.BusinessLogicLayer.Common
            rundate = o.GetUSFormatDate(lblrundate.Text.Trim)
            o.Dispose()
            Return rundate
        End Function
        Function GetDayWeek() As Integer
            Dim dweek As Integer
            Dim o As New BrinksArya.BusinessLogicLayer.Common
            dweek = o.GetUSFormatDate(lblrundate.Text.Trim).DayOfWeek()
            o.Dispose()
            Return dweek
        End Function
    End Class

End Namespace

