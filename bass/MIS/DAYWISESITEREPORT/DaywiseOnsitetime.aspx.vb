Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Namespace BASS
    Public Class Service
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean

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
                    Master.Page.Title = "Daywise Report Screen"
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("DaywiseOnsitetime.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then
                            'Session("IsAddAllowed") = (RetValue And 2) / 2
                            'Session("IsEditAllowed") = (RetValue And 4) / 4
                            'Session("IsDeleteAllowed") = (RetValue And 8) / 8
                            'Me.rundate.Text = objcommon.getBritishFormatDate(Now())
                            Call bindbranch()
                            txtfromdate.Text = objcommon.getBritishFormatDate(Now())
                            txttodate.Text = objcommon.getBritishFormatDate(Now())
                            'bindrun(Session("branchid"))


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

            Dim fromtime As String = Me.txtfromtime.Text
            Dim frommin As Integer
            Dim tomin As Integer
            If Len(fromtime) > 0 Then
                Dim splitString() As String = fromtime.Split(":"c)
                frommin = CInt((splitString(0) * 60) + splitString(1))
            End If

            Dim totime As String = Me.txttotime.Text
            If Len(totime) > 0 Then
                Dim totimesplit() As String = totime.Split(":"c)
                tomin = CInt((totimesplit(0) * 60) + totimesplit(1))
            End If



            Dim timestatus As String = ""

            If Me.pretime.Checked Then
                timestatus = "Premise Time"
            End If
            If Me.traveltime.Checked Then
                timestatus = "Travel Time"
            End If

            Server.Transfer("Viewdaywise.aspx?style=" & Me.ddlview.SelectedItem.Text & "&branchid=" & GetId(Chklbranch, 1) & "&fromdate=" & Me.txtfromdate.Text & "&todate=" & Me.txttodate.Text & "&fromtime=" & fromtime & "&totime=" & totime & "&timestatus=" & timestatus & "&frommin=" & frommin & "&tomin=" & tomin)
        End Sub

    End Class
End Namespace
