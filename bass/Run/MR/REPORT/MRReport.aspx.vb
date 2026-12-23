Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Namespace BASS
    Public Class MRReport
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents Requiredfieldvalidator6 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator7 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator8 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator1 As System.Web.UI.WebControls.RequiredFieldValidator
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
                'lblsearch.Text = BRANCH_IDS & " and branchid = " & Session("branchid")
                If Not Page.IsPostBack Then
                    Master.Page.Title = "Master Run"
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("MRReport.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            'Me.rundate.Text = objcommon.getBritishFormatDate(Now())
                            Call bindbranch()

                            bindroot(-1)


                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
                ' Me.lbsubmit.Attributes.Add("onclick", " return getCheck(this.checked,this.id,'ddlrunno');")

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
            Objbranch.Dispose()
        End Sub

        '''''''''''''''''''''''''''code for run binding''''''''''''''''''
        'Public Sub bindrun(ByVal branchid As Integer)
        '    Dim objrslist As New BrinksArya.BusinessLogicLayer.MasterRun
        '    Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
        '    objrslist.WhereClause = " where branchid =" & branchid
        '    ddlrunno.DataSource = objrslist.GetMasterRunForRpt(False)
        '    chkbranchall.Visible = True
        '    ddlrunno.DataBind()
        '    objrslist.Dispose()
        '    objcommon.Dispose()
        'End Sub
        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        Public Sub bindroot(ByVal branchid As Integer)
            Dim objrslist As New BrinksArya.BusinessLogicLayer.BranchRoute
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            objrslist.WhereClause = " where branchid =" & branchid
            ddlrunno.DataSource = objrslist.Get_BranchRoute(False)
            chkbranchall.Visible = True
            ddlrunno.DataBind()
            objrslist.Dispose()
            objcommon.Dispose()
        End Sub

        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim routno = ObjCommon.GetControlValue(Me.ddlrunno)
            Dim day = ObjCommon.GetControlValue(Me.Chkdays)
            If Me.ddlview.SelectedItem.Text <> "Excel" Then
                Dim jscript As String
                'jscript = "<script language=JavaScript>window.open(""ViewMasterRun.aspx?style=" & Me.ddlview.SelectedItem.Text & "&branchid=" & IIf(Me.ddlbranch.SelectedValue.ToString = 0, 0, Me.ddlbranch.SelectedValue.ToString) & "&runno=" & IIf(Me.ddlrunno.SelectedItem.Value = "", 0, Me.ddlrunno.SelectedItem.Value) & """)<" & "/" & "script>"
                jscript = "<script language=JavaScript>window.open(""ViewMasterRun.aspx?style=" & Me.ddlview.SelectedItem.Text & "&branchid=" & IIf(Me.ddlbranch.SelectedValue.ToString = 0, 0, Me.ddlbranch.SelectedValue.ToString) & "&routno=" & routno & "" & "&day=" & day & """)<" & "/" & "script>"
                Me.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            Else
                Server.Transfer("ViewMasterRun.aspx?style=" & Me.ddlview.SelectedItem.Text & "&branchid=" & IIf(Me.ddlbranch.SelectedValue.ToString = 0, 0, Me.ddlbranch.SelectedValue.ToString) & "&routno=" & routno & "" & "&day=" & day)
            End If
        End Sub

        Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Call bindroot(ddlbranch.SelectedItem.Value)

        End Sub
    End Class
    ' Server.Transfer("ViewRouteSheet.aspx?style=" & Me.ddlview.SelectedItem.Text & "&branchid=" & Me.ddlbranch.SelectedValue.ToString & "&runno='" & IIf(Me.ddlrunno.SelectedItem.Value = "", 0, Me.ddlrunno.SelectedItem.Text) & "'&rundate=" & Me.rundate.Text)
    'Server.Transfer("ViewEBillGeneralCancelReport.aspx?style=" & Me.ddlviewin.SelectedItem.Text & "&fromdate=" & IIf(Me.txtfromdate.Text.Trim.Equals(""), "", Me.txtfromdate.Text) & "&todate=" & IIf(Me.txttodate.Text.Trim.Equals(""), "", Me.txttodate.Text))
End Namespace
