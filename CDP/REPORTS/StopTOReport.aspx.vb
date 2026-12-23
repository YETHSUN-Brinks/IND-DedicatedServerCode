Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Namespace BASS
    Public Class StopTOReport
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents Requiredfieldvalidator6 As System.Web.UI.WebControls.RequiredFieldValidator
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
                    Master.Page.Title = "CDP Stop TakeOver Report"
                    'lbsubmit.Attributes.Add("onClick", "return CheckTodate(); ")
                    Dim BassMst As MPBASSMain = Me.Master

                    RetValue = BassMst.GetPermission("CDPMISReport.aspx") '"StopTOReport.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then

                            bindbranch()
                            Call bindCust(-1, -1)
                            BindBillCustomer()
                            txtfromdate.Text = objcommon.getBritishFormatDate(Now().Date)
                            txttodate.Text = objcommon.getBritishFormatDate(Now().Date)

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
        Private Sub BindBillCustomer()
            Dim O As New BrinksArya.BusinessLogicLayer.BiilToCust
            O.OrderBy = "order by billtocustomer"
            dllbillcst.DataSource = O.GetCitCustomer(False)
            dllbillcst.DataBind()
        End Sub

        Public Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            chkbranch.DataSource = Objbranch.Getbranch(False)
            chkbranch.DataBind()
            Objbranch.Dispose()
        End Sub
       
        Public Sub bindCust(ByVal branchid As String, ByVal billcust As String)
            Dim obj As New BrinksArya.BusinessLogicLayer.BillToCustDt
            If billcust <> "" Then
                obj.WhereClause = " where branchid in(" & branchid & ") and billtocustomerid in (" & billcust & ")"

            Else
                obj.WhereClause = " where branchid in(" & branchid & ")"
            End If
            chkcust.DataSource = obj.GetdistBillCust()
            Me.chkcust.DataBind()
            obj.Dispose()

        End Sub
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
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim branchid = ObjCommon.GetControlValue(Me.chkbranch) 'IIf(Me.ddlbranch.SelectedValue.ToString = 0, 0, Me.ddlbranch.SelectedValue.ToString)
            Dim customerid = ObjCommon.GetControlValue(Me.chkcust)
            Dim billcustid = ObjCommon.GetControlValue(Me.dllbillcst) 'IIf(Me.ddlCustomer.SelectedValue.ToString = 0, 0, Me.ddlCustomer.SelectedValue.ToString)
            Dim branchname = GetText(Me.chkbranch) 'Me.ddlbranch.SelectedItem.Text.ToString
            Session("branchname") = branchname
            Session("branchid") = branchid
            Session("billcustid") = billcustid
            Session("customerid") = customerid
            Server.Transfer("ViewStopTO.aspx?style=" & Me.ddlview.SelectedItem.Text & "&branchid=" & branchid & "&custid=" & customerid & "&fromdate=" & txtfromdate.Text & "&todate=" & txttodate.Text & "&billcustomerid=" & billcustid)
        End Sub

        Protected Sub chkbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkbranch.SelectedIndexChanged
            Dim ObjCommon As New BASS.BrinksArya.BusinessLogicLayer.Common
            Dim branch = ObjCommon.GetControlValue(Me.chkbranch)
            Dim billcust = ObjCommon.GetControlValue(Me.dllbillcst)
            If branch <> "" Then
                Call bindCust(branch, billcust)
            Else
                Call bindCust(-1, billcust)
            End If
            ObjCommon.Dispose()
        End Sub


    End Class
    
End Namespace
