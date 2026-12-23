'*******************************************************************'Created By     : VishalSingh
'Created On     : 
'Modified By    : Shyam Saraf
'Modified On    : 28/10/2005
'Path           : /masters/editbranch.aspx
'Version        : 
'Description    : 
'Copyright      : Binks Arya India Pvt. Ltd.
'*******************************************************************
Imports System.Text


Namespace BASS

    Public Class editbranch
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewFlag As Boolean = True
        Public dval As Integer
        'Dim str, str1 As String

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents txtnetworkname As System.Web.UI.WebControls.TextBox
        Protected WithEvents rfvnetwork As System.Web.UI.WebControls.RequiredFieldValidator


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            Dim RetVal As Integer
            Master.Page.Title = "Edit Branch Details"
            Try
                txtbranchcode.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    txtmodifiedby.Text = Session("UserName")
                    txtmodifiedon.Text = CREATED_DATETIME

                    RegisterCloseScript()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("branch.aspx")

                    If RetVal > 0 Then
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        ddlcityname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If Editflg = 1 Or Editflg = 3 Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You are adding Branch Information"

                                bindcity()
                                bindtimezone()
                                viewFlag = True
                            Else
                                viewFlag = False
                            End If
                        ElseIf Editflg = 2 Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You are modifying Branch Information"
                                lblmodifiedby.Text = "Modified By"
                                lblmodifiedon.Text = "Modified On"

                                bindcity()
                                bindtimezone()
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

        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.Branch
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.BranchCollection
            Try
                obj.WhereClause = " where branchid = " & Request.QueryString("id")
                itm = obj.Getbranch
                txtbranchcode.Text = itm(0).branchcode
                txtbranchname.Text = itm(0).branchname
                txtaddress.Text = itm(0).address
                ddlcityname.Items.FindByValue(itm(0).cityid).Selected = True

                If ddltimezone.Items.Count > 1 Then ddltimezone.SelectedValue = itm(0).timezoneid
                txtpincode.Text = itm(0).pincode
                txttelephone.Text = itm(0).telephone
                txtfaxno.Text = itm(0).faxno
                txtemailid.Text = itm(0).emailid
                txtremarks.Text = itm(0).remarks
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
                itm = Nothing
            End Try

        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean)
            If Page.IsValid = True Then
                Dim Objbranch As New BrinksArya.BusinessLogicLayer.Branch
                Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                Try
                    If Page.IsValid = True Then
                        Objbranch.branchid = Request.QueryString("id")
                        Objbranch.branchcode = txtbranchcode.Text
                        Objbranch.branchname = txtbranchname.Text
                        Objbranch.address = txtaddress.Text
                        Objbranch.cityid = ddlcityname.SelectedValue.ToString
                        Objbranch.timezoneid = ddltimezone.SelectedValue.ToString
                        Objbranch.pincode = txtpincode.Text
                        Objbranch.telephone = txttelephone.Text
                        Objbranch.faxno = txtfaxno.Text
                        Objbranch.emailid = txtemailid.Text
                        'Objbranch.contactperson = txtcontactperson.Text
                        Objbranch.remarks = txtremarks.Text
                        Objbranch.AddedBy = Session("UserId")
                        Objbranch.ModifiedBy = Session("UserId")
                        lblmessage.Text = ""
                        If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                            dval = Objbranch.Save()
                            If dval >= 0 Then
                                lblmessage.Text = REC_ADDED
                            ElseIf dval = -1 Then
                                lblmessage.Text = REC_EXISTS
                            Else
                                lblmessage.Text = CONTACT_ADMIN
                            End If
                        ElseIf Request.QueryString("flg") = 2 Then
                            dval = Objbranch.Edit()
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
                            If Request.QueryString("flg") = 3 Then
                                Server.Transfer(str1)
                            Else
                                Server.Transfer("branch.aspx")
                            End If
                        End If
                    End If

                    Objbranch.Dispose()
                    objcommon.Dispose()
                End Try
            End If
        End Sub
        Private Sub bindcity()
            Dim Objcityname As New BASS.BrinksArya.BusinessLogicLayer.City
            Objcityname.OrderBy = " Order by cityname"
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            ddlcityname.DataSource = Objcityname.Getcity(True)
            ddlcityname.DataBind()
            Objcityname.Dispose()
            ObjCommon.Dispose()
        End Sub
        Public Sub bindtimezone()
            Dim Objtimezone As New BASS.BrinksArya.BusinessLogicLayer.timezone
            Objtimezone.OrderBy = " Order by timezone"
            ddltimezone.DataSource = Objtimezone.Gettimezone(True)
            ddltimezone.DataBind()
            Objtimezone.Dispose()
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
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then

                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('branch.aspx');")
            End If
        End Sub
        'Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
        '    MyBase.OnLoad(e) ' call the base class method
        '    ddlcountryname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        '    ddlzonename.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        '    ddlstatename.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        '    ddlcityname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        'End Sub 'OnLoad



    End Class

End Namespace
