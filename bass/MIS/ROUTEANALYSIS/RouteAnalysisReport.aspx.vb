Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Imports Microsoft.VisualBasic
Namespace BASS
    Public Class RouteAnalysisReport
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
                    Master.Page.Title = "Route Analysis Report"
                    Dim BassMst As MPBASSMain = Me.Master
                    'RetValue = BassMst.GetPermission("MRReport.aspx")
                    RetValue = 15

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            'Me.rundate.Text = objcommon.getBritishFormatDate(Now())
                            Call bindbranch()

                            Call bindroute(-1)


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
        Public Sub bindroute(ByVal branchid As Integer)
            Dim objbranchroute As New BrinksArya.BusinessLogicLayer.BranchRoute
            objbranchroute.WhereClause = " where branchid =" & branchid
            Me.chklrouteno.DataSource = objbranchroute.Get_BranchRoute(False)
            Me.chklrouteno.DataBind()
            objbranchroute.Dispose()
        End Sub
        Private Function GetID(ByVal CheckBoxList As CheckBoxList) As String
            Dim Id As String = Nothing
            For Each itm As ListItem In CheckBoxList.Items
                If itm.Selected = True Then
                    Id = Id & "," & itm.Value
                End If
            Next
            If Not Id Is Nothing Then Id = Right(Id, Len(Id) - 1)
            Return Id
        End Function
        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim seconddate1 As Date
            Dim seconddate As String
            Dim objCommon As New BrinksArya.BusinessLogicLayer.Common
            seconddate1 = DateAdd(DateInterval.Day, 1, objCommon.GetUSFormatDate(Me.txtfromdate.Text))
            Dim Dy As Integer = DatePart(DateInterval.Weekday, seconddate1)
            If Dy = 1 Then
                seconddate = objCommon.getBritishFormatDate(DateAdd(DateInterval.Day, 1, seconddate1))
            Else
                seconddate = objCommon.getBritishFormatDate(seconddate1)
            End If
            Server.Transfer("ViewRouteAnalysis.aspx?style=" & Me.ddlview.SelectedItem.Text & "&branchid=" & IIf(Me.ddlbranch.SelectedValue.ToString = 0, 0, Me.ddlbranch.SelectedValue.ToString) & "&routeno=" & GetID(Me.chklrouteno) & "&firstdate=" & Me.txtfromdate.Text & "&seconddate=" & seconddate & "&branchname=" & Me.ddlbranch.SelectedItem.Text)
        End Sub

        Protected Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            Call bindroute(ddlbranch.SelectedItem.Value)
        End Sub
    End Class
    
End Namespace
