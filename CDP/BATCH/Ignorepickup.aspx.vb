Imports System.Text
Imports System.Data
Imports System.Data.SqlClient
Namespace BASS
    Public Class IgnorePickup
        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean
        Public dval As Integer


        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim RetValue As Integer
            Master.Page.Title = "CDP Ignore Pickup"

            Try
                If Not Page.IsPostBack Then
                    'bastopid.CpdId = ""
                    ' Me.bastopid.IsEdit = "0"
                    Dim BassMst As MPBASSMain = Me.Master 'BassMst is variable of type Master Page  '
                    RetValue = BassMst.GetPermission("StopEntry.aspx") 'This function returns value based on rights assigned to that Page'
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else
                        If (RetValue And 1) / 1 Then 'check whether user has permission to view this page or not '
                            GetValues()

                        Else
                            ViewFlag = True
                        End If
                    End If
                End If
            Catch er As Exception
                Call TrapError(er)
            Finally
                If ViewFlag Then Server.Transfer("../Blankpage.aspx") 'if user don't have rights to view this page it redirects to  BlankPage'
            End Try
        End Sub
        Public Sub GetValues()
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            lblrundate.Text = Request.QueryString("date")
            lblstopname.Text = Request.QueryString("name")
            txtmodifiedby.Text = Session("UserName")
            txtmodifiedon.Text = objcommon.getBritishFormatDate(Now.Date)

        End Sub
        Private Overloads Sub TrapError(ByVal ex As System.Exception)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Private Overloads Sub TrapError(ByVal ex As String)
            Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
            Session("Message") = traperror.TrapError(ex)
            Server.Transfer(ERROR_PAGE)
            traperror.Dispose()
        End Sub
        Protected Sub lbsubmit_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbsubmit.ServerClick
            SubmitValue(False)
        End Sub

        Protected Sub lbSave_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbSave.ServerClick
            SubmitValue(True)

        End Sub
        Sub SubmitValue(ByVal VReturn As Boolean)

            Dim Objstop As New BrinksArya.BusinessLogicLayer.Batch
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common

            Try
                If Page.IsValid = True Then



                    Objstop.cdpid = Trim(Request.QueryString("cdpid"))
                    Objstop.Remarks = txtremarks.Text
                    Objstop.AddedBy = Session("UserId")
                    Objstop.ModifiedBy = Session("UserId")

                    dval = Objstop.Ignore
                    If dval >= 0 Then
                        lblmessage.Text = REC_ADDED

                    ElseIf dval = -1 Then
                        lblmessage.Text = REC_EXISTS
                    Else
                        lblmessage.Text = CONTACT_ADMIN
                    End If

                End If
             
            Catch ex As Exception
                Call TrapError(ex)
            Finally
                If dval >= 0 Then

                    Dim obj As New BrinksArya.BusinessLogicLayer.Common
                    If VReturn = True Then
                        If Request.QueryString("flg") = 3 Then
                            Server.Transfer(str1)
                        Else
                            Server.Transfer("atmHandedover.aspx")
                        End If
                    End If
                End If
            End Try
        End Sub
    End Class

End Namespace
