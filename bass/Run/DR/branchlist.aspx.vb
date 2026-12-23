Imports BASS
Imports System.Data
Imports System.Data.SqlClient
Namespace BASS
    Public Class branchlist
        Inherits System.Web.UI.Page

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents atmreason As System.Web.UI.WebControls.Label
        Protected WithEvents Label1 As System.Web.UI.WebControls.Label
        Protected WithEvents lblmessage As System.Web.UI.WebControls.Label




        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            lbltitle.Text = "Branch not in Master Run"
            BindBranchInfo()
        End Sub
        Sub BindBranchInfo()
            Dim o As New BrinksArya.BusinessLogicLayer.DailyRunAdd
            o.WhereClause = Session("BRANCH_IDS")
            o.OrderBy = " order by branchname"
            Dim dr As SqlDataReader
            dr = o.GetBranchNotInMR
            dlbc.DataSource = dr
            dlbc.DataBind()
            dr.Close()
            o.Dispose()
        End Sub
       
    End Class
End Namespace
