Imports System.Data
Imports System.Data.OleDb
Namespace BASS.DAGenericDB
    Public Class DAGenericDBConn
        'Protected strConnect As String
        Public ReadOnly Property GetConnectionString() As String
            Get
                Return "Provider=SQLOLEDB;Data Source=kaushik;user id=sa;password=;Initial catalog=test"
            End Get
        End Property
        Public Function GetOleDBConnection() As OleDbConnection
            Dim OConnection As New OleDbConnection(GetConnectionString)
            Return OConnection
        End Function
        Public Sub CloseConnection(ByVal Conn As OleDbConnection)
            If Conn.State = ConnectionState.Open Then Conn.Close()
        End Sub
    End Class
End Namespace
