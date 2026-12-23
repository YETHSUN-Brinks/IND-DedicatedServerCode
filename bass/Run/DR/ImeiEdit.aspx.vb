Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS.BrinksArya.DataConnectionlayer
Imports Infragistics.Web.SampleBrowser.Core.Framework.Data.Models.AdventureWorks
Imports Microsoft.ReportingServices.ReportProcessing.ProcessingAbortedException

Namespace BASS
    Partial Class Run_DR_ImeiEdit
        Inherits System.Web.UI.Page



        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
            If Not Page.IsPostBack Then
                Dim dailyrunid As String = Request.QueryString("DailyRunid")
                Dim id As Integer = Request.QueryString("isIMEINoChanged")
                Dim userid = Session("UserId")
                If Not String.IsNullOrEmpty(dailyrunid) Then

                    bindvalues(dailyrunid)
                    Dim Branchid = lblbranchid.ID
                    bindEmp(Branchid)
                    bindBranch(userid)
                    bindReason()
                    ddlBranch.SelectedValue = lblbranchid.ID

                    BindDataToTable(dailyrunid)


                End If
            End If
        End Sub


        Public Sub bindvalues(ByVal dailyrunid As String)
            Dim sdr As SqlDataReader
            Dim constring As String = ConfigurationManager.ConnectionStrings("ConnectionString").ConnectionString
            Using con As SqlConnection = New SqlConnection(constring)
                Using cmd As SqlCommand = New SqlCommand("uspGetRouteDetail_IMEI", con)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@dailyrunid", dailyrunid)

                    con.Open()
                    sdr = cmd.ExecuteReader()
                    While sdr.Read
                        If sdr.HasRows = True Then
                            Me.lblbranchname.Text = sdr("branchname")
                            Me.lblcustodian.Text = sdr("atmofficer1")
                            Me.lblbranchid.ID = sdr("branchid")
                            Me.lblrundate.Text = sdr("rundate")
                            Me.lblrno.Text = sdr("routeno")
                        End If
                    End While
                    con.Close()


                End Using
                con.Close()
                con.Dispose()
            End Using


        End Sub

        Public Sub bindBranch(ByVal userId As Integer)
            Dim constring As String = ConfigurationManager.ConnectionStrings("ConnectionString").ConnectionString
            Using con As SqlConnection = New SqlConnection(constring)
                Using cmd As SqlCommand = New SqlCommand("uspGetBranch_IMEI", con)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@userid", userId)
                    con.Open()

                    Using sdr As SqlDataReader = cmd.ExecuteReader()
                        If sdr.HasRows Then
                            ddlBranch.Items.Clear()
                            While sdr.Read()
                                Dim listItem As New ListItem()
                                listItem.Text = sdr("branchname").ToString()
                                listItem.Value = sdr("branchid").ToString()
                                ddlBranch.Items.Add(listItem)
                            End While
                        Else
                            ddlBranch.Items.Clear()
                            ddlBranch.Items.Add(New ListItem("-- No Data found --", "0"))
                        End If
                    End Using
                End Using
                con.Close()
                con.Dispose()
            End Using
        End Sub


        Public Sub bindEmp(ByVal branchid As Integer)
            Dim constring As String = ConfigurationManager.ConnectionStrings("ConnectionString").ConnectionString
            Using con As SqlConnection = New SqlConnection(constring)
                Using cmd As SqlCommand = New SqlCommand("uspGetIMEIRegisteredEmployee_IMEI", con)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@branchid", branchid)
                    con.Open()

                    Using sdr As SqlDataReader = cmd.ExecuteReader()
                        If sdr.HasRows Then
                            ddlEmployee.Items.Clear()
                            ddlEmployee.Items.Add(New ListItem("--Select--", "0"))
                            While sdr.Read()
                                Dim listItem As New ListItem()
                                listItem.Text = sdr("employeename").ToString()
                                listItem.Value = sdr("deviceid").ToString()
                                ddlEmployee.Items.Add(listItem)
                            End While

                        Else
                            ddlEmployee.Items.Clear()
                            ddlEmployee.Items.Add(New ListItem("-- No Data found --", "0"))
                        End If
                    End Using
                End Using
                con.Close()
                con.Dispose()
            End Using
        End Sub


        Public Sub bindReason()
            Dim constring As String = ConfigurationManager.ConnectionStrings("ConnectionString").ConnectionString
            Using con As SqlConnection = New SqlConnection(constring)
                Using cmd As SqlCommand = New SqlCommand("uspGetReason_IMEI", con)
                    cmd.CommandType = CommandType.StoredProcedure
                    con.Open()
                    Dim sdr As SqlDataReader = cmd.ExecuteReader()
                    If sdr.HasRows Then
                        ddlreason.Items.Clear()
                        While sdr.Read()
                            Dim listItem As New ListItem()
                            listItem.Text = sdr("Reason").ToString()
                            listItem.Value = sdr("ReasonID").ToString()
                            ddlreason.Items.Add(listItem)
                        End While
                    Else
                        ddlreason.Items.Clear()
                        ddlreason.Items.Add(New ListItem("-- No Data found --", "0"))
                    End If
                    sdr.Close()
                End Using
                con.Close()
                con.Dispose()
            End Using

        End Sub

        Protected Sub btnAdd_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAdd.Click

            Dim branch As String = ddlBranch.SelectedValue
            Dim employee As String = ddlEmployee.SelectedValue
            Dim reason As String = ddlreason.SelectedValue
            Dim remark As String = txtRemarks.Text.Trim()

            If branch = "0" OrElse employee = "0" OrElse reason = "0" OrElse String.IsNullOrEmpty(remark) Then
                Dim alertScript As String = "alert('Please select all provided Feilds and remarks.');"
                ClientScript.RegisterStartupScript(Me.GetType(), "alert", alertScript, True)
                Return
            End If

            Dim branchid As Integer = Convert.ToInt32(Session("branchid"))
            Dim dailyrunid As String = Request.QueryString("DailyRunid")
            Dim deviceid As Integer = Convert.ToInt32(ddlEmployee.SelectedValue)
            Dim employeename As String = ddlEmployee.SelectedItem.Text
            Dim reasonid As Integer = Convert.ToInt32(ddlreason.SelectedValue)
            Dim remarks As String = txtRemarks.Text
            Dim addedby As Integer = Convert.ToInt32(Session("UserId"))
            Dim retStatus As Integer = 0
            Dim retMessage As String = ""
            Dim constring As String = ConfigurationManager.ConnectionStrings("ConnectionString").ConnectionString
            Using con As SqlConnection = New SqlConnection(constring)
                Using cmd As SqlCommand = New SqlCommand("uspInsertRouteIMEIConfiguration_IMEI", con)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@dailyrunid", dailyrunid)
                    cmd.Parameters.AddWithValue("@branchid", branchid)
                    cmd.Parameters.AddWithValue("@deviceid", deviceid)
                    cmd.Parameters.AddWithValue("@employeename", employeename)
                    cmd.Parameters.AddWithValue("@reasonid", reasonid)
                    cmd.Parameters.AddWithValue("@remarks", remarks)
                    cmd.Parameters.AddWithValue("@addedby", addedby)
                    cmd.Parameters.Add("@retStatus", SqlDbType.Int).Direction = ParameterDirection.Output
                    cmd.Parameters.Add("@retMessage", SqlDbType.VarChar, 1000).Direction = ParameterDirection.Output

                    con.Open()
                    cmd.ExecuteNonQuery()

                    retStatus = Convert.ToInt32(cmd.Parameters("@retStatus").Value)
                    retMessage = cmd.Parameters("@retMessage").Value.ToString()
                End Using
                con.Close()
                con.Dispose()
            End Using
            If retStatus = 1 Then
                Dim successMessage As String = "alert('" & retMessage & "');"
                ClientScript.RegisterStartupScript(Me.GetType(), "SuccessMessage", successMessage, True)
            Else
                Dim errorMessage As String = "alert('Error: " & retMessage & "');"
                ClientScript.RegisterStartupScript(Me.GetType(), "ErrorMessage", errorMessage, True)
            End If
            BindDataToTable(dailyrunid)

        End Sub
        Protected Sub BindDataToTable(ByVal dailyrunid As String)

            Dim id As Integer = Request.QueryString("isIMEINoChanged")

            If Session("ROUTEIMEI") = "1" AndAlso Session("IsApproveAllowed") = 1 Then
                If id = 1 Then
                    btnAdd.Visible = False
                    ddlBranch.Enabled = False
                    ddlEmployee.Enabled = False
                    ddlreason.Enabled = False
                    txtRemarks.Enabled = False

                    Dim conn As String = ConfigurationManager.ConnectionStrings("ConnectionString").ConnectionString

                    Using con As SqlConnection = New SqlConnection(conn)
                        Using command As New SqlCommand("uspGetRouteIMEIConfigurationData_IMEI", con)
                            command.CommandType = CommandType.StoredProcedure
                            command.Parameters.AddWithValue("@dailyrunid", dailyrunid)
                            con.Open()
                            Dim adapter As New SqlDataAdapter(command)
                            Dim dataTable As New DataTable()
                            adapter.Fill(dataTable)

                            If dataTable.Rows.Count > 0 Then

                                ddlBranch.SelectedValue = dataTable.Rows(0)("branchid").ToString()
                                ddlEmployee.SelectedValue = dataTable.Rows(0)("deviceid").ToString()
                                ddlreason.SelectedValue = dataTable.Rows(0)("reasdonid").ToString()
                                txtRemarks.Text = dataTable.Rows(0)("rejectedreason").ToString()
                                ImeiId.Value = dataTable.Rows(0)("id").ToString
                            End If
                            dataTable.Columns.Add("SrNo", GetType(Integer))
                            For i As Integer = 0 To dataTable.Rows.Count - 1
                                dataTable.Rows(i)("SrNo") = i + 1
                            Next
                            Imeitbl.DataSource = dataTable
                            Imeitbl.DataBind()
                            Dim status As String = dataTable.Rows(0)("status").ToString()
                            If status = "Request Approved" OrElse status = "Request Rejected" Then
                                btnApprove.Visible = False
                                btnReject.Visible = False
                                txtRemarks2.Visible = False
                                lblremarks2.Visible = False
                            End If
                            Return
                        End Using
                    End Using
                End If

            End If

            If Session("ROUTEIMEI") = "1" And Session("IsApproveAllowed") = 0 Then
                btnApprove.Visible = False
                btnReject.Visible = False
                txtRemarks2.Visible = False
                lblremarks2.Visible = False
            End If

            Dim constring As String = ConfigurationManager.ConnectionStrings("ConnectionString").ConnectionString

            Using con As SqlConnection = New SqlConnection(constring)
                Using command As New SqlCommand("uspGetRouteIMEIConfigurationData_IMEI", con)
                    command.CommandType = CommandType.StoredProcedure
                    command.Parameters.AddWithValue("@dailyrunid", dailyrunid)
                    con.Open()
                    Dim adapter As New SqlDataAdapter(command)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)
                    dataTable.Columns.Add("SrNo", GetType(Integer))
                    For i As Integer = 0 To dataTable.Rows.Count - 1
                        dataTable.Rows(i)("SrNo") = i + 1
                    Next
                    Imeitbl.DataSource = dataTable
                    Imeitbl.DataBind()

                End Using
                con.Close()
                con.Dispose()
            End Using
        End Sub

        Protected Sub ddlBranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ddlBranch.SelectedIndexChanged
            Dim selectedBranchId As Integer = ddlBranch.SelectedValue
            bindEmp(selectedBranchId)
        End Sub

        Protected Sub btnApprove_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnApprove.Click

            Dim dailyrunid As String = Request.QueryString("DailyRunid")
            Dim id As Integer = ImeiId.Value
            Dim approveby As Integer = Convert.ToInt32(Session("UserId"))
            Dim status As String = "Request Approved"
            Dim remarks As String = txtRemarks2.Text

            Dim connectionString As String = ConfigurationManager.ConnectionStrings("ConnectionString").ConnectionString

            Using connection As SqlConnection = New SqlConnection(connectionString)
                Dim command As New SqlCommand("uspApproveRejectRouteIMEIConfiguration_IMEI", connection)
                command.CommandType = CommandType.StoredProcedure

                command.Parameters.AddWithValue("@Id", id)
                command.Parameters.AddWithValue("@status", status)
                command.Parameters.AddWithValue("@remarks", remarks)
                command.Parameters.AddWithValue("@approveby", approveby)
                command.Parameters.AddWithValue("@dailyrunid", dailyrunid)

                Dim retStatusParam As SqlParameter = New SqlParameter("@retStatus", SqlDbType.Int)
                retStatusParam.Direction = ParameterDirection.Output
                command.Parameters.Add(retStatusParam)

                Dim retMessageParam As SqlParameter = New SqlParameter("@retMessage", SqlDbType.VarChar, 1000)
                retMessageParam.Direction = ParameterDirection.Output
                command.Parameters.Add(retMessageParam)

                connection.Open()
                command.ExecuteNonQuery()

                Dim retStatus As Integer = Convert.ToInt32(retStatusParam.Value)
                Dim retMessage As String = retMessageParam.Value.ToString()

                connection.Close()
                connection.Dispose()

                If retStatus = 1 Then
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alert", "alert('" & retMessage & "'); window.close();", True)
                Else
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alert", "alert('Error: " & retMessage & "'); window.close();", True)
                End If


            End Using

        End Sub


        Protected Sub btnReject_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnReject.Click

            Dim dailyrunid As String = Request.QueryString("DailyRunid")
            Dim remarks As String = txtRemarks2.Text
            If String.IsNullOrWhiteSpace(remarks) Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Error", "alert('Please provide remarks for rejection.');", True)
                Return
            End If

            Dim id As Integer = ImeiId.Value
            Dim approveby As Integer = Convert.ToInt32(Session("UserId"))
            Dim status As String = "Request Rejected"
            Dim connectionString As String = ConfigurationManager.ConnectionStrings("ConnectionString").ConnectionString

            Using connection As SqlConnection = New SqlConnection(connectionString)
                Dim command As New SqlCommand("uspApproveRejectRouteIMEIConfiguration_IMEI", connection)
                command.CommandType = CommandType.StoredProcedure

                command.Parameters.AddWithValue("@Id", id)
                command.Parameters.AddWithValue("@status", status)
                command.Parameters.AddWithValue("@remarks", remarks)
                command.Parameters.AddWithValue("@approveby", approveby)
                command.Parameters.AddWithValue("@dailyrunid", dailyrunid)

                Dim retStatusParam As SqlParameter = New SqlParameter("@retStatus", SqlDbType.Int)
                retStatusParam.Direction = ParameterDirection.Output
                command.Parameters.Add(retStatusParam)

                Dim retMessageParam As SqlParameter = New SqlParameter("@retMessage", SqlDbType.VarChar, 1000)
                retMessageParam.Direction = ParameterDirection.Output
                command.Parameters.Add(retMessageParam)

                connection.Open()
                command.ExecuteNonQuery()

                Dim retStatus As Integer = Convert.ToInt32(retStatusParam.Value)
                Dim retMessage As String = retMessageParam.Value.ToString()

                connection.Close()
                connection.Dispose()

                If retStatus = 1 Then
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alert", "alert('" & retMessage & "'); window.close();", True)
                Else
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alert", "alert('Error: " & retMessage & "');  window.close();", True)
                End If


            End Using

        End Sub








    End Class
End Namespace
