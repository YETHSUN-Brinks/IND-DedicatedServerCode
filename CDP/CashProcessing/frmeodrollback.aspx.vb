Imports System
Imports System.Text
Imports System.Collections
Imports System.Web.UI.WebControls
Imports System.Data.SqlClient

Namespace BASS
    Partial Class frmeodrollback
        Inherits System.Web.UI.Page
        Private Image As String
        Private Image_Name As String = Nothing
        Private ViewFlag As Boolean
        Private billcustid As String
        Private custid As String
        Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim objcommon As New BrinksArya.BusinessLogicLayer.Common
            Dim RetValue As Integer

            Try

                If Not Page.IsPostBack Then

                    Call RegistercloseScript()
                    'bastopid.CpdId = ""
                    ' Me.bastopid.IsEdit = "0"
                    Dim BassMst As MPBASSMain = Me.Master 'BassMst is variable of type Master Page  '
                    RetValue = BassMst.GetPermission("FRMLFixList.aspx") 'This function returns value based on rights assigned to that Page'
                    If RetValue <= 0 Then
                        ViewFlag = True
                    Else

                        If (RetValue And 1) / 1 Then 'check whether user has permission to view this page or not '



                        If Request.QueryString("flg") = "2" Then
                                Master.Page.Title = "Rollback EOD"
                                Me.lbltitle.Text = "Your are rollbacking EOD."
                                BindEODData()
                            End If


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

        Private Sub GetValue()

            'Dim obj As New BrinksArya.BusinessLogicLayer.FixVariableRule
            'Dim ds As New DataSet
            'obj.billtocustomerid = Request.QueryString("billcustid")
            'obj.customerid = Request.QueryString("custid")
            'obj.stopid = Request.QueryString("stopid")



            'ds = obj.GetRuleDetail()

            'For Each dr As DataRow In ds.Tables(0).Rows
            '    If dr.Item("chargetype") = "Fix" Then
            '        Me.txtFrmAmt.Text = dr.Item("fromamount")
            '        Me.txtToAmt.Text = dr.Item("toamount")
            '        Me.txtCharges.Text = dr.Item("charges")
            '    ElseIf dr.Item("chargetype") = "Variable" Then
            '        If dr.Item("srno") = 1 Then
            '            Me.chkVar1.Checked = True
            '            Me.txtVarfrm1.Text = dr.Item("fromamount")
            '            Me.txtVarTo1.Text = dr.Item("toamount")
            '            Me.txtVarCh1.Text = dr.Item("charges")
            '            Me.txtVarfrm1.Enabled = True
            '            Me.txtVarTo1.Enabled = True
            '            Me.txtVarCh1.Enabled = True

            '        ElseIf dr.Item("srno") = 2 Then
            '            Me.chkVar2.Checked = True
            '            Me.txtVarfrm2.Text = dr.Item("fromamount")
            '            Me.txtVarTo2.Text = dr.Item("toamount")
            '            Me.txtVarCh2.Text = dr.Item("charges")
            '            Me.txtVarfrm2.Enabled = True
            '            Me.txtVarTo2.Enabled = True
            '            Me.txtVarCh2.Enabled = True
            '        ElseIf dr.Item("srno") = 3 Then
            '            Me.chkVar3.Checked = True
            '            Me.txtVarfrm3.Text = dr.Item("fromamount")
            '            Me.txtVarTo3.Text = dr.Item("toamount")
            '            Me.txtVarCh3.Text = dr.Item("charges")
            '            Me.txtVarfrm3.Enabled = True
            '            Me.txtVarTo3.Enabled = True
            '            Me.txtVarCh3.Enabled = True
            '        ElseIf dr.Item("srno") = 4 Then
            '            Me.chkVar4.Checked = True
            '            Me.txtVarfrm4.Text = dr.Item("fromamount")
            '            Me.txtVarTo4.Text = dr.Item("toamount")
            '            Me.txtVarCh4.Text = dr.Item("charges")
            '            Me.txtVarfrm4.Enabled = True
            '            Me.txtVarTo4.Enabled = True
            '            Me.txtVarCh4.Enabled = True
            '        ElseIf dr.Item("srno") = 5 Then
            '            Me.chkVar5.Checked = True
            '            Me.txtVarfrm5.Text = dr.Item("fromamount")
            '            Me.txtVarTo5.Text = dr.Item("toamount")
            '            Me.txtVarCh5.Text = dr.Item("charges")
            '            Me.txtVarfrm5.Enabled = True
            '            Me.txtVarTo5.Enabled = True
            '            Me.txtVarCh5.Enabled = True
            '        End If
            '    ElseIf dr.Item("chargetype") = "Merging" Then
            '        Me.chkmergingcharges.Checked = True
            '        Me.txtmergingcharges.Enabled = True
            '        Me.txtmergingcharges.Text = dr.Item("charges")
            '    ElseIf dr.Item("chargetype") = "Counting" Then
            '        Me.chkcountingcharges.Checked = True
            '        Me.txtcountingcharges.Enabled = True
            '        Me.txtcountingcharges.Text = dr.Item("charges")
            '    ElseIf dr.Item("chargetype") = "BCL Fixed" Or dr.Item("chargetype") = "BCL Percentages" Then
            '        Me.chkBclCharges.Checked = True
            '        Me.txtKM.Text = dr.Item("fromamount")
            '        Me.ddlBCLChargeType.Enabled = True
            '        Me.ddlBCLChargeType.ClearSelection()
            '        Me.ddlBCLChargeType.Items.FindByText(dr.Item("chargetype").ToString().Substring(4)).Selected = True
            '        Me.txtBClCharges.Text = dr.Item("charges")
            '        Me.txtKM.Enabled = True
            '        Me.txtBClCharges.Enabled = True
            '    ElseIf dr.Item("chargetype") = "KM" Then
            '        Me.chkKmCharges.Checked = True
            '        Me.txtKmCharges.Text = dr.Item("charges")
            '        If (dr.Item("fromamount") = 1) Then
            '            Me.rdSingle.Checked = True
            '        ElseIf (dr.Item("fromamount") = 2) Then
            '            Me.rdRound.Checked = True
            '        End If
            '        Me.txtKmCharges.Enabled = True
            '    ElseIf dr.Item("chargetype") = "SPECIAL Fixed" Or dr.Item("chargetype") = "SPECIAL Percentages" Then
            '        Me.chkSpecialCharges.Checked = True
            '        Me.txtSpecialCharges.Text = dr.Item("charges")
            '        Me.ddlSPCharge.Enabled = True
            '        Me.ddlSPCharge.ClearSelection()
            '        Me.ddlSPCharge.Items.FindByText(dr.Item("chargetype").ToString().Substring(8)).Selected = True
            '        Me.txtSpecialCharges.Enabled = True
            '    End If
            'Next

            ''Call BindStops(-1, -1, -1, "ADD")

            'obj.Dispose()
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
        Sub SaveRecord()

            Dim sqlParams(4) As SqlParameter
            'Dim myparam As SqlParameter = sqlParams.Parameters.Add("@Mparam", SqlDbType.Structured)
            'myparam = _table
            Dim RetValue As Integer
            sqlParams(0) = New SqlParameter("@eodid", Me.hdneodid.Value)
            sqlParams(1) = New SqlParameter("@timeinterval", Me.txteodrollbacktimeinterval.Text)
            sqlParams(2) = New SqlParameter("@remarks", Me.txtremarks.Text)
            sqlParams(3) = New SqlParameter("@rollbackby", Session("userid"))
            sqlParams(4) = New SqlParameter("@RetValue", SqlDbType.Int, Nothing, ParameterDirection.ReturnValue, False, Nothing, Nothing, Nothing, DataRowVersion.Default, Nothing)
            BAIPL.DataAccessLayer.SqlHelper.ExecuteScalar(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "uspInsertEodRollbackData_Burial", sqlParams)
            RetValue = sqlParams(4).Value
            sqlParams = Nothing

            If RetValue = 1 Then
                lblmessage.Text = "Rollbacked Successfully......"
            ElseIf RetValue = -1 Then
                lblmessage.Text = "Already Rollbacked.........."
            Else
                lblmessage.Text = "Contact Admin......."
            End If

        End Sub

        Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
            SaveRecord()
        End Sub



        Sub RegistercloseScript()

            btnclose.Attributes.Add("onclick", "cancelme('frmeodlisting.aspx');")

        End Sub



        Private Overloads Sub BindEODData()
            Dim ds As New DataSet

            Dim sqlParams(1) As SqlParameter
            sqlParams(0) = New SqlParameter("@eodid", Request.QueryString("eodid"))
            ds = BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.StoredProcedure, "uspGetEodDataForRollback_Burial", sqlParams)

            Me.txtBranch.Text = ds.Tables(0).Rows(0).Item("branchname").ToString()
            Me.txteoddate.Text = ds.Tables(0).Rows(0).Item("eoddate").ToString()
            Me.hdneodid.Value = ds.Tables(0).Rows(0).Item("eodid").ToString()

        End Sub
    End Class
End Namespace