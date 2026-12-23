Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS


Namespace BASS


    Public Class editcellularmaster
        Inherits System.Web.UI.Page
        Private dval As Integer
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Private Image As String
        Private Editflg As String
        Protected WithEvents PagePosition As pagecount
        Protected WithEvents ibsearch As ImageButton
        Private ViewFlag As Boolean = True
        Protected WithEvents lblsearch As New Label
        Private Image_Name As String = Nothing

        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetVal As Integer
            Master.Page.Title = "Edit Mobile Numbers"
            Try
                txtcellno.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    ' Adding new record
                    txtmodifiedby.Text = Session("UserName")
                    txtmodifiedon.Text = CREATED_DATETIME
                    If Editflg = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    bindbranch()
                    ddlbranch.ClearSelection()
                    'ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                    If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                        ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                    End If
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("cellularmaster.aspx")


                    If RetVal > 0 Then
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If Editflg = "1" Or Editflg = "3" Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding Cellular Information"
                                ViewFlag = True
                            Else
                                ViewFlag = False
                            End If
                            'Mdifying existing record
                        ElseIf Editflg = "2" Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are modifying Cellular Information"
                                lblmodifiedby.Text = "Modified By"
                                lblmodifiedon.Text = "Modified On"
                                Call GetValues()
                                ViewFlag = True
                            Else
                                ViewFlag = False
                            End If
                        End If
                        txtmodifiedon.Text = Now
                    Else
                        ViewFlag = False
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If ViewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                'str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                'str1 = str.Substring(3)
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('cellularmaster.aspx');")
            End If
        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.Cellular
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.CellularCollection

            obj.WhereClause = " where cellularid = " & Request.QueryString("id")
            itm = obj.GetCellular()
            txtcellno.Text = itm(0).cellnumber
            txtcelldscrp.Text = itm(0).cellulardescription
            ddlbranch.ClearSelection()
            If Not ddlbranch.Items.FindByValue(itm(0).branchid) Is Nothing Then
                ddlbranch.Items.FindByValue(itm(0).branchid).Selected = True
            End If
            txtremarks.Text = itm(0).remarks
            obj.Dispose()
            itm = Nothing
            
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim Obj As New BrinksArya.BusinessLogicLayer.Cellular

            Try
                If Page.IsValid = True Then

                    Obj.cellularId = Request.QueryString("id")
                    Obj.cellnumber = txtcellno.Text
                    Obj.cellulardescription = txtcelldscrp.Text
                    Obj.Remarks = txtremarks.Text
                    Obj.branchid = ddlbranch.SelectedItem.Value.ToString
                    Obj.AddedBy = Session("UserId")
                    Obj.ModifiedBy = Session("UserId")
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dval = Obj.Save()
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = Obj.Edit()
                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dval >= 0 Then
                    If VReturn = True Then
                        Obj.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("cellularmaster.aspx")
                        End If
                    End If
                End If

            End Try

        End Sub
        Sub bindbranch()

            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataBind()
            Objbranch.Dispose()
           
        End Sub
        Private Sub txtcellno_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtcellno.TextChanged

        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -4
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        'Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
        '    MyBase.OnLoad(e)
        '    ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        'End Sub
    End Class

End Namespace
