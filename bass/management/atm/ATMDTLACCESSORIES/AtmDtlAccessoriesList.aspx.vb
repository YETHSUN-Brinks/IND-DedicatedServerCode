Imports BASS
Imports System.Text
Namespace BASS

    Public Class AtmDtlAccessoriesList
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean
        Private RetValue As Integer
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            Try
                If Not Page.IsPostBack Then
                    Master.Page.Title = "Assign Atm Accessories"
                    cbldtlaccessories.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("AtmDtlAccessoriesList.aspx")

                    
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            lbltitle.Text = "You Are Modifying Atm Accessories Information"
                            BindDtlAccessories()
                            lblatmno.Text = Request.QueryString("atmno")
                        Else
                            ViewFlag = True
                        End If
                    End If

                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If ViewFlag Then Server.Transfer("../../../blankpage.aspx")
            End Try
        End Sub
        Private Sub BindDtlAccessories()
            Dim obj As New BrinksArya.BusinessLogicLayer.AtmDtlAccessories
            obj.OrderBy = " Order by name"
            obj.WhereClause = " where atmid = " & Request.QueryString("atmid")
            cbldtlaccessories.DataSource = obj.GetV_AtmDtlAccessories(False)
            cbldtlaccessories.DataBind()
            Call CheckAll()
        End Sub
        Private Sub CheckAll()
            Dim itm As ListItem
            For Each itm In cbldtlaccessories.Items
                itm.Selected = True
            Next
        End Sub
        Private Function GetDeselected() As String
            Dim itm As ListItem
            Dim str As New StringBuilder
            For Each itm In cbldtlaccessories.Items
                If itm.Selected = False Then
                    str.Append(itm.Value & ",")
                End If
            Next
            If str.Length <> 0 Then
                str.Remove(str.Length - 1, 1)
            End If
            Return str.ToString
        End Function
        Private Sub btncancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btncancel.Click
            Server.Transfer("../atm/atm.aspx")
        End Sub

        Private Sub btnsubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnsubmit.Click, btnsubmite.Click
            Dim obj As New BrinksArya.BusinessLogicLayer.AtmDtlAccessories
            Try
                If Page.IsValid = True Then
                    Dim str As String = GetDeselected()
                    If str.Length <> 0 Then
                        obj.atmid = str
                        If obj.Delete() >= 0 Then
                            BindDtlAccessories()
                            lblmessage.Text = "Record Deleted Sucessfully"
                            If CType(sender, Button).ID = "btnsubmite" Then
                                Server.Transfer("../atm/atm.aspx")
                            End If
                        Else
                            lblmessage.Text = "Error While Deleting Record"
                        End If
                    Else
                        If CType(sender, Button).ID = "btnsubmite" Then
                            Server.Transfer("../atm/atm.aspx")
                        End If
                    End If
                End If
                  Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
            End Try
        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
    End Class

End Namespace
