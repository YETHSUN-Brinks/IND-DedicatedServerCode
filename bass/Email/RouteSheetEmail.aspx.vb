Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Namespace BASS
    Public Class RouteSheet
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
                    Master.Page.Title = "Route Sheet Email"
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("RouteSheet.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            Me.rundate.Text = objcommon.getBritishFormatDate(Now())
                            Call bindbranch()

                            bindrun(Session("branchid"))


                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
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
        Public Sub bindrun(ByVal branchid As Integer)
            Dim objrslist As New BrinksArya.BusinessLogicLayer.DailyRun
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            objrslist.WhereClause = " where branchid =" & branchid & " and rundate='" & objcommon.GetUSFormatDate(Me.rundate.Text) & "'"
            ddlrunno.DataSource = objrslist.GetRun(False)
            ddlrunno.DataBind()
            objrslist.Dispose()
            objcommon.Dispose()
        End Sub

        Private Function GetId(ByVal CheckBoxList As CheckBoxList, ByVal flg As Integer) As String
            Dim i, j As Integer
            Dim Str As String = ""
            Dim Id As String = Nothing
            Dim Id1 As String = Nothing
            For i = 0 To CheckBoxList.Items.Count - 1
                If CheckBoxList.Items(i).Selected = True Then
                    Str = Str & IIf(Str.Length > 0, "','", "") & CheckBoxList.Items(i).Value
                End If
            Next
            If Str Is Nothing Then
                If flg = 1 Then
                    For j = 0 To CheckBoxList.Items.Count - 1
                        Id1 = Id1 & IIf(Id1.Length > 0, "','", "") & CheckBoxList.Items(j).Value
                    Next
                    If Len(Id1) <= 0 Then
                        Id = 0
                    Else
                        Id = Right(Id1, Len(Id1) - 1)
                    End If
                Else
                    Id = 0
                End If
            Else
                Id = Str
            End If

            Return Id
        End Function


        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim runno As String = GetId(ddlrunno, 0)
            Dim run As String = objcommon.GetControlTextValue(ddlrunno)

            objcommon.Dispose()
            Server.Transfer("ViewRouteSheet.aspx?style=" & Me.ddlview.SelectedItem.Text & "&branchid=" & IIf(Me.ddlbranch.SelectedValue.ToString = 0, 0, Me.ddlbranch.SelectedValue.ToString) & "&runno='" & IIf(runno = "", 0, runno) & "'" & "&rundate=" & Me.rundate.Text & "&branch=" & IIf(Me.ddlbranch.SelectedItem.Text = "", "", Me.ddlbranch.SelectedItem.Text) & "&run=" & run)

        End Sub

        Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Call bindrun(ddlbranch.SelectedItem.Value)
        End Sub
    End Class
    ' Server.Transfer("ViewRouteSheet.aspx?style=" & Me.ddlview.SelectedItem.Text & "&branchid=" & Me.ddlbranch.SelectedValue.ToString & "&runno='" & IIf(Me.ddlrunno.SelectedItem.Value = "", 0, Me.ddlrunno.SelectedItem.Text) & "'&rundate=" & Me.rundate.Text)
    'Server.Transfer("ViewEBillGeneralCancelReport.aspx?style=" & Me.ddlviewin.SelectedItem.Text & "&fromdate=" & IIf(Me.txtfromdate.Text.Trim.Equals(""), "", Me.txtfromdate.Text) & "&todate=" & IIf(Me.txttodate.Text.Trim.Equals(""), "", Me.txttodate.Text))
End Namespace
