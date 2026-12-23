
Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls


Namespace BASS
    Public Class StopHandover
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean = True
        Private countflg As String
        Private dVal As Integer

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents txtbranchname As System.Web.UI.WebControls.TextBox
        Protected WithEvents rfvcity As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtaddress As System.Web.UI.WebControls.TextBox
        Protected WithEvents ddlatm As System.Web.UI.WebControls.DropDownList


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim retval As Integer
            Master.Page.Title = "Stop Hand Over"
            Try

                If Not Page.IsPostBack Then

                    ddlbranch.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("StopHandover.aspx")
                    Me.lbltitle.Text = "You are Modifying Stops Handover Information"
                    Me.lbsubmit.Attributes.Add("onclick", "return ValidationCheck();")
                    Me.lbSave.Attributes.Add("onclick", "return ValidationCheck();")
                    RegisterCloseScript()
                    div1.Visible = False
                    txtstatusdate.Attributes.Add("onBlur", "return getdateValidationGT" + "('txtstatusdate','Handover ');")
                    If retval > 0 Then
                        Me.txtstatusdate.Attributes.Add("OnKeyPress", DATE_NUMBER)
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',500);")
                        Me.ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlbank.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        txtmodifiedby.Text = Session("UserName")
                        txtmodifiedon.Text = Now
                        bindbranch()
                        ddlbranch.ClearSelection()
                        If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                            ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                        End If
                        bindcustomer(Session("branchid"))
                        bindatm(-1, -1)

                       
                       
                    Else
                        viewflag = False
                    End If
              
              

                End If

            Catch er As Exception
                Call TrapError(er)
            Finally
                If (viewflag = False) Then Server.Transfer("../../../blankpage.aspx")
            End Try

        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('../../../default.aspx');")
            End If
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(chkcust, False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(chkcust, True)

        End Sub
       

        Sub SubmitValue(ByVal lstbox As CheckBoxList, ByVal VReturn As Boolean)

            Dim ObjStop As New BrinksArya.BusinessLogicLayer.Stops
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Page.IsValid = True Then
                    Dim item As ListItem
                    For Each item In lstbox.Items
                        If item.Selected = True Then
                           
                            ObjStop.stopid = item.Value()
                            ObjStop.handoverdate = ObjCommon.GetUSFormatDate(txtstatusdate.Text)
                            ObjStop.statusid = 46
                            ObjStop.remarks = txtremarks.Text
                            ObjStop.pickupdate = ""
                            ObjStop.stopname = ""
                            ObjStop.UserId = Session("UserId")
                            dVal = ObjStop.UpdateHO
                            If dVal = ObjStop.UserId Then
                                lblmessage.Text = REC_ADDED
                                div1.Visible = False
                            ElseIf dVal = -2 Then
                                lblmessage.Text = "<b><i><font color=red size=2>Hand over Date is less than Taken over Date,You can not Handover Stop</font></i></b>"
                                div1.Visible = False
                            ElseIf dVal = -3 Then
                                lblmessage.Text = "<b><i><font color=red size=2>Stop is already Handedover,You can not Handover Stop</font></i></b>"
                                div1.Visible = False
                            ElseIf dVal = -1 Then
                                Dim lblrundate As New Label
                                div1.Visible = True
                                Dim str As New StringBuilder
                                str.Append("<tr class=normalTextSmallerBold>")
                                str.Append("    <td>")
                                str.Append(ObjStop.stopname)
                                str.Append("    </td>")
                                str.Append("    <td>")
                                str.Append(ObjCommon.getBritishFormatDate(ObjStop.pickupdate) & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<font size=1>Handover date should be greater than last pickup date</font>")
                                str.Append("    </td>")
                                'str.Append("    <td>")
                                'str.Append("<b><i><font size=1>Hand Over Shuld be greater than or equal to takenoverdate and pickupdate</font></i></b>")
                                'str.Append("    </td>")
                                str.Append("</tr>")
                                lblrundate.Text = str.ToString
                                Me.plstops.Controls.Add(lblrundate)
                                lbhf.Text = "<b><i><font color=red size=2>Hand Over date is Wrong for Following Stops, You can not Handover Stop</font></i></b>"

                            Else
                                lblmessage.Text = CONTACT_ADMIN
                            End If
                        End If

                    Next
                End If
                Call bindatm(ddlbranch.SelectedItem.Value, ddlbank.SelectedItem.Value)
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dVal = 1 Then
                    If VReturn = True Then
                        Server.Transfer("../../../default.aspx")
                    End If
                End If
            End Try
        End Sub
        Private Sub MessageBox(ByVal strMsg As String)
            Dim lbl As New Label
            lbl.Text = "<script language='javascript'>" & Environment.NewLine _
            & "window.alert(" & "'" & strMsg & "'" & ")</script>"
            ' add the label to the page to display the alert
            Page.Controls.Add(lbl)
        End Sub
        Private Sub MoveDive(ByVal strMsg As String)
            Dim lbl As New Label
            lbl.Text = "<script language='javascript'>" & Environment.NewLine _
            & "move(2940) </script>"
            Page.Controls.Add(lbl)
        End Sub

        Sub bindcustomer(ByVal branchid As Integer)
            Dim Objbank As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
            Objbank.OrderBy = " Order by customername"
            Objbank.WhereClause = " where branchid=" & branchid
            ddlbank.DataSource = Objbank.GetBranchCustomer(True)
            ddlbank.DataBind()
            Objbank.Dispose()
        End Sub
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Private Sub bindatm(ByVal branchid As Integer, ByVal customerid As Integer)


            Dim objatm As New BASS.BrinksArya.BusinessLogicLayer.Stops
            objatm.OrderBy = " Order by stopname"
            objatm.WhereClause = " where statusid=46 and branchid= " & branchid & " and customerid =" & customerid
            chkcust.DataSource = objatm.GetStopsWithdate(False)
            chkcust.DataBind()
            objatm.Dispose()
           
        End Sub
        Private Sub ddlbank_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbank.SelectedIndexChanged
            bindatm(ddlbranch.SelectedItem.Value, ddlbank.SelectedItem.Value)
        End Sub
        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            bindcustomer(ddlbranch.SelectedItem.Value)
            bindatm(-1, -1)
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            dVal = -4
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            dVal = -4
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub

        Public Function GetDateTime(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy HH:mm")
        End Function

        Public Function GetDate(ByVal Date1 As DateTime) As String
            Return Format(Date1, "dd/MM/yyyy")
        End Function
        Public Function GetLock(ByVal lock As Boolean) As String
            If lock = True Then
                Return "Yes"
            Else
                Return "No"
            End If
        End Function

    End Class

End Namespace
