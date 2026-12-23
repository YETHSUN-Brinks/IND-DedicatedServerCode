Imports System.Data.SqlClient

Partial Class STOPS_StopDisplayImages
    Inherits System.Web.UI.Page



    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If Not Page.IsPostBack Then

            Dim dailyrunstopid As Integer = Request.QueryString("stopid")
            Call Getimages(dailyrunstopid)

        End If
      

    End Sub


    Private Sub Getimages(ByVal hdndailyrunstopidid As Integer)
        Dim constr As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString

        Dim con As New SqlConnection(constr)

        Dim command As SqlCommand = New SqlCommand("select PhotoName,dailyrunstopid,remarks,capturedon,SyncDate,'http://'+T_PhotoStopATM.localip+'/'+T_PhotoStopATM.virtualdirectory+T_PhotoStopATM.virtualpath+T_PhotoStopATM.photoname photolocalurl, 'http://'+T_PhotoStopATM.staticip+'/'+T_PhotoStopATM.virtualdirectory+T_PhotoStopATM.virtualpath+T_PhotoStopATM.photoname photoliveurl    from T_PhotoStopATM where routetype='DSB' and dailyrunstopid=" & hdndailyrunstopidid & " ", con)

        Dim da As SqlDataAdapter = New SqlDataAdapter(command)

        Dim dt As DataTable = New DataTable()

        da.Fill(dt)

        dlImages.DataSource = dt

        dlImages.DataBind()
    End Sub

End Class
