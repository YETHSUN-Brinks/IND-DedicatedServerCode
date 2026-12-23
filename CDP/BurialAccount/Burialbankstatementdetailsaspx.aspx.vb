Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports System.IO
Imports Microsoft.VisualBasic.FileIO

Namespace BASS
    Partial Class Burialbankstatementdetailsaspx
        Inherits System.Web.UI.Page

        Shared finaldatawithflag As DataTable
        Dim Obj As New BrinksArya.BusinessLogicLayer.Burial

        Protected Sub btnUpload_Click(sender As Object, e As System.EventArgs) Handles btnUpload.Click
            Try


                'If ddlmonth.SelectedValue = "0" Or ddlmonth.SelectedValue = "" Then
                '    ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Please Select Month');", True)
                '    Return
                'End If

                'If ddlyear.SelectedValue = "" Or ddlyear.SelectedValue = "" Then
                '    ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Please Select Year');", True)
                '    Return
                'End If

                'If Not FileUploadExcelFile.HasFile Then
                '    ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Please Select File');", True)
                '    Return
                'End If

                If FileUploadExcelFile.HasFile Then
                    Dim strFileType As String = System.IO.Path.GetExtension(FileUploadExcelFile.FileName).ToString().ToLower()
                    If strFileType = ".csv" Then
                        Dim dt As New DataSet
                        'Dim month As Integer = Convert.ToInt382(ddlmonth.SelectedValue)
                        'Dim year As Integer = Convert.ToInt382(ddlyear.SelectedValue)

                        Call checkcsv()
                    Else
                        ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Please select csv file for upload');", True)
                    End If

                Else
                    ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Please select csv file for upload');", True)

                End If
            Catch ex As Exception
                ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Please Check Data is proper format');", True)

            End Try
        End Sub

        Private Sub checkcsv()
            Dim strFileName As String = ""
            Dim strFileType As String = ""
            Dim connn As OleDbConnection
            Try
                Dim connString As String = ""

                strFileName = DateTime.Now.ToString("ddMMyyyy_HHmmss")
                strFileType = System.IO.Path.GetExtension(FileUploadExcelFile.FileName).ToString().ToLower()

                FileUploadExcelFile.SaveAs(Server.MapPath("~/Burialbankstatementdetails/" + strFileName + strFileType))

                Dim fi As New FileInfo(Server.MapPath("~/Burialbankstatementdetails/" + strFileName + strFileType))

                'Dim connectionString As String = String.Format("Provider=Microsoft.Jet.OleDb.4.0;Data Source={0};Extended Properties=""Text;HDR=YES;FMT=Delimited""", Path.GetDirectoryName(fi.FullName.Trim()))
                Dim connectionString As String = [String].Format("Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties=""Text;HDR=Yes;FORMAT=Delimited\""", Path.GetDirectoryName(fi.FullName))
                'Dim connectionString As String = [String].Format("Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties=""Excel 12.0 Xml;HDR=YES;IMEX=1;""", fi.FullName)

                connn = New OleDbConnection(connectionString)
                connn.Open()
                Dim dtBurial As DataTable = FetchData(fi.FullName)







                Dim dtBurialIncorrectdata As DataTable
                dtBurialIncorrectdata = dtBurial.Clone()

                connn.Close()
                Dim Errors As New Data.DataColumn("Errors", GetType(System.String))
                dtBurialIncorrectdata.Columns.Add(Errors)

                For i As Integer = 0 To dtBurial.Rows.Count - 1

                    If dtBurial.Columns.Count = 67 Then


                        'For Each dr As DataRow In dtBurial.Rows
                        Dim IsCorrect As Integer = 0
                        If dtBurial.Rows(i)("dep date") <> "" Then
                            If Not IsDate(dtBurial.Rows(i)("dep date")) Then
                                'ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Excel File Contains Non Date Data =" & dr(7) & ". Please Enter Date in mm-dd-yyyy format');", True)
                                If IsCorrect = 0 Then
                                    dtBurialIncorrectdata.ImportRow(dtBurial.Rows(i))
                                End If
                                hdnIsInsert.Value = 1
                                IsCorrect = 1
                                'Errors.DefaultValue = " Excel File Contains Non Date Data =" & dtBurial.Rows(i)("DEP DATE") & ". Please Enter Date in mm-dd-yyyy format; "
                                dtBurialIncorrectdata.Rows(i)("Errors") = " DEP DATE should be mm-dd-yyyy format;" + "<br />" + " "
                                'dtBurialIncorrectdata.Columns.Add(Errors)
                                'Return
                            End If
                        End If
                        If dtBurial.Rows(i)("ADJ DATE") <> "" Then
                            If Not IsDate(dtBurial.Rows(i)("ADJ DATE")) Then
                                'ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Excel File Contains Non Date Data =" & dr(8) & ". Please Enter Date in mm-dd-yyyy format');", True)
                                If IsCorrect = 0 Then
                                    dtBurialIncorrectdata.ImportRow(dtBurial.Rows(i))
                                End If
                                IsCorrect = 1
                                hdnIsInsert.Value = 1
                                dtBurialIncorrectdata.Rows(i)("Errors") += " ADJ DATE should be mm-dd-yyyy format;" + "<br />" + " "
                                'Errors.DefaultValue(i) += " Excel File Contains Non Date Data =" & dtBurial.Rows(i)("ADJ DATE") & ". Please Enter Date in mm-dd-yyyy format; "
                                'dtBurialIncorrectdata.Columns.Add(Errors)
                                'Return
                            End If
                        End If

                        If dtBurial.Rows(i)("CLG DATE") <> "" Then
                            If Not IsDate(dtBurial.Rows(i)("CLG DATE")) Then
                                'ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Excel File Contains Non Date Data =" & dr(9) & ". Please Enter Date in mm-dd-yyyy format');", True)
                                If IsCorrect = 0 Then
                                    dtBurialIncorrectdata.ImportRow(dtBurial.Rows(i))
                                End If
                                IsCorrect = 1
                                hdnIsInsert.Value = 1
                                dtBurialIncorrectdata.Rows(i)("Errors") += " CLG DATE should be mm-dd-yyyy format; " + "<br />" + " "
                                'Errors.DefaultValue += " Excel File Contains Non Date Data =" & dtBurial.Rows(i)("CLG DATE") & ". Please Enter Date in mm-dd-yyyy format; "
                                'dtBurialIncorrectdata.Columns.Add(Errors)
                                'Return
                            End If
                        End If
                        If dtBurial.Rows(i)("CR DATE") <> "" Then
                            If Not IsDate(dtBurial.Rows(i)("CR DATE")) Then
                                'ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Excel File Contains Non Date Data =" & dr(10) & ". Please Enter Date in mm-dd-yyyy format');", True)
                                If IsCorrect = 0 Then
                                    dtBurialIncorrectdata.ImportRow(dtBurial.Rows(i))
                                End If
                                IsCorrect = 1
                                hdnIsInsert.Value = 1
                                dtBurialIncorrectdata.Rows(i)("Errors") += " CR DATE should be mm-dd-yyyy format; " + "<br />" + ""
                                'Errors.DefaultValue += " Excel File Contains Non Date Data =" & dtBurial.Rows(i)("CR DATE") & ". Please Enter Date in mm-dd-yyyy format; "
                                'dtBurialIncorrectdata.Columns.Add(Errors)
                                'Return
                            End If
                        End If
                        If dtBurial.Rows(i)("REC DATE") <> "" Then
                            If Not IsDate(dtBurial.Rows(i)("REC DATE")) Then
                                'ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Excel File Contains Non Date Data =" & dr(11) & ". Please Enter Date in mm-dd-yyyy format');", True)
                                If IsCorrect = 0 Then
                                    dtBurialIncorrectdata.ImportRow(dtBurial.Rows(i))
                                End If
                                IsCorrect = 1
                                hdnIsInsert.Value = 1
                                dtBurialIncorrectdata.Rows(i)("Errors") += " REC DATE should be mm-dd-yyyy format; " + "<br />" + ""
                                'Errors.DefaultValue += " Excel File Contains Non Date Data =" & dtBurial.Rows(i)("REC DATE") & ". Please Enter Date in mm-dd-yyyy format; "
                                'dtBurialIncorrectdata.Columns.Add(Errors)
                                'Return
                            End If
                        End If
                        If dtBurial.Rows(i)("RTN DATE") <> "" Then
                            If Not IsDate(dtBurial.Rows(i)("RTN DATE")) Then
                                'ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Excel File Contains Non Date Data =" & dr(12) & ". Please Enter Date in mm-dd-yyyy format');", True)
                                If IsCorrect = 0 Then
                                    dtBurialIncorrectdata.ImportRow(dtBurial.Rows(i))
                                End If
                                IsCorrect = 1
                                hdnIsInsert.Value = 1
                                dtBurialIncorrectdata.Rows(i)("Errors") += " RTN DATE should be mm-dd-yyyy format; " + "<br />" + ""
                                'Errors.DefaultValue += " Excel File Contains Non Date Data =" & dtBurial.Rows(i)("RTN DATE") & ". Please Enter Date in mm-dd-yyyy format; "
                                'dtBurialIncorrectdata.Columns.Add(Errors)
                                'Return
                            End If
                        End If
                        If dtBurial.Rows(i)("REV DATE") <> "" Then
                            If Not IsDate(dtBurial.Rows(i)("REV DATE")) Then
                                'ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Excel File Contains Non Date Data =" & dr(13) & ". Please Enter Date in mm-dd-yyyy format');", True)
                                If IsCorrect = 0 Then
                                    dtBurialIncorrectdata.ImportRow(dtBurial.Rows(i))
                                End If
                                IsCorrect = 1
                                hdnIsInsert.Value = 1
                                dtBurialIncorrectdata.Rows(i)("Errors") += " REV DATE should be mm-dd-yyyy format; " + "<br />" + ""
                                'Errors.DefaultValue += " Excel File Contains Non Date Data =" & dtBurial.Rows(i)("REV DATE") & ". Please Enter Date in mm-dd-yyyy format; "
                                'dtBurialIncorrectdata.Columns.Add(Errors)
                                'Return
                            End If
                        End If
                        If dtBurial.Rows(i)("REAL DATE") <> "" Then
                            If Not IsDate(dtBurial.Rows(i)("REAL DATE")) Then
                                'ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Excel File Contains Non Date Data =" & dr(14) & ". Please Enter Date in mm-dd-yyyy format');", True)
                                If IsCorrect = 0 Then
                                    dtBurialIncorrectdata.ImportRow(dtBurial.Rows(i))
                                End If
                                IsCorrect = 1
                                hdnIsInsert.Value = 1
                                dtBurialIncorrectdata.Rows(i)("Errors") += " REAL DATE should be mm-dd-yyyy format; " + "<br />" + " "
                                'Errors.DefaultValue += " Excel File Contains Non Date Data =" & dtBurial.Rows(i)("REAL DATE") & ". Please Enter Date in mm-dd-yyyy format; "
                                'dtBurialIncorrectdata.Columns.Add(Errors)
                                'Return
                            End If
                        End If

                        If dtBurial.Rows(i)("NOF INS") <> "" Then
                            If Not IsNumeric(dtBurial.Rows(i)("NOF INS")) Then
                                'ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Excel File Contains Non Numeric Data  = " & dr(21) & "');", True)
                                If IsCorrect = 0 Then
                                    dtBurialIncorrectdata.ImportRow(dtBurial.Rows(i))
                                End If
                                IsCorrect = 1
                                hdnIsInsert.Value = 1
                                dtBurialIncorrectdata.Rows(i)("Errors") += " NOF INS should be number format " + "<br />" + ""
                                'Errors.DefaultValue += " Excel File Contains Non Numeric Data  = " & dtBurial.Rows(i)("NOF INS") & "; "
                                'dtBurialIncorrectdata.Columns.Add(Errors)
                                'Return

                            End If
                        End If
                        If dtBurial.Rows(i)("SLIP AMOUNT") <> "" Then
                            If Not IsNumeric(dtBurial.Rows(i)("SLIP AMOUNT")) Then
                                'ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Excel File Contains Non Numeric Data = " & dr(22) & "');", True)
                                If IsCorrect = 0 Then
                                    dtBurialIncorrectdata.ImportRow(dtBurial.Rows(i))
                                End If
                                IsCorrect = 1
                                hdnIsInsert.Value = 1
                                dtBurialIncorrectdata.Rows(i)("Errors") += " SLIP AMOUNT should be number format " + "<br />" + ""
                                'Errors.DefaultValue += " Excel File Contains Non Numeric Data  = " & dtBurial.Rows(i)("SLIP AMOUNT") & "; "
                                'dtBurialIncorrectdata.Columns.Add(Errors)
                                'Return

                            End If
                        End If
                        If dtBurial.Rows(i)("RECOVERED AMOUNT1") <> "" Then
                            If Not IsNumeric(dtBurial.Rows(i)("RECOVERED AMOUNT1")) Then
                                'ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Excel File Contains Non Numeric Data = " & dr(23) & "');", True)
                                If IsCorrect = 0 Then
                                    dtBurialIncorrectdata.ImportRow(dtBurial.Rows(i))
                                End If
                                IsCorrect = 1
                                hdnIsInsert.Value = 1
                                dtBurialIncorrectdata.Rows(i)("Errors") += " RECOVERED AMOUNT1 should be number format " + "<br />" + ""
                                'Errors.DefaultValue = " Excel File Contains Non Numeric Data  = " & dtBurial.Rows(i)("RECOVERED AMOUNT1") & "; "
                                'dtBurialIncorrectdata.Columns.Add(Errors)
                                'Return

                            End If
                        End If
                        If dtBurial.Rows(i)("SUB CUS") <> "" Then
                            If Not IsNumeric(dtBurial.Rows(i)("SUB CUS")) Then
                                'ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Excel File Contains Non Numeric Data = " & dr(24) & "');", True)
                                If IsCorrect = 0 Then
                                    dtBurialIncorrectdata.ImportRow(dtBurial.Rows(i))
                                End If
                                IsCorrect = 1
                                hdnIsInsert.Value = 1
                                dtBurialIncorrectdata.Rows(i)("Errors") += " SUB CUS should be number format " + "<br />" + ""
                                'Errors.DefaultValue += " Excel File Contains Non Numeric Data  = " & dtBurial.Rows(i)("SUB CUS") & "; "
                                'dtBurialIncorrectdata.Columns.Add(Errors)
                                'Return

                            End If
                        End If
                        If dtBurial.Rows(i)("IN SL") <> "" Then
                            If Not IsNumeric(dtBurial.Rows(i)("IN SL")) Then
                                'ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Excel File Contains Non Numeric Data = " & dr(37) & "');", True)
                                If IsCorrect = 0 Then
                                    dtBurialIncorrectdata.ImportRow(dtBurial.Rows(i))
                                End If
                                IsCorrect = 1
                                hdnIsInsert.Value = 1
                                dtBurialIncorrectdata.Rows(i)("Errors") += " IN SL should be number format " + "<br />" + ""
                                'Errors.DefaultValue += " Excel File Contains Non Numeric Data  = " & dtBurial.Rows(i)("IN SL") & "; "
                                'dtBurialIncorrectdata.Columns.Add(Errors)
                                'Return

                            End If
                        End If
                        If dtBurial.Rows(i)("INST NO") <> "" Then
                            If Not IsNumeric(dtBurial.Rows(i)("INST NO")) Then
                                'ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Excel File Contains Non Numeric Data  = " & dr(38) & "');", True)
                                If IsCorrect = 0 Then
                                    dtBurialIncorrectdata.ImportRow(dtBurial.Rows(i))
                                End If
                                IsCorrect = 1
                                hdnIsInsert.Value = 1
                                dtBurialIncorrectdata.Rows(i)("Errors") += " INST NO should be number format " + "<br />" + ""
                                'Errors.DefaultValue += " Excel File Contains Non Numeric Data  = " & dtBurial.Rows(i)("INST NO") & "; "
                                'dtBurialIncorrectdata.Columns.Add(Errors)
                                'Return

                            End If
                        End If
                        If dtBurial.Rows(i)("INSTRUMENT AMOUNT") <> "" Then
                            If Not IsNumeric(dtBurial.Rows(i)("INSTRUMENT AMOUNT")) Then
                                'ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Excel File Contains Non Numeric Data = " & dr(40) & "');", True)
                                If IsCorrect = 0 Then
                                    dtBurialIncorrectdata.ImportRow(dtBurial.Rows(i))
                                End If
                                IsCorrect = 1
                                hdnIsInsert.Value = 1
                                dtBurialIncorrectdata.Rows(i)("Errors") += " INSTRUMENT AMOUNT should be number format " + "<br />" + ""
                                'Errors.DefaultValue += " Excel File Contains Non Numeric Data  = " & dtBurial.Rows(i)("INSTRUMENT AMOUNT") & "; "
                                'dtBurialIncorrectdata.Columns.Add(Errors)
                                'Return

                            End If
                        End If
                        If dtBurial.Rows(i)("ADJUSTED AMOUNT") <> "" Then
                            If Not IsNumeric(dtBurial.Rows(i)("ADJUSTED AMOUNT")) Then
                                'ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Excel File Contains Non Numeric Data = " & dr(42) & "');", True)
                                If IsCorrect = 0 Then
                                    dtBurialIncorrectdata.ImportRow(dtBurial.Rows(i))
                                End If
                                IsCorrect = 1
                                hdnIsInsert.Value = 1
                                dtBurialIncorrectdata.Rows(i)("Errors") += " ADJUSTED AMOUNT should be number format " + "<br />" + ""
                                'Errors.DefaultValue += " Excel File Contains Non Numeric Data  = " & dtBurial.Rows(i)("ADJUSTED AMOUNT") & "; "
                                'dtBurialIncorrectdata.Columns.Add(Errors)
                                'Return

                            End If
                        End If
                        If dtBurial.Rows(i)("RECOVERED AMOUNT2") <> "" Then
                            If Not IsNumeric(dtBurial.Rows(i)("RECOVERED AMOUNT2")) Then
                                'ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Excel File Contains Non Numeric Data = " & dr(43) & "');", True)
                                If IsCorrect = 0 Then
                                    dtBurialIncorrectdata.ImportRow(dtBurial.Rows(i))
                                End If
                                IsCorrect = 1
                                hdnIsInsert.Value = 1
                                dtBurialIncorrectdata.Rows(i)("Errors") += " RECOVERED AMOUNT2 should be number format " + "<br />" + ""
                                'Errors.DefaultValue += " Excel File Contains Non Numeric Data  = " & dtBurial.Rows(i)("RECOVERED AMOUNT") & "; "
                                'dtBurialIncorrectdata.Columns.Add(Errors)
                                'Return

                            End If
                        End If
                        If dtBurial.Rows(i)("RTN") <> "" Then
                            If Not IsNumeric(dtBurial.Rows(i)("RTN")) Then
                                'ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Excel File Contains Non Numeric Data = " & dr(52) & "');", True)
                                If IsCorrect = 0 Then
                                    dtBurialIncorrectdata.ImportRow(dtBurial.Rows(i))
                                End If
                                IsCorrect = 1
                                hdnIsInsert.Value = 1
                                dtBurialIncorrectdata.Rows(i)("Errors") += " RTN should be number format " + "<br />" + ""
                                'Errors.DefaultValue += " Excel File Contains Non Numeric Data  = " & dtBurial.Rows(i)("RTN") & "; "
                                'dtBurialIncorrectdata.Columns.Add(Errors)
                                'Return

                            End If
                        End If
                        'dtBurialIncorrectdata.Columns.Add(Errors)
                        'Next
                    Else
                        ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('Number of columns are not match with exist system. Please check the Number of columns');", True)
                    End If
                Next
                'For Each dr As DataRow In dscsv.Tables(0).Rows

                '    If IsDBNull(dr(2)) Then dr(2) = 0
                '    If IsDBNull(dr(38)) Then dr(38) = 0
                '    If IsDBNull(dr(4)) Then dr(4) = 0
                '    If IsDBNull(dr(238)) Then dr(238) = 0
                '    If IsDBNull(dr(24)) Then dr(24) = 0
                '    If IsDBNull(dr(387)) Then dr(387) = 0
                'Next

                Dim sqlflag As New Data.DataColumn("sqlflag", GetType(System.String))
                dtBurial.Columns.Add(sqlflag)
                Dim uploadfilename As New Data.DataColumn("uploadfilename", GetType(System.String))
                uploadfilename.DefaultValue = strFileName + strFileType
                dtBurial.Columns.Add(uploadfilename)


                If hdnIsInsert.Value = 0 Then



                    'check duplicate records
                    Dim Existingrecord = Obj.CHECKEXISTINGRECORD(dtBurial)

                    Dim foundRow() As DataRow
                    foundRow = Existingrecord.Select("sqlflag='OVERWRITE'")

                    'overwrite table to show on  gridview
                    Dim overwrite = dtBurial.Clone()


                    'final data for saving when duplicate record present
                    If (foundRow.Length > 0) Then


                        For Each dr1 As DataRow In Existingrecord.Rows
                            For Each dr2 As DataRow In dtBurial.Rows

                                If (dr1("Depost_Branch") = dr2("Depost Branch") And dr1("SLIP_AMOUNT") = dr2("SLIP AMOUNT") And dr1("DEP_DATE") = dr2("DEP DATE") And dr1("sqlflag") = "OVERWRITE") Then

                                    dr2("sqlflag") = dr1("sqlflag")
                                    overwrite.ImportRow(dr2)

                                End If

                            Next

                        Next

                    End If
                    ViewState("finaldatawithflag") = dtBurial



                    If overwrite.Rows.Count > 0 Then

                        Dim DupErrors As New Data.DataColumn("Errors", GetType(System.String))
                        DupErrors.DefaultValue = "Record already exist"
                        overwrite.Columns.Add(DupErrors)


                        lblMsg.Text = "" + overwrite.Rows.Count.ToString + " records already exist out of " + dtBurial.Rows.Count.ToString + " records "
                        gvBurialbankstatementdetails.DataSource = overwrite
                        gvBurialbankstatementdetails.DataBind()
                        btnOverWrite.Visible = True
                        BtnSubmit.Visible = True
                        btnclear.Visible = True

                    Else

                        Dim Result As Integer = Obj.ReadAndInsertRevenueRatio(dtBurial, Session("UserId"))
                        If Result > 0 Then
                            ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('EXCEL FILE UPLOADED SUCCESSFULLY');", True)
                        Else
                            ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('EXCEL FILE NOT UPLOADED SUCCESSFULLY');", True)
                        End If

                    End If





                Else
                    lblMsg.Text = "Following records as per incorrect data in columns solved in the grid"
                    gvBurialbankstatementdetails.DataSource = dtBurialIncorrectdata
                    gvBurialbankstatementdetails.DataBind()
                    btnclear.Visible = True
                End If
                'webdatagridrevenueratio.DataSource = dscsv
                'webdatagridrevenueratio.DataBind()

            Catch ex As Exception
                ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, " alert('" & ex.Message.ToString & "');", True)
                lblerrormessage.Text = ex.Message.ToString

            Finally
                'connn.Dispose()

            End Try

        End Sub
       

        Protected Shared Function FetchData(filepath As String) As DataTable
            'Try
            Dim dt As New DataTable()
            Dim IsFirstRowHeader As Boolean = True
            Dim columnf As String() = New String() {""}
            Using parser As New TextFieldParser(filepath)
                parser.TrimWhiteSpace = True
                parser.TextFieldType = FieldType.Delimited
                parser.SetDelimiters(",")
                If IsFirstRowHeader Then
                    columnf = parser.ReadFields()
                    For Each sds As String In columnf
                        Dim year As New DataColumn(sds.Trim().ToLower(), Type.[GetType]("System.String"))
                        dt.Columns.Add(year)
                    Next
                End If
                While True
                    If IsFirstRowHeader = False Then
                        Dim parts As String() = parser.ReadFields()
                        If parts Is Nothing Then
                            Exit While
                        End If
                        dt.Rows.Add(parts)
                    End If
                    IsFirstRowHeader = False
                End While
            End Using
            Return dt

            'Catch ex As Exception
            '    ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, " alert('" & ex.Message.ToString & "');", True)

            'Finally


            'End Try
        End Function


        Private Sub readcsv(ByVal month As Integer, ByVal year As Integer)

            Dim dscsv As DataTable
            dscsv = CType(ViewState("DataTable"), DataTable)
            'Dim objrevenueratio As New revenueratio

            Try

                'bjrevenueratio.ReadAndInsertRevenueRatio(dscsv, month, year, Session("UserId"))

                'If objrevenueratio.ErrorMsg = "" Then
                '    ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('Excel file uploaded successfully');", True)

                'Else
                '    ClientScript.RegisterClientScriptBlock(Page.GetType(), UniqueID, "alert('" & objrevenueratio.ErrorMsg & "');", True)
                'End If

                'Dim objjv As New jv
                'Try
                '    objjv.GenerateAccuralJV(month, year)
                'Catch ex As Exception
                'Finally
                '    objjv.Dispose()
                'End Try

            Catch ex As SqlException

            Finally
                'FillGrid()
            End Try

        End Sub
        Protected Sub gvBurialbankstatementdetails_OnRowDataBound(sender As Object, e As GridViewRowEventArgs)
            If e.Row.RowType = DataControlRowType.DataRow Then
                Dim lblErrors As Label = DirectCast(e.Row.FindControl("lblErrors"), Label)
                If lblErrors.Text <> Nothing Then
                    e.Row.Cells(0).ForeColor = Color.Red
                Else
                    e.Row.Cells(0).ForeColor = Color.Black
                End If
            End If
        End Sub

        Protected Sub btnOverWrite_Click(sender As Object, e As System.EventArgs) Handles btnOverWrite.Click
            Dim Result As Integer = Obj.Insertbanstatementwithflag(ViewState("finaldatawithflag"), Session("UserId"), "OVERWRITE")
            If Result > 0 Then
                ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('EXCEL FILE UPLOADED SUCCESSFULLY');", True)
                gvBurialbankstatementdetails.DataSource = Nothing
                gvBurialbankstatementdetails.DataBind()
                btnOverWrite.Visible = False
                BtnSubmit.Visible = False
                btnclear.Visible = False
                lblMsg.Text = ""
            Else
                ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('EXCEL FILE NOT UPLOADED SUCCESSFULLY');", True)
                gvBurialbankstatementdetails.DataSource = Nothing
                gvBurialbankstatementdetails.DataBind()
                btnOverWrite.Visible = False
                BtnSubmit.Visible = False
                btnclear.Visible = False
                lblMsg.Text = ""
            End If
        End Sub

        Protected Sub BtnSubmit_Click(sender As Object, e As System.EventArgs) Handles BtnSubmit.Click
            Dim Result As Integer = Obj.Insertbanstatementwithflag(ViewState("finaldatawithflag"), Session("UserId"), "NEW")
            If Result > 0 Then
                ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('EXCEL FILE UPLOADED SUCCESSFULLY');", True)
                gvBurialbankstatementdetails.DataSource = Nothing
                gvBurialbankstatementdetails.DataBind()
                btnOverWrite.Visible = False
                BtnSubmit.Visible = False
                btnclear.Visible = False
                lblMsg.Text = ""
            Else
                ScriptManager.RegisterStartupScript(Me, [GetType](), "showalert", "alert('EXCEL FILE NOT UPLOADED SUCCESSFULLY');", True)
                gvBurialbankstatementdetails.DataSource = Nothing
                gvBurialbankstatementdetails.DataBind()
                btnOverWrite.Visible = False
                BtnSubmit.Visible = False
                btnclear.Visible = False
                lblMsg.Text = ""
            End If
        End Sub

        Protected Sub btnclear_Click(sender As Object, e As System.EventArgs) Handles btnclear.Click
            gvBurialbankstatementdetails.DataSource = Nothing
            gvBurialbankstatementdetails.DataBind()
            btnOverWrite.Visible = False
            BtnSubmit.Visible = False
            btnclear.Visible = False
            lblMsg.Text = ""
        End Sub
    End Class
End Namespace
