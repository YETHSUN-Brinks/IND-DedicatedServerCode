'*******************************************************************
'Created By     : VishalSingh
'Created On     : 09/26/2005
'Modified By    : VishalSingh
'Modified On    : 09/26/2005
'Path           : /masters/editnetworkemp.aspx
'Version        : 1.0
'Description    : This is a source code file of UI editnetworkemp.aspx
'Copyright      : Binks Arya India Pvt. Ltd..
'*******************************************************************Imports System
Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS
Imports System.Data.SqlClient

Namespace BASS

    Public Class editnetworkeemp
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewFlag As Boolean = True
        Private dval As Integer

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub
        Protected WithEvents rfvbranch As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents rfvcity As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlcomboaccess As System.Web.UI.WebControls.DropDownList
        Protected WithEvents Requiredfieldvalidator3 As System.Web.UI.WebControls.RequiredFieldValidator
        Protected WithEvents ddlnetworkname As System.Web.UI.WebControls.DropDownList


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Master.Page.Title = " Edit Switch Employee Details"
            Dim retval As Integer
            Try
                ddlnetwork.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    ' Adding new record
                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    Dim BassMst As MPBASSMain = Me.Master
                    retval = BassMst.GetPermission("networkemp.aspx")


                    If retval > 0 Then
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        Me.ddlstatus.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        Me.ddlnetwork.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                        If Editflg = "1" Or Editflg = "3" Then
                            If (retval And 2) / 2 Then
                                lbltitle.Text = "You Are Adding Network Employee Information"
                                lblmodifiedby.Text = "Added by"
                                lblmodifiedon.Text = "Added On"

                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME
                                Call bindstatus()
                                'Call bindnetwork()
                                viewFlag = True
                            Else
                                viewFlag = False
                            End If
                            'Mdifying existing record
                        ElseIf Editflg = "2" Then
                            If (retval And 4) / 4 Then
                                lbltitle.Text = "You Are Modifying Network Employee Information"
                                lblmodifiedby.Text = "Modified  by"
                                lblmodifiedon.Text = "Modified On"
                                txtmodifiedby.Text = Session("UserName")
                                txtmodifiedon.Text = CREATED_DATETIME

                                Call bindstatus()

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
        '    Me.ddlnetwork.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        'End Sub 'OnLoad

        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.networkemp
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.networkempCollection
            obj.WhereClause = " where networkempid = " & Request.QueryString("id")
            itm = obj.Getnetworkemp()

            rdbcit.Enabled = False
            rdbatm.Enabled = False
            Dim LobType = itm(0).LobType
            If LobType = "ATM" Then
                Call bindnetwork()
                If Not ddlnetwork.Items.FindByValue(itm(0).networkid) Is Nothing Then
                    ddlnetwork.Items.FindByValue(itm(0).networkid).Selected = True
                    rdbatm.Checked = True
                   
                End If
            End If
            If LobType = "CIT" Then
                Call BindBillingCustomer()
                If Not ddlnetwork.Items.FindByValue(itm(0).billtocustomerid) Is Nothing Then
                    ddlnetwork.Items.FindByValue(itm(0).billtocustomerid).Selected = True
                    rdbcit.Checked = True

                End If
            End If
            If Not ddlstatus.Items.FindByValue(itm(0).statusid) Is Nothing Then
                ddlstatus.Items.FindByValue(itm(0).statusid).Selected = True
            End If

            txtnetworkempname.Text = itm(0).networkempname
            Txtnetworkempcode.Text = itm(0).networkempcode
            txtremarks.Text = itm(0).remarks
            txttelephone.Text = itm(0).telephone
            txtcellnumber.Text = itm(0).cellnumber
            Txtemail.Text = itm(0).emailid
            obj.Dispose()
            itm = Nothing



        End Sub
        Public Sub bindnetwork()
            Dim Objnetwork As New BASS.BrinksArya.BusinessLogicLayer.Network
            Objnetwork.OrderBy = " Order by networkname"
            ddlnetwork.DataSource = Objnetwork.Getnetwork(True)
            ddlnetwork.DataBind()
            Objnetwork.Dispose()
        End Sub
        Public Sub bindstatus()
            Dim Objstatus As New BASS.BrinksArya.BusinessLogicLayer.status
            Objstatus.OrderBy = " Order by statusname"
            ddlstatus.DataSource = Objstatus.GetEmpStatus(True)
            ddlstatus.DataBind()
            ddlstatus.Dispose()

        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim Objnetworkemp As New BASS.BrinksArya.BusinessLogicLayer.networkemp

            Try
                If Page.IsValid = True Then
                    Objnetworkemp.networkempid = Request.QueryString("id")
                    Objnetworkemp.networkempname = txtnetworkempname.Text
                    Objnetworkemp.networkempcode = Txtnetworkempcode.Text
                    Objnetworkemp.telephone = txttelephone.Text
                    Objnetworkemp.cellnumber = txtcellnumber.Text
                    Objnetworkemp.emailid = Txtemail.Text
                    Objnetworkemp.statusid = ddlstatus.SelectedItem.Value.ToString
                    Objnetworkemp.Remarks = txtremarks.Text
                    Objnetworkemp.AddedBy = Session("UserId")
                    Objnetworkemp.ModifiedBy = Session("UserId")

                    If (rdbatm.Checked = True) Then
                        Objnetworkemp.LobType = "ATM"
                        Objnetworkemp.networkid = ddlnetwork.SelectedItem.Value
                    End If
                    If (rdbcit.Checked = True) Then
                        Objnetworkemp.LobType = "CIT"
                        Objnetworkemp.billtocustomerid = ddlnetwork.SelectedItem.Value
                    End If

                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dval = Objnetworkemp.Save()
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED

                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If

                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = Objnetworkemp.Edit()
                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                            'If VReturn = True Then
                            '    Server.Transfer("networkemp.aspx")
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
                        Objnetworkemp.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("networkemp.aspx")
                        End If
                    End If
                End If
            End Try

        End Sub
        Private Sub txtmodifiedby_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtmodifiedby.TextChanged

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
                btnclose.Attributes.Add("onclick", "cancelme('networkemp.aspx');")
            End If
        End Sub
        'Added on 27092022
        Private Sub rdbatm_CheckedChanged(sender As Object, e As EventArgs) Handles rdbatm.CheckedChanged
            Dim Objnetwork As New BASS.BrinksArya.BusinessLogicLayer.Network
            If rdbatm.Checked = True Then
                Objnetwork.OrderBy = " Order by networkname"
                ddlnetwork.DataSource = Objnetwork.Getnetwork(True)
                ddlnetwork.DataTextField = "networkname"
                ddlnetwork.DataValueField = "networkid"
                ddlnetwork.DataBind()
                Objnetwork.Dispose()
            End If
        End Sub

        Private Sub rdbcit_CheckedChanged(sender As Object, e As EventArgs) Handles rdbcit.CheckedChanged
            BindBillingCustomer()
        End Sub

        Public Sub BindBillingCustomer()
            Dim con As SqlConnection = New SqlConnection(ConfigurationManager.AppSettings("connectionString"))
            Dim cmd As SqlCommand = New SqlCommand("SP_GETCITBillingCustomer", con)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Connection = con
            Using sda As New SqlDataAdapter(cmd)
                Dim ds As New DataSet()
                sda.Fill(ds)
                ddlnetwork.DataSource = ds.Tables(0)
                ddlnetwork.DataTextField = "billtocustomer"
                ddlnetwork.DataValueField = "billtocustomerid"
                ddlnetwork.DataBind()
            End Using

            ddlnetwork.Items.Insert(0, New ListItem("--Select--", "0"))
        End Sub

    End Class

End Namespace

