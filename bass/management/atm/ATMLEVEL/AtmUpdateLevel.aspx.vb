Namespace BASS

    Public Class AtmUpdateLevel
        Inherits System.Web.UI.Page
        Protected WithEvents ddlatm As System.Web.UI.WebControls.DropDownList
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents RequiredFieldValidator1 As System.Web.UI.WebControls.RequiredFieldValidator


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            If Not Page.IsPostBack Then
                Master.Page.Title = "Atm Level"
                Call BindAtm()
            End If
        End Sub
        Private Sub BindAtm()
            Dim obj As New BrinksArya.BusinessLogicLayer.Atm
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.AtmCollection
            obj.WhereClause = "where atmid in (" & Request.QueryString("atmid") & ")"
            dgchild.DataSource = obj.GetAtm(False)
            dgchild.DataBind()
            obj.Dispose()
            itm = Nothing
        End Sub

    End Class

End Namespace
