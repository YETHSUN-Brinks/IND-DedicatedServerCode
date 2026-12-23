Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Data.SqlClient
Imports System.Globalization
Imports System.Diagnostics
Imports BASS.BrinksArya.BusinessLogicLayer

Namespace BASS
    Partial Class frmVaultEntry

        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean



        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim RetValue As Integer

            Try
                If Not Page.IsPostBack Then
                    If Session("UserId") = Nothing Then
                        Server.Transfer("~\logout.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            lblusername.Text = " " & Session("UserName")
                            lblcr.Text = "(c) Copyright Brinks India Pvt. Ltd."
                            athelp.HRef = "#"
                            athelp.HRef = "#"

                            If Not String.IsNullOrEmpty(Request.QueryString("vaultDate")) Then
                                txtVaultdate.Text = Request.QueryString("vaultDate")
                            Else
                                txtVaultdate.Text = DateTime.Today.ToString("dd/MM/yyyy")
                            End If

 If Not String.IsNullOrEmpty(Request.QueryString("branchid")) Then
     Dim branchid As String = Request.QueryString("branchid")
     If ddlbranch.Items.FindByValue(branchid) IsNot Nothing Then
         ddlbranch.SelectedValue = branchid
         ddlbranch.Enabled = False
     End If
 End If

                            Session("Servername") = Request.ServerVariables("SERVER_NAME")

                            If Not String.IsNullOrEmpty(Request.QueryString("vaultid")) Then
                                Dim vaultid As String = Request.QueryString("vaultid")



                                btnsubmit.Visible = False
                                ibsearch.Visible = False
                                txtVaultdate.Enabled = False

                                GetDataEntry(vaultid)
                            End If
                        End If
                    End If



                    RetValue = 15
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then 'check whether user has permission to view this page or not '

                        Else
                            ViewFlag = True
                        End If
                    End If
                End If


            Catch er As Exception
                Call TrapError(er)
            Finally
                If ViewFlag Then Server.Transfer("../Blankpage.aspx") 'if user don't have rights to view this page it redirects to  BlankPage'
            End Try
        End Sub
        'Private Sub BindBranch()
        '    Dim o As New BrinksArya.BusinessLogicLayer.Branch
        '    o.WhereClause = Session("BRANCH_IDS")
        '    Me.ddlbranch.DataSource = o.Getbranch(True)
        '    Me.ddlbranch.DataBind()
        '    o.Dispose()
        'End Sub
        'Private Sub BindBillCustomer()
        '    Dim O As New BrinksArya.BusinessLogicLayer.BiilToCust
        '    O.OrderBy = "order by billtocustomer"
        '    ddlbilltocust.DataSource = O.GetCitCustomer(True)
        '    ddlbilltocust.DataBind()
        'End Sub
        '******************************
        'Binds a Customer dropdownlist'
        '******************************

        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub

        Protected Sub ibsearch_Click(sender As Object, e As ImageClickEventArgs) Handles ibsearch.Click
            Dim billToCustomerId As Integer = Convert.ToInt32(ddlbilltocust.SelectedValue)
            Dim branchId As Integer = Convert.ToInt32(ddlbranch.SelectedValue)
            Dim vaultDate As String = txtVaultdate.Text

            Dim dataTable As DataTable = GetDataFromStoredProcedure(billToCustomerId, branchId, vaultDate)

            If dataTable.Rows.Count > 0 Then

                'Opening Balance
                txt500Note_OP.Text = dataTable.Rows(0)("vaultOpening_500_note_Pcs").ToString()
                txt200Note_OP.Text = dataTable.Rows(0)("vaultOpening_200_note_Pcs").ToString()
                txt100Note_OP.Text = dataTable.Rows(0)("vaultOpening_100_note_Pcs").ToString()
                txt50Note_OP.Text = dataTable.Rows(0)("vaultOpening_50_note_Pcs").ToString()
                txt20Note_OP.Text = dataTable.Rows(0)("vaultOpening_20_note_Pcs").ToString()
                txt10Note_OP.Text = dataTable.Rows(0)("vaultOpening_10_note_Pcs").ToString()
                txt5Note_OP.Text = dataTable.Rows(0)("vaultOpening_5_note_Pcs").ToString()
                txt2Note_OP.Text = dataTable.Rows(0)("vaultOpening_2_note_Pcs").ToString()
                txt1Note_OP.Text = dataTable.Rows(0)("vaultOpening_1_note_Pcs").ToString()
                txt20Coin_OP.Text = dataTable.Rows(0)("vaultOpening_20_coin_Pcs").ToString()
                txt10Coin_OP.Text = dataTable.Rows(0)("vaultOpening_10_coin_Pcs").ToString()
                txt5Coin_OP.Text = dataTable.Rows(0)("vaultOpening_5_coin_Pcs").ToString()
                txt2Coin_OP.Text = dataTable.Rows(0)("vaultOpening_2_coin_Pcs").ToString()
                txt1Coin_OP.Text = dataTable.Rows(0)("vaultOpening_1_coin_Pcs").ToString()

                read500Note_OP.Text = dataTable.Rows(0)("vaultOpening_500_note_Amt").ToString()
                read200Note_OP.Text = dataTable.Rows(0)("vaultOpening_200_note_Amt").ToString()
                read100Note_OP.Text = dataTable.Rows(0)("vaultOpening_100_note_Amt").ToString()
                read50Note_OP.Text = dataTable.Rows(0)("vaultOpening_50_note_Amt").ToString()
                read20Note_OP.Text = dataTable.Rows(0)("vaultOpening_20_note_Amt").ToString()
                read10Note_OP.Text = dataTable.Rows(0)("vaultOpening_10_note_Amt").ToString()
                read5Note_OP.Text = dataTable.Rows(0)("vaultOpening_5_note_Amt").ToString()
                read2Note_OP.Text = dataTable.Rows(0)("vaultOpening_2_note_Amt").ToString()
                read1Note_OP.Text = dataTable.Rows(0)("vaultOpening_1_note_Amt").ToString()
                read20Coin_OP.Text = dataTable.Rows(0)("vaultOpening_20_coin_Amt").ToString()
                read10Coin_OP.Text = dataTable.Rows(0)("vaultOpening_10_coin_Amt").ToString()
                read5Coin_OP.Text = dataTable.Rows(0)("vaultOpening_5_coin_Amt").ToString()
                read2Coin_OP.Text = dataTable.Rows(0)("vaultOpening_2_coin_Amt").ToString()
                read1Coin_OP.Text = dataTable.Rows(0)("vaultOpening_1_coin_Amt").ToString()

                'Pickup Entry
                txt500Note_IN.Text = dataTable.Rows(0)("Pickup_500_note_Pcs").ToString()
                txt200Note_IN.Text = dataTable.Rows(0)("Pickup_200_note_Pcs").ToString()
                txt100Note_IN.Text = dataTable.Rows(0)("Pickup_100_note_Pcs").ToString()
                txt50Note_IN.Text = dataTable.Rows(0)("Pickup_50_note_Pcs").ToString()
                txt20Note_IN.Text = dataTable.Rows(0)("Pickup_20_note_Pcs").ToString()
                txt10Note_IN.Text = dataTable.Rows(0)("Pickup_10_note_Pcs").ToString()
                txt5Note_IN.Text = dataTable.Rows(0)("Pickup_5_note_Pcs").ToString()
                txt2Note_IN.Text = dataTable.Rows(0)("Pickup_2_note_Pcs").ToString()
                txt1Note_IN.Text = dataTable.Rows(0)("Pickup_1_note_Pcs").ToString()
                txt20Coin_IN.Text = dataTable.Rows(0)("Pickup_20_coin_Pcs").ToString()
                txt10Coin_IN.Text = dataTable.Rows(0)("Pickup_10_coin_Pcs").ToString()
                txt5Coin_IN.Text = dataTable.Rows(0)("Pickup_5_coin_Pcs").ToString()
                txt2Coin_IN.Text = dataTable.Rows(0)("Pickup_2_coin_Pcs").ToString()
                txt1Coin_IN.Text = dataTable.Rows(0)("Pickup_1_coin_Pcs").ToString()

                read500Note_IN.Text = dataTable.Rows(0)("Pickup_500_note_Amt").ToString()
                read200Note_IN.Text = dataTable.Rows(0)("Pickup_200_note_Amt").ToString()
                read100Note_IN.Text = dataTable.Rows(0)("Pickup_100_note_Amt").ToString()
                read50Note_IN.Text = dataTable.Rows(0)("Pickup_50_note_Amt").ToString()
                read20Note_IN.Text = dataTable.Rows(0)("Pickup_20_note_Amt").ToString()
                read10Note_IN.Text = dataTable.Rows(0)("Pickup_10_note_Amt").ToString()
                read5Note_IN.Text = dataTable.Rows(0)("Pickup_5_note_Amt").ToString()
                read2Note_IN.Text = dataTable.Rows(0)("Pickup_2_note_Amt").ToString()
                read1Note_IN.Text = dataTable.Rows(0)("Pickup_1_note_Amt").ToString()
                read20Coin_IN.Text = dataTable.Rows(0)("Pickup_20_coin_Amt").ToString()
                read10Coin_IN.Text = dataTable.Rows(0)("Pickup_10_coin_Amt").ToString()
                read5Coin_IN.Text = dataTable.Rows(0)("Pickup_5_coin_Amt").ToString()
                read2Coin_IN.Text = dataTable.Rows(0)("Pickup_2_coin_Amt").ToString()
                read1Coin_IN.Text = dataTable.Rows(0)("Pickup_1_coin_Amt").ToString()

                'vault Out
                txt500Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_500_note_Pcs").ToString()
                txt200Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_200_note_Pcs").ToString()
                txt100Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_100_note_Pcs").ToString()
                txt50Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_50_note_Pcs").ToString()
                txt20Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_20_note_Pcs").ToString()
                txt10Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_10_note_Pcs").ToString()
                txt5Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_5_note_Pcs").ToString()
                txt2Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_2_note_Pcs").ToString()
                txt1Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_1_note_Pcs").ToString()
                txt20Coin_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_20_coin_Pcs").ToString()
                txt10Coin_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_10_coin_Pcs").ToString()
                txt5Coin_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_5_coin_Pcs").ToString()
                txt2Coin_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_2_coin_Pcs").ToString()
                txt1Coin_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_1_coin_Pcs").ToString()

                read500Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_500_note_Amt").ToString()
                read200Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_200_note_Amt").ToString()
                read100Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_100_note_Amt").ToString()
                read50Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_50_note_Amt").ToString()
                read20Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_20_note_Amt").ToString()
                read10Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_10_note_Amt").ToString()
                read5Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_5_note_Amt").ToString()
                read2Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_2_note_Amt").ToString()
                read1Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_1_note_Amt").ToString()
                read20Coin_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_20_coin_Amt").ToString()
                read10Coin_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_10_coin_Amt").ToString()
                read5Coin_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_5_coin_Amt").ToString()
                read2Coin_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_2_coin_Amt").ToString()
                read1Coin_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_1_coin_Amt").ToString()

                'Closing Balance
                txt500Note_Closing.Text = dataTable.Rows(0)("vaultClosing_500_note_Pcs").ToString()
                txt200Note_Closing.Text = dataTable.Rows(0)("vaultClosing_200_note_Pcs").ToString()
                txt100Note_Closing.Text = dataTable.Rows(0)("vaultClosing_100_note_Pcs").ToString()
                txt50Note_Closing.Text = dataTable.Rows(0)("vaultClosing_50_note_Pcs").ToString()
                txt20Note_Closing.Text = dataTable.Rows(0)("vaultClosing_20_note_Pcs").ToString()
                txt10Note_Closing.Text = dataTable.Rows(0)("vaultClosing_10_note_Pcs").ToString()
                txt5Note_Closing.Text = dataTable.Rows(0)("vaultClosing_5_note_Pcs").ToString()
                txt2Note_Closing.Text = dataTable.Rows(0)("vaultClosing_2_note_Pcs").ToString()
                txt1Note_Closing.Text = dataTable.Rows(0)("vaultClosing_1_note_Pcs").ToString()
                txt20Coin_Closing.Text = dataTable.Rows(0)("vaultClosing_20_coin_Pcs").ToString()
                txt10Coin_Closing.Text = dataTable.Rows(0)("vaultClosing_10_coin_Pcs").ToString()
                txt5Coin_Closing.Text = dataTable.Rows(0)("vaultClosing_5_coin_Pcs").ToString()
                txt2Coin_Closing.Text = dataTable.Rows(0)("vaultClosing_2_coin_Pcs").ToString()
                txt1Coin_Closing.Text = dataTable.Rows(0)("vaultClosing_1_coin_Pcs").ToString()

                read500Note_Closing.Text = dataTable.Rows(0)("vaultClosing_500_note_Amt").ToString()
                read200Note_Closing.Text = dataTable.Rows(0)("vaultClosing_200_note_Amt").ToString()
                read100Note_Closing.Text = dataTable.Rows(0)("vaultClosing_100_note_Amt").ToString()
                read50Note_Closing.Text = dataTable.Rows(0)("vaultClosing_50_note_Amt").ToString()
                read20Note_Closing.Text = dataTable.Rows(0)("vaultClosing_20_note_Amt").ToString()
                read10Note_Closing.Text = dataTable.Rows(0)("vaultClosing_10_note_Amt").ToString()
                read5Note_Closing.Text = dataTable.Rows(0)("vaultClosing_5_note_Amt").ToString()
                read2Note_Closing.Text = dataTable.Rows(0)("vaultClosing_2_note_Amt").ToString()
                read1Note_Closing.Text = dataTable.Rows(0)("vaultClosing_1_note_Amt").ToString()
                read20Coin_Closing.Text = dataTable.Rows(0)("vaultClosing_20_coin_Amt").ToString()
                read10Coin_Closing.Text = dataTable.Rows(0)("vaultClosing_10_coin_Amt").ToString()
                read5Coin_Closing.Text = dataTable.Rows(0)("vaultClosing_5_coin_Amt").ToString()
                read2Coin_Closing.Text = dataTable.Rows(0)("vaultClosing_2_coin_Amt").ToString()
                read1Coin_Closing.Text = dataTable.Rows(0)("vaultClosing_1_coin_Amt").ToString()

                OldVaultID.Text = dataTable.Rows(0)("previousVaultID").ToString()

                'Assign values

                txtOpenBalanceTotal.Text = dataTable.Rows(0)("vaultOpening_Total_note_Pcs").ToString()
                readOpenBalanceTotal.Text = dataTable.Rows(0)("vaultOpening_Total_Amt").ToString()

                txtVaultInTotal.Text = dataTable.Rows(0)("Pickup_Total_note_Pcs").ToString()
                readVaultInTotal.Text = dataTable.Rows(0)("Pickup_Total_Amt").ToString()

                txtVaultOutTotal.Text = dataTable.Rows(0)("DeliveryDeposit_Total_note_Pcs").ToString()
                readVaultOutTotal.Text = dataTable.Rows(0)("DeliveryDeposit_Total_Amt").ToString()

                txtVaultClosingTotal.Text = dataTable.Rows(0)("vaultClosing_Total_note_Pcs").ToString()
                readVaultClosingTotal.Text = dataTable.Rows(0)("vaultClosing_Total_Amt").ToString()


            End If

        End Sub



        Private Function GetDataFromStoredProcedure(billToCustomerId As Integer, branchId As Integer, vaultDate As String) As DataTable
            Dim connectionstring As String = ConfigurationManager.AppSettings("ConnectionString")
            Dim query As String = "uspGetVaultBalanceForEntry_CDPVAULT"

            Using connection As New SqlConnection(connectionstring)
                Using command As New SqlCommand(query, connection)
                    command.CommandType = CommandType.StoredProcedure

                    command.CommandTimeout = 300

                    command.Parameters.AddWithValue("@BillToCustomerId", billToCustomerId)
                    command.Parameters.AddWithValue("@BranchId", branchId)
                    command.Parameters.AddWithValue("@VaultDate", vaultDate)
                    command.Parameters.Add("@retStatus", SqlDbType.Int).Direction = ParameterDirection.Output
                    command.Parameters.Add("@retMessage", SqlDbType.VarChar, 1000).Direction = ParameterDirection.Output

                    connection.Open()
                    Dim dataTable As New DataTable()
                    dataTable.Load(command.ExecuteReader())
                    Dim retstatus = Convert.ToInt32(command.Parameters("@retStatus").Value)
                    Dim retmessage = Convert.ToString(command.Parameters("@retMessage").Value)

                    If retstatus = 1 Then
                        Return dataTable
                    Else
                        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMessage", "alert('Error: " & retmessage & "');", True)
                        Return dataTable
                    End If
                    connection.Close()
                End Using
            End Using
        End Function


        Protected Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnsubmit.Click

            Dim vaultClosingTotalPcs As Integer = Integer.Parse(txtVaultClosingTotal.Text)
            Dim vaultClosingTotalAmt As Integer = Integer.Parse(readVaultClosingTotal.Text)

            If vaultClosingTotalPcs = 0 AndAlso vaultClosingTotalAmt = 0 Then
                ClientScript.RegisterStartupScript(Me.GetType(), "NoRecordFoundAlert", "alert('Error: No record found to insert.');", True)
                Return
            End If

            Dim billToCustomerId As Integer = Convert.ToInt32(ddlbilltocust.SelectedValue)
            Dim branchId As Integer = Convert.ToInt32(ddlbranch.SelectedValue)
            Dim Addedby As Integer = Session("UserId")
            Dim PreViousvaultID As Integer = Integer.Parse(OldVaultID.Text)

            Dim inputDate As String = txtVaultdate.Text
            If String.IsNullOrEmpty(inputDate) Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMessage", "alert('Please enter a date.');", True)
                Return
            End If

            Dim parsedDate As DateTime
            If Not DateTime.TryParseExact(inputDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, parsedDate) Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMessage", "alert('Please enter a date in the format dd/MM/yyyy.');", True)
                Return
            End If
            Dim vaultDate As String = parsedDate.ToString("dd/MM/yyyy")



            Dim vaultOpening_2000_note As Integer = 0
            Dim vaultOpening_500_note As Integer = Integer.Parse(txt500Note_OP.Text)
            Dim vaultOpening_200_note As Integer = Integer.Parse(txt200Note_OP.Text)
            Dim vaultOpening_100_note As Integer = Integer.Parse(txt100Note_OP.Text)
            Dim vaultOpening_50_note As Integer = Integer.Parse(txt50Note_OP.Text)
            Dim vaultOpening_20_note As Integer = Integer.Parse(txt20Note_OP.Text)
            Dim vaultOpening_10_note As Integer = Integer.Parse(txt10Note_OP.Text)
            Dim vaultOpening_5_note As Integer = Integer.Parse(txt5Note_OP.Text)
            Dim vaultOpening_2_note As Integer = Integer.Parse(txt2Note_OP.Text)
            Dim vaultOpening_1_note As Integer = Integer.Parse(txt1Note_OP.Text)
            Dim vaultOpening_20_coin As Integer = Integer.Parse(txt20Coin_OP.Text)
            Dim vaultOpening_10_coin As Integer = Integer.Parse(txt10Coin_OP.Text)
            Dim vaultOpening_5_coin As Integer = Integer.Parse(txt5Coin_OP.Text)
            Dim vaultOpening_2_coin As Integer = Integer.Parse(txt2Coin_OP.Text)
            Dim vaultOpening_1_coin As Integer = Integer.Parse(txt1Coin_OP.Text)


            Dim pickup_2000_note As Integer = 0
            Dim pickup_500_note As Integer = Integer.Parse(txt500Note_IN.Text)
            Dim pickup_200_note As Integer = Integer.Parse(txt200Note_IN.Text)
            Dim pickup_100_note As Integer = Integer.Parse(txt100Note_IN.Text)
            Dim pickup_50_note As Integer = Integer.Parse(txt50Note_IN.Text)
            Dim pickup_20_note As Integer = Integer.Parse(txt20Note_IN.Text)
            Dim pickup_10_note As Integer = Integer.Parse(txt10Note_IN.Text)
            Dim pickup_5_note As Integer = Integer.Parse(txt5Note_IN.Text)
            Dim pickup_2_note As Integer = Integer.Parse(txt2Note_IN.Text)
            Dim pickup_1_note As Integer = Integer.Parse(txt1Note_IN.Text)
            Dim pickup_20_coin As Integer = Integer.Parse(txt20Coin_IN.Text)
            Dim pickup_10_coin As Integer = Integer.Parse(txt10Coin_IN.Text)
            Dim pickup_5_coin As Integer = Integer.Parse(txt5Coin_IN.Text)
            Dim pickup_2_coin As Integer = Integer.Parse(txt2Coin_IN.Text)
            Dim pickup_1_coin As Integer = Integer.Parse(txt1Coin_IN.Text)


            Dim DeliveryDeposit_2000_note As Integer = 0
            Dim DeliveryDeposit_500_note As Integer = Integer.Parse(txt500Note_OUT.Text)
            Dim DeliveryDeposit_200_note As Integer = Integer.Parse(txt200Note_OUT.Text)
            Dim DeliveryDeposit_100_note As Integer = Integer.Parse(txt100Note_OUT.Text)
            Dim DeliveryDeposit_50_note As Integer = Integer.Parse(txt50Note_OUT.Text)
            Dim DeliveryDeposit_20_note As Integer = Integer.Parse(txt20Note_OUT.Text)
            Dim DeliveryDeposit_10_note As Integer = Integer.Parse(txt10Note_OUT.Text)
            Dim DeliveryDeposit_5_note As Integer = Integer.Parse(txt5Note_OUT.Text)
            Dim DeliveryDeposit_2_note As Integer = Integer.Parse(txt2Note_OUT.Text)
            Dim DeliveryDeposit_1_note As Integer = Integer.Parse(txt1Note_OUT.Text)
            Dim DeliveryDeposit_20_coin As Integer = Integer.Parse(txt20Coin_OUT.Text)
            Dim DeliveryDeposit_10_coin As Integer = Integer.Parse(txt10Coin_OUT.Text)
            Dim DeliveryDeposit_5_coin As Integer = Integer.Parse(txt5Coin_OUT.Text)
            Dim DeliveryDeposit_2_coin As Integer = Integer.Parse(txt2Coin_OUT.Text)
            Dim DeliveryDeposit_1_coin As Integer = Integer.Parse(txt1Coin_OUT.Text)


            Dim vaultClosing_2000_note As Integer = 0
            Dim vaultClosing_500_note As Integer = Integer.Parse(txt500Note_Closing.Text)
            Dim vaultClosing_200_note As Integer = Integer.Parse(txt200Note_Closing.Text)
            Dim vaultClosing_100_note As Integer = Integer.Parse(txt100Note_Closing.Text)
            Dim vaultClosing_50_note As Integer = Integer.Parse(txt50Note_Closing.Text)
            Dim vaultClosing_20_note As Integer = Integer.Parse(txt20Note_Closing.Text)
            Dim vaultClosing_10_note As Integer = Integer.Parse(txt10Note_Closing.Text)
            Dim vaultClosing_5_note As Integer = Integer.Parse(txt5Note_Closing.Text)
            Dim vaultClosing_2_note As Integer = Integer.Parse(txt2Note_Closing.Text)
            Dim vaultClosing_1_note As Integer = Integer.Parse(txt1Note_Closing.Text)
            Dim vaultClosing_20_coin As Integer = Integer.Parse(txt20Coin_Closing.Text)
            Dim vaultClosing_10_coin As Integer = Integer.Parse(txt10Coin_Closing.Text)
            Dim vaultClosing_5_coin As Integer = Integer.Parse(txt5Coin_Closing.Text)
            Dim vaultClosing_2_coin As Integer = Integer.Parse(txt2Coin_Closing.Text)
            Dim vaultClosing_1_coin As Integer = Integer.Parse(txt1Coin_Closing.Text)


            Dim vaultClosing_500_Amt As Integer = Integer.Parse(read500Note_Closing.Text)
            Dim vaultClosing_200_Amt As Integer = Integer.Parse(read200Note_Closing.Text)
            Dim vaultClosing_100_Amt As Integer = Integer.Parse(read100Note_Closing.Text)
            Dim vaultClosing_50_Amt As Integer = Integer.Parse(read50Note_Closing.Text)
            Dim vaultClosing_20_Amt As Integer = Integer.Parse(read20Note_Closing.Text)
            Dim vaultClosing_10_Amt As Integer = Integer.Parse(read10Note_Closing.Text)
            Dim vaultClosing_5_Amt As Integer = Integer.Parse(read5Note_Closing.Text)
            Dim vaultClosing_2_Amt As Integer = Integer.Parse(read2Note_Closing.Text)
            Dim vaultClosing_1_Amt As Integer = Integer.Parse(read1Note_Closing.Text)
            Dim vaultClosing_20_Amt_Coin As Integer = Integer.Parse(read20Coin_Closing.Text)
            Dim vaultClosing_10_Amt_Coin As Integer = Integer.Parse(read10Coin_Closing.Text)
            Dim vaultClosing_5_Amt_Coin As Integer = Integer.Parse(read5Coin_Closing.Text)
            Dim vaultClosing_2_Amt_Coin As Integer = Integer.Parse(read2Coin_Closing.Text)
            Dim vaultClosing_1_Amt_Coin As Integer = Integer.Parse(read1Coin_Closing.Text)


            Dim retStatus As Integer
            Dim retMessage As String = ""

            'If vaultClosing_500_note < 0 OrElse
            '   vaultClosing_200_note < 0 OrElse
            '   vaultClosing_100_note < 0 OrElse
            '   vaultClosing_50_note < 0 OrElse
            '   vaultClosing_20_note < 0 OrElse
            '   vaultClosing_10_note < 0 OrElse
            '   vaultClosing_5_note < 0 OrElse
            '   vaultClosing_2_note < 0 OrElse
            '   vaultClosing_1_note < 0 OrElse
            '   vaultClosing_20_coin < 0 OrElse
            '   vaultClosing_10_coin < 0 OrElse
            '   vaultClosing_5_coin < 0 OrElse
            '   vaultClosing_2_coin < 0 OrElse
            '   vaultClosing_1_coin < 0 Then

            '    ClientScript.RegisterStartupScript(Me.GetType(), "NegativeClosingAlert", "alert('Error: Closing balance cannot be negative.');", True)
            'Else

            Using connection As New SqlConnection(ConfigurationManager.AppSettings("ConnectionString"))
                Using command As New SqlCommand("uspInsertVaultBalanceData_CDPVAULT", connection)
                    command.CommandType = CommandType.StoredProcedure


                    command.Parameters.AddWithValue("@previousVaultID", PreViousvaultID)
                    command.Parameters.AddWithValue("@billtocustomerid", billToCustomerId)
                    command.Parameters.AddWithValue("@branchid", branchId)
                    command.Parameters.AddWithValue("@vaultdate", vaultDate)


                    command.Parameters.AddWithValue("@vaultOpening_2000_note", vaultOpening_2000_note)
                    command.Parameters.AddWithValue("@vaultOpening_500_note", vaultOpening_500_note)
                    command.Parameters.AddWithValue("@vaultOpening_200_note", vaultOpening_200_note)
                    command.Parameters.AddWithValue("@vaultOpening_100_note", vaultOpening_100_note)
                    command.Parameters.AddWithValue("@vaultOpening_50_note", vaultOpening_50_note)
                    command.Parameters.AddWithValue("@vaultOpening_20_note", vaultOpening_20_note)
                    command.Parameters.AddWithValue("@vaultOpening_10_note", vaultOpening_10_note)
                    command.Parameters.AddWithValue("@vaultOpening_5_note", vaultOpening_5_note)
                    command.Parameters.AddWithValue("@vaultOpening_2_note", vaultOpening_2_note)
                    command.Parameters.AddWithValue("@vaultOpening_1_note", vaultOpening_1_note)
                    command.Parameters.AddWithValue("@vaultOpening_20_coin", vaultOpening_20_coin)
                    command.Parameters.AddWithValue("@vaultOpening_10_coin", vaultOpening_10_coin)
                    command.Parameters.AddWithValue("@vaultOpening_5_coin", vaultOpening_5_coin)
                    command.Parameters.AddWithValue("@vaultOpening_2_coin", vaultOpening_2_coin)
                    command.Parameters.AddWithValue("@vaultOpening_1_coin", vaultOpening_1_coin)

                    command.Parameters.AddWithValue("@pickup_2000_note", pickup_2000_note)
                    command.Parameters.AddWithValue("@pickup_500_note", pickup_500_note)
                    command.Parameters.AddWithValue("@pickup_200_note", pickup_200_note)
                    command.Parameters.AddWithValue("@pickup_100_note", pickup_100_note)
                    command.Parameters.AddWithValue("@pickup_50_note", pickup_50_note)
                    command.Parameters.AddWithValue("@pickup_20_note", pickup_20_note)
                    command.Parameters.AddWithValue("@pickup_10_note", pickup_10_note)
                    command.Parameters.AddWithValue("@pickup_5_note", pickup_5_note)
                    command.Parameters.AddWithValue("@pickup_2_note", pickup_2_note)
                    command.Parameters.AddWithValue("@pickup_1_note", pickup_1_note)
                    command.Parameters.AddWithValue("@pickup_20_coin", pickup_20_coin)
                    command.Parameters.AddWithValue("@pickup_10_coin", pickup_10_coin)
                    command.Parameters.AddWithValue("@pickup_5_coin", pickup_5_coin)
                    command.Parameters.AddWithValue("@pickup_2_coin", pickup_2_coin)
                    command.Parameters.AddWithValue("@pickup_1_coin", pickup_1_coin)

                    command.Parameters.AddWithValue("@DeliveryDeposit_2000_note", DeliveryDeposit_2000_note)
                    command.Parameters.AddWithValue("@DeliveryDeposit_500_note", DeliveryDeposit_500_note)
                    command.Parameters.AddWithValue("@DeliveryDeposit_200_note", DeliveryDeposit_200_note)
                    command.Parameters.AddWithValue("@DeliveryDeposit_100_note", DeliveryDeposit_100_note)
                    command.Parameters.AddWithValue("@DeliveryDeposit_50_note", DeliveryDeposit_50_note)
                    command.Parameters.AddWithValue("@DeliveryDeposit_20_note", DeliveryDeposit_20_note)
                    command.Parameters.AddWithValue("@DeliveryDeposit_10_note", DeliveryDeposit_10_note)
                    command.Parameters.AddWithValue("@DeliveryDeposit_5_note", DeliveryDeposit_5_note)
                    command.Parameters.AddWithValue("@DeliveryDeposit_2_note", DeliveryDeposit_2_note)
                    command.Parameters.AddWithValue("@DeliveryDeposit_1_note", DeliveryDeposit_1_note)
                    command.Parameters.AddWithValue("@DeliveryDeposit_20_coin", DeliveryDeposit_20_coin)
                    command.Parameters.AddWithValue("@DeliveryDeposit_10_coin", DeliveryDeposit_10_coin)
                    command.Parameters.AddWithValue("@DeliveryDeposit_5_coin", DeliveryDeposit_5_coin)
                    command.Parameters.AddWithValue("@DeliveryDeposit_2_coin", DeliveryDeposit_2_coin)
                    command.Parameters.AddWithValue("@DeliveryDeposit_1_coin", DeliveryDeposit_1_coin)

                    command.Parameters.AddWithValue("@vaultClosing_2000_note", vaultClosing_2000_note)
                    command.Parameters.AddWithValue("@vaultClosing_500_note", vaultClosing_500_note)
                    command.Parameters.AddWithValue("@vaultClosing_200_note", vaultClosing_200_note)
                    command.Parameters.AddWithValue("@vaultClosing_100_note", vaultClosing_100_note)
                    command.Parameters.AddWithValue("@vaultClosing_50_note", vaultClosing_50_note)
                    command.Parameters.AddWithValue("@vaultClosing_20_note", vaultClosing_20_note)
                    command.Parameters.AddWithValue("@vaultClosing_10_note", vaultClosing_10_note)
                    command.Parameters.AddWithValue("@vaultClosing_5_note", vaultClosing_5_note)
                    command.Parameters.AddWithValue("@vaultClosing_2_note", vaultClosing_2_note)
                    command.Parameters.AddWithValue("@vaultClosing_1_note", vaultClosing_1_note)
                    command.Parameters.AddWithValue("@vaultClosing_20_coin", vaultClosing_20_coin)
                    command.Parameters.AddWithValue("@vaultClosing_10_coin", vaultClosing_10_coin)
                    command.Parameters.AddWithValue("@vaultClosing_5_coin", vaultClosing_5_coin)
                    command.Parameters.AddWithValue("@vaultClosing_2_coin", vaultClosing_2_coin)
                    command.Parameters.AddWithValue("@vaultClosing_1_coin", vaultClosing_1_coin)
                    command.Parameters.AddWithValue("@addedby", Addedby)



                    command.Parameters.Add("@retStatus", SqlDbType.Int).Direction = ParameterDirection.Output
                    command.Parameters.Add("@retMessage", SqlDbType.VarChar, 1000).Direction = ParameterDirection.Output
                    connection.Open()
                    command.ExecuteNonQuery()

                    retStatus = Convert.ToInt32(command.Parameters("@retStatus").Value)
                    retMessage = Convert.ToString(command.Parameters("@retMessage").Value)
                End Using

            End Using
            'End If

            If retStatus = 1 Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMessage", "alert('" & retMessage & "');", True)
            Else
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMessage", "alert('Error: " & retMessage & "');", True)
            End If

        End Sub

        Protected Sub btnviewmis_Click(ByVal sender As Object, ByVal e As EventArgs)
            Dim inputDate As String = txtVaultdate.Text

            If String.IsNullOrEmpty(inputDate) Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMessage", "alert('Please enter a date.');", True)
                Return
            End If

            Dim parsedDate As DateTime
            If Not DateTime.TryParseExact(inputDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, parsedDate) Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "alertMessage", "alert('Please enter a date in the format dd/MM/yyyy.');", True)
                Return
            End If
            Dim vaultDate As String = parsedDate.ToString("MM-dd-yyyy")
			Dim branchid As String = ddlbranch.SelectedValue.ToString()

            'Response.Redirect("~/vaultbalance/ViewNKGSBMIS.aspx?vaultDate=" & Server.UrlEncode(vaultDate))
			Response.Redirect("~/vaultbalance/ViewNKGSBMIS.aspx?vaultDate=" & vaultDate & "&branchid=" & branchid )
        End Sub

        Protected Sub redirectToDefault(ByVal sender As Object, ByVal e As EventArgs)
            Response.Redirect("~/Vaultbalance/FrmVaultBalanceMainListing.aspx")
        End Sub


        Private Sub GetDataEntry(ByVal vaultid As String)

            Dim connectionstring As String = ConfigurationManager.AppSettings("ConnectionString")
            Dim query As String = "uspGetVaultEntry_CDPVAULT"

            Using connection As New SqlConnection(connectionstring)
                Using command As New SqlCommand(query, connection)
                    command.CommandType = CommandType.StoredProcedure
                    command.Parameters.AddWithValue("@vaultid", vaultid)


                    connection.Open()
                    Dim dataTable As New DataTable()
                    dataTable.Load(command.ExecuteReader())

                    If dataTable.Rows.Count > 0 Then

                        'Opening Balance
                        txt500Note_OP.Text = dataTable.Rows(0)("vaultOpening_500_note").ToString()
                        txt200Note_OP.Text = dataTable.Rows(0)("vaultOpening_200_note").ToString()
                        txt100Note_OP.Text = dataTable.Rows(0)("vaultOpening_100_note").ToString()
                        txt50Note_OP.Text = dataTable.Rows(0)("vaultOpening_50_note").ToString()
                        txt20Note_OP.Text = dataTable.Rows(0)("vaultOpening_20_note").ToString()
                        txt10Note_OP.Text = dataTable.Rows(0)("vaultOpening_10_note").ToString()
                        txt5Note_OP.Text = dataTable.Rows(0)("vaultOpening_5_note").ToString()
                        txt2Note_OP.Text = dataTable.Rows(0)("vaultOpening_2_note").ToString()
                        txt1Note_OP.Text = dataTable.Rows(0)("vaultOpening_1_note").ToString()
                        txt20Coin_OP.Text = dataTable.Rows(0)("vaultOpening_20_coin").ToString()
                        txt10Coin_OP.Text = dataTable.Rows(0)("vaultOpening_10_coin").ToString()
                        txt5Coin_OP.Text = dataTable.Rows(0)("vaultOpening_5_coin").ToString()
                        txt2Coin_OP.Text = dataTable.Rows(0)("vaultOpening_2_coin").ToString()
                        txt1Coin_OP.Text = dataTable.Rows(0)("vaultOpening_1_coin").ToString()


                        read500Note_OP.Text = dataTable.Rows(0)("vaultOpening_500_amt").ToString()
                        read200Note_OP.Text = dataTable.Rows(0)("vaultOpening_200_amt").ToString()
                        read100Note_OP.Text = dataTable.Rows(0)("vaultOpening_100_amt").ToString()
                        read50Note_OP.Text = dataTable.Rows(0)("vaultOpening_50_amt").ToString()
                        read20Note_OP.Text = dataTable.Rows(0)("vaultOpening_20_amt").ToString()
                        read10Note_OP.Text = dataTable.Rows(0)("vaultOpening_10_amt").ToString()
                        read5Note_OP.Text = dataTable.Rows(0)("vaultOpening_5_amt").ToString()
                        read2Note_OP.Text = dataTable.Rows(0)("vaultOpening_2_amt").ToString()
                        read1Note_OP.Text = dataTable.Rows(0)("vaultOpening_1_amt").ToString()
                        read20Coin_OP.Text = dataTable.Rows(0)("vaultOpening_20_Coin_amt").ToString()
                        read10Coin_OP.Text = dataTable.Rows(0)("vaultOpening_10_Coin_amt").ToString()
                        read5Coin_OP.Text = dataTable.Rows(0)("vaultOpening_5_Coin_amt").ToString()
                        read2Coin_OP.Text = dataTable.Rows(0)("vaultOpening_2_Coin_amt").ToString()
                        read1Coin_OP.Text = dataTable.Rows(0)("vaultOpening_1_Coin_amt").ToString()


                        'Pickup Entry
                        txt500Note_IN.Text = dataTable.Rows(0)("Pickup_500_note").ToString()
                        txt200Note_IN.Text = dataTable.Rows(0)("Pickup_200_note").ToString()
                        txt100Note_IN.Text = dataTable.Rows(0)("Pickup_100_note").ToString()
                        txt50Note_IN.Text = dataTable.Rows(0)("Pickup_50_note").ToString()
                        txt20Note_IN.Text = dataTable.Rows(0)("Pickup_20_note").ToString()
                        txt10Note_IN.Text = dataTable.Rows(0)("Pickup_10_note").ToString()
                        txt5Note_IN.Text = dataTable.Rows(0)("Pickup_5_note").ToString()
                        txt2Note_IN.Text = dataTable.Rows(0)("Pickup_2_note").ToString()
                        txt1Note_IN.Text = dataTable.Rows(0)("Pickup_1_note").ToString()
                        txt20Coin_IN.Text = dataTable.Rows(0)("Pickup_20_coin").ToString()
                        txt10Coin_IN.Text = dataTable.Rows(0)("Pickup_10_coin").ToString()
                        txt5Coin_IN.Text = dataTable.Rows(0)("Pickup_5_coin").ToString()
                        txt2Coin_IN.Text = dataTable.Rows(0)("Pickup_2_coin").ToString()
                        txt1Coin_IN.Text = dataTable.Rows(0)("Pickup_1_coin").ToString()


                        read500Note_IN.Text = dataTable.Rows(0)("Pickup_500_Amt").ToString()
                        read200Note_IN.Text = dataTable.Rows(0)("Pickup_200_Amt").ToString()
                        read100Note_IN.Text = dataTable.Rows(0)("Pickup_100_Amt").ToString()
                        read50Note_IN.Text = dataTable.Rows(0)("Pickup_50_Amt").ToString()
                        read20Note_IN.Text = dataTable.Rows(0)("Pickup_20_Amt").ToString()
                        read10Note_IN.Text = dataTable.Rows(0)("Pickup_10_Amt").ToString()
                        read5Note_IN.Text = dataTable.Rows(0)("Pickup_5_Amt").ToString()
                        read2Note_IN.Text = dataTable.Rows(0)("Pickup_2_Amt").ToString()
                        read1Note_IN.Text = dataTable.Rows(0)("Pickup_1_Amt").ToString()
                        read20Coin_IN.Text = dataTable.Rows(0)("Pickup_20_Coin_Amt").ToString()
                        read10Coin_IN.Text = dataTable.Rows(0)("Pickup_10_Coin_Amt").ToString()
                        read5Coin_IN.Text = dataTable.Rows(0)("Pickup_5_Coin_Amt").ToString()
                        read2Coin_IN.Text = dataTable.Rows(0)("Pickup_2_Coin_Amt").ToString()
                        read1Coin_IN.Text = dataTable.Rows(0)("Pickup_1_Coin_Amt").ToString()


                        'vault Out
                        txt500Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_500_note").ToString()
                        txt200Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_200_note").ToString()
                        txt100Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_100_note").ToString()
                        txt50Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_50_note").ToString()
                        txt20Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_20_note").ToString()
                        txt10Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_10_note").ToString()
                        txt5Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_5_note").ToString()
                        txt2Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_2_note").ToString()
                        txt1Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_1_note").ToString()
                        txt20Coin_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_20_coin").ToString()
                        txt10Coin_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_10_coin").ToString()
                        txt5Coin_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_5_coin").ToString()
                        txt2Coin_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_2_coin").ToString()
                        txt1Coin_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_1_coin").ToString()


                        read500Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_500_Amt").ToString()
                        read200Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_200_Amt").ToString()
                        read100Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_100_Amt").ToString()
                        read50Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_50_Amt").ToString()
                        read20Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_20_Amt").ToString()
                        read10Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_10_Amt").ToString()
                        read5Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_5_Amt").ToString()
                        read2Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_2_Amt").ToString()
                        read1Note_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_1_Amt").ToString()
                        read20Coin_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_20_Coin_Amt").ToString()
                        read10Coin_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_10_Coin_Amt").ToString()
                        read5Coin_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_5_Coin_Amt").ToString()
                        read2Coin_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_2_Coin_Amt").ToString()
                        read1Coin_OUT.Text = dataTable.Rows(0)("DeliveryDeposit_1_Coin_Amt").ToString()


                        'Closing Balance
                        txt500Note_Closing.Text = dataTable.Rows(0)("vaultClosing_500_note").ToString()
                        txt200Note_Closing.Text = dataTable.Rows(0)("vaultClosing_200_note").ToString()
                        txt100Note_Closing.Text = dataTable.Rows(0)("vaultClosing_100_note").ToString()
                        txt50Note_Closing.Text = dataTable.Rows(0)("vaultClosing_50_note").ToString()
                        txt20Note_Closing.Text = dataTable.Rows(0)("vaultClosing_20_note").ToString()
                        txt10Note_Closing.Text = dataTable.Rows(0)("vaultClosing_10_note").ToString()
                        txt5Note_Closing.Text = dataTable.Rows(0)("vaultClosing_5_note").ToString()
                        txt2Note_Closing.Text = dataTable.Rows(0)("vaultClosing_2_note").ToString()
                        txt1Note_Closing.Text = dataTable.Rows(0)("vaultClosing_1_note").ToString()
                        txt20Coin_Closing.Text = dataTable.Rows(0)("vaultClosing_20_coin").ToString()
                        txt10Coin_Closing.Text = dataTable.Rows(0)("vaultClosing_10_coin").ToString()
                        txt5Coin_Closing.Text = dataTable.Rows(0)("vaultClosing_5_coin").ToString()
                        txt2Coin_Closing.Text = dataTable.Rows(0)("vaultClosing_2_coin").ToString()
                        txt1Coin_Closing.Text = dataTable.Rows(0)("vaultClosing_1_coin").ToString()


                        read500Note_Closing.Text = dataTable.Rows(0)("vaultClosing_500_Amt").ToString()
                        read200Note_Closing.Text = dataTable.Rows(0)("vaultClosing_200_Amt").ToString()
                        read100Note_Closing.Text = dataTable.Rows(0)("vaultClosing_100_Amt").ToString()
                        read50Note_Closing.Text = dataTable.Rows(0)("vaultClosing_50_Amt").ToString()
                        read20Note_Closing.Text = dataTable.Rows(0)("vaultClosing_20_Amt").ToString()
                        read10Note_Closing.Text = dataTable.Rows(0)("vaultClosing_10_Amt").ToString()
                        read5Note_Closing.Text = dataTable.Rows(0)("vaultClosing_5_Amt").ToString()
                        read2Note_Closing.Text = dataTable.Rows(0)("vaultClosing_2_Amt").ToString()
                        read1Note_Closing.Text = dataTable.Rows(0)("vaultClosing_1_Amt").ToString()
                        read20Coin_Closing.Text = dataTable.Rows(0)("vaultClosing_20_Coin_Amt").ToString()
                        read10Coin_Closing.Text = dataTable.Rows(0)("vaultClosing_10_Coin_Amt").ToString()
                        read5Coin_Closing.Text = dataTable.Rows(0)("vaultClosing_5_Coin_Amt").ToString()
                        read2Coin_Closing.Text = dataTable.Rows(0)("vaultClosing_2_Coin_Amt").ToString()
                        read1Coin_Closing.Text = dataTable.Rows(0)("vaultClosing_1_Coin_Amt").ToString()

                        'Assign values

                        txtOpenBalanceTotal.Text = dataTable.Rows(0)("vaultOpening_Total_note_Pcs").ToString()
                        readOpenBalanceTotal.Text = dataTable.Rows(0)("vaultOpening_Total_Amt").ToString()

                        txtVaultInTotal.Text = dataTable.Rows(0)("Pickup_Total_note_Pcs").ToString()
                        readVaultInTotal.Text = dataTable.Rows(0)("Pickup_Total_Amt").ToString()

                        txtVaultOutTotal.Text = dataTable.Rows(0)("DeliveryDeposit_Total_note_Pcs").ToString()
                        readVaultOutTotal.Text = dataTable.Rows(0)("DeliveryDeposit_Total_Amt").ToString()

                        txtVaultClosingTotal.Text = dataTable.Rows(0)("vaultClosing_Total_note_Pcs").ToString()
                        readVaultClosingTotal.Text = dataTable.Rows(0)("vaultClosing_Total_Amt").ToString()


                    Else
                        ClientScript.RegisterStartupScript(Me.GetType(), "NoDataAlert", "alert('No data found.');", True)
                    End If

                End Using
            End Using
        End Sub



    End Class
End Namespace