Namespace BASS

    Public Class editatmmodel
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewFlag As Boolean = True
        Protected WithEvents ddlmsn As System.Web.UI.WebControls.DropDownList
        Public dval As Integer
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents lblErrMsgVendor As System.Web.UI.WebControls.Label
        Protected WithEvents lblErrMsgProduct As System.Web.UI.WebControls.Label
        Protected WithEvents txtbranchcode As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtbranchname As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtatmmodelid As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtatmmanufacturer As System.Web.UI.WebControls.TextBox
        Protected WithEvents Rbibatmmanufacturer As System.Web.UI.WebControls.RadioButton
        Protected WithEvents Dropdownlist1 As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Textbox1 As System.Web.UI.WebControls.TextBox
        Protected WithEvents Requiredfieldvalidator2 As System.Web.UI.WebControls.RequiredFieldValidator



        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetVal As Integer
            Master.Page.Title = "Edit Atm Model"
            Try
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then

                    Me.txtatmmodel.Focus()
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("atmmodel.aspx")

                    
                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    If RetVal > 0 Then
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',500);")
                        txtmodifiedby.Text = Session("UserName")
                        txtmodifiedon.Text = CREATED_DATETIME
                        bindatmmanf()
                        ' bindatmmodelseries()
                        If Editflg = 1 Or Editflg = 3 Then
                            If (RetVal And 2) / 2 Then
                                lbltitle.Text = "You Are adding ATM Model Information"
                                lblmodifiedby.Text = "Added By"
                                lblmodifiedon.Text = "Added On"
                                viewFlag = True
                            Else
                                viewFlag = False
                            End If
                        ElseIf Editflg = 2 Then
                            If (RetVal And 4) / 4 Then
                                lbltitle.Text = "You Are modifying ATM Model Information"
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

                If (viewFlag = False) Then Server.Transfer("../../../blankpage.aspx")
            End Try
        End Sub
        Private Sub bindatmmanf()
            Dim objatmmanf As New BrinksArya.BusinessLogicLayer.AtmManufacturer
            objatmmanf.OrderBy = " Order by atmManufacturer"
            ddlmanf.DataSource = objatmmanf.GetatmManufacturer(True)
            ddlmanf.DataBind()
            objatmmanf.Dispose()
        End Sub
        
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('atmmodel.aspx');")
            End If
        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.atmModelC
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.AtmModelCollection
            Try
                obj.WhereClause = " where atmmodelid = " & Request.QueryString("id")
                itm = obj.Get_AtmModelData
                txtatmmodel.Text = itm(0).atmmodel
                If Not ddlmanf.Items.FindByValue(itm(0).atmmanufacturerid) Is Nothing Then
                    ddlmanf.Items.FindByValue(itm(0).atmmanufacturerid).Selected = True
                End If
                'txtatmmanufacturer.Text = itm(0).atmManufacturer
                txtremarks.Text = itm(0).remarks
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                obj.Dispose()
            End Try
        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            dval = -4
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
			Server.Transfer("../../../Blankpage.aspx")
            'Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            dval = -4
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            'Dim traperror As New BrinksArya.BusinessLogicLayer.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
			Server.Transfer("../../../Blankpage.aspx")
            'Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub

        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim ObjAtmmodel As New BrinksArya.BusinessLogicLayer.atmModelC
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Page.IsValid = True Then
                    ObjAtmmodel.atmModelid = Request.QueryString("id")
                    ObjAtmmodel.atmmodel = txtatmmodel.Text
                    'If not txtiscompusafe.Text.Trim.Equals("") Then ObjAtmmodel.iscompusafe = CType(txtiscompusafe.Text, Integer) Else ObjAtmmodel.iscompusafe = 0
                    ObjAtmmodel.atmmanufacturerid = ddlmanf.SelectedItem.Value
                    ObjAtmmodel.remarks = txtremarks.Text
                    ObjAtmmodel.AddedBy = Session("UserId")
                    ObjAtmmodel.ModifiedBy = Session("UserId")
                    lblmessage.Text = ""
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dval = ObjAtmmodel.Save()
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = ObjAtmmodel.Edit()
                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    End If
                End If
            Catch EX As Exception
                Call TrapError(EX)
            Finally
                If dval >= 0 Then
                    If VReturn = True Then
                        ObjAtmmodel.Dispose()
                        objcommon.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("atmmodel.aspx")
                        End If
                    End If
                End If
            End Try
        End Sub

    End Class

End Namespace
