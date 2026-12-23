Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Data
Imports System.Data.SqlClient
Partial Class REPORTS_BNAReport_CDMDetailsnew
    Inherits System.Web.UI.Page
    Dim con As New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("connectionString").ConnectionString)
    Dim con1 As New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("connectionStringcdm").ConnectionString)
    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        Me.lblheader.Text = "<table cellspacing=0 cellpadding=0 border=0 width=100%>" & _
                                 "<tr> " & _
                                  "<td valign=top><img src=" & Application("APPLICATION_PATH") & "/images/logo.gif border=0 ></td>" & _
                                  "<td width=100%>" & _
                                   "<table cellspacing=0 cellpadding=0 border=0 width=100%>" & _
                                    "<tr>" & _
                                     "<td width=100% align=center>" & _
                                            "<font size=5 color=#ffffff face=Impact> Brinks </font>" & _
                                            "<font size=5 color=#ffffff face=impact>" & _
                                              "<i>e</i>" & _
                                            "</font>" & _
                                            "<font size=5 color=#ffffff face=Impact>CDP</font>&nbsp;" & _
                                            "<font size=3 color=#ffffff face=Impact>v</font>&nbsp;" & _
                                            "<font size=5 color=#ffffff face=Impact>" & ConfigurationManager.AppSettings("version") & "</font>&nbsp;" & _
                                            "<font size=5 color=#ffffff face=Impact>" & ConfigurationManager.AppSettings("servername1") & " Server</font>" & _
                                          "</td>" & _
                                    "</tr>" & _
                                    "<tr>" & _
                                     "<td width=100% valign=bottom>" & _
                                      "<table cellspacing=2 cellpadding=1 border=0 width=100%>" & _
                                       "<tr>" & _
                                        "<td width=85%>&nbsp;</td>" & _
                                        "<td><a href=# title=Help>Help</a></td>" & _
                                        "<td><a href=# title=Contact>Contact</a></td>" & _
                                       "</tr>" & _
                                      "</table>" & _
                                     "</td>" & _
                                    "</tr>" & _
                                   "</table>" & _
                                  "</td>" & _
                                 "</tr>" & _
                                "</table>"
        Try

            If Not Page.IsPostBack Then
                'reportdemo()
                bindbranch()
                txtfromdate.Text = DateTime.Now.ToString("yyyy-MM-dd")
                txttodate.Text = DateTime.Now.ToString("yyyy-MM-dd")
            End If

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Sub bindbranch()
        'Dim dt As New DataTable
        'con.Open()
        'Using cmd = con.CreateCommand()
        '    cmd.CommandType = CommandType.StoredProcedure
        '    cmd.CommandText = "sp_getbranchname"
        '    'cmd.Parameters.AddWithValue("@MyInputParam", 123)
        '    Using da As New SqlDataAdapter(cmd)
        '        da.Fill(dt)
        '    End Using
        'End Using


        'Dim str As String = "select branchid,branchname from V_Branch where  branchid  in(" & Session("branchids") & ") Order by branchname"
        'Dim cmd As SqlCommand

        'ddlbranch.DataSource = dt
        'ddlbranch.DataTextField = "branchname"
        'ddlbranch.DataValueField = "branchid"
        'ddlbranch.DataBind()
        'con.Close()
        'ddlbranch.Items.Insert(0, New ListItem("Select", String.Empty))

        'Dim constr As New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("connectionString").ConnectionString)

        Using con As New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("connectionString").ConnectionString)
            Using cmd As New SqlCommand("select branchid,branchname from V_Branch where  branchid  in(" & Session("branchids") & ") Order by branchname")
                cmd.CommandType = CommandType.Text
                cmd.Connection = con
                con.Open()
                ddlbranch.DataSource = cmd.ExecuteReader()
                ddlbranch.DataTextField = "branchname"
                ddlbranch.DataValueField = "branchid"
                ddlbranch.DataBind()
                con.Close()
            End Using
        End Using
        ddlbranch.Items.Insert(0, New ListItem("Select", String.Empty))
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As System.EventArgs) Handles btnSearch.Click
        If ddlbranch.SelectedValue = "" Then
            Labelbr.Text = "please select Branch"
        Else
	Labelbr.Text=""
	reportdemo()
            
        End If
    End Sub
    Private Sub reportdemo()

        Try
            Dim dt As New DataTable
            con1.Open()
            Using cmd = con1.CreateCommand()
                cmd.CommandType = CommandType.StoredProcedure
                cmd.CommandText = "SP_PickupDepositescreen"
                cmd.Parameters.AddWithValue("@safe", txtsafe.Text)
                cmd.Parameters.AddWithValue("@fromdatetime", txtfromdate.Text)
                cmd.Parameters.AddWithValue("@Todatetime", txttodate.Text)
                cmd.Parameters.AddWithValue("@fromdate", txtfromtime.Text)
                cmd.Parameters.AddWithValue("@totime", txttotime.Text)
                cmd.Parameters.AddWithValue("@transid", txtactivityby.Text)
                cmd.Parameters.AddWithValue("@branchid", ddlbranch.SelectedValue)
                cmd.Parameters.AddWithValue("@userid", txtdepositedby.Text)
                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
            customerBreakupGrid.DataSource = dt
            customerBreakupGrid.DataBind()
            con1.Close()


        Finally
            'objcommon.Dispose()
        End Try
    End Sub

    Protected Sub customerBreakupGrid_PageIndexChanging(sender As Object, e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles customerBreakupGrid.PageIndexChanging
        customerBreakupGrid.PageIndex = e.NewPageIndex
        reportdemo()
    End Sub

End Class
