Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
Imports BASS
Partial Class RevisedIndent_RevisedIndentDetails
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            bindIndentDetails()
        End If
    End Sub
    Private Sub bindIndentDetails()

        Dim indentID As String = Request.QueryString("ID").ToString()
        Dim ObjIndent As New BrinksArya.BusinessLogicLayer.Indent
        ObjIndent.indentid = indentID
        gvDetailsIndent.DataSource = ObjIndent.GetReviseIndentDetails
        gvDetailsIndent.DataBind()
        If ObjIndent.GetReviseIndentDetails.Tables(0).Rows.Count > 0 Then
            Label1.Visible = True
            Label2.Visible = True
            Label3.Visible = True
            Label4.Visible = True
            lblBilltocustomer.Text = ObjIndent.GetReviseIndentDetails.Tables(0).Rows(0).Item("billtocustomer").ToString()
            lblCustomername.Text = ObjIndent.GetReviseIndentDetails.Tables(0).Rows(0).Item("customername").ToString()
            lblCustomerAtmnumber.Text = ObjIndent.GetReviseIndentDetails.Tables(0).Rows(0).Item("custatmnumber").ToString()
            lblBrachname.Text = ObjIndent.GetReviseIndentDetails.Tables(0).Rows(0).Item("branchname").ToString()

        Else
            Label1.Visible = False
            Label2.Visible = False
            Label3.Visible = False
            Label4.Visible = False
            lblMsg.Text = "No records found."

        End If


    End Sub
End Class
