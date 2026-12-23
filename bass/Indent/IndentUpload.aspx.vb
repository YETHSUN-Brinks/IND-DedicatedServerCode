Imports System.Data.SqlClient
Imports System.Xml.Linq
Imports System.Data.OleDb
Imports System.Collections.Generic
Imports System.Data
Imports System.IO

Partial Class IndentUpload
    Inherits System.Web.UI.Page
    Dim ClaimWithoutErrorNotUpdated As Integer
    Private ViewFlag As Boolean
    Dim dsnew As New DataSet()
    Shared dt2 As New DataTable("ValidIndent")
    Shared dt3 As New DataTable("ProblematicIndent")
    Shared _IsExcelValid As Boolean = True

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Try
            Dim RetValue As Integer
            If Not Page.IsPostBack Then

                grvExcelData.Visible = True
                ' Call BindBlankGrid()

                lblProIndent.Visible = False
                lblNonProIndent.Visible = False
                'btnOverWrite.Visible = False
                'btnAddAsNew.Visible = False
                BtnSubmit.Enabled = True
                btnclose.Attributes.Add("onclick", "cancelme('IndentMainList.aspx');")
                'btnclose.Attributes.Add("onclick", "alert('hi')")               

            End If
        Catch ex As Exception
            'Call TrapError(ex)
        Finally
            If ViewFlag Then Server.Transfer("../blankpage.aspx")
        End Try
    End Sub

    Private Sub BindBlankGrid()
        Try
            Dim con As New SqlConnection(Convert.ToString(ConfigurationManager.AppSettings("connectionString")))

            If con.State = ConnectionState.Closed Then
                con.Open()
            End If

            Dim IndentData As String = " "
            Dim cmd1 As New SqlCommand("SP_ValidateIndentDataX", con)
            cmd1.CommandType = CommandType.StoredProcedure
            cmd1.CommandTimeout = 999999
            cmd1.Parameters.Add("@IndentData", SqlDbType.Xml)
            cmd1.Parameters("@IndentData").Value = Convert.ToString(IndentData)
            cmd1.Parameters.AddWithValue("@UserID", Convert.ToString(Session("UserID")))
            Dim rdr = cmd1.ExecuteReader()

            Dim ds1 As New DataSet()
            Dim dt1 As New DataTable("ValidatedIndent")
            dt1.Load(rdr)
            ds1.Tables.Add(dt1)
            Dim dr As DataRow
            dr = dt1.NewRow()
            dt1.Rows.Add(dr)
            grvExcelData.DataSource = dt1
            grvExcelData.DataBind()
        Catch ex As Exception

        End Try

    End Sub

    Protected Sub btnUpload_Click(ByVal sender As Object, ByVal e As EventArgs)
        Session("File") = Nothing
        Lblmsg.Text = ""
        Lblmsg.Visible = False
        Dim IsColoumValid As Boolean = True
        Dim isEmpty As Boolean = True
        Dim result As Boolean = True

        btnOverWrite.Visible = False
        grvExcelData.Visible = True
        Try
            dt2 = Nothing
            'BtnSubmit.Enabled = True
            lblNonProIndent.Visible = False
            grvNonProIndent.Visible = False

            If (txtFilePath.HasFile) Then
                Dim conn As New OleDbConnection()
                Dim cmd As New OleDbCommand()
                Dim da As New OleDbDataAdapter()
                Dim ds As New DataSet()
                Dim query As String = Nothing
                Dim connString As String = ""
                Dim strFileName As String = DateTime.Now.ToString("ddMMyyyy_HHmmss")

                Dim strFileType As String = System.IO.Path.GetExtension(txtFilePath.FileName).ToString().ToLower()
                ' Session("File") = (strFileName & strFileType & "~") + txtFilePath.FileName


                Dim path As String = ""
                path = ConfigurationManager.AppSettings("IndentFilePath")
                Dim servername As String = ConfigurationManager.AppSettings("IndentFileName")
                Dim FolderDate As String = path & "\" & DateTime.Now.ToString("ddMMyyyy")
                Dim filename As String = System.IO.Path.GetFileName(txtFilePath.PostedFile.FileName)


                If strFileType = ".xls" OrElse strFileType = ".xlsx" Then
                    If Directory.Exists(FolderDate) Then
                        Dim FullPath As String = String.Format("{0}\{1}", FolderDate, servername & strFileName & strFileType)
                        txtFilePath.SaveAs(FullPath)
                        Session("File") = FullPath
                    Else
                        Directory.CreateDirectory(FolderDate)
                        Dim FullPath As String = String.Format("{0}\{1}", FolderDate, servername & strFileName & strFileType)
                        txtFilePath.SaveAs(FullPath)
                        Session("File") = FullPath
                    End If


                    'Dim path As String = ""
                    'path = ConfigurationManager.AppSettings("SLAPathTest")
                    '  Dim file As HttpPostedFile = fuUploadSLA.PostedFile

                    'Dim FullPath As String = String.Format("{0}\{1}", path, filename)
                    'Dim file As HttpPostedFile = fuUploadSLA.PostedFile

                    'file.SaveAs(FullPath)
                    ' txtFilePath.SaveAs(Server.MapPath("~/UploadedExcel/" & strFileName & strFileType))


                    Dim newdt As New DataTable("IndentTable")
                    newdt.Columns.Add("CustAtmNumber", GetType(String))
                    newdt.Columns.Add("IndentDate", GetType(DateTime))
                    newdt.Columns.Add("ReplenishmentDate", GetType(DateTime))
                    newdt.Columns.Add("RequestedAmount", GetType(Decimal))
                    newdt.Columns.Add("DenoAmt2000", GetType(Integer))
                    newdt.Columns.Add("DenoAmt1000", GetType(Integer))
                    newdt.Columns.Add("DenoAmt500", GetType(Integer))
                    newdt.Columns.Add("DenoAmt200", GetType(Integer))
                    newdt.Columns.Add("DenoAmt100", GetType(Integer))
                    newdt.Columns.Add("DenoAmt50", GetType(Integer))
                    newdt.Columns.Add("OrderNo", GetType(String))
                    newdt.Columns.Add("ReplenishmentType", GetType(String))
                    newdt.Columns.Add("Location", GetType(String))
                    newdt.Columns.Add("ProblemIDs", GetType(String))
                    newdt.Columns.Add("isProblemetic", GetType(Integer))
                    newdt.Columns.Add("isDuplicate", GetType(Integer))
                    newdt.Columns.Add("indentId", GetType(Integer))
                    newdt.Columns.Add("Servicetypeid", GetType(Integer))

                    If strFileType.Trim() = ".xlsx" OrElse strFileType.Trim() = ".xls" Then
                        ' connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + (Server.MapPath("~/UploadedExcel/" & strFileName & strFileType)) & ";Extended Properties=""Excel 12.0;HDR=Yes;IMEX=2"""
                        connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Session("File") & ";Extended Properties=""Excel 12.0;HDR=Yes;IMEX=2"""
                    End If
                    query = "SELECT  * FROM [Sheet1$]"
                    Dim exDT As New DataTable()
                    Dim exDA As New OleDbDataAdapter(query, connString)
                    exDA.Fill(exDT)
                    'Create the connection object
                    conn = New OleDbConnection(connString)

                    'Open connection
                    If conn.State = ConnectionState.Closed Then
                        conn.Open()
                    End If

                    'Create the command object
                    cmd = New OleDbCommand(query, conn)
                    da = New OleDbDataAdapter(cmd)
                    ds = New DataSet()
                    da.Fill(ds)
                    conn.Close()


                    Dim dt As DataTable = ds.Tables(0)


                    'column name validation 14-11-2016

                    For index = 0 To dt.Columns.Count - 1

                        If index = 0 And dt.Columns(index).ColumnName <> "ATM Id" Then

                            Lblmsg.Text = " Column Name of Column " + Convert.ToString(index + 1) + "  should be 'ATM Id'. Please check in Upload Format Sample "
                            IsColoumValid = False
                            Lblmsg.Visible = True
                            Lblmsg.ForeColor = System.Drawing.Color.Red

                            Return
                        ElseIf index = 1 And dt.Columns(index).ColumnName <> "Indent Date(MM/DD/YYYY)" Then

                            Lblmsg.Text = " Column Name of Column " + Convert.ToString(index + 1) + "  should be 'Indent Date(MM/DD/YYYY)'. Please check in Upload Format Sample "
                            IsColoumValid = False
                            Lblmsg.Visible = True
                            Lblmsg.ForeColor = System.Drawing.Color.Red
                            Return

                        ElseIf index = 2 And dt.Columns(index).ColumnName <> "Replenishment Date" Then

                            Lblmsg.Text = " Column Name of column " + Convert.ToString(index + 1) + "  should be 'Replenishment Date'. Please check in Upload Format Sample "
                            IsColoumValid = False
                            Lblmsg.Visible = True
                            Lblmsg.ForeColor = System.Drawing.Color.Red
                            Return

                        ElseIf index = 3 And dt.Columns(index).ColumnName <> "Requested Amount" Then

                            Lblmsg.Text = " Column Name of Column " + Convert.ToString(index + 1) + "  should be 'Requested Amount'. Please check in Upload Format Sample "

                            IsColoumValid = False
                            Lblmsg.Visible = True
                            Lblmsg.ForeColor = System.Drawing.Color.Red
                            Return

                        ElseIf index = 4 And dt.Columns(index).ColumnName <> "50" Then

                            Lblmsg.Text = " Column Name of Column " + Convert.ToString(index + 1) + "  should be '50'. Please check in Upload Format Sample "
                            IsColoumValid = False
                            Lblmsg.Visible = True
                            Lblmsg.ForeColor = System.Drawing.Color.Red

                            Return

                        ElseIf index = 5 And dt.Columns(index).ColumnName <> "100" Then

                            Lblmsg.Text = " Column Name of  Column " + Convert.ToString(index + 1) + "  should be '100'. Please check in Upload Format Sample "
                            IsColoumValid = False
                            Lblmsg.Visible = True
                            Lblmsg.ForeColor = System.Drawing.Color.Red
                            Return
                        ElseIf index = 6 And dt.Columns(index).ColumnName <> "200" Then

                            'Lblmsg.Text = " Column Name of  Column " + Convert.ToString(index + 1) + "  should be '200'. Please check in Upload Format Sample "
			    Lblmsg.Text = "Please check Upload Format,'200' Denomination is missing,Download with 'New' and try again."
                            IsColoumValid = False
                            Lblmsg.Visible = True
                            Lblmsg.ForeColor = System.Drawing.Color.Red
                            Return

                        ElseIf index = 7 And dt.Columns(index).ColumnName <> "500" Then

                            Lblmsg.Text = " Column Name of  Column " + Convert.ToString(index + 1) + "  should be '500'. Please check in Upload Format Sample "
                            IsColoumValid = False
                            Lblmsg.Visible = True
                            Lblmsg.ForeColor = System.Drawing.Color.Red
                            Return

                        ElseIf index = 8 And dt.Columns(index).ColumnName <> "1000" Then

                            Lblmsg.Text = " Column Name of  Column " + Convert.ToString(index + 1) + "  should be '1000'. Please check in Upload Format Sample "
                            IsColoumValid = False
                            Lblmsg.Visible = True
                            Lblmsg.ForeColor = System.Drawing.Color.Red
                            Return

                        ElseIf index = 9 And dt.Columns(index).ColumnName <> "2000" Then

                            Lblmsg.Text = " Column Name of  Column " + Convert.ToString(index + 1) + "  should be '2000'. Please check in Upload Format Sample "
                            IsColoumValid = False
                            Lblmsg.Visible = True
                            Lblmsg.ForeColor = System.Drawing.Color.Red
                            Return

                        ElseIf index = 10 And dt.Columns(index).ColumnName <> "Order No" Then

                            Lblmsg.Text = " Column Name of  Column " + Convert.ToString(index + 1) + "  should be 'Order No'. Please check in Upload Format Sample "
                            IsColoumValid = False
                            Lblmsg.Visible = True
                            Lblmsg.ForeColor = System.Drawing.Color.Red
                            Return

                        ElseIf index = 11 And dt.Columns(index).ColumnName <> "Replenishment Type" Then

                            Lblmsg.Text = " Column Name of  Column  " + Convert.ToString(index + 1) + "  should be 'Replenishment Type'. Please check in Upload Format Sample "
                            IsColoumValid = False
                            Lblmsg.Visible = True
                            Lblmsg.ForeColor = System.Drawing.Color.Red
                            Return

                        ElseIf index = 12 And dt.Columns(index).ColumnName <> "City" Then

                            Lblmsg.Text = " Column Name of  Column  " + Convert.ToString(index + 1) + "  should be 'City'. Please check in Upload Format Sample "
                            IsColoumValid = False
                            Lblmsg.Visible = True
                            Lblmsg.ForeColor = System.Drawing.Color.Red
                            Return


                        End If


                    Next


                    'column name validation 14-11-2016



                    If dt.Columns.Count < 13 Then
                        'Check for atleast 15 columns in excel
                        IsColoumValid = False
                        Lblmsg.Visible = True

                        Lblmsg.Text = "Uploaded Excel File is not in proper format.Download Indent Upload Format From System."
                        Lblmsg.ForeColor = System.Drawing.Color.Red
                        'grvExcelData.Height = 10
                        Return
                    ElseIf IsColoumValid = True Then

                        Try
                            dt = dt.Rows.Cast(Of DataRow)().Where(Function(row) Not row.ItemArray.All(Function(field) TypeOf field Is System.DBNull OrElse String.Compare(TryCast(field, String).Trim(), String.Empty) = 0)).CopyToDataTable()
                        Catch ex As Exception
                        End Try

                        'For i As Integer = 0 To dt.Rows.Count - 1
                        '    isEmpty = True
                        '    For j As Integer = 0 To dt.Columns.Count - 1
                        '        'Checks for the Empty row.
                        '        If String.IsNullOrEmpty(Convert.ToString(dt.Rows(i)(j))) = False Then
                        '            isEmpty = False
                        '        End If
                        '    Next
                        '    If isEmpty = True Then
                        '        'removes the empty row.
                        '        dt.Rows.RemoveAt(i)
                        '        i -= 1
                        '    End If
                        'Next

                        For i As Integer = 0 To dt.Rows.Count - 1
                            Dim dr As DataRow = newdt.NewRow()

                            dr("CustAtmNumber") = dt.Rows(i)(0)
                            dr("IndentDate") = dt.Rows(i)(1)
                            dr("ReplenishmentDate") = dt.Rows(i)(2)
                            dr("RequestedAmount") = dt.Rows(i)(3)
                            dr("DenoAmt2000") = IIf(dt.Rows(i)(9) Is DBNull.Value, 0, dt.Rows(i)(9))
                            dr("DenoAmt1000") = IIf(dt.Rows(i)(8) Is DBNull.Value, 0, dt.Rows(i)(8))
                            dr("DenoAmt500") = IIf(dt.Rows(i)(7) Is DBNull.Value, 0, dt.Rows(i)(7)) 'Convert.ToInt64(dt.Rows(i)(5))
                            dr("DenoAmt200") = IIf(dt.Rows(i)(6) Is DBNull.Value, 0, dt.Rows(i)(6)) 'Convert.ToInt64(dt.Rows(i)(5))
                            dr("DenoAmt100") = IIf(dt.Rows(i)(5) Is DBNull.Value, 0, dt.Rows(i)(5)) 'Convert.ToInt64(dt.Rows(i)(6))
                            dr("DenoAmt50") = IIf(dt.Rows(i)(4) Is DBNull.Value, 0, dt.Rows(i)(4))  'Convert.ToInt64(dt.Rows(i)(7))
                            dr("OrderNo") = dt.Rows(i)(10)
                            dr("ReplenishmentType") = dt.Rows(i)(11)
                            dr("Location") = dt.Rows(i)(12)
                            dr("ProblemIDs") = ""
                            dr("Servicetypeid") = 0
                            dr("isProblemetic") = 0
                            dr("isDuplicate") = 0
                            dr("indentId") = 0

                            newdt.Rows.Add(dr)
                        Next

                        Dim con As New SqlConnection(Convert.ToString(ConfigurationManager.AppSettings("connectionString")))

                        'newdt.Clear()
                        Dim newdt1 As New DataTable

                        'This will fetch only those ATM IDs which are in branches accessed by the current logged in User.
                        Dim myda As SqlDataAdapter
                        myda = New SqlDataAdapter("SP_GetAutorizedBranchAtmList", con)
                        myda.SelectCommand.CommandType = CommandType.StoredProcedure
                        myda.SelectCommand.Parameters.AddWithValue("@IndentFile", newdt)
                        myda.SelectCommand.Parameters.AddWithValue("@UserID", Convert.ToInt32(Session("UserID")))
                        myda.Fill(newdt1)

                        ' newdt.Clear()
                        'newdt = newdt1

                        If newdt1.Rows.Count = 0 Then
                            Lblmsg.Visible = True
                            Lblmsg.Text = "Indent not uploaded because file did not have any ATM ID belonging to your branch."
                            Lblmsg.ForeColor = Color.Red
                            btnOverWrite.Visible = False
                            Exit Sub
                        End If

                        Dim IsValid As Boolean = ValidateExcelFile(newdt)
                        Dim dtvalid As DataTable = newdt
                        Dim dtProblem As DataTable = newdt
                        dt3 = newdt

                        dtvalid.DefaultView.RowFilter = " ProblemIDs=''"
                        dtvalid = dtvalid.DefaultView.ToTable()

                        dt3.DefaultView.RowFilter = " ProblemIDs<>''"
                        dt3 = dt3.DefaultView.ToTable()

                        Dim TotalCount As Integer = 0
                        If IsValid = False Then
                            'SetLabels(newdt)
                            TotalCount = dt3.Rows.Count
                            lblProIndent.Visible = True
                            _IsExcelValid = IsValid
                            grvExcelData.DataSource = dt3
                            grvExcelData.DataBind()
                            grvExcelData.Visible = True
                            'btnOverWrite.Enabled = False
                            'BtnSubmit.Enabled = True
                        End If

                        If dt3.Select("ProblemIDs like 'Duplicate%'").Count > 0 Then
                            Lblmsg.Visible = True
                            Lblmsg.Text = "File contains duplicate ATM IDs, Please remove duplicate ATM IDs and try again."
                            Lblmsg.ForeColor = Color.Red
                            'BtnSubmit.Enabled = False
                            btnOverWrite.Visible = False
                            Exit Sub
                        End If

                        'ElseIf IsValid = True Then

                        Session("FinalData") = dtvalid
                        Dim IndentData As XElement = CreateXML(dtvalid)
                        TotalCount = dtvalid.Rows.Count

                        If con.State = ConnectionState.Closed Then
                            con.Open()
                        End If

                        Try

                            Dim cmd1 As New SqlCommand("SP_ValidateIndentDataX", con)
                            cmd1.CommandType = CommandType.StoredProcedure
                            cmd1.CommandTimeout = 999999
                            cmd1.Parameters.Add("@IndentData", SqlDbType.Xml)
                            cmd1.Parameters("@IndentData").Value = Convert.ToString(IndentData)
                            cmd1.Parameters.AddWithValue("@UserID", Convert.ToString(Session("UserID")))

                            Dim rdr = cmd1.ExecuteReader()

                            Dim ds1 As New DataSet()
                            Dim dt1 As New DataTable("ValidatedIndent")
                            dt1.Load(rdr)
                            ds1.Tables.Add(dt1)

                            ds1.Tables(0).DefaultView.RowFilter = " isProblemetic = 0 "
                            dt2 = ds1.Tables(0).DefaultView.ToTable()

                            ds1.Tables(0).DefaultView.RowFilter = " isProblemetic = 1 "
                            If dt3.Rows.Count <= 0 Then
                                'dt3.Merge(ds1.Tables(0).DefaultView.ToTable())
                                dt3 = ds1.Tables(0).DefaultView.ToTable()
                            End If


                            If dt2 IsNot Nothing Then
                                If (dt2.Rows.Count > 0) Then
                                    dt2.DefaultView.Sort = "isDuplicate desc"
                                    grvNonProIndent.DataSource = dt2.DefaultView.ToTable()
                                    grvNonProIndent.DataBind()
                                    grvNonProIndent.Visible = True
                                    lblNonProIndent.Visible = True

                                Else
                                    grvNonProIndent.DataSource = Nothing
                                    grvNonProIndent.DataBind()
                                    lblNonProIndent.Visible = False
                                    grvNonProIndent.Visible = False
                                    'BtnSubmit.Enabled = True
                                End If
                            End If


                            If dt3 IsNot Nothing Then
                                If dt3.Rows.Count > 0 Then
                                    grvExcelData.DataSource = dt3
                                    grvExcelData.DataBind()
                                    grvExcelData.Visible = True
                                    lblProIndent.Visible = True
                                Else
                                    grvExcelData.Visible = False
                                    lblProIndent.Visible = False
                                End If
                            End If

                            BtnSubmit_Click(Nothing, Nothing)

                            If grvNonProIndent.Rows.Count > 0 Then
                                btnOverWrite.Visible = True
                            Else
                                btnOverWrite.Visible = False
                            End If


                        Catch Ex As Exception
                            Lblmsg.Text = Ex.Message + vbLf & " Please contact your administrator."
                            'Lblmsg.Text = "Error Occured while uploading file. Please contact your administrator.";
                            Lblmsg.ForeColor = System.Drawing.Color.Red
                            Lblmsg.Visible = True
                            'grvExcelData.Height = 10
                        End Try
                        con.Close()

                        con.Dispose()
                        'End If
                        da.Dispose()
                        conn.Close()
                        conn.Dispose()
                    End If
                Else
                    Lblmsg.Text = "Only excel files allowed"
                    Lblmsg.ForeColor = System.Drawing.Color.Red
                    Lblmsg.Visible = True
                    Return

                End If
            Else
                Lblmsg.Text = "Please select the file."
                Lblmsg.ForeColor = System.Drawing.Color.Red
                Lblmsg.Visible = True
            End If
        Catch ex As Exception
            Lblmsg.Text = ex.ToString() + vbLf & " Please contact your administrator."
            Lblmsg.ForeColor = System.Drawing.Color.Red
            Lblmsg.Visible = True
            Return
        End Try

        btnUpload.Enabled = True
        'lblUploadWait.Visible = False
    End Sub



    Protected Sub BtnSubmit_Click(ByVal sender As Object, ByVal e As EventArgs)

        BtnSubmit.Enabled = True
        Dim _SaveItemCount As Integer
        Dim _AutoSaveItemCount As Integer
        Dim _IndentData As New XElement("IndentData")
        Dim _IndentDenoData As New XElement("IndentDataDeno")

        Dim con As New SqlConnection(Convert.ToString(ConfigurationManager.AppSettings("connectionString")))

        If con.State = ConnectionState.Closed Then
            con.Open()
        End If

        Try
            'If (rdbltype.SelectedItem.Value = 0) Then
            For Each i As GridViewRow In grvNonProIndent.Rows

                Dim _chk As CheckBox = TryCast(i.FindControl("ChkIndent"), CheckBox)
                Dim IndentId As String = TryCast(i.FindControl("lblIndent"), Label).Text

                Dim CustATmNo As String = TryCast(i.FindControl("Lblcustatmnumber"), Label).Text
                Dim indentDt As String = TryCast(i.FindControl("LblIndentdate"), Label).Text
                Dim ReplinishDt As String = TryCast(i.FindControl("LblReplenishmentDate"), Label).Text
                Dim loc As String = TryCast(i.FindControl("LblLocation"), Label).Text
                Dim ReqAmt As String = TryCast(i.FindControl("LblRequestedAmount"), Label).Text
                Dim orderNo As String = TryCast(i.FindControl("LblOrderNo"), Label).Text
                Dim repleType As String = TryCast(i.FindControl("LblReplenishmentType"), Label).Text
                Dim ProblemIDs As String = TryCast(i.FindControl("Label1"), Label).Text
                Dim isGenerated As String = TryCast(i.FindControl("lblisGenerated"), Label).Text

                Dim deno2000 As String
                Dim deno1000 As String
                Dim deno500 As String
                Dim deno200 As String
                Dim deno100 As String
                Dim deno50 As String

                If (rdbltype.SelectedItem.Value = 0) Then
                    deno2000 = TryCast(i.FindControl("LblDenoAmt2000"), Label).Text
                    deno1000 = TryCast(i.FindControl("LblDenoAmt1000"), Label).Text
                    deno500 = TryCast(i.FindControl("LblDenoAmt500"), Label).Text
                    deno200 = TryCast(i.FindControl("LblDenoAmt200"), Label).Text
                    deno100 = TryCast(i.FindControl("LblDenoAmt100"), Label).Text
                    deno50 = TryCast(i.FindControl("LblDenoAmt50"), Label).Text
                Else
                    deno2000 = Convert.ToString(Convert.ToInt64(TryCast(i.FindControl("LblDenoAmt2000"), Label).Text) * 2000)
                    deno1000 = Convert.ToString(Convert.ToInt64(TryCast(i.FindControl("LblDenoAmt1000"), Label).Text) * 1000)
                    deno500 = Convert.ToString(Convert.ToInt64(TryCast(i.FindControl("LblDenoAmt500"), Label).Text) * 500)
                    deno200 = Convert.ToString(Convert.ToInt64(TryCast(i.FindControl("LblDenoAmt200"), Label).Text) * 200)
                    deno100 = Convert.ToString(Convert.ToInt64(TryCast(i.FindControl("LblDenoAmt100"), Label).Text) * 100)
                    deno50 = Convert.ToString(Convert.ToInt64(TryCast(i.FindControl("LblDenoAmt50"), Label).Text) * 50)
                End If

                Dim _IndentDetail As XElement = Nothing

                Dim _Detail11 As XElement = Nothing
                Dim _Detail1 As XElement = Nothing
                Dim _Detail2 As XElement = Nothing
                Dim _Detail5 As XElement = Nothing
                Dim _Detail3 As XElement = Nothing
                Dim _Detail4 As XElement = Nothing

                Dim OverWriteFlag As Integer = 0

                If String.IsNullOrEmpty(IndentId) Then
                    OverWriteFlag = 0  'New data to insert 
                    _AutoSaveItemCount = _AutoSaveItemCount + 1
                ElseIf ProblemIDs = "Indent Already Exist with different amount." And isGenerated = "False" Then
                    OverWriteFlag = 2   'Manual overwrite
                Else
                    'If 'ProblemIDs = "" Or isGenerated = "1" Then
                    OverWriteFlag = 1   'Auto Overwrite system generated data 
                    _AutoSaveItemCount = _AutoSaveItemCount + 1
                End If

                _SaveItemCount = _SaveItemCount + 1

                'If (rdbltype.SelectedItem.Value = 0) Then

                Dim TotalPiece As Int32 = Convert.ToInt64(deno2000) / 2000 + Convert.ToInt64(deno1000) / 1000 + Convert.ToInt64(deno500) / 500 + Convert.ToInt64(deno200) / 200 + Convert.ToInt64(deno100) / 100 + Convert.ToInt64(deno50) / 50

                _IndentDetail = New XElement("Details", New XElement("indentid", IndentId), New XElement("CustAtmNumber", CustATmNo), New XElement("IndentDate", [String].Format([String].Format("{0:MM-dd-yyyy}", Convert.ToDateTime(indentDt)))), _
                 New XElement("ReplenishmentDate", [String].Format([String].Format("{0:MM-dd-yyyy}", Convert.ToDateTime(ReplinishDt)))), New XElement("Location", loc), New XElement("RequestedAmount", ReqAmt), New XElement("OrderNo", orderNo), _
                 New XElement("ReplenishmentType", repleType), New XElement("DenoAmt2000", deno2000), New XElement("DenoAmt1000", deno1000), New XElement("DenoAmt500", deno500), New XElement("DenoAmt200", deno200), New XElement("DenoAmt100", deno100), _
                 New XElement("DenoAmt50", deno50), New XElement("Servicetypeid", "0"), New XElement("TotalPiece", Convert.ToString(TotalPiece)), New XElement("Overwriteflag", OverWriteFlag))
                _IndentData.Add(_IndentDetail)

                Dim ReplinishmentDt As String = [String].Format([String].Format("{0:MM-dd-yyyy}", Convert.ToDateTime(ReplinishDt)))

                _Detail11 = New XElement("Details", New XElement("Indentid", IndentId), New XElement("CustAtmNumber", CustATmNo), New XElement("ReplenishmentDate", ReplinishmentDt), New XElement("Denomination", "2000"), New XElement("DenoAmount", deno2000), New XElement("Overwriteflag", OverWriteFlag))
                _Detail1 = New XElement("Details", New XElement("Indentid", IndentId), New XElement("CustAtmNumber", CustATmNo), New XElement("ReplenishmentDate", ReplinishmentDt), New XElement("Denomination", "1000"), New XElement("DenoAmount", deno1000), New XElement("Overwriteflag", OverWriteFlag))
                _Detail2 = New XElement("Details", New XElement("Indentid", IndentId), New XElement("CustAtmNumber", CustATmNo), New XElement("ReplenishmentDate", ReplinishmentDt), New XElement("Denomination", "500"), New XElement("DenoAmount", deno500), New XElement("Overwriteflag", OverWriteFlag))
                _Detail5 = New XElement("Details", New XElement("Indentid", IndentId), New XElement("CustAtmNumber", CustATmNo), New XElement("ReplenishmentDate", ReplinishmentDt), New XElement("Denomination", "200"), New XElement("DenoAmount", deno200), New XElement("Overwriteflag", OverWriteFlag))
                _Detail3 = New XElement("Details", New XElement("Indentid", IndentId), New XElement("CustAtmNumber", CustATmNo), New XElement("ReplenishmentDate", ReplinishmentDt), New XElement("Denomination", "100"), New XElement("DenoAmount", deno100), New XElement("Overwriteflag", OverWriteFlag))
                _Detail4 = New XElement("Details", New XElement("Indentid", IndentId), New XElement("CustAtmNumber", CustATmNo), New XElement("ReplenishmentDate", ReplinishmentDt), New XElement("Denomination", "50"), New XElement("DenoAmount", deno50), New XElement("Overwriteflag", OverWriteFlag))

                _IndentDenoData.Add(_Detail11, _Detail1, _Detail2, _Detail5, _Detail3, _Detail4)

                'End If

            Next

            If (_SaveItemCount > 0) Then
                If (_IndentData IsNot Nothing AndAlso _IndentDenoData IsNot Nothing) Then
                    Dim cmd1 As New SqlCommand("SP_InsertIndentDataX", con)
                    cmd1.CommandType = CommandType.StoredProcedure
                    cmd1.CommandTimeout = 999999

                    cmd1.Parameters.Add("@FileName", SqlDbType.NVarChar)
                    cmd1.Parameters("@FileName").Value = Convert.ToString(Session("File"))

                    cmd1.Parameters.Add("@Addedby", SqlDbType.Int)
                    cmd1.Parameters("@Addedby").Value = Convert.ToString(Session("UserId"))

                    cmd1.Parameters.Add("@Remarks", SqlDbType.NVarChar)
                    cmd1.Parameters("@Remarks").Value = Convert.ToString("")

                    cmd1.Parameters.Add("@IndentData", SqlDbType.Xml)
                    cmd1.Parameters("@IndentData").Value = Convert.ToString(_IndentData)

                    cmd1.Parameters.Add("@IndentDataDeno", SqlDbType.Xml)
                    cmd1.Parameters("@IndentDataDeno").Value = Convert.ToString(_IndentDenoData)

                    cmd1.Parameters.Add("@returnValue", SqlDbType.Int)
                    cmd1.Parameters("@returnValue").Direction = ParameterDirection.ReturnValue
                    Dim rdr = cmd1.ExecuteNonQuery()
                    Dim retval As Integer = 0
                    retval = Convert.ToInt32(cmd1.Parameters("@returnValue").Value)

                    If retval = 0 Then
                        grvNonProIndent.DataSource = Nothing
                        grvNonProIndent.DataBind()

                        If _AutoSaveItemCount > 0 Then
                            Lblmsg.Visible = True
                            Lblmsg.Text = "Non problematic indents saved successfully."
                            lblNonProIndent.Visible = False
                            Lblmsg.ForeColor = System.Drawing.Color.Green
                        End If

                        'dt2.DefaultView.RowFilter = " isProblemetic = 1
                        dt2.DefaultView.RowFilter = " ProblemIDs='Indent Already Exist with different amount.'"
                        grvNonProIndent.DataSource = dt2.DefaultView.ToTable()
                        grvNonProIndent.DataBind()

                        If grvNonProIndent.Rows.Count > 0 Then
                            lblOverwriteNofication.Visible = True
                        End If

                    Else
                        Lblmsg.Visible = True
                        Lblmsg.Text = "Error Occured while uploading file. Please contact your administrator."
                        Lblmsg.ForeColor = System.Drawing.Color.Red
                    End If
                Else
                    Lblmsg.Visible = True
                    Lblmsg.Text = "Please select atleast one record to insert."
                    Lblmsg.ForeColor = System.Drawing.Color.Red
                    BtnSubmit.Enabled = True
                End If

            End If
        Catch Ex As Exception
            Lblmsg.Text = Ex.Message + vbLf & " Please contact your administrator."
            Lblmsg.ForeColor = System.Drawing.Color.Red
            Lblmsg.Visible = True
        End Try
        con.Close()
        con.Dispose()
    End Sub

    Private Sub SetLabels(ByVal dataTable As DataTable)
        Lblmsg.Visible = False
    End Sub

    Protected Function ValidateExcelFile(ByVal dtn As DataTable) As Boolean
        ' Check and Validate Indent File Data
        Dim result As Boolean = True

        Try
            For i As Integer = 0 To dtn.Rows.Count - 1
                If String.IsNullOrEmpty(dtn.Rows(i)(0).ToString()) Then
                    'Atm id
                    dtn.Rows(i)("ProblemIDs") = vbLf & " Atm id is required field."
                    result = False
                End If
                If String.IsNullOrEmpty(dtn.Rows(i)(1).ToString()) Then
                    'indent date
                    dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Indent Date is required field."
                    result = False
                Else
                    Dim dt1 As DateTime = Convert.ToDateTime(dtn.Rows(i)(1))

                    Dim OnlyDate As Integer = Convert.ToInt32(dt1.Day)
                    Dim onlyMonth As Integer = Convert.ToInt32(dt1.Month)
                    Dim OnlyYear As Integer = Convert.ToInt32(dt1.Year)

                    If OnlyDate > 31 OrElse onlyMonth > 12 OrElse OnlyYear > 9999 Then
                        dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Indent Date is not proper."
                        result = False
                    ElseIf dt1 > DateTime.Now Then
                        dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Indent Date can not be future."
                        result = False
                    End If
                End If
                If String.IsNullOrEmpty(dtn.Rows(i)(2).ToString()) Then
                    'replenishment date
                    dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Replenishment Date is required field."
                    result = False
                    'dtn.Rows(i)("IsProblematic") = "1"
                Else
                    Dim dt1 As DateTime = Convert.ToDateTime(dtn.Rows(i)(2))

                    Dim OnlyDate As Integer = Convert.ToInt32(dt1.Day)
                    Dim onlyMonth As Integer = Convert.ToInt32(dt1.Month)
                    Dim OnlyYear As Integer = Convert.ToInt32(dt1.Year)

                    If OnlyDate > 31 OrElse onlyMonth > 12 OrElse OnlyYear > 9999 Then
                        dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Replenishment Date is not proper."
                        result = False
                        'else if (dt1 > DateTime.Now)
                        '{
                        '    dtn.Rows[i]["ErrorMsg"] = dtn.Rows[i]["ErrorMsg"] + "\n Transaction date can not be future.";
                        '    result = false;
                        '}
                    End If
                End If
                If Not String.IsNullOrEmpty(dtn.Rows(i)(2).ToString()) Then
                    If Convert.ToDateTime(dtn.Rows(i)(2)).Date < DateTime.Now.Date Then
                        'inquiry intimation date
                        dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Replenishment Date can not be less than current date."
                        result = False
                    End If
                End If
                'If String.IsNullOrEmpty(dtn.Rows(i)(3).ToString()) Then
                '    dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Replenishment Amount is required."
                '    result = False
                'ElseIf Convert.ToInt64(dtn.Rows(i)(3).ToString()) <= 0 Then
                '    dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Replenishment Amount is required."
                '    result = False
                'Else
                If Not String.IsNullOrEmpty(dtn.Rows(i)(3).ToString()) Then
                    If (dtn.Rows(i)(3).ToString().Contains(".")) Then
                        dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Replenishment Amount should not be in decimal."
                        result = False

                    End If
                End If

                If Not String.IsNullOrEmpty(dtn.Rows(i)(3).ToString()) Then
                    If (dtn.Rows(i)(3).ToString().Contains("-")) Then
                        dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Replenishment Amount should not be negative."
                        result = False

                    End If
                End If

                If (rdbltype.SelectedItem.Value = 0) Then
                    'Amount
                    Dim reminder As Integer
                    If Not String.IsNullOrEmpty(dtn.Rows(i)(9).ToString()) Then
                        reminder = Convert.ToInt32(dtn.Rows(i)(9)) Mod 50
                        If reminder <> 0 Then
                            dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Please enter proper amount for 50 denomination."
                            result = False
                        End If
                    End If

                    If Not String.IsNullOrEmpty(dtn.Rows(i)(8).ToString()) Then
                        reminder = Convert.ToInt32(dtn.Rows(i)(8)) Mod 100
                        If reminder <> 0 Then
                            dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Please enter proper amount for 100 denomination."
                            result = False
                        End If
                    End If
                    If Not String.IsNullOrEmpty(dtn.Rows(i)(7).ToString()) Then
                        reminder = Convert.ToInt32(dtn.Rows(i)(7)) Mod 200
                        If reminder <> 0 Then
                            dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Please enter proper amount for 200 denomination."
                            result = False
                        End If
                    End If

                    If Not String.IsNullOrEmpty(dtn.Rows(i)(6).ToString()) Then
                        reminder = Convert.ToInt32(dtn.Rows(i)(6)) Mod 500
                        If reminder <> 0 Then
                            dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Please enter proper amount for 500 denomination."
                            result = False
                        End If
                    End If

                    If Not String.IsNullOrEmpty(dtn.Rows(i)(5).ToString()) Then
                        reminder = Convert.ToInt32(dtn.Rows(i)(5)) Mod 1000
                        If reminder <> 0 Then
                            dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Please enter proper amount for 1000 denomination."
                            result = False
                        End If
                    End If

                    If Not String.IsNullOrEmpty(dtn.Rows(i)(4).ToString()) Then
                        reminder = Convert.ToInt32(dtn.Rows(i)(4)) Mod 2000
                        If reminder <> 0 Then
                            dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Please enter proper amount for 2000 denomination."
                            result = False
                        End If
                    End If

                    If String.IsNullOrEmpty(dtn.Rows(i)(9).ToString()) AndAlso String.IsNullOrEmpty(dtn.Rows(i)(8).ToString()) AndAlso String.IsNullOrEmpty(dtn.Rows(i)(7).ToString()) AndAlso String.IsNullOrEmpty(dtn.Rows(i)(6).ToString()) AndAlso String.IsNullOrEmpty(dtn.Rows(i)(5).ToString()) AndAlso String.IsNullOrEmpty(dtn.Rows(i)(4).ToString()) Then
                        dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Denomination is required."
                        result = False
                    ElseIf Not (String.IsNullOrEmpty(dtn.Rows(i)(3).ToString())) Then
                        If Not (Convert.ToInt64(dtn.Rows(i)(3)) <= 0) Then
                            If Not ((Convert.ToInt64(dtn.Rows(i)(9)) + Convert.ToInt64(dtn.Rows(i)(8)) + Convert.ToInt64(dtn.Rows(i)(7)) + Convert.ToInt64(dtn.Rows(i)(6)) + Convert.ToInt64(dtn.Rows(i)(5)) + Convert.ToInt64(dtn.Rows(i)(4))) = Convert.ToInt64(dtn.Rows(i)(3))) Then
                                dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Replenishment amount and sum of denomination wise amount are not matching."
                                result = False
                            End If
                        End If
                    End If
                ElseIf (rdbltype.SelectedItem.Value = 1) Then
                    '-------------------------PIECES------------------------
                    'Dim reminder As Integer
                    'If Not String.IsNullOrEmpty(dtn.Rows(i)(4).ToString()) Then
                    '    reminder = Convert.ToInt32(dtn.Rows(i)(4)) Mod 50
                    '    If reminder = 0 Then
                    '        dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Please enter proper amount for 50 denomination."
                    '        result = False
                    '    End If
                    'End If

                    'If Not String.IsNullOrEmpty(dtn.Rows(i)(5).ToString()) Then
                    '    reminder = Convert.ToInt32(dtn.Rows(i)(5)) Mod 100
                    '    If reminder = 0 Then
                    '        dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Please enter proper amount for 100 denomination."
                    '        result = False
                    '    End If
                    'End If

                    'If Not String.IsNullOrEmpty(dtn.Rows(i)(6).ToString()) Then
                    '    reminder = Convert.ToInt32(dtn.Rows(i)(6)) Mod 500
                    '    If reminder = 0 Then
                    '        dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Please enter proper amount for 500 denomination."
                    '        result = False
                    '    End If
                    'End If

                    'If Not String.IsNullOrEmpty(dtn.Rows(i)(7).ToString()) Then
                    '    reminder = Convert.ToInt32(dtn.Rows(i)(7)) Mod 1000
                    '    If reminder = 0 Then
                    '        dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Please enter proper amount for 1000 denomination."
                    '        result = False
                    '    End If
                    'End If

                    If String.IsNullOrEmpty(dtn.Rows(i)(4).ToString()) AndAlso String.IsNullOrEmpty(dtn.Rows(i)(5).ToString()) AndAlso String.IsNullOrEmpty(dtn.Rows(i)(6).ToString()) AndAlso String.IsNullOrEmpty(dtn.Rows(i)(7).ToString()) AndAlso String.IsNullOrEmpty(dtn.Rows(i)(8).ToString()) AndAlso String.IsNullOrEmpty(dtn.Rows(i)(9).ToString()) Then
                        dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Denomination is required."
                        result = False
                    ElseIf Not (String.IsNullOrEmpty(dtn.Rows(i)(3).ToString())) Then
                        If Not (Convert.ToInt64(dtn.Rows(i)(3)) <= 0) Then
                            If Not (((Convert.ToInt64(dtn.Rows(i)(9)) * 50) + (Convert.ToInt64(dtn.Rows(i)(8)) * 100) + (Convert.ToInt64(dtn.Rows(i)(7)) * 200) + (Convert.ToInt64(dtn.Rows(i)(6)) * 500) + (Convert.ToInt64(dtn.Rows(i)(5)) * 1000) + (Convert.ToInt64(dtn.Rows(i)(4)) * 2000)) = Convert.ToInt64(dtn.Rows(i)(3))) Then
                                dtn.Rows(i)("ProblemIDs") = dtn.Rows(i)("ProblemIDs") + vbLf & " Replenishment amount and sum of denomination wise amount are not matching."
                                result = False
                            End If
                        End If
                    End If
                End If

            Next


            Dim duplicate = dtn.AsEnumerable() _
                                        .GroupBy(Function(i) New With {Key .Name = i.Field(Of String)("CustAtmNumber")}) _
                                        .Where(Function(g) g.Count() > 1) _
                                        .Select(Function(g) g.Key).ToList()

            If duplicate.Count > 0 Then

                Dim SchRepFlag As Boolean = False
                Dim AdditionalRepFlag As Boolean = False

                Dim dtrow() As DataRow = Nothing

                For Each item In duplicate
                    dtrow = dtn.Select("CustAtmNumber='" + item.Name + "'")

                    For Each dr As DataRow In dtrow
                        If dr("ReplenishmentType").ToString.Trim().ToLower = "sch. replenishment" Then
                            SchRepFlag = True
                        ElseIf dr("ReplenishmentType").ToString.Trim().ToLower = "additional replenishment" Then
                            AdditionalRepFlag = True
                        End If
                    Next

                    If SchRepFlag = False Or AdditionalRepFlag = False Then
                        For Each dr As DataRow In dtrow
                            dr("ProblemIDs") = "Duplicate Atm ID"
                            result = False
                        Next
                    End If
                Next

            End If

            Return result

        Catch ex As Exception
            Lblmsg.Text = ex.Message + vbLf & " Please contact your administrator."
            Lblmsg.ForeColor = System.Drawing.Color.Red
            Lblmsg.Visible = True
        End Try

    End Function

    Protected Function CreateXML(ByVal dt As DataTable) As XElement

        Dim _IndentData As New XElement("IndentData")

        For i As Integer = 0 To dt.Rows.Count - 1
            'for (int i = 0; i <= 45; i++)

            Dim _IndentDetail As XElement = Nothing

            _IndentDetail = New XElement("Details", New XElement("CustAtmNumber", dt.Rows(i)(0).ToString()), New XElement("IndentDate", [String].Format([String].Format("{0:MM-dd-yyyy}", Convert.ToDateTime(dt.Rows(i)(1).ToString())))), _
             New XElement("ReplenishmentDate", (If(String.IsNullOrEmpty(Convert.ToString(dt.Rows(i)(2))), "", [String].Format([String].Format("{0:MM-dd-yyyy}", Convert.ToDateTime(dt.Rows(i)(2).ToString())))))), New XElement("Location", dt.Rows(i)(12).ToString()), New XElement("RequestedAmount", dt.Rows(i)(3).ToString()), New XElement("OrderNo", dt.Rows(i)(10).ToString()), _
             New XElement("ReplenishmentType", dt.Rows(i)(11).ToString()), New XElement("DenoAmt2000", dt.Rows(i)(4).ToString()), New XElement("DenoAmt1000", dt.Rows(i)(5).ToString()), New XElement("DenoAmt500", dt.Rows(i)(6).ToString()), New XElement("DenoAmt200", dt.Rows(i)(7).ToString()), New XElement("DenoAmt100", dt.Rows(i)(8).ToString()), _
             New XElement("DenoAmt50", dt.Rows(i)(9).ToString()), New XElement("Servicetypeid", "0"))

            _IndentData.Add(_IndentDetail)
        Next
        Return _IndentData
    End Function

    Protected Sub grvExcelData_RowCreated(ByVal sender As Object, ByVal e As GridViewRowEventArgs)
        'If e.Row.RowType = DataControlRowType.DataRow AndAlso (e.Row.RowState = DataControlRowState.Normal OrElse e.Row.RowState = DataControlRowState.Alternate) Then
        '    Dim chkBxSelect As CheckBox = DirectCast(e.Row.Cells(0).FindControl("ChkIndent"), CheckBox)
        '    Dim chkBxHeader As CheckBox = DirectCast(Me.grvExcelData.HeaderRow.FindControl("chkBxHeader"), CheckBox)

        '    chkBxSelect.Attributes("onclick") = String.Format("javascript:ChildClick(this,'{0}');", chkBxHeader.ClientID)
        '    BtnSubmit.Enabled = True
        'End If
    End Sub

    Protected Sub grvExcelData_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim lblErr = TryCast(e.Row.FindControl("Label1"), Label)
            Dim dr As DataRow = DirectCast(e.Row.DataItem, DataRowView).Row
            If _IsExcelValid = True Then
                If dr.Field(Of Boolean)("isDuplicate") = False AndAlso dr.Field(Of Boolean)("isProblemetic") = True Then
                    'Dim chk = TryCast(e.Row.FindControl("ChkIndent"), CheckBox)
                    'chk.Visible = False
                    If Not String.IsNullOrEmpty(lblErr.Text) Then
                        e.Row.ForeColor = System.Drawing.Color.Red
                    End If
                End If
            End If
        End If
    End Sub

    Protected Sub grvNonProIndent_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim dr As DataRow = DirectCast(e.Row.DataItem, DataRowView).Row

            'If dr.Field(Of Boolean)("isDuplicate") = True Then
            '    Dim chk = TryCast(e.Row.FindControl("ChkIndent"), CheckBox)
            '    chk.Visible = False
            '    chk.Checked = False
            '    e.Row.ForeColor = System.Drawing.Color.Red
            'ElseIf dr.Field(Of Boolean)("isDuplicate") = False Then
            '    Dim chk = TryCast(e.Row.FindControl("ChkIndent"), CheckBox)
            '    chk.Visible = True
            '    chk.Checked = True
            'End If

            If dr.Field(Of Boolean)("isAlert") = False AndAlso dr.Field(Of Boolean)("isDuplicate") = False Then
                Dim chk = TryCast(e.Row.FindControl("ChkIndent"), CheckBox)
                chk.Visible = False
            ElseIf dr.Field(Of Boolean)("isAlert") = True AndAlso dr.Field(Of Boolean)("isDuplicate") = True AndAlso dr.Field(Of Boolean)("isProblemetic") = False Then
                Dim chk = TryCast(e.Row.FindControl("ChkIndent"), CheckBox)
                chk.Visible = True
                Dim lblErr1 = TryCast(e.Row.FindControl("Label1"), Label)
                If Not String.IsNullOrEmpty(lblErr1.Text) Then
                    e.Row.ForeColor = System.Drawing.Color.Red
                End If
            ElseIf dr.Field(Of Boolean)("isAlert") = False AndAlso dr.Field(Of Boolean)("isDuplicate") = True AndAlso dr.Field(Of Boolean)("isProblemetic") = False Then
                Dim chk = TryCast(e.Row.FindControl("ChkIndent"), CheckBox)
                chk.Visible = True
                Dim lblErr1 = TryCast(e.Row.FindControl("Label1"), Label)
                If Not String.IsNullOrEmpty(lblErr1.Text) Then
                    e.Row.ForeColor = System.Drawing.Color.Red
                End If
            End If
        End If
    End Sub

    Protected Sub btnOverWrite_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnOverWrite.Click
        BtnSubmit.Enabled = True
        Dim _OverwriteItemCount As Integer
        Dim _ManualOverwriteItemCount As Integer
        Dim _IndentData As New XElement("IndentData")
        Dim _IndentDenoData As New XElement("IndentDataDeno")
        Dim con As New SqlConnection(Convert.ToString(ConfigurationManager.AppSettings("connectionString")))
        Dim _SelIndent As String = ""

        If con.State = ConnectionState.Closed Then
            con.Open()
        End If

        Try
            'If (rdbltype.SelectedItem.Value = 0) Then
            For Each i As GridViewRow In grvNonProIndent.Rows

                Dim _chk As CheckBox = TryCast(i.FindControl("ChkIndent"), CheckBox)
                Dim IndentId1 As Integer = Convert.ToInt32(IIf(String.IsNullOrEmpty(TryCast(i.FindControl("lblIndent"), Label).Text), 0, TryCast(i.FindControl("lblIndent"), Label).Text))
                If _chk.Checked = True AndAlso IndentId1 > 0 Then
                    _OverwriteItemCount = _OverwriteItemCount + 1
                    _SelIndent = _SelIndent & IndentId1 & ","
                    Dim IndentId As String = TryCast(i.FindControl("lblIndent"), Label).Text
                    Dim CustATmNo As String = TryCast(i.FindControl("Lblcustatmnumber"), Label).Text
                    Dim indentDt As String = TryCast(i.FindControl("LblIndentdate"), Label).Text
                    Dim ReplinishDt As String = TryCast(i.FindControl("LblReplenishmentDate"), Label).Text
                    Dim loc As String = TryCast(i.FindControl("LblLocation"), Label).Text
                    Dim ReqAmt As String = TryCast(i.FindControl("LblRequestedAmount"), Label).Text
                    Dim orderNo As String = TryCast(i.FindControl("LblOrderNo"), Label).Text
                    Dim repleType As String = TryCast(i.FindControl("LblReplenishmentType"), Label).Text

                    Dim deno2000 As String
                    Dim deno1000 As String
                    Dim deno500 As String
                    Dim deno200 As String
                    Dim deno100 As String
                    Dim deno50 As String

                    If (rdbltype.SelectedItem.Value = 0) Then
                        deno2000 = TryCast(i.FindControl("LblDenoAmt2000"), Label).Text
                        deno1000 = TryCast(i.FindControl("LblDenoAmt1000"), Label).Text
                        deno500 = TryCast(i.FindControl("LblDenoAmt500"), Label).Text
                        deno200 = TryCast(i.FindControl("LblDenoAmt200"), Label).Text
                        deno100 = TryCast(i.FindControl("LblDenoAmt100"), Label).Text
                        deno50 = TryCast(i.FindControl("LblDenoAmt50"), Label).Text
                    Else
                        deno2000 = Convert.ToString(Convert.ToInt64(TryCast(i.FindControl("LblDenoAmt2000"), Label).Text) * 2000)
                        deno1000 = Convert.ToString(Convert.ToInt64(TryCast(i.FindControl("LblDenoAmt1000"), Label).Text) * 1000)
                        deno500 = Convert.ToString(Convert.ToInt64(TryCast(i.FindControl("LblDenoAmt500"), Label).Text) * 500)
                        deno200 = Convert.ToString(Convert.ToInt64(TryCast(i.FindControl("LblDenoAmt200"), Label).Text) * 200)
                        deno100 = Convert.ToString(Convert.ToInt64(TryCast(i.FindControl("LblDenoAmt100"), Label).Text) * 100)
                        deno50 = Convert.ToString(Convert.ToInt64(TryCast(i.FindControl("LblDenoAmt50"), Label).Text) * 50)
                    End If

                    Dim ProblemIDs As String = TryCast(i.FindControl("Label1"), Label).Text
                    Dim isGenerated As String = TryCast(i.FindControl("lblisGenerated"), Label).Text

                    Dim OverWriteFlag As Integer = 0

                    If String.IsNullOrEmpty(IndentId) Then
                        OverWriteFlag = 0  'New data to insert 
                    ElseIf ProblemIDs = "Indent Already Exist with different amount." And isGenerated = "False" Then
                        OverWriteFlag = 2   'Manual overwrite
                        _ManualOverwriteItemCount = _ManualOverwriteItemCount + 1
                    Else
                        'If ProblemIDs = "" Or isGenerated = "1" Then
                        OverWriteFlag = 1   'Auto Overwrite system generated data 
                    End If

                    Dim _IndentDetail As XElement = Nothing
                    'If (rdbltype.SelectedItem.Value = 0) Then
                    Dim TotalPiece As Int32 = Convert.ToInt64(deno2000) / 2000 + Convert.ToInt64(deno1000) / 1000 + Convert.ToInt64(deno500) / 500 + Convert.ToInt64(deno200) / 200 + Convert.ToInt64(deno100) / 100 + Convert.ToInt64(deno50) / 50
                    _IndentDetail = New XElement("Details", New XElement("indentid", IndentId), New XElement("CustAtmNumber", CustATmNo), New XElement("IndentDate", [String].Format([String].Format("{0:MM-dd-yyyy}", Convert.ToDateTime(indentDt)))), _
                     New XElement("ReplenishmentDate", [String].Format([String].Format("{0:MM-dd-yyyy}", Convert.ToDateTime(ReplinishDt)))), New XElement("Location", loc), New XElement("RequestedAmount", ReqAmt), New XElement("OrderNo", orderNo), _
                     New XElement("ReplenishmentType", repleType), New XElement("DenoAmt2000", deno2000), New XElement("DenoAmt1000", deno1000), New XElement("DenoAmt500", deno500), New XElement("DenoAmt200", deno200), New XElement("DenoAmt100", deno100), _
                     New XElement("DenoAmt50", deno50), New XElement("Servicetypeid", "0"), New XElement("TotalPiece", Convert.ToString(TotalPiece)), New XElement("Overwriteflag", OverWriteFlag))
                    _IndentData.Add(_IndentDetail)

                    Dim _Detail11 As XElement = Nothing
                    Dim _Detail1 As XElement = Nothing
                    Dim _Detail2 As XElement = Nothing
                    Dim _Detail5 As XElement = Nothing
                    Dim _Detail3 As XElement = Nothing
                    Dim _Detail4 As XElement = Nothing

                    Dim ReplinishmentDt As String = [String].Format([String].Format("{0:MM-dd-yyyy}", Convert.ToDateTime(ReplinishDt)))

                    _Detail11 = New XElement("Details", New XElement("Indentid", IndentId), New XElement("CustAtmNumber", CustATmNo), New XElement("ReplenishmentDate", ReplinishmentDt), New XElement("Denomination", "2000"), New XElement("DenoAmount", deno2000), New XElement("Overwriteflag", OverWriteFlag))
                    _Detail1 = New XElement("Details", New XElement("Indentid", IndentId), New XElement("CustAtmNumber", CustATmNo), New XElement("ReplenishmentDate", ReplinishmentDt), New XElement("Denomination", "1000"), New XElement("DenoAmount", deno1000), New XElement("Overwriteflag", OverWriteFlag))
                    _Detail2 = New XElement("Details", New XElement("Indentid", IndentId), New XElement("CustAtmNumber", CustATmNo), New XElement("ReplenishmentDate", ReplinishmentDt), New XElement("Denomination", "500"), New XElement("DenoAmount", deno500), New XElement("Overwriteflag", OverWriteFlag))
                    _Detail5 = New XElement("Details", New XElement("Indentid", IndentId), New XElement("CustAtmNumber", CustATmNo), New XElement("ReplenishmentDate", ReplinishmentDt), New XElement("Denomination", "200"), New XElement("DenoAmount", deno200), New XElement("Overwriteflag", OverWriteFlag))
                    _Detail3 = New XElement("Details", New XElement("Indentid", IndentId), New XElement("CustAtmNumber", CustATmNo), New XElement("ReplenishmentDate", ReplinishmentDt), New XElement("Denomination", "100"), New XElement("DenoAmount", deno100), New XElement("Overwriteflag", OverWriteFlag))
                    _Detail4 = New XElement("Details", New XElement("Indentid", IndentId), New XElement("CustAtmNumber", CustATmNo), New XElement("ReplenishmentDate", ReplinishmentDt), New XElement("Denomination", "50"), New XElement("DenoAmount", deno50), New XElement("Overwriteflag", OverWriteFlag))

                    _IndentDenoData.Add(_Detail11, _Detail1, _Detail2, _Detail5, _Detail3, _Detail4)

                    'End If
                End If
            Next

            If (_OverwriteItemCount > 0) Then

                If (_IndentData IsNot Nothing AndAlso _IndentDenoData IsNot Nothing) Then
                    If con.State = ConnectionState.Closed Then
                        con.Open()
                    End If

                    Dim cmd1 As New SqlCommand("SP_OverWriteIndentDataX", con)
                    cmd1.CommandType = CommandType.StoredProcedure
                    cmd1.CommandTimeout = 999999

                    cmd1.Parameters.Add("@FileName", SqlDbType.NVarChar)
                    cmd1.Parameters("@FileName").Value = Convert.ToString(Session("File"))

                    cmd1.Parameters.Add("@Addedby", SqlDbType.Int)
                    cmd1.Parameters("@Addedby").Value = Convert.ToString(Session("UserId"))

                    cmd1.Parameters.Add("@IndentData", SqlDbType.Xml)
                    cmd1.Parameters("@IndentData").Value = Convert.ToString(_IndentData)

                    cmd1.Parameters.Add("@IndentDataDeno", SqlDbType.Xml)
                    cmd1.Parameters("@IndentDataDeno").Value = Convert.ToString(_IndentDenoData)

                    cmd1.Parameters.Add("@Overwriteflag", SqlDbType.Int)
                    cmd1.Parameters("@Overwriteflag").Value = Convert.ToString(2) ' 2 = Manual overwrite flag


                    cmd1.Parameters.Add("@returnValue", SqlDbType.Int)
                    cmd1.Parameters("@returnValue").Direction = ParameterDirection.ReturnValue
                    Dim rdr = cmd1.ExecuteNonQuery()
                    Dim retval As Integer = 0
                    retval = Convert.ToInt32(cmd1.Parameters("@returnValue").Value)

                    If retval = 0 Then
                        If _ManualOverwriteItemCount > 0 Then
                            Lblmsg.Visible = True
                            Lblmsg.Text = "Indents Uploaded successfully."
                            lblNonProIndent.Visible = False
                            Lblmsg.ForeColor = System.Drawing.Color.Green
                        End If
                        RefreshNonProblematicGrid(_SelIndent)
                        lblOverwriteNofication.Visible = False
                        lblNonProIndent.Visible = False
                    Else
                        Lblmsg.Visible = True
                        Lblmsg.Text = "Error Occured while uploading file. Please contact your administrator."
                        Lblmsg.ForeColor = System.Drawing.Color.Red

                    End If

                Else
                    'Lblmsg.Visible = True
                    'Lblmsg.Text = "Please select atleast one record."
                    'Lblmsg.ForeColor = System.Drawing.Color.Red
                    BtnSubmit.Enabled = True
                    btnOverWrite.Enabled = True
                End If
            Else
                'Lblmsg.Visible = True
                'Lblmsg.Text = "Please select atleast one record."
                'Lblmsg.ForeColor = System.Drawing.Color.Red
                BtnSubmit.Enabled = True
                btnOverWrite.Enabled = True
            End If
        Catch Ex As Exception
            Lblmsg.Text = Ex.Message + vbLf & " Please contact your administrator."
            Lblmsg.ForeColor = System.Drawing.Color.Red
            Lblmsg.Visible = True
        End Try
        con.Close()
        con.Dispose()
    End Sub

    Private Sub RefreshNonProblematicGrid(ByVal _Data As String)
        'dt2.DefaultView.RowFilter = " indentid NOT IN (" & _Data.Trim(",") & ")"
        'dt2.DefaultView.RowFilter = " ProblemIDs='Indent Already Exist with different amount.'"
        'grvNonProIndent.DataSource = dt2.DefaultView.ToTable()
        grvNonProIndent.DataSource = Nothing
        grvNonProIndent.DataBind()
    End Sub


    Protected Sub rdbltype_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rdbltype.SelectedIndexChanged
        Lblmsg.Visible = False
        lblNonProIndent.Visible = False
        lblProIndent.Visible = False
        grvExcelData.DataSource = Nothing
        grvExcelData.DataBind()
        grvNonProIndent.DataSource = Nothing
        grvNonProIndent.DataBind()
    End Sub


   



End Class
