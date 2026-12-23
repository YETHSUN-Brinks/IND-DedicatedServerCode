Imports System.Data.SqlClient
Imports System.Text
Imports System.Data
Namespace BASS
    Public Class Msg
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
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            Master.Page.Title = "Blank Page"
            'If Request.QueryString("id") = "AtmC" Then
            Me.lbltitle.Text = "Atm Status Already Changed"
            Call GetCallDetail(Request.QueryString("id"), Request.QueryString("flg"))
            'End If

        End Sub

        'Protected Sub bnback_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles bnback.Click
        '    Dim path As String = Server.MapPath("/Run/Rs/rslist.aspx")
        '    Response.Redirect("/Bass/Run/Rs/rslist.aspx")
        'End Sub


        Private Sub GetCallDetail(ByVal Dailyrunatmid As Integer, ByVal Type As Integer)
            Dim sql As String
            If Type = 2 Then
                sql = "select t_dailyrunatm.statusid,t_dailyrunatm.modifiedby,t_employee.fname + ' ' + t_employee.lname as empname from t_dailyrunatm inner join t_usermst on t_dailyrunatm.modifiedby =t_usermst.userid " & _
                                            " inner join t_employee on  t_employee.employeeid = t_usermst.empid " & _
                                                " where t_dailyrunatm.statusid<>16 and Dailyrunatmid = " & Dailyrunatmid
            ElseIf Type = 4 Then
                sql = "select t_dailyrunstop.statusid,t_dailyrunstop.modifiedby,t_employee.fname + ' ' + t_employee.lname as empname from t_dailyrunstop inner join t_usermst on t_dailyrunstop.modifiedby =t_usermst.userid " & _
                                                            " inner join t_employee on  t_employee.employeeid = t_usermst.empid " & _
                                                                " where t_dailyrunstop.statusid<>16 and Dailyrunstopid = " & Dailyrunatmid
            End If

            Dim sdr As SqlDataReader
            Dim empname As String = Nothing
            Dim statusid As Integer = Nothing

            sdr = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, sql)
            If sdr.HasRows = True Then
                While sdr.Read
                    statusid = sdr(0)
                    empname = sdr(2).ToString()
                End While
            End If

            If statusid = 17 Then
                Me.lblmsg.ForeColor = Color.Red
                Me.lblmsg.Font.Size = 10
                Me.lblmsg.Text = "Atm cannot be cancelled because Data entry has been already completed by " & empname
                Me.bnback.Visible = True
            ElseIf statusid = 20 Then
                Me.lblmsg.ForeColor = Color.Red
                Me.lblmsg.Font.Size = 10
                Me.lblmsg.Text = "Atm cannot be cancelled because Atm status has been changed to Reassigned by " & empname
                Me.bnback.Visible = True
            ElseIf statusid = 18 Then
                Me.lblmsg.ForeColor = Color.Red
                Me.lblmsg.Font.Size = 10
                Me.lblmsg.Text = "Atm cannot be cancelled because Atm has been already cancelled by " & empname
                Me.bnback.Visible = True
            End If
            sdr.Close()
        End Sub

    End Class
End Namespace
