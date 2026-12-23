Imports System.Data.SqlClient
Partial Class STOPS_Addednewfield
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            Dim cdpid As String = Request.QueryString("id")
            Call Addedfield(cdpid)
            lbltitle.Text = "Add DFS Details"
            lblcdpid.Value = cdpid
        End If
    End Sub
    Private Sub Addedfield(ByVal hdncdpid As String)
        Dim constr As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
        Dim con As New SqlConnection(constr)
        Dim command As SqlCommand = New SqlCommand("select isnull(shiftno,'')shiftno,isnull(posno,'')posno,isnull(casherno,'')casherno,depslipno,branchname,stopname,cast(pickupdate as date)pickupdate,stopdesc from T_cdpstopentry inner join T_Stop ON dbo.T_CdpStopEntry.stopid = dbo.T_Stop.stopid INNER JOIN V_Branch ON dbo.T_Stop.branchid = dbo.V_Branch.branchid where cdpid=" & hdncdpid & " ", con)
        Dim da As SqlDataAdapter = New SqlDataAdapter(command)
        Dim dt As DataTable = New DataTable()
        da.Fill(dt)
        If dt.Rows.Count > 0 Then
            txtshiftno.Text = dt.Rows(0)("shiftno").ToString()
            txtposno.Text = dt.Rows(0)("posno").ToString()
            txtcashno.Text = dt.Rows(0)("casherno").ToString()
            lblpickdate.Text = Convert.ToDateTime(dt.Rows(0)("pickupdate")).ToString("dd/MM/yyyy")
            lbldeps.Text = dt.Rows(0)("depslipno").ToString()
            lbltextbranch.Text = dt.Rows(0)("branchname").ToString()
            lbltextstopnm.Text = dt.Rows(0)("stopname").ToString()
            lbltxtstopdesc.Text = dt.Rows(0)("stopdesc").ToString()
        End If
    End Sub
    Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
        Dim psono As String
        Dim casherno As String
        Dim shiftno As String
        Dim i As Integer
        Dim constr As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
        Dim con As New SqlConnection(constr)
        Dim ds1 As DataTable = findsimilardata(txtposno.Text, txtcashno.Text, txtshiftno.Text, lblcdpid.Value)
        If ds1.Rows.Count > 0 Then
            If ds1.Rows(0)("count1").ToString() = "0" Then
                con.Open()
                Dim command As SqlCommand = New SqlCommand("update T_cdpstopentry set posno='" + txtposno.Text + "',casherno='" + txtcashno.Text + "' ,shiftno='" + txtshiftno.Text + "' where cdpid=" & lblcdpid.Value & " ", con)
                i = command.ExecuteNonQuery()
                con.Close()
                If (i > 0) Then
                    lblmessage.Text = "Record updated succesfully"
                End If
            Else
                lblmessage.Text = "Record Already Exit"
            End If
           
        End If

        ' Dim con As String = New SqlConnection(constr)

        'Using (sqlCon)

        'Dim sqlComm As New SqlCommand()

        'sqlComm.Connection = con
        'sqlComm.CommandText = "sp_insertposshiftno"
        'sqlComm.CommandType = CommandType.StoredProcedure
        'sqlComm.Parameters.AddWithValue("@cdpid", lblcdpid.Value.ToString().Replace("''", ""))
        'sqlComm.Parameters.AddWithValue("@shiftno", Integer.Parse(txtshiftno.Text))
        'sqlComm.Parameters.AddWithValue("@posno", txtposno.Text)
        'sqlComm.Parameters.AddWithValue("@casherno", txtcashno.Text)
        'con.Open()
        'i = sqlComm.ExecuteScalar()
        'If i >= 0 Then
        '    lblmessage.Text = "Record updated succesfully"
        'Else
        '    lblmessage.Text = "Record Already Exit."
        'End If
        'con.Close()
    End Sub

    Private Function findsimilardata(ByVal pos1 As String, ByVal cash As String, ByVal shift As String, ByVal cp As String) As DataTable
        Dim constr As String = ConfigurationManager.ConnectionStrings("connectionString").ConnectionString
        Dim con As New SqlConnection(constr)
        con.Open()
        Dim command As SqlCommand = New SqlCommand("select count(1) as count1 from  T_cdpstopentry where posno='" + pos1 + "' and casherno='" + cash + "' and shiftno='" + shift + "' and cdpid=" + cp + "", con)
        Dim adp As SqlDataAdapter = New SqlDataAdapter(command)
        Dim dt As DataTable = New DataTable
        adp.Fill(dt)
        con.Close()
        Return dt

    End Function


End Class
