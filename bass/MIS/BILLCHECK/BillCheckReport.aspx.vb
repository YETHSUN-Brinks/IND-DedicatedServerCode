Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Namespace BASS
    Public Class BillCheckReport
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean
        Private All As Boolean = False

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
                    Master.Page.Title = "ATM Bill Check"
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
                            Call BindCustomer()
                            Call BindLOB()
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
        Private Sub BindCustomer()
            Dim ObjCustomer As New BASS.BrinksArya.BusinessLogicLayer.Customer
            ObjCustomer.OrderBy = " order by customername"
            Me.chklcustomer.DataSource = ObjCustomer.GetCustomer(False)
            Me.chklcustomer.DataBind()
            ObjCustomer.Dispose()
        End Sub
        Private Sub BindLOB()
            Dim ObjLOB As New BASS.BrinksArya.BusinessLogicLayer.Lob
            ObjLOB.OrderBy = " order by lob"
            Me.chkllob.DataSource = ObjLOB.GetLob(False)
            Me.chkllob.DataBind()
            ObjLOB.Dispose()
        End Sub
        Private Sub BindServiceGroup()
            Dim ObjServiceGroup As New BASS.BrinksArya.BusinessLogicLayer.ServiceGroup
            Dim LobId As String = Nothing
            'If All = False Then
            LobId = GetID(Me.chkllob)
            If Not LobId Is Nothing Then
                ObjServiceGroup.WhereClause = "where lobid in (" & LobId & ")"
            Else
                ObjServiceGroup.WhereClause = "where lobid in (-1)"
            End If

            'End If
            ObjServiceGroup.OrderBy = " order by servicegroup"
            Me.chklservicegroup.DataSource = ObjServiceGroup.GetServiceGroup(False)
            Me.chklservicegroup.DataBind()
            ObjServiceGroup.Dispose()
        End Sub
        Private Sub BindServiceSubGroup()
            Dim ObjServiceSubGroup As New BASS.BrinksArya.BusinessLogicLayer.ServiceSubGroup
            Dim ServiceGroupId As String = Nothing
            'If All = False Then
            ServiceGroupId = GetID(Me.chklservicegroup)
            If Not ServiceGroupId Is Nothing Then
                ObjServiceSubGroup.WhereClause = "where servicegroupid in (" & ServiceGroupId & ")"
            Else
                ObjServiceSubGroup.WhereClause = "where servicegroupid in (-1)"
            End If
            'End If
            ObjServiceSubGroup.OrderBy = " order by servicesubgroup"
            Me.chklservicesubgroup.DataSource = ObjServiceSubGroup.Getservicesubgroup(False)
            Me.chklservicesubgroup.DataBind()
            ObjServiceSubGroup.Dispose()
        End Sub
        Private Sub BindService()
            Dim ObjService As New BASS.BrinksArya.BusinessLogicLayer.servicetype
            Dim ServiceSubGroupId As String = Nothing
            'If All = False Then
            ServiceSubGroupId = GetID(Me.chklservicesubgroup)
            If Not ServiceSubGroupId Is Nothing Then
                ObjService.WhereClause = "where servicesubgroupid in (" & ServiceSubGroupId & ")"
            Else
                ObjService.WhereClause = "where servicesubgroupid in (-1)"
            End If
            'End If
            ObjService.OrderBy = " order by servicetype"
            Me.chklservice.DataSource = ObjService.Getservicetype(False)
            Me.chklservice.DataBind()
            ObjService.Dispose()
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
            Server.Transfer("ViewBillCheck.aspx?style=" & Me.ddlview.SelectedItem.Text & "&customerid=" & GetID(Me.chklcustomer) & "&lobid=" & GetID(Me.chkllob) & "&servicegroupid=" & GetID(Me.chklservicegroup) & "&servicesubgroupid=" & GetID(Me.chklservicesubgroup) & "&serviceid=" & GetID(Me.chklservice) & "&fromdate=" & Me.txtfromdate.Text & "&todate=" & Me.txttodate.Text)
        End Sub
        Protected Sub chkllob_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkllob.SelectedIndexChanged
            Call BindServiceGroup()
        End Sub

        Protected Sub chklservicesubgroup_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chklservicesubgroup.SelectedIndexChanged
            Call BindService()
        End Sub

        Protected Sub chklservicegroup_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chklservicegroup.SelectedIndexChanged
            Call BindServiceSubGroup()
        End Sub
    End Class
    ' Server.Transfer("ViewRouteSheet.aspx?style=" & Me.ddlview.SelectedItem.Text & "&branchid=" & Me.ddlbranch.SelectedValue.ToString & "&runno='" & IIf(Me.ddlrunno.SelectedItem.Value = "", 0, Me.ddlrunno.SelectedItem.Text) & "'&rundate=" & Me.rundate.Text)
    'Server.Transfer("ViewEBillGeneralCancelReport.aspx?style=" & Me.ddlviewin.SelectedItem.Text & "&fromdate=" & IIf(Me.txtfromdate.Text.Trim.Equals(""), "", Me.txtfromdate.Text) & "&todate=" & IIf(Me.txttodate.Text.Trim.Equals(""), "", Me.txttodate.Text))
End Namespace
