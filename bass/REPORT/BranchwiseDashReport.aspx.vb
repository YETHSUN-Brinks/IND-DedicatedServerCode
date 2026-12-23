Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
Imports BASS
Partial Class REPORT_BranchwiseDashReport
    Inherits System.Web.UI.Page
    Private ViewFlag As Boolean

    Protected Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            Dim retval As Integer
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    lbltitle.Text = "Select Criteria to view the report"
                    bindBranch()
                    Call BindMonth()
                    Call BindYear()
                    'ddlmonth.Items.Insert(0, "--Select--")
                    'ddlyear.Items.Insert(0, "--Select--")
                    'ddlmonth.Items.FindByValue(Month(Now.Date)).Selected = True
                    'ddlyear.Items.FindByValue(Year(Now.Date)).Selected = True
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
            End Try
        End If
    End Sub
    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Server.Transfer("../ErrMessage.aspx")
        traperror.Dispose()
    End Sub
    Private Overloads Sub TrapError(ByVal ex As String)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        Session("Message") = traperror.TrapError(ex)
        Server.Transfer(ERROR_PAGE)
        traperror.Dispose()
    End Sub
    Private Sub bindBranch()
        Dim obj As New BrinksArya.BusinessLogicLayer.Indent
        obj.WhereClause = Session("BRANCH_IDS")
        ddlbranch.DataSource = obj.Getbranch(True)
        ddlbranch.DataBind()

        obj.Dispose()
    End Sub
    Public Function BindYear()
        Dim objyear As New BrinksArya.BusinessLogicLayer.Common
        objyear.GetYear(Me.ddlyear)
        objyear.Dispose()
    End Function
    Public Function BindMonth()
        Dim objmonth As New BrinksArya.BusinessLogicLayer.Common
        objmonth.GetMonth(Me.ddlmonth)
        objmonth.Dispose()
    End Function

    Private Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
        Dim frmnth As String
        Dim fromyear As String
        If Page.IsValid = True Then

            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim branchid = ObjCommon.GetControlValue(Me.ddlbranch)
            Dim branchname = GetText(Me.ddlbranch)
            If branchid <> "" Then

                If ddlmonth.SelectedValue <> "0" Then
                    frmnth = ddlmonth.SelectedItem.Value
                    Session("Month") = ddlmonth.SelectedItem.Text
                Else
                    frmnth = "0"
                End If
                If ddlyear.SelectedValue <> "0" Then
                    fromyear = ddlyear.SelectedItem.Value
                    Session("Year") = ddlmonth.SelectedItem.Text
                Else
                    fromyear = "0"
                End If
                Server.Transfer("ViewBranchwisedash.aspx?branchid=" & branchid & "&month=" & frmnth & "&year=" & fromyear)
            Else

                lblmessage.Text = "Please Select atleast one Branch"
            End If
        End If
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
End Class
