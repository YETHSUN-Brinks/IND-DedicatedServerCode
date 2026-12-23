Imports System.Data.SqlClient
Imports BASS
Imports BASS.BrinksArya.BusinessLogicLayer
Imports System.Xml.Linq
Partial Class RevisedIndent_EditRevisedIndent
    Inherits System.Web.UI.Page
    Private ViewFlag As Boolean = True
    Shared IndentID As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim RetVal As Integer
        Master.Page.Title = "Edit Indent Details"
        Try
            If Not Page.IsPostBack Then
                Dim BassMst As MPBASSMain = Me.Master
                lbltitle.Text = "You are editing Final Indent details."
                'RetVal = BassMst.GetPermission("IndentMainList.aspx")
                RetVal = BassMst.GetPermission("RevisedIndentMainList.aspx")
                'Page.MaintainScrollPositionOnPostBack = True
                'Me.txtIndentDate.Focus()
                RegistercloseScript()
                GetValues()
                txt2000.Attributes.Add("OnKeypress", ONLY_NUMBER)
                txt1000.Attributes.Add("OnKeypress", ONLY_NUMBER)
                txt500.Attributes.Add("OnKeypress", ONLY_NUMBER)
                txt200.Attributes.Add("OnKeypress", ONLY_NUMBER)
                txt100.Attributes.Add("OnKeypress", ONLY_NUMBER)
                txt50.Attributes.Add("OnKeypress", ONLY_NUMBER)
                txtfinal2000.Attributes.Add("OnKeypress", ONLY_NUMBER)
                txtfinal1000.Attributes.Add("OnKeypress", ONLY_NUMBER)
                txtfinal500.Attributes.Add("OnKeypress", ONLY_NUMBER)
                txtfinal200.Attributes.Add("OnKeypress", ONLY_NUMBER)
                txtfinal100.Attributes.Add("OnKeypress", ONLY_NUMBER)
                txtfinal50.Attributes.Add("OnKeypress", ONLY_NUMBER)
                ViewFlag = True
            End If

        Catch ex As Exception
            Call TrapError(ex)
        Finally
            If ViewFlag = False Then Server.Transfer("../Blankpage.aspx")
        End Try
    End Sub
    Sub RegistercloseScript()
        btnclose.Attributes.Add("onclick", "cancelme('RevisedIndentMainList.aspx');")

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
    Private Sub GetValues()
        Dim objIndent As New BASS.BrinksArya.BusinessLogicLayer.Indent
        Dim itm As New BASS.BrinksArya.BusinessLogicLayer.Collections.IndentCollection
        Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common


        Dim _WhereClause As String
        IndentID = Convert.ToInt32(Request.QueryString("id"))
        _WhereClause = " where ind.Revindentid=" & Request.QueryString("id")
        Dim dt1 As New DataTable("Indent")
        Try
            Dim con As New SqlConnection(Convert.ToString(ConfigurationManager.AppSettings("connectionString")))

            If con.State = ConnectionState.Closed Then
                con.Open()
            End If

            Dim cmd1 As New SqlCommand("SP_finalindentgetvalues", con)
            cmd1.CommandType = CommandType.StoredProcedure
            cmd1.CommandTimeout = 999999

            cmd1.Parameters.Add("@WhereClause", SqlDbType.NVarChar)
            cmd1.Parameters("@WhereClause").Value = Convert.ToString(_WhereClause)
            Dim rdr As SqlDataReader = cmd1.ExecuteReader()

            'Dim itmList As New BrinksArya.BusinessLogicLayer.Collections.IndentCollection
            'Dim fNextResult As Boolean = True

            'Do Until Not fNextResult
            '    Do While rdr.Read

            '        itmList.Add(New Indent(rdr("Revindentid"), rdr("customerid"), rdr("customername"), rdr("billtocustomerid"), rdr("billtocustomer"), rdr("branchid"), rdr("branchname"), rdr("custatmnumber"), rdr("replenishmentdate"), rdr("TotalfirstIndent"), rdr("2000"), rdr("1000"), rdr("500"), rdr("200"), rdr("100"), rdr("50"), rdr("orderno"), rdr("replenishmenttype")))
            '    Loop
            '    fNextResult = rdr.NextResult
            'Loop
            'itm = itmList
            While rdr.Read()
                IndentID = Convert.ToInt32(rdr("Revindentid"))
                lblAtmNumber.Text = Convert.ToString(rdr("custatmnumber"))
                lblBillCust.Text = Convert.ToString(rdr("billtocustomer"))
                lblServCust.Text = Convert.ToString(rdr("customername"))
                lblbranch.Text = Convert.ToString(rdr("branchname"))
                'txtIndentDate.Text = objcommon.getBritishFormatDate(itm(0).indentDate)
                txtReplDate.Text = objcommon.getBritishFormatDate(rdr("replenishmentdate"))
                'txtOrderNo.Text = itm(0).orderno
                txtfinalAmount.Text = Convert.ToInt32(rdr("TotalFinalIndent"))
                txtfinal2000.Text = Convert.ToInt32(rdr("FinalDeno2000"))
                txtfinal1000.Text = Convert.ToInt32(rdr("FinalDeno1000"))
                txtfinal500.Text = Convert.ToInt32(rdr("FinalDeno500"))
                txtfinal200.Text = Convert.ToInt32(rdr("FinalDeno200"))
                txtfinal100.Text = Convert.ToInt32(rdr("FinalDeno100"))
                txtfinal50.Text = Convert.ToInt32(rdr("FinalDeno50"))
                txtAmount.Text = Convert.ToInt32(rdr("TotalfirstIndent"))
                txt2000.Text = Convert.ToInt32(rdr("firstDeno2000"))
                txt1000.Text = Convert.ToInt32(rdr("firstDeno1000"))
                txt500.Text = Convert.ToInt32(rdr("firstDeno500"))
                txt200.Text = Convert.ToInt32(rdr("firstDeno200"))
                txt100.Text = Convert.ToInt32(rdr("firstDeno100"))
                txt50.Text = Convert.ToInt32(rdr("firstDeno50"))
                ddlreplenishment.SelectedItem.Text = Convert.ToString(rdr("replenishmenttype"))

                ' txtReplenishmentType.Text = itm(0).replenishmenttype
                ' rdr.Close()
                'rdr = Nothing
            End While
        Catch ex As Exception
            TrapError(ex)
        End Try

    End Sub
    Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
        SaveData(0)
    End Sub
    Private Sub lbSubmitNExit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSubmitNExit.ServerClick
        SaveData(1)
    End Sub

    Private Sub SaveData(ByVal _Close As Integer)
        'Dim _IndentDenoData As New XElement("IndentDataDeno")
        Dim con As New SqlConnection(Convert.ToString(ConfigurationManager.AppSettings("connectionString")))
        Dim cmd1 As New SqlCommand("SP_EditRevisedIndentfinaldetail", con)
        Try

            If ddlreplenishment.SelectedIndex <> 0 Then


                If ddlreplenishment.SelectedItem.Text = "Sch. Replenishment" Then

                    If String.IsNullOrEmpty(txtAmount.Text) Then
                        lblmessage.Text = "Please enter First Total amount greater than 0."
                        Exit Sub
                        'ElseIf Convert.ToDecimal(txtAmount.Text) <= 0 Then
                        '    lblmessage.Text = "Please enter First Total amount greater than 0."
                        '    Exit Sub
                    End If
                    Dim reminder As Integer
                    If Not String.IsNullOrEmpty(txt2000.Text) Then
                        reminder = Convert.ToInt64(txt2000.Text) Mod 2000
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for First 2000 denomination."
                            Exit Sub
                        End If
                    End If
                    If Not String.IsNullOrEmpty(txt1000.Text) Then
                        reminder = Convert.ToInt64(txt1000.Text) Mod 1000
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for First 1000 denomination."
                            Exit Sub
                        End If
                    End If
                    If Not String.IsNullOrEmpty(txt500.Text) Then
                        reminder = Convert.ToInt64(txt500.Text) Mod 500
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for First 500 denomination."
                            Exit Sub
                        End If
                    End If
                    If Not String.IsNullOrEmpty(txt200.Text) Then
                        reminder = Convert.ToInt64(txt200.Text) Mod 200
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for First 200 denomination."
                            Exit Sub
                        End If
                    End If
                    If Not String.IsNullOrEmpty(txt100.Text) Then
                        reminder = Convert.ToInt64(txt100.Text) Mod 100
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for First 100 denomination."
                            Exit Sub
                        End If
                    End If
                    If Not String.IsNullOrEmpty(txt50.Text) Then
                        reminder = Convert.ToInt64(txt50.Text) Mod 50
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for First 50 denomination."
                            Exit Sub
                        End If
                    End If

                    If String.IsNullOrEmpty(txt2000.Text) AndAlso String.IsNullOrEmpty(txt1000.Text) AndAlso String.IsNullOrEmpty(txt500.Text) AndAlso String.IsNullOrEmpty(txt200.Text) AndAlso String.IsNullOrEmpty(txt100.Text) AndAlso String.IsNullOrEmpty(txt50.Text) Then
                        lblmessage.Text = "At least one denomination is required."
                        Exit Sub
                    ElseIf Not (String.IsNullOrEmpty(txtAmount.Text)) Then
                        If Not (Convert.ToInt64(txtAmount.Text) <= 0) Then
                            If Not (Convert.ToInt64(IIf(String.IsNullOrEmpty(txt2000.Text), 0, txt2000.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txt1000.Text), 0, txt1000.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txt500.Text), 0, txt500.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txt200.Text), 0, txt200.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txt100.Text), 0, txt100.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txt50.Text), 0, txt50.Text)) = Convert.ToInt64(txtAmount.Text)) Then
                                lblmessage.Text = "First Total Amount and Sum of denomination details should be same."
                                Exit Sub
                            End If
                        End If
                    End If
                    If String.IsNullOrEmpty(txtfinalAmount.Text) Then
                        lblmessage.Text = "Please enter Final Total amount greater than 0."
                        Exit Sub
                    ElseIf Convert.ToDecimal(txtfinalAmount.Text) <= 0 Then
                        lblmessage.Text = "Please enter Final Total amount greater than 0."
                        Exit Sub
                    End If
                    If Not String.IsNullOrEmpty(txtfinal2000.Text) Then
                        reminder = Convert.ToInt64(txtfinal2000.Text) Mod 2000
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for Final 2000 denomination."
                            Exit Sub
                        End If
                    End If
                    If Not String.IsNullOrEmpty(txtfinal1000.Text) Then
                        reminder = Convert.ToInt64(txtfinal1000.Text) Mod 1000
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for Final 1000 denomination."
                            Exit Sub
                        End If
                    End If
                    If Not String.IsNullOrEmpty(txtfinal500.Text) Then
                        reminder = Convert.ToInt64(txtfinal500.Text) Mod 500
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for Final 500 denomination."
                            Exit Sub
                        End If
                    End If
                    If Not String.IsNullOrEmpty(txtfinal200.Text) Then
                        reminder = Convert.ToInt64(txtfinal200.Text) Mod 200
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for Final 200 denomination."
                            Exit Sub
                        End If
                    End If
                    If Not String.IsNullOrEmpty(txtfinal100.Text) Then
                        reminder = Convert.ToInt64(txtfinal100.Text) Mod 100
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for Final 100 denomination."
                            Exit Sub
                        End If
                    End If
                    If Not String.IsNullOrEmpty(txtfinal50.Text) Then
                        reminder = Convert.ToInt64(txtfinal50.Text) Mod 50
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for Final 50 denomination."
                            Exit Sub
                        End If
                    End If

                    If String.IsNullOrEmpty(txtfinal2000.Text) AndAlso String.IsNullOrEmpty(txtfinal1000.Text) AndAlso String.IsNullOrEmpty(txtfinal500.Text) AndAlso String.IsNullOrEmpty(txtfinal200.Text) AndAlso String.IsNullOrEmpty(txtfinal100.Text) AndAlso String.IsNullOrEmpty(txtfinal50.Text) Then
                        lblmessage.Text = "At least one denomination is required."
                        Exit Sub
                    ElseIf Not (String.IsNullOrEmpty(txtfinalAmount.Text)) Then
                        If Not (Convert.ToInt64(txtfinalAmount.Text) <= 0) Then
                            If Not (Convert.ToInt64(IIf(String.IsNullOrEmpty(txtfinal2000.Text), 0, txtfinal2000.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txtfinal1000.Text), 0, txtfinal1000.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txtfinal500.Text), 0, txtfinal500.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txtfinal200.Text), 0, txtfinal200.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txtfinal100.Text), 0, txtfinal100.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txtfinal50.Text), 0, txtfinal50.Text)) = Convert.ToInt64(txtfinalAmount.Text)) Then
                                lblmessage.Text = "Final Total Amount and Sum of denomination details should be same."
                                Exit Sub
                            End If
                        End If
                    End If

                ElseIf ddlreplenishment.SelectedItem.Text = "Sch. EOD" Then
                    If txtAmount.Text > 0 Then
                        lblmessage.Text = "Please enter First Total amount to 0."
                        Exit Sub
                    End If
                    If txtfinalAmount.Text > 0 Then
                        lblmessage.Text = "Please enter Final Total amount to 0."
                        Exit Sub
                    End If
                    If Convert.ToInt64(txt2000.Text) > 0 Then
                        lblmessage.Text = "Please enter First 2000 amount to 0."
                        Exit Sub
                    End If
                    If Convert.ToInt64(txt1000.Text) > 0 Then
                        lblmessage.Text = "Please enter First 1000 amount to 0."
                        Exit Sub
                    End If
                    If Convert.ToInt64(txt500.Text) > 0 Then
                        lblmessage.Text = "Please enter First 500 amount to 0."
                        Exit Sub
                    End If
                    If Convert.ToInt64(txt200.Text) > 0 Then
                        lblmessage.Text = "Please enter First 200 amount to 0."
                        Exit Sub
                    End If
                    If Convert.ToInt64(txt100.Text) > 0 Then
                        lblmessage.Text = "Please enter First 100 amount to 0."
                        Exit Sub
                    End If
                    If Convert.ToInt64(txt50.Text) > 0 Then
                        lblmessage.Text = "Please enter First 50 amount to 0."
                        Exit Sub
                    End If
                    If Convert.ToInt64(txtfinal2000.Text) > 0 Then
                        lblmessage.Text = "Please enter Final 2000 amount to 0."
                        Exit Sub
                    End If
                    If Convert.ToInt64(txtfinal1000.Text) > 0 Then
                        lblmessage.Text = "Please enter Final 1000 amount to 0."
                        Exit Sub
                    End If
                    If Convert.ToInt64(txtfinal500.Text) > 0 Then
                        lblmessage.Text = "Please enter Final 500 amount to 0."
                        Exit Sub
                    End If
                    If Convert.ToInt64(txtfinal200.Text) > 0 Then
                        lblmessage.Text = "Please enter Final 200 amount to 0."
                        Exit Sub
                    End If
                    If Convert.ToInt64(txtfinal100.Text) > 0 Then
                        lblmessage.Text = "Please enter Final 100 amount to 0."
                        Exit Sub
                    End If
                    If Convert.ToInt64(txtfinal50.Text) > 0 Then
                        lblmessage.Text = "Please enter Final 50 amount to 0."
                        Exit Sub
                    End If

                    Dim reminder As Integer
                    If Not String.IsNullOrEmpty(txt2000.Text) Then
                        reminder = Convert.ToInt64(txt2000.Text) Mod 2000
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for First 2000 denomination."
                            Exit Sub
                        End If
                    End If
                    If Not String.IsNullOrEmpty(txt1000.Text) Then
                        reminder = Convert.ToInt64(txt1000.Text) Mod 1000
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for First 1000 denomination."
                            Exit Sub
                        End If
                    End If
                    If Not String.IsNullOrEmpty(txt500.Text) Then
                        reminder = Convert.ToInt64(txt500.Text) Mod 500
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for First 500 denomination."
                            Exit Sub
                        End If
                    End If
                    If Not String.IsNullOrEmpty(txt200.Text) Then
                        reminder = Convert.ToInt64(txt200.Text) Mod 200
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for First 200 denomination."
                            Exit Sub
                        End If
                    End If
                    If Not String.IsNullOrEmpty(txt100.Text) Then
                        reminder = Convert.ToInt64(txt100.Text) Mod 100
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for First 100 denomination."
                            Exit Sub
                        End If
                    End If
                    If Not String.IsNullOrEmpty(txt50.Text) Then
                        reminder = Convert.ToInt64(txt50.Text) Mod 50
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for First 50 denomination."
                            Exit Sub
                        End If
                    End If
                    If Not String.IsNullOrEmpty(txtfinal2000.Text) Then
                        reminder = Convert.ToInt64(txtfinal2000.Text) Mod 2000
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for First 2000 denomination."
                            Exit Sub
                        End If
                    End If
                    If Not String.IsNullOrEmpty(txtfinal1000.Text) Then
                        reminder = Convert.ToInt64(txtfinal1000.Text) Mod 1000
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for First 1000 denomination."
                            Exit Sub
                        End If
                    End If
                    If Not String.IsNullOrEmpty(txtfinal500.Text) Then
                        reminder = Convert.ToInt64(txtfinal500.Text) Mod 500
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for First 500 denomination."
                            Exit Sub
                        End If
                    End If
                    If Not String.IsNullOrEmpty(txtfinal200.Text) Then
                        reminder = Convert.ToInt64(txtfinal200.Text) Mod 200
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for Final 200 denomination."
                            Exit Sub
                        End If
                    End If
                    If Not String.IsNullOrEmpty(txtfinal100.Text) Then
                        reminder = Convert.ToInt64(txtfinal100.Text) Mod 100
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for Final 100 denomination."
                            Exit Sub
                        End If
                    End If
                    If Not String.IsNullOrEmpty(txtfinal50.Text) Then
                        reminder = Convert.ToInt64(txtfinal50.Text) Mod 50
                        If reminder <> 0 Then
                            lblmessage.Text = "Please enter proper amount for Final 50 denomination."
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

                    If String.IsNullOrEmpty(txtfinal2000.Text) AndAlso String.IsNullOrEmpty(txtfinal1000.Text) AndAlso String.IsNullOrEmpty(txtfinal500.Text) AndAlso String.IsNullOrEmpty(txtfinal200.Text) AndAlso String.IsNullOrEmpty(txtfinal100.Text) AndAlso String.IsNullOrEmpty(txtfinal50.Text) Then
                        lblmessage.Text = "At least one denomination is required."
                        Exit Sub
                    ElseIf Not (String.IsNullOrEmpty(txtfinalAmount.Text)) Then
                        If Not (Convert.ToInt64(txtfinalAmount.Text) <= 0) Then
                            If Not (Convert.ToInt64(IIf(String.IsNullOrEmpty(txtfinal2000.Text), 0, txtfinal2000.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txtfinal1000.Text), 0, txtfinal1000.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txtfinal500.Text), 0, txtfinal500.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txtfinal200.Text), 0, txtfinal200.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txtfinal100.Text), 0, txtfinal100.Text)) + Convert.ToInt64(IIf(String.IsNullOrEmpty(txtfinal50.Text), 0, txtfinal50.Text)) = Convert.ToInt64(txtfinalAmount.Text)) Then
                                lblmessage.Text = "Replenishment Amount and Sum of denomination details should be same."
                                Exit Sub
                            End If
                        End If
                    End If

                End If




            End If





            If con.State = ConnectionState.Closed Then
                con.Open()
            End If

            cmd1.CommandType = CommandType.StoredProcedure
            cmd1.CommandTimeout = 999999

            cmd1.Parameters.Add("@indentid", SqlDbType.NVarChar)
            cmd1.Parameters("@indentid").Value = Convert.ToString(IndentID)

            cmd1.Parameters.Add("@Firsttotalamount", SqlDbType.Money)
            cmd1.Parameters("@Firsttotalamount").Value = Convert.ToString(txtAmount.Text)
            cmd1.Parameters.Add("@D2000", SqlDbType.Money)
            cmd1.Parameters("@D2000").Value = Convert.ToString(txt2000.Text)
            cmd1.Parameters.Add("@D1000", SqlDbType.Money)
            cmd1.Parameters("@D1000").Value = Convert.ToString(txt1000.Text)
            cmd1.Parameters.Add("@D500", SqlDbType.Money)
            cmd1.Parameters("@D500").Value = Convert.ToString(txt500.Text)
            cmd1.Parameters.Add("@D200", SqlDbType.Money)
            cmd1.Parameters("@D200").Value = Convert.ToString(txt200.Text)
            cmd1.Parameters.Add("@D100", SqlDbType.Money)
            cmd1.Parameters("@D100").Value = Convert.ToString(txt100.Text)
            cmd1.Parameters.Add("@D50", SqlDbType.Money)
            cmd1.Parameters("@D50").Value = Convert.ToString(txt50.Text)
            cmd1.Parameters.Add("@Finaltotalamount", SqlDbType.Money)
            cmd1.Parameters("@Finaltotalamount").Value = Convert.ToString(txtfinalAmount.Text)
            cmd1.Parameters.Add("@Final2000", SqlDbType.Money)
            cmd1.Parameters("@Final2000").Value = Convert.ToString(txtfinal2000.Text)
            cmd1.Parameters.Add("@Final1000", SqlDbType.Money)
            cmd1.Parameters("@Final1000").Value = Convert.ToString(txtfinal1000.Text)
            cmd1.Parameters.Add("@Final500", SqlDbType.Money)
            cmd1.Parameters("@Final500").Value = Convert.ToString(txtfinal500.Text)
            cmd1.Parameters.Add("@Final200", SqlDbType.Money)
            cmd1.Parameters("@Final200").Value = Convert.ToString(txtfinal200.Text)
            cmd1.Parameters.Add("@Final100", SqlDbType.Money)
            cmd1.Parameters("@Final100").Value = Convert.ToString(txtfinal100.Text)
            cmd1.Parameters.Add("@Final50", SqlDbType.Money)
            cmd1.Parameters("@Final50").Value = Convert.ToString(txtfinal50.Text)
            cmd1.Parameters.Add("@replenishmenttype", SqlDbType.NVarChar)
            cmd1.Parameters("@replenishmenttype").Value = Convert.ToString(ddlreplenishment.SelectedItem.Text)
            cmd1.Parameters.Add("@modifiedby", SqlDbType.Int)
            cmd1.Parameters("@modifiedby").Value = Convert.ToString(Session("UserId"))
            cmd1.Parameters.Add("@returnValue", SqlDbType.Int)
            cmd1.Parameters("@returnValue").Direction = ParameterDirection.ReturnValue
            Dim rdr = cmd1.ExecuteNonQuery()
            Dim retval As Integer = 0
            retval = Convert.ToInt32(cmd1.Parameters("@returnValue").Value)

            If retval = 1 Then
                RefreshData()
                lblmessage.Text = "Indent saved successfully."
                If _Close = 1 Then
                    Response.Redirect("RevisedIndentMainList.aspx")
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
            '_IndentDenoData = Nothing

        End Try
    End Sub
    Private Sub RefreshData()
        txtAmount.Enabled = False
        txt2000.Enabled = False
        txt1000.Enabled = False
        txt500.Enabled = False
        txt200.Enabled = False
        txt100.Enabled = False
        txt50.Enabled = False
        txtfinalAmount.Enabled = False
        txtfinal2000.Enabled = False
        txtfinal1000.Enabled = False
        txtfinal500.Enabled = False
        txtfinal200.Enabled = False
        txtfinal100.Enabled = False
        txtfinal50.Enabled = False
        ddlreplenishment.Enabled = False
    End Sub
End Class
