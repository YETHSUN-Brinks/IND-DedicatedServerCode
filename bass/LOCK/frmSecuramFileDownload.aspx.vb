
Imports System.Data.SqlClient
Imports System.IO
Imports BASS

Partial Class LOCK_frmSecuramFileDownload
    Inherits System.Web.UI.Page

    Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick

        Dim LockDS As New DataSet
        Dim SNGDT, CENCONDT As New DataTable
        Try
            If Page.IsValid = True Then

                BindBlankGrid()

            End If
        Catch ex As Exception
            TrapError(ex)
        Finally

        End Try
    End Sub



    Private Sub BindBlankGrid()
        Try
            Dim con As New SqlConnection(Convert.ToString(ConfigurationManager.AppSettings("connectionString")))

            If con.State = ConnectionState.Closed Then
                con.Open()
            End If

            'Using con As New SqlConnection(con)
            Using cmd As New SqlCommand("usp_GetToBeOpenLockData_Securam")
                Using sda As New SqlDataAdapter()
                    cmd.Connection = con
                    sda.SelectCommand = cmd
                    Using ds As New DataSet()
                        sda.Fill(ds)

                        If (ds.Tables(0).Rows.Count > 0) Then
                            grvExcelData.DataSource = ds.Tables(0)
                            grvExcelData.DataBind()
                            btnExport.Visible = True
                            divCd.Visible = True
                        Else
                            btnExport.Visible = False
                            divCd.Visible = False
                        End If




                    End Using
                End Using
            End Using

            'Dim IndentData As String = " "
            'Dim cmd1 As New SqlCommand("usp_GetToBeOpenLockData_Securam", con)
            'cmd1.CommandType = CommandType.StoredProcedure
            'cmd1.CommandTimeout = 999999

            'Dim rdr = cmd1.ExecuteReader()
            'cmd1.Connection = con
            'Dim ds1 As New DataSet()
            'Dim da As New SqlDataAdapter()
            'da.Fill(ds1)


            'grvExcelData.DataSource = ds1.Tables(0)
            'grvExcelData.DataBind()
        Catch ex As Exception

        End Try

    End Sub

    Protected Sub ExportToExcel(sender As Object, e As EventArgs)
        Response.Clear()
        Response.Buffer = True
        Response.AddHeader("content-disposition", "attachment;filename=GridViewExport.xls")
        Response.Charset = ""
        Response.ContentType = "application/vnd.ms-excel"
        Using sw As New StringWriter()
            Dim hw As New HtmlTextWriter(sw)

            'To Export all pages
            grvExcelData.AllowPaging = False
            ' Me.BindBlankGrid()
            'Me.DataBind()


            grvExcelData.HeaderRow.ForeColor = Color.Black
            'For Each cell As TableCell In grvExcelData.HeaderRow.Cells
            '    cell.BackColor = grvExcelData.HeaderStyle.BackColor
            'Next
            'For Each row As GridViewRow In grvExcelData.Rows
            '    row.BackColor = Color.White
            '    For Each cell As TableCell In row.Cells
            '        If row.RowIndex Mod 2 = 0 Then
            '            cell.BackColor = grvExcelData.AlternatingRowStyle.BackColor
            '        Else
            '            cell.BackColor = grvExcelData.RowStyle.BackColor
            '        End If
            '        cell.CssClass = "textmode"
            '    Next
            'Next

            grvExcelData.RenderControl(hw)
            'style to format numbers to string
            Dim style As String = "<style> .textmode { } </style>"
            Response.Write(style)
            Response.Output.Write(sw.ToString())
            Response.Flush()
            Response.[End]()
        End Using
    End Sub

    Public Overrides Sub VerifyRenderingInServerForm(control As Control)
        ' Verifies that the control is rendered
    End Sub

    Private Sub TrapError(ByVal ErrException As Exception)
        Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
        ObjCommon.RegisterError(ErrException, Request.Path)
        Dim ErrNo As Integer = Err.Number
        Dim ErrSource As String = ErrException.Source
        Dim ErrMessage As String = ErrException.Message
        ObjCommon.Dispose()
        Call TrapError(ErrNo, ErrMessage, ErrSource)
    End Sub 'TrapError

    '*****************************************************************************
    'TTrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String) register the errors to event log and redirect to the error page
    '*****************************************************************************
    Private Sub TrapError(ByVal ErrorNumber As Integer, ByVal ErrorMessage As String, ByVal ErrorSource As String)
        Session("Message") = ErrorNumber & "," & ErrorMessage & "," & ErrorSource
        Server.Transfer("../ErrMessage.aspx")
    End Sub 'TrapError
    '*****************************************************************************
    'rapError(ByVal ErrorMessage As String) register the errors to event log and redirect to the error page
    '*****************************************************************************
    Private Sub TrapError(ByVal ErrorMessage As String)
        Session("Message") = ErrorMessage
        Server.Transfer("../ErrMessage.aspx")
    End Sub 'TrapError

End Class
