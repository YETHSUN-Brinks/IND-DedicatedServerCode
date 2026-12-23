Imports BASS
Partial Class UserControls_AtmInRouteSheet
    Inherits System.Web.UI.UserControl
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        '
    End Sub
    Public Sub BindAtmInRS(ByVal atmid As String, ByVal hd As String)
        Dim obj As New BASS.BrinksArya.BusinessLogicLayer.atmHandedOver
        obj.atmid = atmid
        obj.HandedOverDate = hd
        dgdetail.DataSource = obj.GetAtmInRS
        dgdetail.DataBind()
        obj.Dispose()
    End Sub
    Public Sub BindAtmInRSComp(ByVal atmid As String, ByVal hd As String)
        Dim obj As New BASS.BrinksArya.BusinessLogicLayer.atmHandedOver
        obj.atmid = atmid
        obj.HandedOverDate = hd
        dgdetail.DataSource = obj.GetAtmInRSComp
        dgdetail.DataBind()
        obj.Dispose()
    End Sub
    Public Sub BindAtmInRSComp(ByVal ds As DataSet)
        dgdetail.DataSource = ds
        dgdetail.DataBind()
    End Sub
    Public Function title(ByVal msg As String)
        lbltitle.Text = msg
    End Function
    Public Function GetDateTime(ByVal Date1 As DateTime) As String
        Return Format(Date1, "dd/MM/yyyy HH:mm")
    End Function

    Public Function GetDate(ByVal Date1 As DateTime) As String
        Return Format(Date1, "dd/MM/yyyy")
    End Function
    Public Function GetLock(ByVal lock As Boolean) As String
        If lock = True Then
            Return "Yes"
        Else
            Return "No"
        End If
    End Function
End Class
