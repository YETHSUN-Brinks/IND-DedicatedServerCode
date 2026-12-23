Imports System.Data.SqlClient
Imports System.Text
Imports BASS.GlobalValues

Partial Class management_cit_BILL_billcustemailid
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
        Master.Page.Title = " Email Information"
        btncancel.Attributes.Add("onclick", "cancelme('billcustemail.aspx');")


        Try

            ddlbillcust.Focus()

            Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
            If Not Page.IsPostBack Then
                Dim BassMst As MPBASSMain = Me.Master
                RetVal = BassMst.GetPermission("billcustdt.aspx")


                'If Editflg = "3" Then
                '    Str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                '    str1 = Str.Substring(3)
                'End If
                'RegisterCloseScript()
                'If RetVal > 0 Then
                '    If Editflg = 1 Or Editflg = 3 Then
                '        If (RetVal And 2) / 2 Then
                ' lbltitle.Text = "You are adding City Information"
                'txtmodifiedby.Text = Session("UserName")
                'lblmodifiedby.Text = "Added By"
                'lblmodifiedon.Text = "Added On"
                Call bindbillcust()
                ' 

                'Me.ddlbillcust.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")


                '    viewflag = True
                'Else
                '    viewflag = False
                'End If
                '        ElseIf Editflg = 2 Then
                'If (RetVal And 4) / 4 Then
                '    viewflag = True
                'Else
                '    viewflag = False
                'End If
                '        End If
                ''txtmodifiedon.Text = Now
                '    Else
                'viewflag = False
                'End If
            End If
        Catch er As Exception
            Call TrapError(er)
        Finally

            If (viewflag = False) Then Server.Transfer("../../../Blankpage.aspx")
        End Try
    End Sub
    Sub bindbillcust()

        Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.BiilToCust
        Me.ddlbillcust.DataSource = Objstate.GetCitCustomer(True)
        Me.ddlbillcust.DataBind()
        Objstate.Dispose()

    End Sub

   
    Function UpdateEmail() As String
        Dim dgItem As DataGridItem
        Dim check As CheckBox

        Dim ChkdItems As String = ""
        Dim SortField As String = ""
        Dim ChkBxIndex As String = ""
        Dim BxChkd As Boolean = False
        Dim toemailid, ccemailid As TextBox
        Dim em As New BASS.BrinksArya.BusinessLogicLayer.email


        ' CheckedItems = New ArrayList

        For Each dgItem In dgatm.Items
            ChkBxIndex = dgatm.DataKeys(dgItem.ItemIndex)
            toemailid = dgItem.FindControl("txttoemailid")
            ccemailid = dgItem.FindControl("txtccemailid")
            check = dgItem.FindControl("cbcity")
            If check.Checked Then
                If toemailid.Text.Trim <> "" Then

                    em.billtocustomerid = ddlbillcust.SelectedItem.Value
                    em.toemailid = toemailid.Text
                    em.ccemailid = ccemailid.Text
                    em.cityid = ChkBxIndex
                    em.addedby = Session("UserId")
                    em.Save()
                    label1.Text = "EmailID is updated successfully"
                Else
                    label1.Text = "Enter EmailID in textbox"
                End If
            Else

            End If
        Next

    End Function

    'Sub bindservicecust(ByVal billtocustomerid As Integer)

    '    Dim objsrcust As New BASS.BrinksArya.BusinessLogicLayer.Customer
    '    objsrcust.WhereClause = "where customerid not in(select servicecustomerid from v_billtocustomerdetail where billtocustomerid=" & billtocustomerid & ")"
    '    Me.chksrcust.DataSource = objsrcust.GetCustomer(False)
    '    Me.chksrcust.DataBind()

    '    Me.countsrcudt.Value = Me.chksrcust.Items.Count
    '    If Me.chksrcust.Items.Count > 0 Then
    '        Me.chkbillall.Visible = True
    '    Else
    '        Me.chkbillall.Visible = False
    '    End If
    '    objsrcust.Dispose()

    'End Sub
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

    Private Overloads Sub BindCity()
        Dim ObjCell As New BASS.BrinksArya.BusinessLogicLayer.City
        Try
            'ObjCell.WhereClause = lblsearch.Text

            Dim str As String = "SELECT cityid,stateid,cityname,citycode,statename,remarks FROM v_city where  cityid not in (select cityid  from T_BillToCustEmail where billtocustomerid= " & Me.ddlbillcust.SelectedItem.Value & ")"

            Dim GetVeh As ArrayList = ObjCell.GetcityForBillToCust(str)

            dgatm.DataSource = GetVeh
            dgatm.DataBind()
            ' Get and Sets the record count and page defenition
            'Call PagePosition.PageInfo(dgatm.PageCount, dgatm.CurrentPageIndex, GetVeh.Count)
        Catch ex As Exception
            Call TrapError(ex)
        Finally
            ObjCell.Dispose()
        End Try
    End Sub 'BindCellul

    Private Sub dgatm_PageIndexChanged(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridPageChangedEventArgs) Handles dgatm.PageIndexChanged
        dgatm.CurrentPageIndex = e.NewPageIndex
        Call BindCity()
    End Sub
    'Sub RegisterCloseScript()
    '    If Request.QueryString("flg") = 3 Then

    '        btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
    '    Else
    '        btnclose.Attributes.Add("onclick", "cancelme('billcustdt.aspx');")
    '    End If
    'End Sub

    'Private Sub SubmitValue(ByVal VReturn As Boolean)
    '    Dim Objbilldt As New BrinksArya.BusinessLogicLayer.BillToCustDt
    '    Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

    '    Try
    '        If Page.IsValid = True Then
    '            'Objcit.billtocustomerid = Request.QueryString("id")
    '            Objbilldt.billtocustomerid = Me.ddlbillcust.SelectedValue
    '            Objbilldt.servicecustomerids = objcommon.GetControlValue(chksrcust)
    '            Objbilldt.addedby = Session("UserId")
    '            lblmessage.Text = ""
    '            If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
    '                dVal = Objbilldt.Save()
    '                If dVal >= 0 Then
    '                    Call bindservicecust(Me.ddlbillcust.SelectedValue)
    '                    lblmessage.Text = REC_ADDED
    '                ElseIf dVal = -1 Then
    '                    lblmessage.Text = REC_EXISTS
    '                Else
    '                    lblmessage.Text = CONTACT_ADMIN
    '                End If
    '            End If
    '        End If
    '    Catch ex As Exception
    '        Call TrapError(ex)
    '    Finally
    '        If dVal >= 0 Then
    '            If VReturn = True Then
    '                Objbilldt.Dispose()
    '                If Request.QueryString("flg") = 3 Then
    '                    Server.Transfer(str1)
    '                Else
    '                    Server.Transfer("billcustdt.aspx")
    '                End If
    '            End If
    '        End If
    '    End Try

    'End Sub

    'Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
    '    Call SubmitValue(False)
    'End Sub

    'Private Sub lbSave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
    '    Call SubmitValue(True)
    'End Sub

    'Private Sub ddlbillcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbillcust.SelectedIndexChanged
    '    Call bindservicecust(Me.ddlbillcust.SelectedValue)
    'End Sub


    Protected Sub btnupdate_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnupdate.ServerClick 
        UpdateEmail()
    End Sub

    Protected Sub ddlbillcust_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbillcust.SelectedIndexChanged
        Call BindCity()
    End Sub

End Class
