Imports System.Data.SqlClient
Imports System.Data

Namespace BASS
    Public Class adddr
        Inherits System.Web.UI.Page

        Private viewflag As Boolean = True
        Private countflg As String

        Protected WithEvents runsubmit As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents runsubex As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents runclose As System.Web.UI.HtmlControls.HtmlInputButton
        Protected WithEvents branchtype As System.Web.UI.WebControls.CheckBox
        Protected WithEvents routetype As System.Web.UI.WebControls.CheckBox
        Protected WithEvents rwtype As System.Web.UI.WebControls.CheckBox
        Protected WithEvents atmtype As System.Web.UI.WebControls.CheckBox
        Private dVal As Integer
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents ckshift1 As System.Web.UI.WebControls.CheckBox
        Protected WithEvents ckshift2 As System.Web.UI.WebControls.CheckBox


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here

            If Not Page.IsPostBack Then
                Dim retval As Integer
                Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                Try
                    If Not Page.IsPostBack Then
                        Dim BassMst As MPBASSMain = Me.Master
                        retval = BassMst.GetPermission("Recon.aspx")
                        If retval > 0 Then
                            lbltitle.Text = "Select Criteria to view the report"
                            'Me.cbremoveall.Attributes.Add("OnClick", "return allCheck()")
                            'txtrundate.Text = objcommon.getBritishFormatDate(Now.Date)
                            'Call bindshift()
                            Call bindbranch()

                            Call bindbillcust()

                            Call Bindmonth(ddlfrommonth)
                            Call BindYear(ddlfromyear, 2006)
                            Call Bindmonth(ddltomonth)
                            Call BindYear(ddltoyear, 2006)

                            viewflag = True
                            'lbsubmit.Attributes.Add("onclick", "return validate();")
                        Else
                            viewflag = False
                        End If
                    End If
                Catch er As Exception
                    Call TrapError(er)
                Finally
                    If (viewflag = False) Then Server.Transfer("../blankpage.aspx")
                End Try
            End If
        End Sub
       
      
        Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            Objbranch.OrderBy = " order by branchname"

            Dim dr As BASS.BrinksArya.BusinessLogicLayer.Collections.BranchCollection
            dr = Objbranch.Getbranch(False)

            Me.ckbranch.DataSource = dr
            Me.ckbranch.DataBind()
            Objbranch.Dispose()
            dr = Nothing
        End Sub
        Sub bindbillcust()
            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            'Objstate.WhereClause = " where branchid in (" & branchid & ")"
            Objstate.OrderBy = " order by billtocustomer "
            Me.ddlbilltocst.DataSource = Objstate.GetCdpBillCustomer1(True)
            Me.ddlbilltocst.DataBind()
            Objstate.Dispose()
        End Sub

        Private Sub BindCustomer(ByVal whereclause As String)
            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            Objstate.WhereClause = whereclause
            Objstate.OrderBy = " order by customername"
            Chkservicecust.DataSource = Objstate.GetBillToCustomerDetailinfo1(False)
            Chkservicecust.DataBind()
            Objstate.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub

        Public Sub BindYear(ByVal ddl As DropDownList, ByVal year As Integer)
            Dim curryear As String
            Dim j As Integer = 0
            ddl.Items.Clear()
            curryear = System.DateTime.Now.Year()
            For i As Integer = year To curryear
                ddl.Items.Add(New ListItem(i, i))
            Next i

            If Not ddl.Items.FindByValue(System.DateTime.Now.Year()) Is Nothing Then
                ddl.Items.FindByValue(System.DateTime.Now.Year()).Selected = True
            End If
        End Sub
        Public Sub Bindmonth(ByVal ddl As DropDownList)

            For i As Integer = 1 To 12
                ddl.Items.Add(New ListItem(MonthName(i, True), i))
            Next
            If Not ddl.Items.FindByValue(Month(Now.Date)) Is Nothing Then
                ddl.Items.FindByValue(Month(Now.Date)).Selected = True
            End If


        End Sub


        Protected Sub ckbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ckbranch.SelectedIndexChanged
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim bids As String
            bids = objcommon.GetControlValue(ckbranch)
            Dim whereclause As String = " where billtocustomerid = " & ddlbilltocst.SelectedItem.Value & " and branchid in (" & IIf(bids = "", 0, bids) & ") "
            BindCustomer(whereclause)
            objcommon.Dispose()
        End Sub

        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim frommonth As Integer
            Dim frommonthname As String
            Dim fromyear As Integer

            Dim tomonth As Integer
            Dim tomonthname As String
            Dim toyear As Integer

            Dim billtocustid As Integer
            Dim billtocustname As String
            Dim bids As String
            Dim custids As String
            Dim QryBuilder As New StringBuilder

            Dim fromdate As String
            Dim todate As String
            Dim rtype As Integer
            

            frommonth = ddlfrommonth.SelectedItem.Value
            frommonthname = ddlfrommonth.SelectedItem.Text
            fromyear = ddlfromyear.SelectedItem.Value
            billtocustid = ddlbilltocst.SelectedItem.Value
            billtocustname = ddlbilltocst.SelectedItem.Text
            bids = objcommon.GetControlValue(ckbranch)
            custids = objcommon.GetControlValue(Chkservicecust)
            objcommon.Dispose()

            tomonth = ddltomonth.SelectedItem.Value
            tomonthname = ddltomonth.SelectedItem.Text
            toyear = ddltoyear.SelectedItem.Value
            fromdate = objcommon.getBritishFormatDate(DateSerial(fromyear, frommonth, 1).ToString())
            todate = objcommon.getBritishFormatDate(DateSerial(toyear, tomonth, Date.DaysInMonth(toyear, tomonth)).ToString())
            fromdate = objcommon.GetUSFormatDate(fromdate)
            todate = objcommon.GetUSFormatDate(todate)
            rtype = rdbltype.SelectedValue
            'If billtocustid > 0 Then
            '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_RSStopsAttended.billtocustomerid in (" & billtocustid & ")") Else QryBuilder.Append(" where V_RSStopsAttended.billtocustomerid in (" & billtocustid & ")")
            'End If

            'If bids = "" Then
            '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_RSStopsAttended.branchid in (" & Session("branchids") & ")") Else QryBuilder.Append(" where  V_RSStopsAttended.branchid in (" & Session("branchids") & ")")
            'ElseIf bids <> "" Then
            '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_RSStopsAttended.branchid in (" & bids & ")") Else QryBuilder.Append(" where  V_RouteServiceStatistic_Rpt.branchid in (" & bids & ")")
            'End If

            'If custids <> "" Then
            '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_RSStopsAttended.customerid in (" & custids & ")") Else QryBuilder.Append(" where V_RSStopsAttended.customerid in (" & custids & ")")
            'End If

            'If month > 0 Then
            '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and MONTH(V_RSStopsAttended.arrivaltime) = " & month & "") Else QryBuilder.Append(" where MONTH(V_RSStopsAttended.arrivaltime) = " & month & "")
            'End If

            'If year > 0 Then
            '    If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and YEAR(V_RSStopsAttended.arrivaltime) = " & year & "") Else QryBuilder.Append(" where YEAR(V_RSStopsAttended.arrivaltime) = " & year & "")
            'End If


            Server.Transfer("ViewRSStopsAttended.aspx?billtocustid=" & billtocustid & "&billtocustname=" & billtocustname & "&bids=" & bids & " &custids=" & custids & "&frommonth=" & frommonth & "&frommonthname=" & frommonthname & "&fromyear=" & fromyear & "&tomonth=" & tomonth & "&tomonthname=" & tomonthname & "&toyear=" & toyear & "&fromdate=" & fromdate & "&todate=" & todate & "&rtype=" & rtype)

            'Server.Transfer("ViewRSStopsAttended.aspx?wherecluase=" & QryBuilder.ToString & "")
        End Sub
        Function GetMonth(ByVal mnth As Integer) As String
            Dim mname As String = ""
            If mnth = 1 Then
                mname = "JAN"
            ElseIf mnth = 2 Then
                mname = "FEB"
            ElseIf mnth = 3 Then
                mname = "MAR"
            End If
            Return mname
        End Function

    End Class

End Namespace
