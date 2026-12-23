Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Imports System.Net.Mail
Imports System.IO


Namespace BASS
    Public Class CDPMISReport
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents Requiredfieldvalidator6 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator7 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator8 As System.Web.UI.WebControls.RequiredFieldValidator
        'Protected WithEvents Requiredfieldvalidator1 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents rgvgun As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents Button1 As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents lblsubup As System.Web.UI.HtmlControls.HtmlInputButton


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetValue As Integer
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try

                If Not Page.IsPostBack Then
                    Master.Page.Title = "CDP Customer Report"
                    lbsubmit.Attributes.Add("onClick", "return CheckTodate(); ")
                    Dim BassMst As MPBASSMain = Me.Master

                    RetValue = BassMst.GetPermission("CDPMISSumReport.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then

                            bindbranch()
                            Call bindbillcustnew()
                            Call bindCust(-1, -1)
                            txtfromdate.Text = objcommon.getBritishFormatDate(Now().Date)
                            txttodate.Text = objcommon.getBritishFormatDate(Now().Date)

                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
                divburial.Visible = False
            Catch er As Exception
                'Call TrapError(er)
            Finally

                If ViewFlag Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub


        Public Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            chklBranch.DataSource = Objbranch.Getbranch(True)
            chklBranch.DataBind()
            chklBranch.Items.RemoveAt(0)
            Objbranch.Dispose()
        End Sub
        Sub bindbillcust(ByVal branchid As String)

            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            Objstate.WhereClause = " where branchid  in (" & branchid & ")"
            Objstate.OrderBy = " order by billtocustomer"
            Me.ddlbillcust.DataSource = Objstate.GetCdpBillCustomer2(True)
            Me.ddlbillcust.DataBind()
            Objstate.Dispose()

        End Sub

        Sub bindbillcustnew()

            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            'Objstate.WhereClause = " where branchid  in (" & branchid & ")"
            Objstate.OrderBy = " order by billtocustomer"
            Me.ddlbillcust.DataSource = Objstate.GetATMBillCustomer2(True)
            Me.ddlbillcust.DataBind()
            Objstate.Dispose()

        End Sub
        Public Sub bindCust(ByVal billtocustomerid As Integer, ByVal branchid As String)
            Dim obj As New BASS.BrinksArya.BusinessLogicLayer.brbilltocust
            obj.WhereClause = " where billtocustomerid =" & billtocustomerid & " and branchid in (" & branchid & ")"
            obj.OrderBy = " order by customername"
            ckcustomer.DataSource = obj.GetBillToCustomerDetailinfo(False)
            ckcustomer.DataBind()
            If Me.ckcustomer.Items.Count() > 0 Then
                Me.ckcustall.Visible = True
            Else
                Me.ckcustall.Visible = False
            End If
            obj.Dispose()

        End Sub
        Protected Sub billtocustomerid_SelectedIndexChanged(sender As Object, e As EventArgs)
            If ddlbillcust.SelectedValue = "3" Then
                divburial.Visible = True
            Else
                divburial.Visible = False
            End If
        End Sub
        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim custname As String
            Dim branchids As String
            Dim burialOption As String

            If rbBurial.Checked Then
                burialOption = "BURIAL"
            ElseIf rbNonBurial.Checked Then
                burialOption = "NON BURIAL"
            Else
                burialOption = "All"
            End If

            If ckcustall.Checked = True Then
                custname = "ALL"
            Else
                custname = objcommon.GetControlValue(ckcustomer)
                If String.IsNullOrEmpty(custname) Then
                    custname = "ALL"
                End If
            End If

            If chkselectallbranch.Checked = True Then
                branchids = "ALL"
            Else
                branchids = objcommon.GetControlValue(Me.chklBranch)
            End If

            Response.Redirect("ViewCDPMISSum.aspx?rname=" & ddlrtype.SelectedItem.Value & "&branchid=" & branchids & "&billtocustomerid=" & IIf(Me.ddlbillcust.SelectedItem.Value = 0, 0, Me.ddlbillcust.SelectedItem.Value) & "&custname=" & custname & "&fromdate=" & txtfromdate.Text & "&todate=" & txttodate.Text & "&rpt=" & ddlrp.SelectedItem.Value & "&brname=" & IIf(ddlbranch.SelectedItem.Value.Equals(0), "", ddlbranch.SelectedItem.Text) & "&burial_nonburial=" & burialOption)
        End Sub


        'Protected Sub chklbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chklBranch.SelectedIndexChanged
        '    Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        '    Dim branchids As String
        '    branchids = objcommon.GetControlValue(Me.chklBranch)
        '    Call bindbillcust(branchids)
        '    bindCust(ddlbillcust.SelectedItem.Value, branchids)
        '    objcommon.Dispose()
        'End Sub
        'Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
        '    Call bindbillcust(ddlbranch.SelectedItem.Value)
        '    bindCust(ddlbillcust.SelectedItem.Value, ddlbranch.SelectedItem.Value)
        'End Sub
        'Protected Sub lbsendmail_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsendmail.ServerClick
        '    Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        '    Dim custname As String = objcommon.GetControlValue(ckcustomer)
        '    Response.Redirect("ViewCDPMISSumEmail.aspx?style=" & Me.ddlview.SelectedItem.Text & "&branchid=" & IIf(Me.ddlbranch.SelectedValue.ToString = 0, 0, Me.ddlbranch.SelectedValue.ToString) & "&billtocustomerid=" & IIf(Me.ddlbillcust.SelectedItem.Value = 0, 0, Me.ddlbillcust.SelectedItem.Value) & "&custname=" & custname & "&fromdate=" & txtfromdate.Text & "&todate=" & txttodate.Text & "&rpt=" & ddlemail.SelectedItem.Value & "&brname=" & IIf(ddlbranch.SelectedItem.Value.Equals(0), "", ddlbranch.SelectedItem.Text))
        'End Sub
        Private Sub CreateExcelFiel()
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim customerid As String = objcommon.GetControlValue(Me.ckcustomer)
            Dim tomail, ccmail, billtocus As String
            tomail = ""
            ccmail = ""
            billtocus = ""

            Dim myReader As SqlDataReader
            Dim Sql As String = "select * from V_BillE where customerid in (" & customerid & ") and cityid in (select cityid from t_customer where customerid in(" & customerid & "))"
            myReader = BAIPL.DataAccessLayer.SqlHelper.ExecuteReader(ConfigurationManager.AppSettings("ConnectionString"), CommandType.Text, Sql)
            While myReader.Read()
                tomail = myReader("email")
                ccmail = myReader("ccemail")
                billtocus = myReader("billtocustomer")
            End While

            If tomail <> "" Then
                Dim Fname As String = Nothing
                Fname = Format(Date.Now, "MMddyyyyHHmm") & ddlbranch.SelectedItem.Text.Trim & "  --" & billtocus & "  Details.xls"
                Response.Clear()
                Response.Buffer = True
                Response.Charset = ""
                Dim oStringWriter As New System.IO.StringWriter()
                Dim oHtmlTextWriter As New System.Web.UI.HtmlTextWriter(oStringWriter)
                Me.pnlexcel.RenderControl(oHtmlTextWriter)
                File.AppendAllText(Server.MapPath(".\\Reports\\" & Fname), oStringWriter.ToString())
                oHtmlTextWriter.Dispose()
                oStringWriter.Dispose()
                Call SendMailC(Fname, tomail, ccmail)
            Else
                lblmessage.Text = "<b><i><font color=red size=2>Email Address not Found</font></i></b>"
            End If
        End Sub

        Private Sub SendMailC(ByVal Fname1 As String, ByVal tomail As String, ByVal ccmail As String)
            Dim Status, SendMailTime As String
            Dim Code
            Dim MessageBody As String = "CDP Report "
            Dim Subject As String = "CDP Report "
            'Dim Mail As Boolean = SendMail(, ConfigurationManager.AppSettings("ToAdress"), "Test", Fname, MessageBody, Subject)
            If Err.Number = 0 Then

                Dim MailFrom = ConfigurationManager.AppSettings("FromAdress")
                Dim MailTo = tomail
                'Dim MailTo = ConfigurationManager.AppSettings("ToAdress") ' itm(0).mailid ' ' Cahnge In Live Server For Send Mail 1.195.22.150
                Dim Body As String = HTMLtext(MessageBody)
                Using message As New MailMessage(MailFrom, MailTo, Subject, Body)

                    Dim copy As New MailAddress(ccmail)
                    message.CC.Add(copy) '' Cahnge In Live Server For Send Mail 1.195.22.150

                    Dim mailClient As New SmtpClient(ConfigurationManager.AppSettings("MailServer"))
                    mailClient.UseDefaultCredentials = True
                    message.Priority = MailPriority.High
                    message.IsBodyHtml = True

                    message.Attachments.Add(New Attachment(Server.MapPath(".\Reports\" & Fname1)))
                    mailClient.Send(message)
                End Using

            End If
            If Err.Number <> 0 Then
                Status = Err.Description
                Code = Err.Number
            Else
                Status = "<b><i>Mail has been sucessfully send</i></b>"
                Code = 0

            End If
            lblmessage.Text = Status
            File.Delete(Server.MapPath(".\\Reports\\" & Fname1))
            Dim ival As Integer
            SendMailTime = Now

            Dim customerid As String
            Dim i As Integer
            Dim cust As String()
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            customerid = ObjCommon.GetControlValue(Me.ckcustomer)
            cust = customerid.Split(",")
            For i = 0 To UBound(cust)
                ival = UpdateEmailStatus(SendMailTime, Convert.ToInt32(cust(i)))
            Next

        End Sub
        Sub BindGrid()
            btnsm.Enabled = True
            Dim dsCDPMISSum As New DataSet
            Dim str As String
            str = " select  convert(varchar,pickupdate,103) as 'Pickup Date',branchname as Branch, customername as Customer,stopdesc as 'Location',HirarchyCode as 'Custoemr Code',TotalAmt,n1000 as 'Note 1000',n500 as 'Note 500',n100 as 'Note 100',n50 as 'Note 50',n20 as 'Note 20',n10 as 'Note 10',n5 as 'Note 5',n2 as 'Note 2',n1 as 'Note 1',TotalCoinAmt,depslipno as 'Deposit Slip No',sealno  as 'Blue Seal' from V_CDP_MIS_DS " & BuildQuery()
            dsCDPMISSum = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, str)
            dgcdp.DataSource = dsCDPMISSum.Tables(0).DefaultView
            dgcdp.DataBind()
            If dsCDPMISSum.Tables(0).Rows.Count = 0 Then
                ' btnsm.Enabled = False
                Me.lblmessage.Text = "<b><i><font color=red size=2>No Record is found you can not send e-mail</font></i></b>"
            Else
                CreateExcelFiel()
            End If
            dsCDPMISSum.Dispose()
        End Sub
        Function BuildQuery() As String
            Dim strQuery As New StringBuilder
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim branchid, emailstatus As Integer
            Dim customerid As String
            Dim fromdate, todate As String
            branchid = Convert.ToInt32(ddlbranch.SelectedItem.Value)
            'billtocustomerid = Convert.ToInt32(Me.ddlbillcust.SelectedItem.Value)
            customerid = ObjCommon.GetControlValue(Me.ckcustomer)
            fromdate = ObjCommon.GetUSFormatDate(Me.txtfromdate.Text.Trim)
            todate = ObjCommon.GetUSFormatDate(Me.txttodate.Text.Trim)
            emailstatus = Convert.ToInt32(Me.ddlemail.SelectedItem.Value)

            If branchid = 0 Then
                If strQuery.Length = 0 Then strQuery.Append(Session("BRANCH_IDS")) Else strQuery.Append(" and branchid=" & Session("branchid"))
            Else
                If strQuery.Length = 0 Then strQuery.Append(" where branchid=" & branchid) Else strQuery.Append(" and branchid =" & branchid)
            End If
            'If billtocustomerid > 0 Then
            '    If strQuery.Length = 0 Then strQuery.Append(" where billtocustomerid=" & billtocustomerid) Else strQuery.Append(" and billtocustomerid =" & billtocustomerid)
            'End If

            If customerid > 0 Then
                If strQuery.Length = 0 Then strQuery.Append(" where customerid in(" & customerid & ")") Else strQuery.Append(" and customerid in(" & customerid & ")")
            End If
            If Trim(fromdate) <> "" And Trim(todate) <> "" Then
                If strQuery.Length = 0 Then strQuery.Append(" WHERE pickupdate between '" & fromdate & " ' and '" & todate & "'") Else strQuery.Append(" and pickupdate between '" & fromdate & " ' and '" & todate & "'")
            End If
            If emailstatus <> 2 Then
                If strQuery.Length = 0 Then strQuery.Append(" where ismailsend=" & emailstatus) Else strQuery.Append(" and ismailsend =" & emailstatus)
            End If
            Return (strQuery.ToString)
        End Function
        Private Function HTMLtext(ByVal Body As String) As String
            Dim StrBilder As New StringBuilder
            StrBilder.Append("<b>Dear Sir,<br><br> " & Body & "</b><br><br>")
            StrBilder.Append("<br><br>Best Wishes<br><br>BAIPL  Team</b>")
            Return StrBilder.ToString
        End Function
        Protected Sub btnsm_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsm.Click
            Try
                pnlexcel.Visible = True
                BindGrid()
                ' btnsm.Enabled = False
                pnlexcel.Visible = False
            Catch er As Exception
                Call TrapError(er)
            End Try

        End Sub
        Protected Sub ddlbillcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbillcust.SelectedIndexChanged
            Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim branchids As String
            branchids = objcommon.GetControlValue(Me.chklBranch)
            Call bindCust(ddlbillcust.SelectedItem.Value, branchids)
            objcommon.Dispose()
        End Sub

        Protected Sub ckcustomer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ckcustomer.SelectedIndexChanged
            btnsm.Enabled = True
        End Sub

        Function UpdateEmailStatus(ByVal sendmailtime As String, ByVal cust As Integer) As Integer
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim branchid, emailstatus As Integer
            Dim customerid As Integer
            Dim fromdate, todate As String
            branchid = Convert.ToInt32(ddlbranch.SelectedItem.Value)
            customerid = cust
            fromdate = ObjCommon.GetUSFormatDate(Me.txtfromdate.Text.Trim)
            todate = ObjCommon.GetUSFormatDate(Me.txttodate.Text.Trim)
            emailstatus = Convert.ToInt32(Me.ddlemail.SelectedItem.Value)

            Dim sqlparams(8) As SqlParameter
            Dim retvalue As Integer
            sqlparams(0) = New SqlParameter("@branchid", branchid)
            sqlparams(1) = New SqlParameter("@customerid", customerid)
            sqlparams(2) = New SqlParameter("@frdate", fromdate)
            sqlparams(3) = New SqlParameter("@todate", todate)
            sqlparams(4) = New SqlParameter("@emailsent", sendmailtime)
            sqlparams(5) = New SqlParameter("@ismailsend", emailstatus)
            sqlparams(6) = New SqlParameter("@addedby", Session("USERID"))
            sqlparams(7) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "SP_InsertCDPCustRptLog", sqlparams)
            retvalue = sqlparams(7).Value
            sqlparams = Nothing
            Return retvalue
        End Function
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

        'Private Sub chkselectallbranch_CheckedChanged(sender As Object, e As EventArgs) Handles chkselectallbranch.CheckedChanged
        '    Dim objcommon As New BASS.BrinksArya.BusinessLogicLayer.Common
        '    Dim branchids As String
        '    branchids = objcommon.GetControlValue(Me.chklBranch)
        '    Call bindbillcust(branchids)
        '    bindCust(ddlbillcust.SelectedItem.Value, branchids)
        '    objcommon.Dispose()
        'End Sub
    End Class
End Namespace
