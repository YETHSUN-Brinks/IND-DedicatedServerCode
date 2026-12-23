

Imports System.Net.Mail
Imports System
Imports System.Data
Imports System.Text
Imports System.IO
Imports BASS.GlobalValues
Imports System.Web.Configuration
Imports System.Configuration
Imports System.Collections.Generic
Imports System.Data.SqlClient

Partial Class Run_RS_RPT_ViewRouteSheet
    Inherits System.Web.UI.Page
    Dim QryBuilder As New StringBuilder
    Dim QryBuilder1 As New StringBuilder
    Dim QryBuilder2 As New StringBuilder
    Dim irno As Integer
    Dim destinationcityid As Integer
    Dim consolid As Integer
    Dim chaid As Integer
    Dim fromdate As String
    Dim todate As String
    Dim customerid As String
    Dim branchid As String
    Dim rundate, runno, run As String
    Dim brname As String
    Dim custname As String
    Dim filenames As New ArrayList
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not Page.IsPostBack Then
                'Put user code to initialize the page here
                If Request.QueryString("style").Equals("HTML") Then
                    'filenames(0) = ""
                    ShowReport()
                ElseIf Request.QueryString("style").Equals("PDF") Then
                    ShowReport()
                    'showPDF()
                ElseIf Request.QueryString("style").Equals("Excel") Then
                    ShowReport()
                    'showEXL()
                End If
            End If
        Catch ex As Exception
        Finally

        End Try
    End Sub
    Private Sub showPDF()
        'crReportDocument.RecordSelectionFormula = QryBuilder.ToString
        Dim oStream As New MemoryStream
        'oStream = crReportDocument.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat)
        Response.Clear()
        Response.Buffer = True
        Page.Response.ContentType = "application/pdf"
        Response.BinaryWrite(oStream.ToArray())
        Response.End()
    End Sub
    Private Sub showEXL()
        'crReportDocument.RecordSelectionFormula = QryBuilder.ToString
        Dim oStream As New MemoryStream
        'oStream = crReportDocument.ExportToStream(CrystalDecisions.Shared.ExportFormatType.Excel)
        Response.Clear()
        Response.Buffer = True
        Page.Response.ContentType = "application/vnd.ms-excel"
        Response.BinaryWrite(oStream.ToArray())
        Response.End()
    End Sub
    Public Sub ShowReport()
        Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        Dim obj As New BASS.BrinksArya.BusinessLogicLayer.DailyRun
        Dim obj1 As New BASS.BrinksArya.BusinessLogicLayer.DailyRunEmail
        Dim itm, itm1 As ArrayList
        'Dim rrun As String
        branchid = Convert.ToInt32(Request.QueryString("branchid"))
        runno = Trim(Request.QueryString("runno"))
        run = Trim(Request.QueryString("run"))
        rundate = ObjCommon.GetUSFormatDate(Request.QueryString("rundate"))
        'Dim Sqlquery As String = "Select * from  V_DailyRun "
        Dim runnoarry, runn As Array
        runnoarry = runno.Split(",")
        runn = run.Split(",")
        Dim i As Integer = 0

        For i = 0 To runnoarry.GetUpperBound(0)

            If branchid = 0 Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_DailyRun.branchid in (" & Session("branchids") & ")") Else QryBuilder.Append(" where V_DailyRun.branchid in (" & Session("branchids") & ")")
            ElseIf branchid > 0 Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_DailyRun.branchid =" & branchid) Else QryBuilder.Append(" where V_DailyRun.branchid = " & branchid)
            End If

            If Len(runno) > 10 Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_DailyRun.dailyrunid in (" & runnoarry(i) & ")") Else QryBuilder.Append(" where V_DailyRun.dailyrunid in(" & runnoarry(i) & ")")
            End If

            If Not rundate Is Nothing Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_DailyRun.rundate = '" & rundate & "'") Else QryBuilder.Append(" where V_DailyRun.rundate = '" & rundate & "'")
            End If

            'Sqlquery = Sqlquery & QryBuilder.ToString
            obj.WhereClause = QryBuilder.ToString
            itm = obj.GetDailyRun()
            QryBuilder.Remove(0, QryBuilder.Length)

            If branchid = 0 Then
                If Len(QryBuilder1.ToString) > 0 Then QryBuilder1.Append(" and V_RSEmail.branchid in (" & Session("branchids") & ")") Else QryBuilder1.Append(" where V_RSEmail.branchid in (" & Session("branchids") & ")")
            ElseIf branchid > 0 Then
                If Len(QryBuilder1.ToString) > 0 Then QryBuilder1.Append(" and V_RSEmail.branchid =" & branchid) Else QryBuilder1.Append(" where V_RSEmail.branchid = " & branchid)
            End If

            If Len(runno) > 10 Then
                If Len(QryBuilder1.ToString) > 0 Then QryBuilder1.Append(" and V_RSEmail.dailyrunid in (" & runnoarry(i) & ")") Else QryBuilder1.Append(" where V_RSEmail.dailyrunid in(" & runnoarry(i) & ")")
            End If

            If Not rundate Is Nothing Then
                If Len(QryBuilder1.ToString) > 0 Then QryBuilder1.Append(" and V_RSEmail.rundate = '" & rundate & "'") Else QryBuilder1.Append(" where V_RSEmail.rundate = '" & rundate & "'")
            End If

            obj1.WhereClause = QryBuilder1.ToString
            itm1 = obj1.GetDailyRun()

            Session("Itm1") = itm1
            QryBuilder1.Remove(0, QryBuilder1.Length)

            atm.DataSource = itm
            atm.DataBind()
            hdnrun.Text = runn(i)
            hdnrun.Text = hdnrun.Text.Substring(hdnrun.Text.IndexOf("/") + 1, hdnrun.Text.IndexOf("/"))
            Call EXCEL()

            obj.Dispose()
            ObjCommon.Dispose()

        Next

        SendMailBranchWise(Request.QueryString("branch"), Convert.ToInt32(Request.QueryString("branchid")))
    End Sub

   
    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Server.Transfer(ERROR_PAGE1)
        traperror.Dispose()
    End Sub
    Private Overloads Sub TrapError(ByVal ex As String)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
        Session("Message") = traperror.TrapError(ex)
        Server.Transfer(ERROR_PAGE1)
        traperror.Dispose()
    End Sub

    Public Function GetDate(ByVal Date1 As DateTime) As String
        If Convert.ToString(Date1) = "1/1/1900" Then
            Return ""
        Else
            Return Format(Date1, "dd/MM/yyyy ")
        End If
    End Function
    Public Function GetDateTime(ByVal Date1 As DateTime) As String
        If Convert.ToString(Date1) = "1/1/1900 12:00:00 AM" Then
            Return ""
        Else
            Return Format(Date1, "dd/MM/yyyy HH:MM")
        End If
    End Function
    Public Function GetNo(ByVal no As Integer) As String
        If no = 0 Then
            Return ""
        Else
            Return no
        End If
    End Function
    Private Sub EXCEL()
        Dim Fname As String = Nothing
        Fname = Request.QueryString("branch") & "-" & hdnrun.Text & "Details.xls"
        filenames.Insert(filenames.Count, Fname)
        Response.Clear()
        Response.Buffer = True
        Response.Charset = ""
        Dim oStringWriter As New System.IO.StringWriter()
        Dim oHtmlTextWriter As New System.Web.UI.HtmlTextWriter(oStringWriter)
        png.RenderControl(oHtmlTextWriter)
        File.AppendAllText(Server.MapPath(".\\CallCount\\" & Fname), oStringWriter.ToString())
        Dim a As String = Server.MapPath(".\\CallCount\\" & Fname)
        'SendMailBranchWise("", Convert.ToInt32(Request.QueryString("branchid")), Fname)
        oHtmlTextWriter.Dispose()
        oStringWriter.Dispose()
    End Sub

    Private Sub SendMailBranchWise(ByVal BranchName As String, ByVal Branchid As Integer)
        'Dim filen As String() = filenames.ToArray()
        Dim MessageBody As String = "Routesheet Details report of " & BranchName & " branch for " & Date.Today & "."
        Dim Subject As String = "Routesheet Details report of " & BranchName & " branch."
        'Dim Mail As Boolean = SendMail(, ConfigurationManager.AppSettings("ToAdress"), "Test", Fname, MessageBody, Subject)
        'If Err.Number = 0 Then
        Dim objMail As New BASS.BrinksArya.BusinessLogicLayer.EmailRoute
        Dim itm As New BASS.BrinksArya.BusinessLogicLayer.Collections.EmailCollection
        objMail.WhereClause = " where branchid=" & Branchid
        itm = objMail.GetEmail()
        Dim MailFrom = ConfigurationManager.AppSettings("FromAdress")
        Dim MailTo = "sam@brinksarya.com"  ' Cahnge In Live Server For Send Mail 1.195.22.150"
        'Dim MailTo = ConfigurationManager.AppSettings("ToAdress") ' itm(0).mailid ' ' Cahnge In Live Server For Send Mail 1.195.22.150
        Dim Body As String = HTMLtext(MessageBody)
        Using message As _
                    New MailMessage(MailFrom, MailTo, Subject, Body)

            Dim copy As New MailAddress(ConfigurationManager.AppSettings("CC"))
            message.CC.Add(copy) '' Cahnge In Live Server For Send Mail 1.195.22.150

            Dim mailClient As New SmtpClient(ConfigurationManager.AppSettings("MailServer"))
            mailClient.UseDefaultCredentials = True
            message.Priority = MailPriority.High
            message.IsBodyHtml = True

            For Each s As String In filenames.ToArray()
                message.Attachments.Add(New Attachment(Server.MapPath(".\CallCount\" & s)))
            Next
            mailClient.Send(message)
        End Using

        For Each s As String In filenames.ToArray()
            File.Delete(Server.MapPath(".\\CallCount\\" & s))
        Next
        itm.Clear()
        objMail.Dispose()
        'End If
        'File.Delete(Server.MapPath(".\\CallCount\\" & Fname1))
    End Sub

    Private Function HTMLtext(ByVal Body As String) As String
        Dim StrBilder As New StringBuilder
        StrBilder.Append("<b>Dear Sir,<br><br> " & Body & "</b><br><br>")
        StrBilder.Append("<br><br>Best Wishes<br><br>BAIPL CSC Team</b>")
        Return StrBilder.ToString
    End Function
End Class