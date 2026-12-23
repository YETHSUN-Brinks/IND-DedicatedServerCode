Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS


Namespace BASS


    Public Class editcustresponsezone
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewFlag As Boolean = True
        Dim dval As Integer
        Protected WithEvents Rngddlbank As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents Requiredfieldvalidator5 As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents Requiredfieldvalidator6 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator7 As System.Web.UI.WebControls.RangeValidator
        Protected WithEvents cvbdt As System.Web.UI.WebControls.CompareValidator
        Protected WithEvents Requiredfieldvalidator8 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Requiredfieldvalidator9 As System.Web.UI.WebControls.RangeValidator

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents txtbranchcode As System.Web.UI.WebControls.TextBox
        Protected WithEvents txtbranchname As System.Web.UI.WebControls.TextBox
        Protected WithEvents ddlbranch As System.Web.UI.WebControls.DropDownList

        Protected WithEvents Requiredfieldvalidator2 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents Textbox1 As System.Web.UI.WebControls.TextBox

        Protected WithEvents cbbranch As System.Web.UI.WebControls.CheckBox
        Protected WithEvents Checkbox1 As System.Web.UI.WebControls.CheckBox
        ' Protected WithEvents ddlroute As System.Web.UI.WebControls.TextBox


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim objauthorize As New BASS.BrinksArya.BusinessLogicLayer.Authorize
            Dim retval As Integer
            Master.Page.Title = " Edit Service Response Zone"
            Try
                txtzone.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    objauthorize.PageName = "customerresponsezone.aspx"
                    objauthorize.GroupId = Session("GroupId")
                    objauthorize.UserName = Session("UserName")
                    retval = objauthorize.GetPermission
                    If retval > 0 Then
                        If Editflg = "1" Or Editflg = "3" Then
                            If (retval And 2) / 2 Then
                                lblmodifiedby.Text = "Added by"
                                lblmodifiedon.Text = "Added On"

                                lbltitle.Text = "You are adding Customer Response Zone Information"

                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                Call bindbank()
                                viewFlag = True
                            Else
                                viewFlag = False
                            End If
                            'Mdifying existing record
                        ElseIf Editflg = "2" Then
                            If (retval And 4) / 4 Then
                                lbltitle.Text = "You are modifying Customer Response Zone Information"
                                lblmodifiedby.Text = "Modified  by"
                                lblmodifiedon.Text = "Modified On"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                Call bindbank()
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
                objauthorize.Dispose()
                If viewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub

        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.custresponsezone
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.CustResponseZoneCollection
            obj.WhereClause = " where responsezoneid = " & Request.QueryString("id")
            itm = obj.GetCustResponseZone
            ddlcust.Items.FindByValue(itm(0).customerid).Selected = True
            txtzone.Text = itm(0).responsezone
            txtdispatchtime.Text = itm(0).responsetime1
            txtarrivaltime.Text = itm(0).responsetime2
            txtrestoredtime.Text = itm(0).responsetime3

            txtbrinksdispatchtime.Text = itm(0).baiplresptime1
            txtbrinksarrivaltime.Text = itm(0).baiplresptime2
            txtbrinksrestoredtime.Text = itm(0).baiplresptime3
            txtremarks.Text = itm(0).remarks
            obj.Dispose()
            itm = Nothing

        End Sub

        Public Sub bindbank()

            Dim objbank As New BASS.BrinksArya.BusinessLogicLayer.Customer
            objbank.OrderBy = " Order by customername"
            Me.ddlcust.DataSource = objbank.GetCustomer(True)
            ddlcust.DataBind()
            objbank.Dispose()
           
        End Sub
        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim Objresponsezone As New BrinksArya.BusinessLogicLayer.custresponsezone
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                If Page.IsValid = True Then
                    Objresponsezone.customerid = ddlcust.SelectedItem.Value.ToString
                    Objresponsezone.responsezoneid = Request.QueryString("id")
                    Objresponsezone.responsezone = txtzone.Text
                    Objresponsezone.responsetime1 = Me.txtdispatchtime.Text
                    Objresponsezone.responsetime2 = Me.txtarrivaltime.Text
                    Objresponsezone.responsetime3 = Me.txtrestoredtime.Text

                    Objresponsezone.baiplresptime1 = Me.txtbrinksdispatchtime.Text
                    Objresponsezone.baiplresptime2 = Me.txtbrinksarrivaltime.Text
                    Objresponsezone.baiplresptime3 = Me.txtbrinksrestoredtime.Text
                    Objresponsezone.Remarks = txtremarks.Text
                    Objresponsezone.AddedBy = Session("UserId")
                    Objresponsezone.ModifiedBy = Session("UserId")

                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dval = Objresponsezone.Save()
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                            
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = Objresponsezone.Edit()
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
                        Objresponsezone.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("custresponsezone.aspx")
                        End If
                    End If
                End If

            End Try
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('custresponsezone.aspx');")
            End If
        End Sub

        '*****************************************************************************
        'TrapError(ByVal ErrException As Exception) register the errors to event log and redirect to the error page
        '*****************************************************************************
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            dval = -4
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
			Server.Transfer("../../../Blankpage.aspx")
            'Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            dval = -4
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
			Server.Transfer("../../../Blankpage.aspx")
            'Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub


    End Class

End Namespace
