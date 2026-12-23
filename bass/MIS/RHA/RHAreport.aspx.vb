Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Namespace BASS
    Public Class Service
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean
        Dim i As Integer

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
                    Master.Page.Title = "Route Header Report"
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("RHAreport.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then

                            Call bindbranch()
                            txtfromdate.Text = objcommon.getBritishFormatDate(Now())
                            txttodate.Text = objcommon.getBritishFormatDate(Now())
                            Call bindvehicleoption()
                            txtkm.Text = 0
                            Call addattributes()
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                'Call TrapError(er)
            Finally

                If ViewFlag Then Server.Transfer("../../Blankpage.aspx")
            End Try
        End Sub
        Public Sub addattributes()
            rdbot.Attributes.Add("onclick", "validate(" & rdbot.ClientID & "," & rdbkm.ClientID & "," & rdball.ClientID & "," & ddlOperator.ClientID & ");")
            rdbkm.Attributes.Add("onclick", "validate(" & rdbot.ClientID & "," & rdbkm.ClientID & "," & rdball.ClientID & "," & ddlOperator.ClientID & ");")
            rdball.Attributes.Add("onclick", "validate(" & rdbot.ClientID & "," & rdbkm.ClientID & "," & rdball.ClientID & "," & ddlOperator.ClientID & ");")
            ddlOperator.Attributes.Add("onchange", "validateddl(" & rdbot.ClientID & "," & rdbkm.ClientID & "," & rdball.ClientID & "," & ddlOperator.ClientID & ");")
            txtBetFrom.Attributes.Add("OnBlur", "CheckTime(this.id,""Please Enter Proper Time"");")
            txtBetTo.Attributes.Add("OnBlur", "CheckTime(this.id,""Please Enter Proper Time"");")
            txtfromtime.Attributes.Add("OnBlur", "CheckTime(this.id,""Please Enter Proper Time"");")
            'rdbot.Attributes.Add("onclick", "validate(" & rdbot.ClientID & "," & rdbkm.ClientID & "," & rdball.ClientID & ");")
            'rdbkm.Attributes.Add("onclick", "validate(" & rdbot.ClientID & "," & rdbkm.ClientID & "," & rdball.ClientID & ");")
            'rdball.Attributes.Add("onclick", "validate(" & rdbot.ClientID & "," & rdbkm.ClientID & "," & rdball.ClientID & ");")
        End Sub
        'Public Sub bindhrs()
        '    For i = 0 To 23
        '        ddlhr.Items.Add(i)
        '    Next
        '    ddlhr.Items(0).Text = 0
        'End Sub
        'Public Sub bindmins()
        '    For i = 0 To 59
        '        ddlmin.Items.Add(i)
        '    Next
        '    ddlmin.Items(0).Text = 0
        'End Sub
        Public Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            Chklbranch.DataSource = Objbranch.Getbranch(False)
            Chklbranch.DataBind()
            Objbranch.Dispose()
        End Sub
        Public Sub bindvehicleoption()
            Dim ObjVehicle As New BASS.BrinksArya.BusinessLogicLayer.Vehicle
            chklVehicle.DataSource = ObjVehicle.GetVehicleOption(False)
            chklVehicle.DataBind()
            ObjVehicle.Dispose()
        End Sub

        Private Function GetId(ByVal CheckBoxList As CheckBoxList, ByVal flg As Integer) As String
            Dim i, j As Integer
            Dim Str As String = Nothing
            Dim Id As String = Nothing
            Dim Id1 As String = Nothing
            For i = 0 To CheckBoxList.Items.Count - 1
                If CheckBoxList.Items(i).Selected = True Then
                    Str = Str & "," & CheckBoxList.Items(i).Value
                End If
            Next
            If Str Is Nothing Then
                If flg = 1 Then
                    For j = 0 To CheckBoxList.Items.Count - 1
                        Id1 = Id1 & "," & CheckBoxList.Items(j).Value
                    Next
                    If Len(Id1) <= 0 Then
                        Id = -1
                    Else
                        Id = Right(Id1, Len(Id1) - 1)
                    End If
                Else
                    Id = -1
                End If
            Else
                Id = Right(Str, Len(Str) - 1)

            End If
            Return Id
        End Function
        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Dim frmkm, frmtime, totime, tokm As Integer
            Dim isExceed As String = ""
            If IsValid = True Then
                If rdbot.Checked = True Then
                    Dim intArr(1) As String
                    If ddlOperator.SelectedValue <> 6 Then
                        'Convert time into minutes
                        If txtfromtime.Text <> "" Then
                            intArr = txtfromtime.Text.Split(":")
                            frmtime = Convert.ToInt32(intArr(0)) * 60 + Convert.ToInt32(intArr(1))
                        End If
                    ElseIf ddlOperator.SelectedValue = 6 Then
                        If txtBetFrom.Text <> "" Or txtBetTo.Text <> "" Then
                            intArr = txtBetFrom.Text.Split(":")
                            frmtime = Convert.ToInt32(intArr(0)) * 60 + Convert.ToInt32(intArr(1))
                            intArr = txtBetTo.Text.Split(":")
                            totime = Convert.ToInt32(intArr(0)) * 60 + Convert.ToInt32(intArr(1))
                        End If
                    End If
                    frmkm = 0
                ElseIf rdbkm.Checked = True Then
                    frmkm = txtkm.Text
                    If ddlOperator.SelectedValue <> 6 Then
                        frmkm = txtkm.Text
                    ElseIf ddlOperator.SelectedValue = 6 Then
                        If txtKmFrom.Text <> "" Or txtKmTo.Text <> "" Then
                            frmkm = txtKmFrom.Text
                            tokm = txtKmTo.Text
                        End If
                        frmtime = 0
                        totime = 0
                    End If
                ElseIf rdball.Checked = True Then
                    frmtime = 0
                    totime = 0
                    frmkm = 0
                    tokm = 0
                End If
                'Check for Exceed
                If rdbExceed.Checked = True Then
                    isExceed = "1"
                ElseIf rdbNotExceed.Checked = True Then
                    isExceed = "2"
                ElseIf rdbENEAll.Checked = True Then
                    isExceed = "3"
                End If
                Server.Transfer("ViewRHAreport.aspx?style=" & Me.ddlview.SelectedItem.Text & "&branchid=" & GetId(Chklbranch, 1) & "&fromdate=" & Me.txtfromdate.Text & "&todate=" & Me.txttodate.Text & "&frmtime=" & frmtime & "&totime=" & totime & "&frmkm=" & frmkm & "&tokm=" & tokm & "&vehicleoptid=" & GetId(chklVehicle, 1) & "&exceed=" & isExceed & "&op=" & ddlOperator.SelectedValue)
            End If
            'Dim km, hr, min As Integer
            'If rdbot.Checked = True Then
            '    hr = ddlhr.SelectedItem.Value
            '    min = ddlmin.SelectedItem.Value
            '    km = 0
            'ElseIf rdbkm.Checked = True Then
            '    km = txtkm.Text
            '    hr = 0
            '    min = 0
            'ElseIf rdball.Checked = True Then
            '    hr = 0
            '    min = 0
            '    km = 0
            'End If
            'Server.Transfer("ViewRHAreport.aspx?style=" & Me.ddlview.SelectedItem.Text & "&branchid=" & GetId(Chklbranch, 1) & "&fromdate=" & Me.txtfromdate.Text & "&todate=" & Me.txttodate.Text & "&hours=" & hr & "&min=" & min & "&km=" & km)
        End Sub
    End Class
End Namespace
