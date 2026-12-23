Imports System.Text

Namespace BASS
    Public Class atmAddLevel
        Inherits System.Web.UI.Page

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents lblbranch As System.Web.UI.WebControls.Label


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            If Not Page.IsPostBack Then
                lblatmno.Text = Request.QueryString("atmnumber")
                Master.Page.Title = "Atm Level"
                Call BindATM()

            End If
        End Sub
        Private Sub BindATM()
            Dim obj As New BrinksArya.BusinessLogicLayer.Atm
            obj.WhereClause = " where branchid = " & Request.QueryString("branchid") & " and customerid =" & Request.QueryString("customerid") & "and atmid <>" & Request.QueryString("atmid")
            dgatm.DataSource = obj.GetAtm(False)
            dgatm.DataBind()
        End Sub
        Private Function GetAtmId() As String
            Dim item As DataGridItem
            Dim chkitem As CheckBox
            Dim str As New StringBuilder
            For Each item In dgatm.Items
                chkitem = CType(item.FindControl("chkitem"), CheckBox)
                If chkitem.Checked Then
                    str.Append(CType(item.FindControl("lblatmid"), Label).Text & ",")
                End If
            Next
            If str.Length <> 0 Then
                str.Remove(str.Length - 1, 1)
            End If
            Return str.ToString
        End Function
        Private Sub btnsubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmit.Click
            Server.Transfer("AtmUpdateLevel.aspx?atmid=" & GetAtmId())
        End Sub
    End Class

End Namespace
