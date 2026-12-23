Imports Microsoft.VisualBasic
Imports Microsoft.Reporting.WebForms

Public Class ReportServerNetworkCredentials
    Implements IReportServerCredentials

    Private _status As Boolean
    Private _billtocust As String
    Private _reportname As String
    Dim _reportpath As String
    Public Sub New(ByVal billtocust As String)
        MyBase.New()
        _billtocust = billtocust

    End Sub
    Public Sub New()
        MyBase.New()
    End Sub
    Public Sub New(ByVal reportname As String, ByVal reportth As String)
        MyBase.New()
        _reportname = reportname
        _reportpath = reportth
    End Sub
    Public Property IsAdminServer() As Boolean
        Get
            If IsDBNull(_status) Then
                _status = False
            End If
            Return _status
        End Get
        Set(ByVal value As Boolean)
            _status = value
        End Set
    End Property


    Public Function GetFormsCredentials(ByRef authCookie As System.Net.Cookie, ByRef userName As String, ByRef password As String, ByRef authority As String) As Boolean Implements Microsoft.Reporting.WebForms.IReportServerCredentials.GetFormsCredentials
        authCookie = Nothing
        userName = Nothing
        password = Nothing
        authority = Nothing

        Return False
    End Function

    Public ReadOnly Property ImpersonationUser() As System.Security.Principal.WindowsIdentity Implements Microsoft.Reporting.WebForms.IReportServerCredentials.ImpersonationUser
        Get
            Return Nothing
        End Get
    End Property

    Public ReadOnly Property NetworkCredentials() As System.Net.ICredentials Implements Microsoft.Reporting.WebForms.IReportServerCredentials.NetworkCredentials
        Get
            Dim userName As String = ""
            Dim domainName As String = ""
            Dim password As String = ""
            If (_reportname = "FSSATMSBI") Then
                userName = "Administrator"
                domainName = "10.195.20.185"
                password = "passWORD!@#"
             ElseIf (_reportname = "FSSATMICICI") Then
                userName = "Administrator"
                domainName = "10.195.20.185"
                password = "passWORD!@#"

            'ElseIf (_reportname = "RPT_ATMConsumableConsumptionReport_Diebold") Then
              '  userName = "brinksserveradmin"
               ' domainName = "10.195.20.249"
                'password = "Admin@1"

            ElseIf (_billtocust = 145) Then
                userName = ConfigurationManager.AppSettings("SSRS1_UserName")
                domainName = ConfigurationManager.AppSettings("SSRS1_Domain")
                password = ConfigurationManager.AppSettings("SSRS1_Password")
                ' Return New System.Net.NetworkCredential(userName, password, domainName)

            ElseIf IsAdminServer = True Then

                userName = ConfigurationManager.AppSettings("SSRS1_UserName")
                domainName = ConfigurationManager.AppSettings("SSRS1_Domain")
                password = ConfigurationManager.AppSettings("SSRS1_Password")

                'Return New System.Net.NetworkCredential(userName, password, domainName)
            Else

                userName = ConfigurationManager.AppSettings("SSRS_UserName")
                domainName = ConfigurationManager.AppSettings("SSRS_Domain")
                password = ConfigurationManager.AppSettings("SSRS_Password")

            End If

            Return New System.Net.NetworkCredential(userName, password, domainName)
        End Get
    End Property

End Class
