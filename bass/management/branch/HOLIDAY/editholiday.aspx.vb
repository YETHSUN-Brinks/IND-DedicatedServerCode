Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports BASS.BrinksArya
Imports BASS.BrinksArya.BusinessLogicLayer
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Imports BASS


Namespace BASS


    Public Class editholiday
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
        Private ViewFlag As Boolean = True
        Protected WithEvents lblsearch As New Label
        Private Image_Name As String = Nothing

        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim RetValue As Integer
            Master.Page.Title = "Edit Holiday"
            Try
                txtholiday.Focus()


                Editflg = IIf(Request.QueryString("flg") Is Nothing, "", Request.QueryString("flg"))
                If Not Page.IsPostBack Then
                    Dim BassMst As MPBASSMain = Me.Master
                    RetValue = BassMst.GetPermission("Holiday.aspx")

                    ' Adding new record

                    If RetValue > 0 Then
                        txtremarks.Attributes.Add("onKeyUp", "textareaValidation(' " & txtremarks.ClientID & "',250);")
                        If Editflg = "1" Or Editflg = "3" Then
                            If (RetValue And 2) / 2 Then
                                lbltitle.Text = "You are adding Holiday Information"
                            Else
                                ViewFlag = False
                            End If
                            'Mdifying existing record
                        ElseIf Editflg = "2" Then
                            If (RetValue And 4) / 4 Then
                                lbltitle.Text = "You are modifying Holiday Information"
                                lblmodifiedby.Text = MODIFIEDBY
                                lblmodifiedon.Text = "Modified On"
                                Call GetValues()
                            Else
                                ViewFlag = False
                            End If
                        End If
                    Else
                        ViewFlag = False
                    End If
                    txtmodifiedby.Text = Session("UserName")
                    txtmodifiedon.Text = CREATED_DATETIME
                    If Editflg = 3 Then
                        str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                        str1 = str.Substring(3)
                    End If
                    RegisterCloseScript()
                    txtmodifiedon.Text = Now
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally

                If ViewFlag = False Then Server.Transfer("../../../Blankpage.aspx")
            End Try
        End Sub
        Sub RegisterCloseScript()
            If Request.QueryString("flg") = 3 Then
                'str = Mid(Page.Request.RawUrl.ToString, InStr(Page.Request.RawUrl.ToString, "su="), Len(Page.Request.RawUrl.ToString))
                'str1 = str.Substring(3)
                btnclose.Attributes.Add("onclick", "cancelme('" & str1 & "');")
            Else
                btnclose.Attributes.Add("onclick", "cancelme('holiday.aspx');")
            End If
        End Sub
        Private Sub GetValues()
            Dim obj As New BrinksArya.BusinessLogicLayer.Holiday
            Dim objcomm As New BrinksArya.BusinessLogicLayer.Common
            Dim itm As New BrinksArya.BusinessLogicLayer.Collections.HolidayColloection
            obj.WhereClause = " where holidayid = " & Request.QueryString("id")
            itm = obj.GetHoliday
            Me.txtholiday.Text = itm(0).holiday
            Me.txtholidaydate.Text = objcomm.getBritishFormatDate(itm(0).hdate)
            txtremarks.Text = itm(0).remarks
            obj.Dispose()
            objcomm.Dispose()
            itm = Nothing
        End Sub

        Private Sub lbsubmit_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub
        Private Sub lbsave_ServerClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)
        End Sub
        Private Sub SubmitValue(ByVal VReturn As Boolean)
            Dim Obj As New BrinksArya.BusinessLogicLayer.Holiday
            Dim objcomm As New BrinksArya.BusinessLogicLayer.Common
            Dim dval As Integer
            Try
                If Page.IsValid = True Then
                    Obj.holidayid = Request.QueryString("id")
                    Obj.holiday = txtholiday.Text
                    Obj.hdate = objcomm.GetUSFormatDate(txtholidaydate.Text)
                    Obj.remarks = txtremarks.Text
                    Obj.AddedBy = Session("UserId")
                    Obj.ModifiedBy = Session("UserId")
                    If Request.QueryString("flg") = 1 Or Request.QueryString("flg") = 3 Then
                        dval = Obj.Save()
                        If dval >= 0 Then
                            lblmessage.Text = REC_ADDED
                           
                        ElseIf dval = -1 Then
                            lblmessage.Text = REC_EXISTS
                        Else
                            lblmessage.Text = CONTACT_ADMIN
                        End If
                    ElseIf Request.QueryString("flg") = 2 Then
                        dval = Obj.Edit()
                        If dval >= 0 Then
                            lblmessage.Text = REC_MODIDIED
                            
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
                        objcomm.Dispose()
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("holiday.aspx")
                        End If
                    End If
                End If
            end try


        End Sub


        Private Sub txtcellno_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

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

    End Class

End Namespace
