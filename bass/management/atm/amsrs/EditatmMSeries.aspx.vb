Namespace BASS

    Public Class EditatmMSeries
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewFlag As Boolean = True
        Private dval As Integer
#Region " Web Form Designer Generated Code "
        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator1 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlbranch As System.Web.UI.WebControls.DropDownList
        'Protected WithEvents txtbranchname As System.Web.UI.WebControls.TextBox
        'Protected WithEvents rfvatmmodel As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents rangeddlbranch As System.Web.UI.WebControls.RangeValidator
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
            Master.Page.Title = "Edit Atm Model Series"
            Dim retval As Integer
            Try
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    ' Adding new record
                    Me.txtatmseries.Focus()


                    txtmodifiedby.Text = Session("UserName")
                    txtmodifiedon.Text = CREATED_DATETIME
                    If Editflg = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    bindatmmodel()
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("atmMSeries.aspx")

                    If retval > 0 Then
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        ddlatmmodel.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If Editflg = 1 Or Editflg = 3 Then
                            If (retval And 2) / 2 Then
                                lbltitle.Text = "You Are adding ATM Model Series No Information"
                                lblmodifiedby.Text = "Added By"
                                lblmodifiedon.Text = "Added On"
                                viewFlag = True
                            Else
                                viewFlag = False
                            End If
                            'Mdifying existing record
                        ElseIf Editflg = 2 Then
                            If (retval And 4) / 4 Then
                                lbltitle.Text = "You Are modifying  ATM Model Series No Information"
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
        Sub bindatmmodel()
            Dim objmodel As New BASS.BrinksArya.BusinessLogicLayer.atmModelC
            objmodel.OrderBy = " Order by atmmodel"
            ddlatmmodel.DataSource = objmodel.Get_AtmModelData(True)
            ddlatmmodel.DataBind()
            objmodel.Dispose()
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('atmmseries.aspx');")
            End If
        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.atmModelSeries
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.AtmModelSeriesCollection
            Try
                obj.WhereClause = " where atmmodelseriesid = " & Request.QueryString("id")
                itm = obj.Get_atmModelSeries

                If Not ddlatmmodel.Items.FindByValue(itm(0).atmmodelid) Is Nothing Then
                    ddlatmmodel.Items.FindByValue(itm(0).atmmodelid).Selected = True
                End If
                txtatmseries.Text = itm(0).atmseries
                txtmodelcode.Text = itm(0).atmmodelcode
                'ddlbranch.SelectedValue = itm(0).branchid
                'txtatmmodel.Text = itm(0).atmmodel        
                ''txtiscompusafe.Text = itm(0).iscompusafe
                txtremarks.Text = itm(0).remarks
            Catch ex As Exception
                Call TrapError(ex)
            End Try
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub

        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim ObjAtmseries As New BrinksArya.BusinessLogicLayer.atmModelSeries
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Try
                If Page.IsValid = True Then
                    ObjAtmseries.atmModelseriesid = Request.QueryString("id")
                    ObjAtmseries.atmModelid = ddlatmmodel.SelectedItem.Value
                    ObjAtmseries.atmseries = txtatmseries.Text
                    ObjAtmseries.atmmodelcode = Me.txtmodelcode.Text
                    'If ddlbranch.SelectedValue.ToString <> 0 Then ObjAtmReason.branchid = ddlbranch.SelectedValue.ToString
                    ObjAtmseries.remarks = txtremarks.Text
                    ObjAtmseries.AddedBy = Session("UserId")
                    ObjAtmseries.ModifiedBy = Session("UserId")
                    lblmessage.Text = ""
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dval = ObjAtmseries.Save()
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                            'If VReturn = True Then
                            '    Server.Transfer("atmmseries.aspx")
                            'End If
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = ObjAtmseries.Edit()
                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                            'If VReturn = True Then
                            '    Server.Transfer("atmmseries.aspx")
                            'End If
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
                        ObjAtmseries.Dispose()
                        objcommon.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("atmmseries.aspx")
                        End If
                    End If
                End If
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
    End Class

End Namespace
