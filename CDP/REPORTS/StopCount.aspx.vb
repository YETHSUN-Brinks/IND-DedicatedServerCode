Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Namespace BASS
    Public Class StopCount
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        'Protected WithEvents Requiredfieldvalidator6 As System.Web.UI.WebControls.RequiredFieldValidator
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
                    Master.Page.Title = "CDP Pickupdate Report"

                    Dim BassMst As MPBASSMain = Me.Master

                    RetValue = BassMst.GetPermission("StopCount.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then

                            Call BindZone()
                            Call bindbranch(-1)
                            txtfromdate.Text = objcommon.getBritishFormatDate(Now().Date)
                            txttodate.Text = objcommon.getBritishFormatDate(Now().Date)
                            Call bindCust(-1)
                            'Call BindMonth()
                            'Call BindYear()
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                'Call TrapError(er)
            Finally

                If ViewFlag Then Server.Transfer("../Blankpage.aspx")
            End Try
        End Sub
        'Public Function BindYear()
        '    Dim objyear As New BrinksArya.BusinessLogicLayer.Common

        '    objyear.GetYear(Me.ddlyear)
        '    objyear.Dispose()

        'End Function
        'Public Function BindMonth()
        '    Dim objmonth As New BrinksArya.BusinessLogicLayer.Common

        '    objmonth.GetMonth(Me.ddlmonth)
        '    objmonth.Dispose()

        'End Function

        Private Sub BindZone()
            Dim obj As New BrinksArya.BusinessLogicLayer.zone
            chkzone.DataSource = obj.Get_zone()
            chkzone.DataBind()
            obj.Dispose()

        End Sub
        Public Sub bindbranch(ByVal argzoneid As String)
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = " where  zoneid in(" & argzoneid & ") and branchid  in(" & Session("branchids") & ")"
            chkbranch.DataSource = Objbranch.Getbranch(False)
            chkbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Public Sub bindCust(ByVal branchid As String)
            Dim obj As New BrinksArya.BusinessLogicLayer.BranchCustomer
            obj.WhereClause = " where branchid in(" & branchid & ")"
            chkcust.DataSource = obj.GetdistCustomer()
            Me.chkcust.DataBind()
            obj.Dispose()

        End Sub
        'Public Sub bindCust(ByVal branchid As String)
        '    Dim obj As New BrinksArya.BusinessLogicLayer.BranchCustomer
        '    obj.WhereClause = " where branchid in(" & branchid & ")"
        '    chkcust.DataSource = obj.GetdistCustomer()
        '    Me.chkcust.DataBind()
        '    obj.Dispose()

        'End Sub
        Private Function GetText(ByVal chkl As CheckBoxList)
            Dim i As Integer
            Dim str, name As String

            For i = 0 To chkl.Items.Count - 1
                If chkl.Items(i).Selected = True Then
                    str = str & "," & chkl.Items(i).Text
                End If
            Next


            If str Is Nothing Then
                name = ""
            Else
                name = Right(str, Len(str) - 1)
                name = name.Replace("&", " and ")
            End If

            Return name
        End Function

        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            If Page.IsValid = True Then
                Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
                Dim branchid = ObjCommon.GetControlValue(Me.chkbranch) 'IIf(Me.ddlbranch.SelectedValue.ToString = 0, 0, Me.ddlbranch.SelectedValue.ToString)
                Dim customerid = ObjCommon.GetControlValue(Me.chkcust) 'IIf(Me.ddlCustomer.SelectedValue.ToString = 0, 0, Me.ddlCustomer.SelectedValue.ToString)
                Dim branchname = GetText(Me.chkbranch) 'Me.ddlbranch.SelectedItem.Text.ToString
                Session("branchname") = branchname
                Session("branchid") = branchid
                Session("customerid") = customerid
                'Dim frmnth As String = ddlmonth.SelectedItem.Value
                'Dim fromyear As String = ddlyear.SelectedItem.Value
                'Dim counted As String = 1
                Server.Transfer("ViewStopCount.aspx?style=" & Me.ddlview.SelectedItem.Text & "&branchid=" & branchid & "&fromdate=" & ObjCommon.GetUSFormatDate(txtfromdate.Text) & "&todate=" & ObjCommon.GetUSFormatDate(txttodate.Text))

                'Server.Transfer("ViewCDPCall.aspx?style=" & Me.ddlview.SelectedItem.Text & "&branchid=" & branchid & "&custid=" & customerid & "&month=" & frmnth & "&year=" & fromyear & "&count=" & cbcount.SelectedItem.Value)
            End If
        End Sub
        Protected Sub chkzone_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkzone.SelectedIndexChanged
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim objzone = ObjCommon.GetControlValue(Me.chkzone)
            If objzone <> "" Then
                Call bindbranch(objzone)
            Else
                Call bindbranch(-1)
            End If
            ObjCommon.Dispose()
        End Sub

        Protected Sub chkbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkbranch.SelectedIndexChanged
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim branch = ObjCommon.GetControlValue(Me.chkbranch)
            If branch <> "" Then
                Call bindCust(branch)
            Else
                Call bindCust(-1)
            End If
            ObjCommon.Dispose()
        End Sub
    End Class
    
End Namespace
