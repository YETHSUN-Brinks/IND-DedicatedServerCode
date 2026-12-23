Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS
Namespace BASS

    Public Class editbranchholiday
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
        Private ViewFlag As Boolean = True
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
            'Put user code to initialize the page here
            Dim RetValue As Integer
            Master.Page.Title = " Edit Holiday Allocation"

            Try

                ddlbranch.Focus()
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                Me.lbsubmit.Attributes.Add("onclick", "return ValidationCheck();")
                Me.lbSave.Attributes.Add("onclick", "return ValidationCheck();")
                If Not Page.IsPostBack Then
                    ' Adding new record
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("BranchHoliday.aspx")
                    If RetValue > 0 Then
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        bindbranch()
                        BindYear()
                        ddlbranch.ClearSelection()
                        ' ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                        If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                            ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                        End If
                        If Request.QueryString("flg") = 3 Then
                            str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                            str1 = str.Substring(3)
                        End If
                        RegistercloseScript()
                        If Editflg = "1" Or Editflg = "3" Then
                            If (RetValue And 2) / 2 Then
                                lbltitle.Text = "You are adding Branch Holiday Information"

                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                bindholiday()
                            Else
                                ViewFlag = False
                            End If

                            'Mdifying existing record
                        ElseIf Editflg = "2" Then
                            If (RetValue And 4) / 4 Then
                                bindbranch()
                                ddlbranch.ClearSelection()
                                ' ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                If Not Me.ddlbranch.Items.FindByValue(Session("branchid")) Is Nothing Then
                                    ddlbranch.Items.FindByValue(Session("branchid")).Selected = True
                                End If
                                bindholiday()
                                lbltitle.Text = "You are modifying Branch Holiday Information"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                Call GetValues()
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
        Private Sub BindYear()
            Dim BaseYear As Integer = 2010

            For i As Integer = BaseYear To Date.Now().Year()
                Me.ddlyear.Items.Insert(0, New ListItem(i, i))
            Next

        End Sub
        Sub RegistercloseScript()
            If Request.QueryString("flg") = 3 Then
                'str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                'str1 = str.Substring(3)
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('branchholiday.aspx');")
            End If
        End Sub

        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.Customer
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.CustomerCollection
            obj.WhereClause = " where customerid = " & Request.QueryString("id")
            itm = obj.GetCustomer()

            Me.txtremarks.Text = itm(0).remarks
            obj.Dispose()
            itm = Nothing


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
            SubmitValue(cblcustomer, False)

        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(cblcustomer, True)
        End Sub
        Sub SubmitValue(ByVal lstbox As CheckBoxList, ByVal VReturn As Boolean)

            Try
                If Page.IsValid = True Then
                    Dim item As ListItem
                    For Each item In lstbox.Items
                        If item.Selected = True Then
                            Dim obj As New BrinksArya.BusinessLogicLayer.BranchHoliday
                            obj.branchid = ddlbranch.SelectedItem.Value.ToString
                            obj.holidayid = item.Value()
                            obj.remarks = txtremarks.Text
                            If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                                dval = obj.Save
                                If dval >= 0 Then
                                    lblmessage.Text = REC_ADDED
                                ElseIf dval = -1 Then
                                    lblmessage.Text = REC_EXISTS
                                Else
                                    lblmessage.Text = CONTACT_ADMIN
                                End If

                            End If

                        End If
                    Next
                    Call bindholiday()
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dval >= 0 Then
                    If VReturn = True Then
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("branchholiday.aspx")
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
            ddlbranch.Attributes.Add("onblur", "clear_value()")
            ddlbranch.Attributes.Add("onkeydown", "return divert_entry()")

            Objbranch.Dispose()
            
        End Sub
        Private Sub bindholiday()

            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.Holiday
            If Editflg = "1" Then
                Obj.WhereClause = "where holidayid not in (select holidayid from v_branchholiday where branchid=" & ddlbranch.SelectedItem.Value.ToString & ") and datepart(year,hdate) = " & Me.ddlyear.SelectedItem.Value
            End If
            Obj.OrderBy = " Order by holiday"
            cblcustomer.DataSource = Obj.GetHoliday(False)
            cblcustomer.DataBind()
            Obj.Dispose()
           
        End Sub
       
        Private Sub ddlbranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbranch.SelectedIndexChanged
            cblcustomer.Items.Clear()
            If ddlbranch.SelectedValue <> 0 Then
                bindholiday()
            End If
        End Sub
        Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
            MyBase.OnLoad(e) ' call the base class method
            ddlbranch.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        End Sub 'OnLoad

        Protected Sub ddlyear_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlyear.SelectedIndexChanged
            cblcustomer.Items.Clear()
            If ddlbranch.SelectedValue <> 0 Then
                bindholiday()
            End If
        End Sub
    End Class
End Namespace
