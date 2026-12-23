Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS


Namespace BASS


    Public Class editBurialBranchMapping
        Inherits System.Web.UI.Page
        Dim dval As Integer

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub

        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator

        Protected WithEvents txtbranchcode As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtbranchname As System.Web.UI.WebControls.TextBox
        Protected WithEvents rfvcity As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlcity As System.Web.UI.WebControls.DropDownList
        Protected WithEvents ddlstate As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator3 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator4 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator5 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator6 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator7 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator8 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator9 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator10 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator11 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator12 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator13 As System.Web.UI.WebControls.RequiredFieldValidator


        Protected WithEvents rbanqyes As System.Web.UI.WebControls.RadioButton
        Protected WithEvents rbanqno As System.Web.UI.WebControls.RadioButton

        Protected WithEvents Rfvauthoritycode As System.Web.UI.WebControls.RequiredFieldValidator
        Private Image As String
        Private Editflg As String
        Protected WithEvents PagePosition As pagecount
        Protected WithEvents ibsearch As ImageButton
        Private ViewFlag As Boolean
        Protected WithEvents lblsearch As New Label
        Private Image_Name As String = Nothing
        Protected WithEvents rvddlcity As System.Web.UI.WebControls.RangeValidator

        Private designerPlaceholderDeclaration As System.Object
        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Public Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            Dim RetValue As Integer
            'Put user code to initialize the page here
            Try

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    ddlbranch.Focus()
                    Master.Page.Title = " Edit Burial Branch Mapping"
                    ' Adding new record
                    If Not Page.IsPostBack Then
                        Dim BassMst As MPBASSMain = Me.Master
                        RetValue = BassMst.GetPermission("BurialBranchMapping.aspx")


                        If RetValue > 0 Then
                            ViewFlag = True


                            ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                            Me.lbsubmit.Attributes.Add("onclick", "return ValidationCheck();")
                            Me.lbSave.Attributes.Add("onclick", "return ValidationCheck();")

                            bindbranch()
                            BindBurialBank()

                            'ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                            If Request.QueryString("flg") = 3 Then
                                str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                                str1 = str.Substring(3)
                            End If
                            RegistercloseScript()

                            If Editflg = "1" Or Editflg = "3" Then
                                If (RetValue And 2) / 2 Then
                                    lbltitle.Text = "You are adding Burial Branch Mapping Information"
                                    ViewFlag = True
                                Else
                                    ViewFlag = False
                                End If

                                'Mdifying existing record
                            ElseIf Editflg = "2" Then
                                If (RetValue And 4) / 4 Then
                                    lbltitle.Text = "You are modifying Burial Branch Mapping Information"
                                    ViewFlag = True
                                Else
                                    ViewFlag = False
                                End If
                            End If

                            'txtmodifiedon.Text = Now
                            txtmodifiedby.Text = Session("UserName")
                            txtmodifiedon.Text = Now
                        End If

                    End If
                Else
                    ViewFlag = True

                End If

            Catch er As Exception
                Throw New Exception(er.Message)
            Finally

                If ViewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try

        End Sub
        Sub RegistercloseScript()
            If Request.QueryString("flg") = 3 Then
                'str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                'str1 = str.Substring(3)
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('BurialBranchMapping.aspx');")
            End If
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
        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)

        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub
        Sub SubmitValue(ByVal VReturn As Boolean)

            Dim ObjBurialBankBranch As New BrinksArya.BusinessLogicLayer.BurialBankBranch
            Try
                If Page.IsValid = True Then
                    Dim selectedBurialBranches As New StringBuilder

                    ObjBurialBankBranch.branchID = ddlbranch.SelectedItem.Value.ToString
                    ObjBurialBankBranch.burialBankID = ddlBankName.SelectedValue

                    For Each item As ListItem In clbBurialBankBranch.Items
                        If item.Selected = True Then
                            selectedBurialBranches.Append(item.Value + ",")
                        End If
                    Next

                    If selectedBurialBranches.Length > 0 Then
                        selectedBurialBranches.Remove(selectedBurialBranches.Length - 1, 1)
                    End If

                    ObjBurialBankBranch.burialBankBranchID = selectedBurialBranches.ToString()
                    ObjBurialBankBranch.addedby = Session("userid")

                    dval = ObjBurialBankBranch.UpdateBurialBranchMapping()
                    If dval >= 0 Then
                        lblmessage.Text = REC_ADDED
                    ElseIf dval < 0 Then
                        lblmessage.Text = CONTACT_ADMIN
                    Else
                        lblmessage.Text = REC_EXISTS
                    End If


                End If

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dval >= 0 Then
                    If VReturn = True Then
                        Server.Transfer("BurialBranchMapping.aspx")
                    End If
                End If
            End Try
        End Sub
        Sub bindbranch()

            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.Branch
            Objbranch.WhereClause = Session("BRANCH_IDS")
            ddlbranch.DataSource = Objbranch.Getbranch(True)
            ddlbranch.DataTextField = "branchname"
            ddlbranch.DataValueField = "branchid"
            ddlbranch.DataBind()
            Objbranch.Dispose()

            Dim BranchID As String = "0"
            If String.IsNullOrEmpty(Request.QueryString("BranchID")) = False Then
                BranchID = Request.QueryString("BranchID")
            End If

            ddlbranch.SelectedValue = BranchID

        End Sub

        Private Sub BindBurialBank()

            Dim objBurialBankBranch As New BrinksArya.BusinessLogicLayer.BurialBankBranch

            Dim dt As DataTable = objBurialBankBranch.GetBurialBank().Tables(0)
            ddlBankName.DataSource = dt
            ddlBankName.DataTextField = "bankname"
            ddlBankName.DataValueField = "burialbankid"
            ddlBankName.DataBind()

            ddlBankName.Items.Insert(0, New ListItem("--select--", "0"))

            Dim bankid As String = "0"
            If String.IsNullOrEmpty(Request.QueryString("BankID")) = False Then
                bankid = Request.QueryString("BankID")
            End If

            ddlBankName.SelectedValue = bankid
            ddlBankName_SelectedIndexChanged(Nothing, Nothing)

        End Sub

        Public Sub bindBurialBranch()

            Dim ObjBurialBankBranch As New BASS.BrinksArya.BusinessLogicLayer.BurialBankBranch

            ObjBurialBankBranch.branchID = ddlbranch.SelectedValue
            ObjBurialBankBranch.burialBankID = ddlBankName.SelectedValue

            clbBurialBankBranch.DataSource = ObjBurialBankBranch.GetBurialBankBranch()
            clbBurialBankBranch.DataTextField = "BurialBranch"
            clbBurialBankBranch.DataValueField = "burialBankBranchID"
            clbBurialBankBranch.DataBind()

        End Sub

        Public Sub bindSelectedValuesInCheckBoxList()
            Dim ObjBurialBankBranch As New BASS.BrinksArya.BusinessLogicLayer.BurialBankBranch

            ObjBurialBankBranch.branchID = ddlbranch.SelectedValue
            ObjBurialBankBranch.burialBankID = ddlBankName.SelectedValue

            Dim dt As DataTable = ObjBurialBankBranch.GetBurialBranchMapping().Tables(0)

            clbBurialBankBranch.ClearSelection()

            If dt.Rows.Count > 0 Then
                For Each dr As DataRow In dt.Rows
                    For Each item As ListItem In clbBurialBankBranch.Items
                        If dr("burialBankBranchID").ToString() = item.Value Then
                            item.Selected = True
                        End If
                    Next
                Next
            End If

        End Sub

        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            bindBurialBranch()
            bindSelectedValuesInCheckBoxList()
        End Sub

        Private Sub ddlBankName_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlBankName.SelectedIndexChanged
            bindBurialBranch()
            bindSelectedValuesInCheckBoxList()
        End Sub

        Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
            MyBase.OnLoad(e) ' call the base class method
            ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        End Sub 'OnLoad
    End Class

End Namespace
