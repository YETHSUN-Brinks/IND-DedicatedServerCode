Imports Microsoft.VisualBasic
Imports Microsoft.Reporting.WebForms

Public Class ReportServerNetworkCredentials
    Implements IReportServerCredentials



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
           
            Dim userName As String = ConfigurationManager.AppSettings("administrator")
            Dim domainName As String = ConfigurationManager.AppSettings("domainname")
            Dim password As String = ConfigurationManager.AppSettings("AdministratorPass")

            Return New System.Net.NetworkCredential(userName, password, domainName)
        End Get
    End Property
End Class
