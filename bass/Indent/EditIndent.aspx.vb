Imports System.Data.SqlClient
Imports BASS
Imports BASS.BrinksArya.BusinessLogicLayer
Imports System.Xml.Linq

Partial Class Indent_EditIndent
    Inherits System.Web.UI.Page
    Private ViewFlag As Boolean = True
    Shared IndentID As Integer

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ''Put user code to initialize the page here
        Dim RetVal As Integer
        Master.Page.Title = "Edit Indent Details"
        Try
            If Not Page.IsPostBack Then
                Dim BassMst As MPBASSMain = Me.Master
                lbltitle.Text = "You are editing Indent details."
                RetVal = BassMst.GetPermission("IndentMainList.aspx")
                'Page.MaintainScrollPositionOnPostBack = True
                Me.txtIndentDate.Focus()
                RegistercloseScript()
                GetValues()
                txtOrderNo.Attributes.Add("OnKeypress", ONLY_NUMBER)
                txt2000.Attributes.Add("OnKeypress", ONLY_NUMBER)
                txt1000.Attributes.Add("OnKeypress", ONLY_NUMBER)
                txt500.Attributes.Add("OnKeypress", ONLY_NUMBER)
                txt200.Attributes.Add("OnKeypress", ONLY_NUMBER)
                txt100.Attributes.Add("OnKeypress", ONLY_NUMBER)
                txt50.Attributes.Add("OnKeypress", ONLY_NUMBER)
                ViewFlag = True
            End If

        Catch ex As Exception
            Call TrapError(ex)
        Finally
            If ViewFlag = False Then Server.Transfer("../Blankpage.aspx")
        End Try

    End Sub


    Private Sub GetValues()
        Dim objIndent As New BASS.BrinksArya.BusinessLogicLayer.Indent
        Dim itm As New BASS.BrinksArya.BusinessLogicLayer.Collections.IndentCollection
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common


        Dim _WhereClause As String
        IndentID = Convert.ToInt32(Request.QueryString("id"))
        _WhereClause = " where ind.indentid=" & Request.QueryString("id")
        Dim dt1 As New DataTable("Indent")
        Try
            Dim con As New SqlConnection(Convert.ToString(ConfigurationManager.AppSettings("connectionString")))

            If con.State = ConnectionState.Closed Then
                con.Open()
            End If

            Dim cmd1 As New SqlCommand("SP_AtmIndentDetailX", con)
            cmd1.CommandType = CommandType.StoredProcedure
            cmd1.CommandTimeout = 999999

            cmd1.Parameters.Add("@WhereClause", SqlDbType.NVarChar)
            cmd1.Parameters("@WhereClause").Value = Convert.ToString(_WhereClause)
            Dim rdr = cmd1.ExecuteReader()

            Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.IndentCollection
            Dim fNextResult As Boolean = True

            Do Until Not fNextResult
                Do While rdr.Read

                    itmList.Add(New Indent(rdr("indentid"), rdr("customerid"), rdr("customername"), rdr("billtocustomerid"), rdr("billtocustomer"), rdr("branchid"), rdr("branchname"), rdr("custatmnumber"), rdr("indentdate"), rdr("replenishmentdate"), rdr("requestedamount"), rdr("2000"), rdr("1000"), rdr("500"), rdr("200"), rdr("100"), rdr("50"), rdr("orderno"), rdr("replenishmenttype")))
                Loop
                fNextResult = rdr.NextResult
            Loop
            itm = itmList
            IndentID = Convert.ToInt32(itm(0).indentid)
            lblAtmNumber.Text = itm(0).custatmnumber
            lblBillCust.Text = itm(0).billtocustomer
            lblServCust.Text = itm(0).customername
            lblbranch.Text = itm(0).branchname
            txtIndentDate.Text = objcommon.getBritishFormatDate(itm(0).indentDate)
            txtReplDate.Text = objcommon.getBritishFormatDate(itm(0).replenishMentDate)
            txtOrderNo.Text = itm(0).orderno
            txtAmount.Text = String.Format("{0:#0}", itm(0).requestedamount)
            txt2000.Text = String.Format("{0:#0}", itm(0).deno2000)
            txt1000.Text = String.Format("{0:#0}", itm(0).deno1000)
            txt500.Text = String.Format("{0:#0}", itm(0).Deno500)
            txt200.Text = String.Format("{0:#0}", itm(0).Deno200)
            txt100.Text = String.Format("{0:#0}", itm(0).Deno100)
            txt50.Text = String.Format("{0:#0}", itm(0).Deno50)
            txtReplenishmentType.Text = itm(0).replenishmenttype
            rdr.Close()
            rdr = Nothing
        Catch ex As Exception
            TrapError(ex)
        End Try

    End Sub

    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Server.Transfer("../ErrMessage.aspx")
        traperror.Dispose()
    End Sub
    Private Overloads Sub TrapError(ByVal ex As String)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        Session("Message") = traperror.TrapError(ex)
        Server.Transfer(ERROR_PAGE)
        traperror.Dispose()
    End Sub
    Sub RegistercloseScript()
        btnclose.Attributes.Add("onclick", "cancelme('IndentMainList.aspx');")

    End Sub

    Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
        SaveData(0)
    End Sub
    Private Sub lbSubmitNExit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSubmitNExit.ServerClick
        SaveData(1)
    End Sub

    Private Sub SaveData(ByVal _Close As Integer)
        Dim _IndentDenoData As New XElement("IndentDataDeno")
        Dim con As New SqlConnection(Convert.ToString(ConfigurationManager.AppSettings("connectionString")))
        Dim cmd1 As New SqlCommand("SP_EditIndentDetails", con)
        Try
            If String.IsNullOrEmpty(txtAmount.Text) Then
                lblmessage.Text = "Please enter requested amount greater than 0."
                Exit Sub
            ElseIf Convert.ToDecimal(txtAmount.Text) <= 0 Then
                lblmessage.Text = "Please enter requested amount greater than 0."
                Exit Sub
            End If
            Dim reminder As Integer
            If Not String.IsNullOrEmpty(txt2000.Text) Then
                reminder = Convert.ToInt64(txt2000.Text) Mod 2000
                If reminder <> 0 Then
                    lblmessage.Text = "Please enter proper amount for 2000 denomination."
                    Exit Sub
                End If
            End If
            If Not String.IsNullOrEmpty(txt1000.Text) Then
                reminder = Convert.ToInt64(txt1000.Text) Mod 1000
                If reminder <> 0 Then
                    lblmessage.Text = "Please enter proper amount for 1000 denomination."
                    Exit Sub
                End If
            End If
            If Not String.IsNullOrEmpty(txt500.Text) Then
                reminder = Convert.ToInt64(txt500.Text) Mod 500
                If reminder <> 0 Then
                    lblmessage.Text = "Please enter proper amount for 500 denomination."
                    Exit Sub
                End If
            End If
            If Not String.IsNullOrEmpty(txt200.Text) Then
                reminder = Convert.ToInt64(txt200.Text) Mod 200
                If reminder <> 0 Then
                    lblmessage.Text = "Please enter proper amount for 200 denomination."
                    Exit Sub
                End If
            End If
            If Not String.IsNullOrEmpty(txt100.Text) Then
                reminder = Convert.ToInt64(txt100.Text) Mod 100
                If reminder <> 0 Then
                    lblmessage.Text = "Please enter proper amount for 100 denomination."
                    Exit Sub
                End If
            End If
            If Not String.IsNullOrEmpty(txt50.Text) Then
                reminder = Convert.ToInt64(txt50.Text) Mod 50
                If reminder <> 0 Then
                    lblmessage.Text = "Please enter proper amount for 50 denomination."
                    Exit Sub
                End If
            End If

            If String.IsNullOrEmpty(txt2000.Text) AndAlso String.IsNullOrEmpty(txt1000.Text) AndAlso String.IsNullOrEmpty(txt500.Text) AndAlso String.IsNullOrEmpty(txt200.Text) AndAlso String.IsNullOrEmpty(txt100.Text) AndAlso String.IsNullOrEmpty(txt50.Text) Then
                lblmessage.Text = "At least one denomination is required."
                Exit Sub
            ElseIf Not (String.IsNullOrEmpty(txtAmount.Text)) Then
                If Not (Convert.ToInt64(txtAmount.Text) <= 0) Then
                    If Not (Convert.ToInt64(IIf(String.IsNullOrEmpty(txt2000.Text), 0, txt2000.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txt1000.Text), 0, txt1000.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txt500.Text), 0, txt500.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txt200.Text), 0, txt200.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txt100.Text), 0, txt100.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txt50.Text), 0, txt50.Text)) = Convert.ToInt64(txtAmount.Text)) Then
                        lblmessage.Text = "Replenishment Amount and Sum of denomination details should be same."
                        Exit Sub
                    End If
                End If
            End If

            Dim _Detail11 As XElement = Nothing
            Dim _Detail1 As XElement = Nothing
            Dim _Detail2 As XElement = Nothing
            Dim _Detail5 As XElement = Nothing
            Dim _Detail3 As XElement = Nothing
            Dim _Detail4 As XElement = Nothing

            _Detail11 = New XElement("Details", New XElement("IndentID", IndentID), New XElement("Denomination", "2000"), New XElement("DenoAmount", txt2000.Text))
            _Detail1 = New XElement("Details", New XElement("IndentID", IndentID), New XElement("Denomination", "1000"), New XElement("DenoAmount", txt1000.Text))
            _Detail2 = New XElement("Details", New XElement("IndentID", IndentID), New XElement("Denomination", "500"), New XElement("DenoAmount", txt500.Text))
            _Detail5 = New XElement("Details", New XElement("IndentID", IndentID), New XElement("Denomination", "200"), New XElement("DenoAmount", txt200.Text))
            _Detail3 = New XElement("Details", New XElement("IndentID", IndentID), New XElement("Denomination", "100"), New XElement("DenoAmount", txt100.Text))
            _Detail4 = New XElement("Details", New XElement("IndentID", IndentID), New XElement("Denomination", "50"), New XElement("DenoAmount", txt50.Text))

            _IndentDenoData.Add(_Detail11, _Detail1, _Detail2, _Detail5, _Detail3, _Detail4)

            If con.State = ConnectionState.Closed Then
                con.Open()
            End If

            cmd1.CommandType = CommandType.StoredProcedure
            cmd1.CommandTimeout = 999999

            cmd1.Parameters.Add("@indentid", SqlDbType.NVarChar)
            cmd1.Parameters("@indentid").Value = Convert.ToString(IndentID)

            cmd1.Parameters.Add("@orderno", SqlDbType.NVarChar)
            cmd1.Parameters("@orderno").Value = Convert.ToString(txtOrderNo.Text)

            cmd1.Parameters.Add("@requestedAmt", SqlDbType.Money)
            cmd1.Parameters("@requestedAmt").Value = Convert.ToString(txtAmount.Text)


            cmd1.Parameters.Add("@IndentDataDeno", SqlDbType.Xml)
            cmd1.Parameters("@IndentDataDeno").Value = Convert.ToString(_IndentDenoData)

            cmd1.Parameters.Add("@modifiedby", SqlDbType.Int)
            cmd1.Parameters("@modifiedby").Value = Convert.ToString(Session("UserId"))

            cmd1.Parameters.Add("@replenishmenttype", SqlDbType.NVarChar)
            cmd1.Parameters("@replenishmenttype").Value = Convert.ToString(txtReplenishmentType.Text)

            cmd1.Parameters.Add("@returnValue", SqlDbType.Int)
            cmd1.Parameters("@returnValue").Direction = ParameterDirection.ReturnValue
            Dim rdr = cmd1.ExecuteNonQuery()
            Dim retval As Integer = 0
            retval = Convert.ToInt32(cmd1.Parameters("@returnValue").Value)

            If retval = 1 Then
                RefreshData()
                lblmessage.Text = "Indent saved successfully."
                If _Close = 1 Then
                    Response.Redirect("IndentMainList.aspx")
                End If
            Else
                lblmessage.Visible = True
                lblmessage.Text = "Error Occured while updating the indent. Please contact your administrator."
            End If


        Catch ex As Exception
            TrapError(ex)

        Finally
            con.Dispose()
            cmd1.Dispose()
            _IndentDenoData = Nothing

        End Try
    End Sub
    Private Sub RefreshData()
        txtOrderNo.Enabled = False
        txtAmount.Enabled = False
        txt2000.Enabled = False
        txt1000.Enabled = False
        txt500.Enabled = False
        txt200.Enabled = False
        txt100.Enabled = False
        txt50.Enabled = False
        txtReplenishmentType.Enabled = False
    End Sub
End Class
