Partial Class ErrMessage
    Inherits System.Web.UI.Page
    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'Put user code to initialize the page here
        'Dim excUnhandled As Exception = Server.GetLastError
        'Dim exclast As Exception = excUnhandled.InnerException
        'Dim ErrMessage As String = "URL: http://localhost/" & Request.Path & ControlChars.CrLf & _
        '                            "MESSAGE: " & exclast.Message & ControlChars.CrLf & _
        '                            "STACK TRACE: :" & exclast.StackTrace

        '' If necessary create the event log
        'Dim LogName As String = "Chrysler Hi Rise ASRS"
        'If (Not Diagnostics.EventLog.SourceExists(LogName)) Then
        '    Diagnostics.EventLog.CreateEventSource(LogName, LogName)
        'End If

        ''Insert the details into the log
        'Dim log As New Diagnostics.EventLog()
        'log.Source = LogName
        'log.WriteEntry(ErrMessage, Diagnostics.EventLogEntryType.Error)
    End Sub

End Class
