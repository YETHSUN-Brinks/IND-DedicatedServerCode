Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS


Namespace BASS


    Public Class editcustomer
        Inherits System.Web.UI.Page
        Dim dval As Integer


#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Private viewFlag As Boolean = True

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

        Protected WithEvents lblsearch As New Label
        Private Image_Name As String = Nothing
        Protected WithEvents rvddlcity As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents rvpincode As System.Web.UI.WebControls.RangeValidator


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Public Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            Master.Page.Title = "Edit Service Customer Details"
            Dim retval As Integer
            Try
                txtcustomercode.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    'Adding new record

                    bindcity()
                    'bindnetwork()
                    bindstatus()
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("customer.aspx")
                   'retval =1
                    If retval > 0 Then
                        Me.txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        Me.txtaddress.Attributes.Add("onKeyUp", "textareaValidation(' " & txtaddress.ClientID & "',250);")
                        If Editflg = "1" Or Editflg = "3" Then
                            If (retval And 2) / 2 Then
                                lbltitle.Text = "You are adding ServiceCustomer Information"
                                lblmodifiedby.Text = "Added by"
                                lblmodifiedon.Text = "Added On"

                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME

                                viewFlag = True
                            Else
                                viewFlag = False
                            End If
                            'Mdifying existing record
                        ElseIf Editflg = "2" Then
                            If (retval And 4) / 4 Then
                                lbltitle.Text = "You are modifying ServiceCustomer Information"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                lblmodifiedby.Text = "Modified  by"
                                lblmodifiedon.Text = "Modified On"
                                'bindzone()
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
            Dim obj As New BrinksArya.BusinessLogicLayer.Customer
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.CustomerCollection
            obj.WhereClause = " where customerid = " & Request.QueryString("id")
            itm = obj.GetCustomer()

            Me.txtcustomercode.Text = itm(0).customercode
            Me.txtcustomername.Text = itm(0).customername
            Me.txtaddress.Text = itm(0).customeraddress

            ddlcityname.Items.FindByValue(itm(0).cityid).Selected = True
            Me.txtpincode.Text = itm(0).pincode

            Me.txttelephone.Text = itm(0).telephone
            Me.txtfaxno.Text = itm(0).fax
            Me.txtemail.Text = itm(0).email
            Me.txtremarks.Text = itm(0).remarks
            If Not ddlstatus.Items.FindByValue(itm(0).statusid) Is Nothing Then
                ddlstatus.Items.FindByValue(itm(0).statusid).Selected = True
            End If

            obj.Dispose()
            itm = Nothing
            'If Not ddlnetwork.Items.FindByValue(itm(0).networkid) Is Nothing Then
            '    ddlnetwork.Items.FindByValue(itm(0).networkid).Selected = True
            'End If



        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean)

            Dim Obj As New BrinksArya.BusinessLogicLayer.Customer

            Try
                If Page.IsValid = True Then

                    Obj.customerid = Request.QueryString("id")
                    Obj.customercode = Me.txtcustomercode.Text
                    Obj.customername = Me.txtcustomername.Text
                    Obj.customeraddress = txtaddress.Text
                    Obj.cityid = ddlcityname.SelectedValue.ToString
                    Obj.pincode = txtpincode.Text
                    Obj.countryid = "7"
                    Obj.telephone = Me.txttelephone.Text
                    Obj.fax = Me.txtfaxno.Text
                    Obj.email = Me.txtemail.Text

                    'Obj.networkid = ddlnetwork.SelectedItem.Value.ToString

                    Obj.statusid = ddlstatus.SelectedItem.Value.ToString

                    Obj.Remarks = txtremarks.Text

                    Obj.AddedBy = Session("UserId")
                    Obj.ModifiedBy = Session("UserId")


                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dval = Obj.Save()
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                            objcommon.UpdateCustomerForXml()
                            objcommon = Nothing
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = Obj.Edit()
                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
                            objcommon.UpdateCustomerForXml()
                            objcommon = Nothing
                        ElseIf dval = -2 Then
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
                            Server.Transfer("customer.aspx")
                        End If
                    End If
                End If
            End Try
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('customer.aspx');")
            End If
        End Sub

        Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
            MyBase.OnLoad(e) ' call the base class method
            Me.ddlcityname.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            'Me.ddlnetwork.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
            Me.ddlstatus.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")

        End Sub 'OnLoad

        Private Sub bindcity()

            Dim strQuery As New StringBuilder
            Dim Objcityname As New BASS.BrinksArya.BusinessLogicLayer.City
            Dim ObjCommon As New BrinksArya.BusinessLogicLayer.Common
            Objcityname.OrderBy = " Order by cityname"
            ddlcityname.DataSource = Objcityname.Getcity(True)
            ddlcityname.DataBind()
            Objcityname.Dispose()
            ObjCommon.Dispose()
        End Sub
        'Public Function bindnetwork()

        '    Dim Objnetwork As New BASS.BrinksArya.BusinessLogicLayer.Network
        '    ddlnetwork.DataSource = Objnetwork.Getnetwork(True)
        '    ddlnetwork.DataBind()
        '    Objnetwork.Dispose()

        'End Function
        Public Sub bindstatus()
            Dim Objstatus As New BASS.BrinksArya.BusinessLogicLayer.status
            Objstatus.OrderBy = " Order by statusname"
            ddlstatus.DataSource = Objstatus.GetEmpStatus(True)
            ddlstatus.DataBind()
            Objstatus.Dispose()

        End Sub
        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -4
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
			Server.Transfer("../../../Blankpage.aspx")
           ' Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -4
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub

    End Class

End Namespace
