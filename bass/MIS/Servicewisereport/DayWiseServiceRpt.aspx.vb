Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Namespace BASS
    Public Class DayWiseService
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean
        Dim i As Integer
        Dim QryBuilder As New StringBuilder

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
                    Master.Page.Title = "Daywise Service Report"
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("DayWiseServiceRpt.aspx") ''''''''''''''''

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then

                            Call bindbranch()
                            Call BindCustomer()
                            Call BindServiveGroup()

                            txtfromdate.Text = objcommon.getBritishFormatDate(Now())
                            txttodate.Text = objcommon.getBritishFormatDate(Now())
                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If ViewFlag Then Server.Transfer("../../Blankpage.aspx")
            End Try
        End Sub

        Protected Sub ChkServiceSubGroup_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkServiceSubGroup.SelectedIndexChanged
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim id = ObjCommon.GetControlValue(Me.ChkServiceSubGroup)
            If id <> "" Then
                Call BindService(id)
            Else
                Call BindService(-1)
            End If
            ObjCommon.Dispose()
        End Sub


        Protected Sub ChkServiceGroup_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkServiceGroup.SelectedIndexChanged
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim id = ObjCommon.GetControlValue(Me.ChkServiceGroup)
            If id <> "" Then
                Call BindServiceSubGrp(id)
            Else
                Call BindServiceSubGrp(-1)
                Call BindService(-1)
            End If
            ObjCommon.Dispose()
        End Sub

        Private Sub BindServiceSubGrp(ByVal id As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.ServiceSubGroup
            Try
                'Obj.WhereClause = id.ToString
                Obj.WhereClause = " where  servicegroupid in(" & id & ") "
                Obj.OrderBy = " order by servicesubgroup"
                Dim GetArry As ArrayList = Obj.Getservicesubgroup
                ChkServiceSubGroup.DataSource = GetArry
                ChkServiceSubGroup.DataBind()
                Obj.Dispose()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        Private Sub BindService(ByVal id As String)
            Dim Obj As New BrinksArya.BusinessLogicLayer.servicetype
            Try
                'Obj.WhereClause = id.ToString'''''''''''
                Obj.WhereClause = " where  servicesubgroupid in(" & id & ") "
                Obj.OrderBy = " order by servicetype"
                Dim GetArry As ArrayList = Obj.Getservicetype
                ChkServices.DataSource = GetArry
                ChkServices.DataBind()
                Obj.Dispose()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        Private Sub BindServiveGroup()
            Dim Obj As New BrinksArya.BusinessLogicLayer.ServiceGroup
            Try
                Obj.OrderBy = " order by servicegroup"
                Dim Getservicegroup As ArrayList = Obj.GetServiceGroup
                ChkServiceGroup.DataSource = Getservicegroup
                ChkServiceGroup.DataBind()
                Obj.Dispose()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        Private Sub BindCustomer()
            Dim objcustomer As New BASS.BrinksArya.BusinessLogicLayer.Customer
            objcustomer.OrderBy = " order by customername"
            ckcustomer.DataSource = objcustomer.GetCustomer(False)
            ckcustomer.DataBind()
            objcustomer.Dispose()
        End Sub

        Public Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            Chklbranch.DataSource = Objbranch.Getbranch(False)
            Chklbranch.DataBind()
            Objbranch.Dispose()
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
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim customerid = ObjCommon.GetControlValue(Me.ckcustomer)
            ''
            Dim branchid = ObjCommon.GetControlValue(Me.Chklbranch)
            Dim ServiceGroup = ObjCommon.GetControlValue(Me.ChkServiceGroup)
            Dim ServiceSubGroup = ObjCommon.GetControlValue(Me.ChkServiceSubGroup)
            Dim Service = ObjCommon.GetControlValue(Me.ChkServices)

            Dim fromdate As String
            Dim todate As String

            fromdate = ObjCommon.GetUSFormatDate(Me.txtfromdate.Text)
            todate = ObjCommon.GetUSFormatDate(Me.txttodate.Text)

            ''''''''''''' NEW CHANGE START

            If branchid = "" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_RouteServiceStatistic_Rpt.branchid in (" & Session("branchids") & ")") Else QryBuilder.Append(" and  V_RouteServiceStatistic_Rpt.branchid in (" & Session("branchids") & ")")
            ElseIf branchid <> "" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_RouteServiceStatistic_Rpt.branchid in (" & Session("branchids") & ")") Else QryBuilder.Append(" and  V_RouteServiceStatistic_Rpt.branchid in (" & branchid & ")")
            End If

            If customerid <> "" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_RouteServiceStatistic_Rpt.customerid in (" & customerid & ")") Else QryBuilder.Append(" and V_RouteServiceStatistic_Rpt.customerid in (" & customerid & ")")
            End If

            '''' NEW CHANGES
            If ServiceGroup <> "" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_RouteServiceStatistic_Rpt.servicegroupid in (" & ServiceGroup & ")") Else QryBuilder.Append(" and V_RouteServiceStatistic_Rpt.servicegroupid in (" & ServiceGroup & ")")
            End If
            If ServiceSubGroup <> "" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_RouteServiceStatistic_Rpt.servicesubgroupid in (" & ServiceSubGroup & ")") Else QryBuilder.Append(" and V_RouteServiceStatistic_Rpt.servicesubgroupid in (" & ServiceSubGroup & ")")
            End If
            If Service <> "" Then
                If Len(QryBuilder.ToString) > 0 Then QryBuilder.Append(" and V_RouteServiceStatistic_Rpt.servicetypeid in (" & Service & ")") Else QryBuilder.Append(" and V_RouteServiceStatistic_Rpt.servicetypeid in (" & Service & ")")
            End If
            '''' NEW CHANGES

            If QryBuilder.Length > 0 Then QryBuilder.Append(" and rundate between '" & fromdate & "' and '" & todate & "'") Else QryBuilder.Append(" and rundate between '" & fromdate & "' and '" & todate & "'")

            Session("Query") = QryBuilder.ToString

            ''''''''''''' NEW CHANGE END
            Dim chk = Me.RDType.SelectedIndex

            Dim jscript As String
            '''''
            'jscript = "<script language=JavaScript>window.open(""ViewDayWiseServiceRpt.aspx?style=" & Me.ddlview.SelectedItem.Text & "&branchid=" & GetId(Chklbranch, 1) & "&custid=" & customerid & "&chk=" & chk & "&fromdate=" & Me.txtfromdate.Text & "&todate=" & Me.txttodate.Text & """)<" & "/" & "script>"
            'jscript = "<script language=JavaScript>window.open(""ViewDayWiseServiceRpt.aspx?style=" & Me.ddlview.SelectedItem.Text & "&branchid=" & GetId(Chklbranch, 1) _
            '& "&custid=" & customerid & "&ServiceGroup=" & ServiceGroup & "&ServiceSubGroup=" & ServiceSubGroup _
            '& "&Service=" & Service & "&chk=" & chk & "&fromdate=" & Me.txtfromdate.Text & "&todate=" & Me.txttodate.Text & """)<" & "/" & "script>"
            '''''''''
            If ddlview.SelectedItem.Text = "Excel" Then
                Server.Transfer("ViewDayWiseServiceRpt.aspx?style=" & Me.ddlview.SelectedItem.Text & "&chk=" & chk & "&fromdate=" & Me.txtfromdate.Text & "&todate=" & Me.txttodate.Text)
            Else
                jscript = "<script language=JavaScript>window.open(""ViewDayWiseServiceRpt.aspx?style=" & Me.ddlview.SelectedItem.Text & "&chk=" & chk & "&fromdate=" & Me.txtfromdate.Text & "&todate=" & Me.txttodate.Text & """)<" & "/" & "script>"
                Me.ClientScript.RegisterClientScriptBlock(Me.GetType, "scr", jscript)
            End If








        End Sub

        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE1)
            traperror.Dispose()
        End Sub

        
        
    End Class
End Namespace
