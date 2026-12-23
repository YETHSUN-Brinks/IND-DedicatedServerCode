Imports System.Data
Imports System.Text
Imports System.Data.SqlClient

Namespace BASS

    Partial Class Run_RS_rsauditcloseseallist

        Inherits System.Web.UI.Page
        Dim viewflag As Boolean = True
        Private dVal As Integer
        Dim Editflg As String

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            Master.Page.Title = "Atm Close Seal and Audit Count"
            Try
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Call rsDisplay(Request.QueryString("id"))
                    'Call BindLockDG(Request.QueryString("id"))

                End If

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If (viewflag = False) Then Server.Transfer("../../blankpage.aspx")
            End Try

        End Sub

        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub


        Sub rsDisplay(ByVal dailyrunid As String)
            Dim objrslist As New BrinksArya.BusinessLogicLayer.DailyRun
            Dim brn1, brn As String
            brn1 = Session("BRANCH_IDS")
            ' This is made Comment in order to make Samall Query (Comment Start)
            ''brn = brn1.Replace("where", "")
            ''''objrslist.WhereClause = " where sngtransactionid=0 and (auditcount=0 and closeseal=0) and statusid =17 and dailyrunid='" & dailyrunid & "'"
            '''''where  islockclose = 0  and (auditcount > 0 or  closeseal >=0) and dailyrunid = '6FC06749-7950-43A5-B85C-0C463ECD4973'
            ''objrslist.WhereClause = " where (dailyrunid = '" & dailyrunid & "'" & "and " & brn & " and ( islockclose = 0 and comboLock = 0 and statusid =17  and (auditcount > 0 and  closeseal >=0))) or (( dailyrunid = '" & dailyrunid & "'" & "and " & brn & " and statusid  in (17,18) and (comboLock = 0 or islockclose = 0) and locktypeid=3)) "
            ' (Comment End)
            objrslist.WhereClause = brn1 & " and dailyrunid = '" & dailyrunid & "' and ((islockclose = 0 and comboLock = 0 and statusid =17 and (auditcount > 0 and closeseal >=0)) or statusid in (17,18) and (comboLock = 0 or islockclose = 0) and locktypeid=3 )"
            Dim GetAtm As ArrayList = objrslist.GetAuditCloseSealAtm()
            dgatm.DataSource = GetAtm
            dgatm.DataBind()
            objrslist.Dispose()
        End Sub

        Protected Sub CmdBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles CmdBack.Click
            'rslist.aspx
            Server.Transfer("rslist.aspx")
        End Sub

        Private Sub BindLockDG(ByVal dailyrunid As String)
            '' ''Dim sqlparam(1) As SqlParameter
            ' ''Dim objrslist As New BrinksArya.BusinessLogicLayer.DailyRun
            ' ''Dim ds As New DataSet
            '' ''sqlparam(0) = New SqlParameter("@whereclause", WhereClause)
            '' ''sqlparam(0) = New SqlParameter("@whereclause", "")
            ' ''Dim qr As String
            ' ''qr = "Select branchname,rundate,runno,atmid,auditcount,closeseal  from dbo.V_DailyrunAtmCombo  where sngtransactionid=0 and (auditcount=0 and closeseal=0) and statusid =17 and dailyrunid='" & dailyrunid & "'"
            ' ''ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, qr)
            ' ''Me.dgatm.DataSource = ds
            ' ''Me.dgatm.DataBind()
        End Sub

    End Class
End Namespace
