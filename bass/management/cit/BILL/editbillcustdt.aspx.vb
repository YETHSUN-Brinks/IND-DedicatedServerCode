Imports System.Data.SqlClient
Imports System.Text


Namespace BASS

    Public Class editbillcustdt
        Inherits System.Web.UI.Page
        Private Editflg As String
        Private viewflag As Boolean = True
        Private dVal As Integer
#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub


        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetVal As Integer
            Master.Page.Title = " Edit Service Customer Allocation"

            Try
                ddlbillcust.Focus()

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetVal = BassMst.GetPermission("billcustdt.aspx")


                    If Editflg = "3" Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    If RetVal > 0 Then
                        If Editflg = 1 Or Editflg = 3 Then
                            If (RetVal And 2) / 2 Then
                                ' lbltitle.Text = "You are adding City Information"
                                txtmodifiedby.Text = Session("UserName")
                                lblmodifiedby.Text = "Added By"
                                lblmodifiedon.Text = "Added On"
                                Call bindbillcust()
                                Call bindservicecust(-1)
                                'Me.ddlbillcust.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
                                Me.lbSave.Attributes.Add("onclick", "return Validall();")
                                Me.lbsubmit.Attributes.Add("onclick", "return Validall();")

                                viewflag = True
                            Else
                                viewflag = False
                            End If
                        ElseIf Editflg = 2 Then
                            If (RetVal And 4) / 4 Then
                                viewflag = True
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
        Sub bindbillcust()

            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
            Objstate.OrderBy = " Order by billtocustomer"
            Me.ddlbillcust.DataSource = Objstate.GetCitCustomer(True)
            Me.ddlbillcust.DataBind()
            Objstate.Dispose()
           
        End Sub
        Sub bindservicecust(ByVal billtocustomerid As Integer)

            Dim objsrcust As New BASS.BrinksArya.BusinessLogicLayer.Customer
            objsrcust.OrderBy = " Order by customername"
            objsrcust.WhereClause = "where customerid not in(select servicecustomerid from v_billtocustomerdetail where billtocustomerid=" & billtocustomerid & ")"
            Me.chksrcust.DataSource = objsrcust.GetCustomer(False)
            Me.chksrcust.DataBind()

            Me.countsrcudt.Value = Me.chksrcust.Items.Count
            If Me.chksrcust.Items.Count > 0 Then
                Me.chkbillall.Visible = True
            Else
                Me.chkbillall.Visible = False
            End If
            objsrcust.Dispose()
           
        End Sub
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
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then

                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('billcustdt.aspx');")
            End If
        End Sub

        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim Objbilldt As New BrinksArya.BusinessLogicLayer.BillToCustDt
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                If Page.IsValid = True Then
                    'Objcit.billtocustomerid = Request.QueryString("id")
                    Objbilldt.billtocustomerid = Me.ddlbillcust.SelectedValue
                    Objbilldt.servicecustomerids = objcommon.GetControlValue(chksrcust)
                    Objbilldt.addedby = Session("UserId")
                    lblmessage.Text = ""
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dVal = Objbilldt.Save()
                        If dVal >= 0 Then
                            Call bindservicecust(Me.ddlbillcust.SelectedValue)
                            lblmessage.Text = REC_ADDED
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
                        Objbilldt.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("billcustdt.aspx")
                        End If
                    End If
                End If
            End Try

        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            Call SubmitValue(False)
        End Sub

        Private Sub lbSave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            Call SubmitValue(True)
        End Sub

        Private Sub ddlbillcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbillcust.SelectedIndexChanged
            Call bindservicecust(Me.ddlbillcust.SelectedValue)
        End Sub
    End Class

End Namespace
