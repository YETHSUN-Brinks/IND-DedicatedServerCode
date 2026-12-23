Namespace BASS

    Public Class editZone
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean = True
        Private dVal As Integer

#Region " Web Form Designer Generated Code "
        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator1 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtzonenam As System.Web.UI.WebControls.TextBox
        ' Protected WithEvents txtatmmodelid As System.Web.UI.WebControls.TextBox
        'Protected WithEvents txtatmmodel As System.Web.UI.WebControls.TextBox
        'Protected WithEvents txtiscompusafe As System.Web.UI.WebControls.TextBox


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub
        Protected WithEvents Rbiscompusafeyes As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Rbiscompusafeno As System.Web.UI.WebControls.RadioButton

#End Region
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            Dim RetVal As Integer
            Master.Page.Title = " Edit Zone"
            Try
                txtzonename.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("zone.aspx")

                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    If RetVal > 0 Then
                        Me.ddlcountryname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        txtmodifiedby.Text = Session("UserName")
                        txtmodifiedon.Text = CREATED_DATETIME
                        bindcountryname()
                        If Editflg = 1 Or Editflg = 3 Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You Are adding Zone Information"
                                lblmodifiedby.Text = "Added By"
                                lblmodifiedon.Text = "Added On"
                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        ElseIf Editflg = 2 Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You Are modifying Zone Information"
                                viewflag = True
                                Call GetValues()
                            Else
                                viewflag = False
                            End If
                        End If
                        txtmodifiedon.Text = Now
                    Else
                        viewflag = False
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If (viewflag = False) Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('zone.aspx');")
            End If
        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.zone
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.ZoneCollection

            obj.WhereClause = " where zoneid = " & Request.QueryString("id")
            itm = obj.Get_zone
            txtzonename.Text = itm(0).zonename
            ddlcountryname.SelectedValue = itm(0).countryid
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
        'Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
        '    MyBase.OnLoad(e) ' call the base class method
        '    Me.ddlcountryname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        '  End Sub 'OnLoad
        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim Objzone As New BrinksArya.BusinessLogicLayer.zone
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                If Page.IsValid = True Then
                    Objzone.zoneid = Request.QueryString("id")
                    Objzone.zonename = txtzonename.Text.ToString
                    Objzone.countryid = ddlcountryname.SelectedValue
                    Objzone.remarks = txtremarks.Text
                    Objzone.AddedBy = Session("UserId")
                    Objzone.ModifiedBy = Session("UserId")
                    lblmessage.Text = ""
                    If Request.QueryString("flg") = "1" Or Request.QueryString("flg") = "3" Then
                        dVal = Objzone.Save()
                        If dVal >= 0 Then
                            lblmessage.Text = REC_ADDED
                        ElseIf dVal = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dVal = Objzone.Edit()
                        If dVal >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                        ElseIf dVal = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    End If
                End If
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dVal >= 0 Then
                    If VReturn = True Then
                        Objzone.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("zone.aspx")
                        End If
                    End If
                End If
            End Try

        End Sub
        Sub bindcountryname()
            Try
                Dim Objcountryname As New BASS.BrinksArya.BusinessLogicLayer.country
                Objcountryname.OrderBy = " Order by countryname"
                ddlcountryname.DataSource = Objcountryname.Getcountry(True)
                ddlcountryname.DataBind()
                Objcountryname.Dispose()
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dVal = -4
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
    End Class

End Namespace
