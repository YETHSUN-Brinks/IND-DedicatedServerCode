'02/19/2004 :Commented the Code which regisrters the error to event Log
Imports System.Data.SqlClient
Imports System.Web
Imports System.Web.SessionState
Namespace BASS
    Public Class [Global]
        Inherits System.Web.HttpApplication

#Region " Component Designer Generated Code "

        Public Sub New()
            MyBase.New()

            'This call is required by the Component Designer.
            InitializeComponent()

            'Add any initialization after the InitializeComponent() call

        End Sub

        'Required by the Component Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Component Designer
        'It can be modified using the Component Designer.
        'Do not modify it using the code editor.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            components = New System.ComponentModel.Container
        End Sub

#End Region
        Sub Application_Start(ByVal sender As Object, ByVal e As EventArgs)
            ' Fires when the application is started
            Dim str As String
            str = "as"
        End Sub
        Sub Application_End(ByVal sender As Object, ByVal e As EventArgs)
            ' Fires when the application ends
            Dim str As String
            str = Session("UserStatusID")
            If Not Session("UserStatusID") Is Nothing Then
                Update(Session("UserStatusID"))
            End If
            Session.Clear()
            Session.Abandon()
            Session.RemoveAll()
        End Sub
        Sub Session_Start(ByVal sender As Object, ByVal e As EventArgs)
            ' Fires when the session is started
        End Sub
        Sub Application_BeginRequest(ByVal sender As Object, ByVal e As EventArgs)
            ' Fires at the beginning of each request
            Dim url As String = Request.ApplicationPath
            If url.Trim.Equals("/") Then
                Application("APPLICATION_PATH") = ""
            Else
                Application("APPLICATION_PATH") = url
            End If
        End Sub

        Sub Application_AuthenticateRequest(ByVal sender As Object, ByVal e As EventArgs)
            ' Fires upon attempting to authenticate the use
        End Sub
        Sub Application_Error(ByVal sender As Object, ByVal e As EventArgs)
            ' Fires when an error occurs
            'Dim excUnhandled As Exception = Server.GetLastError
            'Dim exclast As Exception = excUnhandled.InnerException
            'Dim ErrMessage As String = "URL: http://localhost/" & Request.Path & ControlChars.CrLf & _
            '                            "MESSAGE: " & exclast.Message & ControlChars.CrLf & _
            '                            "STACK TRACE: :" & exclast.StackTrace

            '' If necessary create the event log
            ''Dim LogName As String = "Chrysler Hi Rise ASRS"
            ''If (Not Diagnostics.EventLog.SourceExists(LogName)) Then
            ''    Diagnostics.EventLog.CreateEventSource(LogName, LogName)
            ''End If

            ''Insert the details into the log
            'Dim log As New Diagnostics.EventLog
            'log.Source = PROEJCT_SOURCE
            'log.WriteEntry(ErrMessage, Diagnostics.EventLogEntryType.Error)
        End Sub
        Sub Session_End(ByVal sender As Object, ByVal e As EventArgs)
            ' Fires when the session ends
            Dim str As String = Session("UserStatusID")
            If Not Session("UserStatusID") Is Nothing Then
                Update(Session("UserStatusID"))
            End If
            Session.Clear()
            Session.Abandon()
            Session.RemoveAll()

            Server.Transfer("~/logout.aspx")
        End Sub
        Public Function Update(ByVal sessionid As String) As Integer
            Dim sqlParams(2) As SqlParameter
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@sessionid", sessionid)
            sqlParams(1) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "ebass..SP_UpdateUserStatus", sqlParams)
            RetValue = sqlParams(1).Value
            sqlParams = Nothing
            Return RetValue
        End Function 'Save
    End Class
End Namespace
