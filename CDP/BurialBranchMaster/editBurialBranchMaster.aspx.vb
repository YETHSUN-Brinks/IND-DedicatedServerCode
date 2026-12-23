Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS


Namespace BASS

    Public Class editBurialBranchMaster
        Inherits System.Web.UI.Page
        Dim dval As Integer

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub

        Private Image As String
        Private Editflg As String
        Protected WithEvents PagePosition As pagecount
        Protected WithEvents ibsearch As ImageButton
        Private ViewFlag As Boolean
        Protected WithEvents lblsearch As New Label
        Private Image_Name As String = Nothing

        Private designerPlaceholderDeclaration As System.Object
        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Public Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

            Dim RetValue As Integer
            'Put user code to initialize the page here
            Try

                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    'ddlbranch.Focus()
                    Master.Page.Title = " Edit Burial Branch Master"
                    ' Adding new record
                    If Not Page.IsPostBack Then
                        Dim BassMst As MPBASSMain = Me.Master
                        RetValue = BassMst.GetPermission("BurialBranchMaster.aspx")

                        If RetValue > 0 Then
                            ViewFlag = True

                            BindState()
                            BindBurialBank()

                            If Request.QueryString("flg") = 3 Then
                                str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                                str1 = str.Substring(3)
                            End If
                            RegistercloseScript()

                            If Editflg = "1" Or Editflg = "3" Then
                                If (RetValue And 2) / 2 Then
                                    lbltitle.Text = "You are adding Burial Branch Master Information"
                                    ViewFlag = True
                                Else
                                    ViewFlag = False
                                End If

                                'Mdifying existing record
                            ElseIf Editflg = "2" Then

                                BindFields()

                                If (RetValue And 4) / 4 Then
                                    lbltitle.Text = "You are modifying Burial Branch Master Information"
                                    ViewFlag = True
                                Else
                                    ViewFlag = False
                                End If

                            End If

                            'txtmodifiedon.Text = Now
                            txtmodifiedby.Text = Session("UserName")
                            txtmodifiedon.Text = Now
                        End If

                    End If
                Else
                    ViewFlag = True

                End If

            Catch er As Exception
                Throw New Exception(er.Message)
            Finally

                If ViewFlag = False Then Server.Transfer("../Blankpage.aspx")
            End Try

        End Sub
        Sub RegistercloseScript()
            If Request.QueryString("flg") = 3 Then
                'str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                'str1 = str.Substring(3)
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('BurialBranchMaster.aspx');")
            End If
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
            SubmitValue(False)

        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub
        Sub SubmitValue(ByVal VReturn As Boolean)

            Dim ObjBurialBankBranchMaster As New BrinksArya.BusinessLogicLayer.BurialBankBranchMaster
            Try
                If Page.IsValid = True Then

                    Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))

                    Dim burialBankBranchID As String = IIf(String.IsNullOrEmpty(Request.QueryString("burialBankBranchID")), "0", Request.QueryString("burialBankBranchID"))

                    ObjBurialBankBranchMaster.stateID = ddlState.SelectedItem.Value.ToString
                    ObjBurialBankBranchMaster.burialBankID = ddlBankName.SelectedValue
                    ObjBurialBankBranchMaster.burialBankBranchID = burialBankBranchID
                    ObjBurialBankBranchMaster.Location = txtLocation.Text
                    ObjBurialBankBranchMaster.SOL_ID = txtSolID.Text
                    ObjBurialBankBranchMaster.RTGS_Code = txtRTGSCode.Text
                    ObjBurialBankBranchMaster.Address1 = txtAddress1.Text
                    ObjBurialBankBranchMaster.Address2 = txtAddress2.Text
                    ObjBurialBankBranchMaster.Address3 = txtAddress3.Text
                    ObjBurialBankBranchMaster.ServiceBranch = ""
                    ObjBurialBankBranchMaster.ProductBifurcation = txtProductBifurcation.Text
                    ObjBurialBankBranchMaster.MICR_Non_MICR = txtMICRNonMICR.Text
                    ObjBurialBankBranchMaster.teleohoneno = txttelephoneno.Text
                    ObjBurialBankBranchMaster.faxno = txtfaxno.Text

                    ObjBurialBankBranchMaster.addedby = Session("userid")

                    If Editflg = "1" Then
                        dval = ObjBurialBankBranchMaster.InsertBurialBankBranch()
                    ElseIf Editflg = "2" Then
                        dval = ObjBurialBankBranchMaster.UpdateBurialBankBranch()
                    End If

                    If dval >= 0 Then
                        lblmessage.Text = REC_ADDED
                    ElseIf dval = -2 Then
                        lblmessage.ForeColor = Color.Red
                        lblmessage.Font.Size = FontSize.Large
                        lblmessage.Font.Bold = True
                        lblmessage.Text = "This SOL ID already exist for selected bank. Please enter other SOL ID and try again."
                    ElseIf dval < 0 Then
                        lblmessage.Text = CONTACT_ADMIN
                    Else
                        lblmessage.Text = REC_EXISTS
                    End If


                End If

            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dval >= 0 Then
                    If VReturn = True Then
                        Server.Transfer("BurialBranchMaster.aspx")
                    End If
                End If
            End Try
        End Sub
       

        Public Sub BindState()

            Dim ObjBurialBankBranchMaster As New BASS.BrinksArya.BusinessLogicLayer.BurialBankBranchMaster
            ddlState.DataSource = ObjBurialBankBranchMaster.GetAllStates()
            ddlState.DataValueField = "Stateid"
            ddlState.DataTextField = "Statename"
            ddlState.DataBind()

            ddlState.Items.Insert(0, New ListItem("--select--", "0"))

        End Sub

        Private Sub BindBurialBank()

            Dim objBurialBankBranchMaster As New BrinksArya.BusinessLogicLayer.BurialBankBranchMaster

            ddlBankName.DataSource = objBurialBankBranchMaster.GetBurialBank.Tables(0)
            ddlBankName.DataTextField = "bankname"
            ddlBankName.DataValueField = "burialbankid"
            ddlBankName.DataBind()

            ddlBankName.Items.Insert(0, New ListItem("--select--", "0"))

        End Sub

        Private Sub BindFields()
            Dim objBurialBankBranchMaster As New BrinksArya.BusinessLogicLayer.BurialBankBranchMaster

            objBurialBankBranchMaster.burialBankBranchID = IIf(String.IsNullOrEmpty(Request.QueryString("burialBankBranchID")), 0, Convert.ToInt32(Request.QueryString("burialBankBranchID")))
            Dim dt As DataTable = objBurialBankBranchMaster.GetBurialBankBranchMaster.Tables(0)


            If dt.Rows.Count > 0 Then

                With dt.Rows(0)
                    ddlState.SelectedValue = .Item("StateID").ToString()
                    ddlBankName.SelectedValue = .Item("BurialBankID").ToString()
                    txtLocation.Text = .Item("Location").ToString()
                    txtSolID.Text = .Item("solid").ToString()
                    txtRTGSCode.Text = .Item("RTGS_Code").ToString()
                    txtAddress1.Text = .Item("address1").ToString()
                    txtAddress2.Text = .Item("address2").ToString()
                    txtAddress3.Text = .Item("address3").ToString()
                    txtProductBifurcation.Text = .Item("product_bifuraction").ToString()
                    txtMICRNonMICR.Text = .Item("MICR_Non_MICR").ToString()
                    txttelephoneno.Text = .Item("teleohoneno").ToString()
                    txtfaxno.Text = .Item("faxno").ToString()
                End With

            End If
        End Sub


    End Class

End Namespace
