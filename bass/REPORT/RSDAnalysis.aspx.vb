Imports System.Data.SqlClient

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
                            txtfromdate.Text = objcommon.getBritishFormatDate(Now.Date)
                            txttodate.Text = objcommon.getBritishFormatDate(Now.Date)
                            addattributes()
                            Call bindzone()
                            Call bindbranch(-1)
                            Call BindCustomer(-1)
                            Call BindMonth(ddlfrmonth)
                            Call BindYear(ddlfryear)
                            Call BindMonth(ddltomonth)
                            Call BindYear(ddltoyear)
                            viewflag = True
                            lbsubmit.Attributes.Add("onclick", "return validate();")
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
        Public Sub addattributes()
            rdbdaily.Attributes.Add("onclick", "validate(" & rdbdaily.ClientID & "," & rdbmonthly.ClientID & ");")
            rdbmonthly.Attributes.Add("onclick", "validate(" & rdbdaily.ClientID & "," & rdbmonthly.ClientID & ");")
        End Sub
        Sub bindzone()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Dim dr As SqlDataReader
            'Objbranch.WhereClause = Session("BRANCH_IDS")
            Objbranch.OrderBy = " order by zonename"
            dr = Objbranch.Getzone()
            Me.routezone.DataSource = dr
            Me.routezone.DataBind()
            Objbranch.Dispose()
            dr = Nothing
        End Sub

        Public Sub BindMonth(ByVal ddlmonth As DropDownList)
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            objcommon.GetMonth(ddlmonth)
            objcommon.Dispose()
        End Sub

        Public Sub BindYear(ByVal ddlyear As DropDownList)
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            objcommon.GetYear(ddlyear)
            objcommon.Dispose()
        End Sub
        Sub bindbranch(ByVal zoneid As String)
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS") & " and zoneid in (" & zoneid & ")"
            Objbranch.OrderBy = " order by branchname"

            Dim dr As BASS.BrinksArya.BusinessLogicLayer.Collections.BranchCollection
            dr = Objbranch.Getbranch(False)

            Me.routebranch.DataSource = dr
            Me.routebranch.DataBind()
            Objbranch.Dispose()
            dr = Nothing
        End Sub
        Private Sub BindCustomer(ByVal branchid As String)
            Dim objcustomer As New BASS.BrinksArya.BusinessLogicLayer.BranchCustomer
            objcustomer.WhereClause = " where branchid in (" & branchid & ")"
            objcustomer.OrderBy = " order by customername"
            ckcustomer.DataSource = objcustomer.GetdistCustomer()
            ckcustomer.DataBind()
            objcustomer.Dispose()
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

        Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick

            Dim cstid, branchname, fromdate, todate, style, type As String
            Dim branchid, zoneid, frommonth, fromyear, tomonth, toyear As String
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            'routeno = IIf(ckroutno.Text = "", "", objcommon.GetControlValue(ckroutno))
            Dim rptview As Integer = 0
            cstid = objcommon.GetControlValue(ckcustomer)
            branchid = objcommon.GetControlValue(routebranch)
            zoneid = objcommon.GetControlValue(routezone)

            'branchname = routebranch.SelectedItem.Text
            style = ddlstyle.SelectedItem.Text
            'rundate = txtrundate.Text
            fromdate = txtfromdate.Text
            todate = txttodate.Text
            frommonth = ddlfrmonth.SelectedItem.Value
            fromyear = ddlfryear.SelectedItem.Value

            tomonth = ddltomonth.SelectedItem.Value
            toyear = ddltoyear.SelectedItem.Value

            type = rdbtype.SelectedItem.Value

            If rdbdaily.Checked = True Then
                rptview = 1
            ElseIf rdbmonthly.Checked = True Then
                rptview = 2
            End If

            Server.Transfer("ViewRSDAnalysis.aspx?branchid=" & branchid & "&cstid=" & cstid & "&zoneid=" & zoneid & "&fromdate=" & fromdate & "&todate=" & todate & "&frmonth=" & frommonth & "&fryear=" & fromyear & "&tomonth=" & tomonth & "&toyear=" & toyear & "&type=" & type & "&style=" & style & "&vtype=" & rptview)

        End Sub

        Protected Sub routezone_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles routezone.SelectedIndexChanged
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim zoneid As String
            zoneid = objcommon.GetControlValue(routezone)
            bindbranch(IIf(zoneid = "", -1, zoneid))
            BindCustomer(-1)
            objcommon.Dispose()
        End Sub

        Protected Sub routebranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles routebranch.SelectedIndexChanged
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim branchid As String
            branchid = objcommon.GetControlValue(routebranch)
            BindCustomer(IIf(branchid = "", -1, branchid))
            objcommon.Dispose()
        End Sub

        Protected Sub Chkallrz_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Chkallrz.CheckedChanged
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim zoneid As String
            zoneid = objcommon.GetControlValue(routezone)
            bindbranch(IIf(zoneid = "", -1, zoneid))
            BindCustomer(-1)
            objcommon.Dispose()
        End Sub

        Protected Sub Chkallrb_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Chkallrb.CheckedChanged
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim branchid As String
            branchid = objcommon.GetControlValue(routebranch)
            BindCustomer(IIf(branchid = "", -1, branchid))
            objcommon.Dispose()
        End Sub
    End Class

End Namespace
