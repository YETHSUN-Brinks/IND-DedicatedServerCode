
Partial Class management_cit_ClientCode_editClientCode
    Inherits System.Web.UI.Page

    Private strClientCodes As String = ""

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            BindBillingCust()
            txtmodifiedon.Text = DateTime.Now()
        End If
    End Sub

    Private Sub ClearScreen()
        ddlBilltocustomer.SelectedIndex = 0
        ddlBilltocustomer_SelectedIndexChanged(Nothing, Nothing)
    End Sub

    Private Sub BindBillingCust()
        Dim objbillingcust As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
        objbillingcust.OrderBy = " Order by billtocustomer"
        ddlBilltocustomer.DataSource = objbillingcust.GetCitCustomer(True)
        ddlBilltocustomer.DataBind()
        objbillingcust.Dispose()
        ddlCustomer.Items.Insert(0, New ListItem("--Select--", "0"))
    End Sub

    Private Sub BindCustomer(ByVal billtocustomerid As Integer)
        Dim objcust As New BASS.BrinksArya.BusinessLogicLayer.BillToCustDt
        objcust.OrderBy = " Order by ServiceCustomer"
        objcust.WhereClause = " where billtocustomerid = " & billtocustomerid

        ddlCustomer.DataSource = objcust.GetBillToCustomerDt()
        ddlCustomer.DataTextField = "ServiceCustomer"
        ddlCustomer.DataValueField = "servicecustomerid"
        ddlCustomer.DataBind()
        'objcust.Dispose()

        If ddlCustomer.Items.Contains(item:=Items("--select--")) = False Then
            ddlCustomer.Items.Insert(0, New ListItem("--Select--", "0"))
        End If
    End Sub

    Private Sub SubmitValues()
        Dim objClientCode As New ClientCode
        objClientCode.BillToCustomerID = ddlBilltocustomer.SelectedValue
        objClientCode.CustomerID = ddlCustomer.SelectedValue
        objClientCode.AddedBy = Session("userid")
        If ViewState("strClientCodes") IsNot Nothing Then
            strClientCodes = ViewState("strClientCodes")
        End If

        objClientCode.ClientCode = strClientCodes

        If objClientCode.UpdateClientCode() Then
            lblmessage.Text = "Record successfully saved."
            lblmessage.ForeColor = Color.Green
        Else
            lblmessage.Text = "Problem occured, Please contact administrator."
            lblmessage.ForeColor = Color.Red
        End If

        'ClearScreen()
    End Sub

    Private Sub GetClientCodes()
        Dim objClientCode As New ClientCode
        objClientCode.BillToCustomerID = ddlBilltocustomer.SelectedValue
        objClientCode.CustomerID = ddlCustomer.SelectedValue

        Dim dt As DataTable = objClientCode.GetClientCodes().Tables(0)

        lstcustomerid.DataSource = dt
        lstcustomerid.DataTextField = "ClientCode"
        lstcustomerid.DataValueField = "ClientCodeID"
        lstcustomerid.DataBind()

        Dim arrList As New ArrayList


        For Each dr As DataRow In dt.Rows
            'Dim line As String = "SERVER1.DOMAIN.COM Running"
            'Dim separators() As String = {","}
            'Dim result() As String
            'result = strClientCodes.Split(separators, StringSplitOptions.RemoveEmptyEntries)

            'result.ToList().IndexOf(dr("ClientCode"))

            'strClientCodes = strClientCodes & "," & dr("ClientCode")

            Dim idx As Integer = arrList.IndexOf(dr("ClientCode"))

            If idx = -1 Then

                arrList.Add(dr("ClientCode"))
                strClientCodes = strClientCodes & "," & dr("ClientCode")

            End If


            'If strClientCodes.Contains(dr("ClientCode")) = False Then
            '    strClientCodes = strClientCodes & "," & dr("ClientCode")
            'End If
        Next

        ViewState("strClientCodes") = strClientCodes

    End Sub

    Protected Sub ddlBilltocustomer_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlBilltocustomer.SelectedIndexChanged
        If ddlBilltocustomer.SelectedIndex > 0 Then
            BindCustomer(ddlBilltocustomer.SelectedValue)
        End If
    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As System.EventArgs) Handles btnSubmit.Click
        SubmitValues()
    End Sub

    Protected Sub btnAddClientCode_Click(sender As Object, e As System.EventArgs) Handles btnAddClientCode.Click
        If ViewState("strClientCodes") IsNot Nothing Then
            strClientCodes = ViewState("strClientCodes")
        End If

        If txtICashID.Text = "" Then
            If strClientCodes.Split(",").Contains(txtClientCode.Text) = False Then
                strClientCodes = strClientCodes & "," & txtClientCode.Text
                'lstcustomerid.Items.Add(txtClientCode.Text)
                lstcustomerid.Items.Insert(0, txtClientCode.Text)
            End If
        Else
            If strClientCodes.Contains(txtClientCode.Text + " -- " + txtICashID.Text) = False Then
                strClientCodes = strClientCodes & "," & txtClientCode.Text + " -- " + txtICashID.Text
                'lstcustomerid.Items.Add(txtClientCode.Text + " -- " + txtICashID.Text)
                lstcustomerid.Items.Insert(0, txtClientCode.Text + " -- " + txtICashID.Text)
            End If
        End If

        ViewState("strClientCodes") = strClientCodes

        txtClientCode.Text = ""
		txtICashID.text = ""

        txtClientCode.Focus()
    End Sub

    Protected Sub btnRemoveClientCode_Click(sender As Object, e As System.EventArgs) Handles btnRemoveClientCode.Click
        If ViewState("strClientCodes") IsNot Nothing Then
            strClientCodes = ViewState("strClientCodes")
        End If



        Dim objClientCode As New ClientCode
        Dim dt As DataSet

        objClientCode.ClientCode =  lstcustomerid.SelectedItem.Text.ToUpper()

        dt = objClientCode.IsClientCodeUsed()

        If dt.Tables(0).Rows.Count = 0 Then




        If strClientCodes.Contains("," & lstcustomerid.SelectedItem.Text) = True Then
            strClientCodes = strClientCodes.Replace("," & lstcustomerid.SelectedItem.Text, "")
        ElseIf strClientCodes.Contains(lstcustomerid.SelectedItem.Text) = True And lstcustomerid.SelectedItem.Text.Length > 0 Then
            strClientCodes = strClientCodes.Replace(lstcustomerid.SelectedItem.Text, "")
        End If

        If lstcustomerid.SelectedItem IsNot Nothing Then
            lstcustomerid.Items.RemoveAt(lstcustomerid.SelectedIndex)
        End If


  Else

            Dim sb As StringBuilder = New StringBuilder()

            For index = 0 To dt.Tables(0).Rows.Count - 1

                If Convert.ToString(sb) = "" Then
                    sb.Append(dt.Tables(0).Rows(index)(1).ToString())

                Else
                    sb.Append("," & dt.Tables(0).Rows(index)(1).ToString())
                End If

            Next
            '  ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMessage", "alert('Clinetcode " & lstcustomerid.SelectedItem.Text & " is  assigned to below stops, so you cannot remove this Clientcode.\nStopname : " & sb.ToString() & "');", True)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMessage", "alert(' You cannot remove this Clinetcode because  this clientcode is assigned to below stops.\nStopname : " & sb.ToString() & "');", True)
            ' ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMessage", "alert('Clinetcode '" + lstcustomerid.SelectedItem.Text + "' Is already assigned to Below stop, so you cannot delete this Clientcode');", True)

        End If



        ViewState("strClientCodes") = strClientCodes

        txtClientCode.Focus()
    End Sub

    Protected Sub btnClose_Click(sender As Object, e As System.EventArgs) Handles btnClose.Click
        Response.Redirect("~/default.aspx")
    End Sub

    Protected Sub ddlCustomer_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlCustomer.SelectedIndexChanged
        GetClientCodes()
    End Sub
End Class
