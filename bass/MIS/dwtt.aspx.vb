Imports System.Data
Imports System.Text
Imports System.Data.SqlClient
Namespace BASS
    Public Class dwtt
        Inherits System.Web.UI.Page
        Private ViewFlag As Boolean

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
            Dim RetValue As Integer
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try

                If Not Page.IsPostBack Then
                    Master.Page.Title = "Day Wise Travel Time"
                    'lbsubmit.Attributes.Add("onClick", "return ValidationCheck(); ")
                    Dim BassMst As MPBASSMain = Me.Master

                    RetValue = 3 'BassMst.GetPermission("dwtt.aspx") '"StopTOReport.aspx")

                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then

                            bindbranch()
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

                'If ViewFlag Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub

        Public Sub bindbranch()
            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            chkbranch.DataSource = Objbranch.Getbranch(False)
            chkbranch.DataBind()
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
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Dim branchid = GetId(chkbranch, 1) 'IIf(Me.ddlbranch.SelectedValue.ToString = 0, 0, Me.ddlbranch.SelectedValue.ToString)
            'Dim branchname = GetText(Me.chkbranch)
            'Session("branchname") = branchname
            'Session("branchid") = branchid
            'Session("vehicleid") = vehicleid
            If rblreport.SelectedItem.Value = 0 Then
                Server.Transfer("Viewdwtt.aspx?style=" & Me.ddlview.SelectedItem.Text & "&bid=" & branchid & "&fdt=" & txtfromdate.Text & "&tdt=" & txttodate.Text & "&ftt=" & IIf(Len(Trim(txtfromtraveltime.Text)) = 0, 0, txtfromtraveltime.Text) & "&ttt=" & IIf(Len(Trim(txttotraveltime.Text)) = 0, 0, txttotraveltime.Text) & "&fkm=" & IIf(Len(Trim(txtfromkmrun.Text)) = 0, 0, txtfromkmrun.Text) & "&tkm=" & IIf(Len(Trim(txttokmrun.Text)) = 0, 0, txttokmrun.Text) & "&rt=" & rblreport.SelectedItem.Value)
            Else
                Server.Transfer("Viewdwttdtl.aspx?style=" & Me.ddlview.SelectedItem.Text & "&bid=" & branchid & "&fdt=" & txtfromdate.Text & "&tdt=" & txttodate.Text & "&ftt=" & IIf(Len(Trim(txtfromtraveltime.Text)) = 0, 0, txtfromtraveltime.Text) & "&ttt=" & IIf(Len(Trim(txttotraveltime.Text)) = 0, 0, txttotraveltime.Text) & "&fkm=" & IIf(Len(Trim(txtfromkmrun.Text)) = 0, 0, txtfromkmrun.Text) & "&tkm=" & IIf(Len(Trim(txttokmrun.Text)) = 0, 0, txttokmrun.Text) & "&rt=" & rblreport.SelectedItem.Value)
            End If
        End Sub

       

    End Class

End Namespace
