
Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Imports BASS
Imports System.IO

Partial Class CDPPendingstops
    Inherits System.Web.UI.Page
    Private ViewFlag As Boolean
#Region " Web Form Designer Generated Code "

    'This call is required by the Web Form Designer.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

    End Sub
    'Protected WithEvents Requiredfieldvalidator6 As System.Web.UI.WebControls.RequiredFieldValidator
    'Protected WithEvents Requiredfieldvalidator7 As System.Web.UI.WebControls.RequiredFieldValidator
    'Protected WithEvents Requiredfieldvalidator8 As System.Web.UI.WebControls.RequiredFieldValidator
    ''Protected WithEvents Requiredfieldvalidator1 As System.Web.UI.WebControls.RequiredFieldValidator
    'Protected WithEvents rgvgun As System.Web.UI.WebControls.RangeValidator
    'Protected WithEvents Button1 As System.Web.UI.HtmlControls.HtmlInputButton
    'Protected WithEvents lblsubup As System.Web.UI.HtmlControls.HtmlInputButton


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
                Master.Page.Title = "CDP Pending Stops Report"
                BindBillCustomer()

                Dim BassMst As MPBASSMain = Me.Master

                RetValue = BassMst.GetPermission("CDPPendingstops.aspx")

                If RetValue <= 0 Then
                    ViewFlag = True
                Else
                    If (RetValue And 1) / 1 Then


                        txtfromdate.Text = objcommon.getBritishFormatDate(Now().Date)

                    Else
                        ViewFlag = True
                    End If
                End If
            End If
        Catch er As Exception
            ''Call TrapError(er)
        Finally

            If ViewFlag Then Server.Transfer("../../../Blankpage.aspx")
        End Try
    End Sub






    Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick


        Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

        Dim addedon As String = objcommon.GetUSFormatDate(txtfromdate.Text)



        Dim branchids As String = Session("branchids")

        Response.Redirect("CDPPendingStopsRpt.aspx?addedon=" & addedon & "&branchid=" & branchids & "&billtocustid=" & ddlbilltocust.SelectedValue & "&Billtocustomername=" & ddlbilltocust.SelectedItem.Text)
    End Sub



    Private Sub BindBillCustomer()
        Dim O As New BrinksArya.BusinessLogicLayer.BiilToCust
        O.OrderBy = "order by billtocustomer"
        ddlbilltocust.DataSource = O.GetCitCustomer(True)
        ddlbilltocust.DataBind()
    End Sub



End Class
