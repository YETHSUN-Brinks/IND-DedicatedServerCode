Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS


Namespace BASS


    Public Class editservicelock
        Inherits System.Web.UI.Page
        Dim dval As Integer

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub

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
        Private ViewFlag As Boolean
        Protected WithEvents lblsearch As New Label
        Private Image_Name As String = Nothing
        Protected WithEvents rvddlcity As System.Web.UI.WebControls.RangeValidator

        Private designerPlaceholderDeclaration As System.Object
        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Public Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            Try
                ddlinterface.Focus()
                Master.Page.Title = "Edit Service Lock"
                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    ' Adding new record
                    BindInterface()
                    BindServiceGroup(False)
                    BindServiceSubGroup(False)
                    If Request.QueryString("flg") = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegistercloseScript()
                    If Editflg = "1" Or Editflg = "3" Then

                        lbltitle.Text = "You are selecting service to interface for opening lock"

                        txtmodifiedby.Text = Session("UserName")
                        txtmodifiedon.Text = CREATED_DATETIME
                        ' BindService()

                        'Mdifying existing record
                    ElseIf Editflg = "2" Then
                        BindInterface()
                        BindServiceGroup(False)
                        BindServiceSubGroup(False)

                        'BindService()
                        lbltitle.Text = "You are modifying Branch Holiday Information"
                        txtmodifiedby.Text = Session("UserName")
                        txtmodifiedon.Text = CREATED_DATETIME

                        Call GetValues()
                    End If
                    txtmodifiedon.Text = Now
                End If
            Catch er As Exception
                Call TrapError(er)
            End Try

        End Sub
        Sub RegistercloseScript()
            If Request.QueryString("flg") = 3 Then
                'str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                'str1 = str.Substring(3)
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('servicelock.aspx');")
            End If
        End Sub

        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.Customer
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.CustomerCollection
            obj.WhereClause = " where customerid = " & Request.QueryString("id")
            itm = obj.GetCustomer()

            Me.txtremarks.Text = itm(0).remarks
            obj.Dispose()
            itm = Nothing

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
        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(cblservice, False)

        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(cblservice, True)
        End Sub
        Sub SubmitValue(ByVal lstbox As CheckBoxList, ByVal VReturn As Boolean)
            Dim item As ListItem

            Try
                If Page.IsValid = True Then
                    For Each item In lstbox.Items
                        If item.Selected = True Then
                            Dim obj As New BrinksArya.BusinessLogicLayer.servicelock
                            obj.interfaceid = ddlinterface.SelectedItem.Value.ToString
                            obj.servicetypeid = item.Value()
                            obj.remarks = txtremarks.Text
                            obj.AddedBy = Session("UserId")
                            If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                                dval = obj.Save
                                If dval >= 0 Then
                                    lblmessage.Text = REC_ADDED
                                ElseIf dval = -1 Then
                                    lblmessage.Text = REC_EXISTS
                                Else
                                    lblmessage.Text = CONTACT_ADMIN
                                End If

                            End If

                        End If
                    Next
                End If
                    Catch ex As Exception
                Call TrapError(ex)
            Finally
                If VReturn = True Then
                    If Request.QueryString("flg") = 3 Then
                        Server.Transfer(str1)
                    Else
                        Server.Transfer("servicelock.aspx")
                    End If
                End If
            End Try

        End Sub
        Public Sub BindInterface()

            Dim Objbranch As New BASS.BrinksArya.BusinessLogicLayer.servicelock
            ' Objbranch.WhereClause = session("BRANCH_IDS")
            ddlinterface.DataSource = Objbranch.GetDistServiceLock(True)
            ddlinterface.DataBind()
            ddlinterface.Attributes.Add("onblur", "clear_value()")
            ddlinterface.Attributes.Add("onkeydown", "return divert_entry()")

            Objbranch.Dispose()

        End Sub

        Public Sub BindService()

            Dim Obj As New BASS.BrinksArya.BusinessLogicLayer.servicetype
            If Editflg = "1" Then
                Obj.WhereClause = " where servicetypeid not in (select servicetypeid from t_servicelock where interfaceid=" & ddlinterface.SelectedItem.Value & " )"

            End If
            cblservice.DataSource = Obj.Getservicetype(False)
            cblservice.DataBind()
            Obj.Dispose()

        End Sub

        Private Sub ddlinterface_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlinterface.SelectedIndexChanged
            cblservice.Items.Clear()
            If ddlinterface.SelectedValue <> 0 Then
                'BindService()
                BindServiceGroup(True)


            End If
        End Sub
        Protected Overrides Sub OnLoad(ByVal e As System.EventArgs)
            MyBase.OnLoad(e) ' call the base class method
            ddlinterface.Attributes.Add("onkeypress", "return " + functionName + "(this," + caseSensitiveKeySort.ToString().ToLower() + ")")
        End Sub 'OnLoad

        Private Sub BindServiceGroup(ByVal whereclause As String)
            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.ServiceGroup
            Objstate.WhereClause = whereclause
            Objstate.OrderBy = " order by servicegroup"
            ddlservicegrp.DataSource = Objstate.GetServiceGroup(True)
            ddlservicegrp.DataBind()
            Objstate.Dispose()
        End Sub
      
        Private Sub BindServiceSubGroup(ByVal whereclause As String)
            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.ServiceSubGroup
            Objstate.WhereClause = whereclause
            Objstate.OrderBy = " order by servicesubgroup"
            ddlservicesubgrp.DataSource = Objstate.Getservicesubgroup(True)
            ddlservicesubgrp.DataBind()
            Objstate.Dispose()
        End Sub


        Protected Sub ddlservicegrp_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlservicegrp.SelectedIndexChanged
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim bids As String
            Dim servicegroupid As String
            bids = objcommon.GetControlValue(ddlinterface)
            servicegroupid = objcommon.GetControlValue(ddlservicegrp)
            Dim whereclause As String = " where servicegroupid in (" & IIf(servicegroupid = "", 0, servicegroupid) & ") "
            BindServiceSubGroup(whereclause)
            objcommon.Dispose()
        End Sub

        Protected Sub ddlservicesubgrp_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlservicesubgrp.SelectedIndexChanged
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim bids As String
            Dim servicegroupid As String
            Dim servicesubgroupid As String
            bids = objcommon.GetControlValue(ddlinterface)
            servicesubgroupid = objcommon.GetControlValue(ddlservicesubgrp)
            servicegroupid = objcommon.GetControlValue(ddlservicegrp)
            Dim whereclause As String = " where servicegroupid in (" & IIf(servicegroupid = "", 0, servicegroupid) & ") and   servicesubgroupid in (" & IIf(servicesubgroupid = "", 0, servicesubgroupid) & ") "
            BindServiceType(whereclause)
            objcommon.Dispose()
        End Sub

        Private Sub BindServiceType(ByVal whereclause As String)
            Dim Objstate As New BASS.BrinksArya.BusinessLogicLayer.servicetype
            Objstate.WhereClause = whereclause
            Objstate.OrderBy = " order by servicetype"
            cblservice.DataSource = Objstate.Getservicetype(False)
            cblservice.DataBind()
            Objstate.Dispose()
        End Sub
    End Class

End Namespace
