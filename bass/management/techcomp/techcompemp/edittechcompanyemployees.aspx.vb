'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/23/2005
'Modified By    : VishalSingh
'Modified On    : 09/23/2005
'Path           : /masters/edittechcompanyemployees.aspx
'Version        : 1.0
'Description    : This is a source code file of UI edittechcompanyemployees.aspx
'Copyright      : Binks Arya India Pvt. Ltd..
'*******************************************************************
Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS
Namespace BASS
    Public Class edittechcompanyemployees
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewFlag As Boolean = True
        Private dval As Integer
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlcomboaccess As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator3 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents rbvrbyes As System.Web.UI.WebControls.RadioButton
        Protected WithEvents rbvrbno As System.Web.UI.WebControls.RadioButton

        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Master.Page.Title = "Edit Tech Employees Details"
            Dim retval As Integer
            Try
                ddltechcomp.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    ' Adding new record
                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("techcompanyemployees.aspx")


                    If retval > 0 Then
                        Me.txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        Me.ddlstatus.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddltechcomp.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If Editflg = "1" Or Editflg = "3" Then
                            If (retval And 2) / 2 Then
                                lbltitle.Text = "You are adding Technical Company information"
                                lblmodifiedby.Text = "Added by"
                                lblmodifiedon.Text = "Added On"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                Call bindstatus()
                                Call bindtechcomp()
                                viewFlag = True
                            Else
                                viewFlag = False
                            End If
                            'Mdifying existing record
                        ElseIf Editflg = "2" Then
                            If (retval And 4) / 4 Then
                                lbltitle.Text = "You are modifying Technical Company information"
                                lblmodifiedby.Text = "Modified  by"
                                lblmodifiedon.Text = "Modified On"

                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                Call bindstatus()
                                Call bindtechcomp()
                                Call GetValues()
                                viewFlag = True
                            Else
                                viewFlag = False
                            End If
                        End If
                        txtmodifiedon.Text = Now
                    Else
                        viewFlag = False
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If viewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        'Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
        '    MyBase.OnLoad(e) ' call the base class method
        '    Me.ddlstatus.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        '    Me.ddltechcomp.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        'End Sub 'OnLoad

        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.techcompemp
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.techcompempCollection
            obj.WhereClause = " where techcompempid = " & Request.QueryString("id")
            itm = obj.Gettechcompemp()

            If Not ddltechcomp.Items.FindByValue(itm(0).techcompanyid) Is Nothing Then
                ddltechcomp.Items.FindByValue(itm(0).techcompanyid).Selected = True
            End If
            If Not ddlstatus.Items.FindByValue(itm(0).statusid) Is Nothing Then
                ddlstatus.Items.FindByValue(itm(0).statusid).Selected = True
            End If

            txttechcompempname.Text = itm(0).techcompempname
            TxtTechcompempcode.Text = itm(0).techcompempcode
            txtremarks.Text = itm(0).remarks
            txttelephone.Text = itm(0).telephone
            txtcellnumber.Text = itm(0).cellnumber
            Txtemail.Text = itm(0).emailid
            obj.Dispose()
            itm = Nothing

        End Sub
        Public Sub bindstatus()

            Dim Objstatus As New BASS.BrinksArya.BusinessLogicLayer.status
            Objstatus.OrderBy = " Order by statusname"
            ddlstatus.DataSource = Objstatus.GetEmpStatus(True)
            ddlstatus.DataBind()
            Objstatus.Dispose()

        End Sub
        Public Sub bindtechcomp()

            Dim objtechcomp As New BASS.BrinksArya.BusinessLogicLayer.techCompany
            objtechcomp.OrderBy = " Order by techcompanyname"
            ddltechcomp.DataSource = objtechcomp.GettechCompany(True)
            ddltechcomp.DataBind()
            objtechcomp.Dispose()

        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim Objtechcompemp As New BASS.BrinksArya.BusinessLogicLayer.techcompemp

            Try
                If Page.IsValid = True Then
                    Objtechcompemp.techcompempid = Request.QueryString("id")
                    Objtechcompemp.techcompempname = txttechcompempname.Text
                    Objtechcompemp.techcompanyid = ddltechcomp.SelectedItem.Value.ToString
                    Objtechcompemp.statusid = ddlstatus.SelectedItem.Value.ToString
                    Objtechcompemp.Remarks = txtremarks.Text
                    Objtechcompemp.AddedBy = Session("UserId")
                    Objtechcompemp.ModifiedBy = Session("UserId")
                    Objtechcompemp.telephone = txttelephone.Text
                    Objtechcompemp.cellnumber = txtcellnumber.Text
                    Objtechcompemp.emailid = Txtemail.Text
                    Objtechcompemp.techcompempcode = TxtTechcompempcode.Text

                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dval = Objtechcompemp.Save()
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED

                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If

                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = Objtechcompemp.Edit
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
                        Objtechcompemp.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("techcompanyemployees.aspx")
                        End If
                    End If
                End If
            End Try

        End Sub


        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub

        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -4
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -4
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('techcompanyemployees.aspx');")
            End If
        End Sub
    End Class

End Namespace

