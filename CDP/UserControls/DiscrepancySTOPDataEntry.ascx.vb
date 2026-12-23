Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports BASS.BrinksArya.BusinessLogicLayer.Collections
Partial Class UserControls_DiscrepancySTOPDataEntry
    Inherits System.Web.UI.UserControl
    Private lookupData As DataSet = Nothing


    Private _CpdId As String
    Public Property CpdId() As String
        Get
            Return _CpdId
        End Get
        Set(ByVal Value As String)
            _CpdId = Value
        End Set
    End Property

    'Public Sub IsEdit()

    'End Sub

    Private Sub GetValues()
        Dim obj As New BrinksArya.BusinessLogicLayer.StopEntry
        Dim itm As New BrinksArya.BusinessLogicLayer.Collections.CDPStopColloection
        Dim ocomman As New BrinksArya.BusinessLogicLayer.Common
        Try
            obj.WhereClause = " where cdpid =" & CpdId & ""
            itm = obj.GetCDPStop(False)
            LblBranch.Text = CStr(itm(0).branchname)
            LblBillingCust.Text = CStr(itm(0).billingcustomername)
            LblServiseCust.Text = CStr(itm(0).customername)
            Lblstopid.Text = CStr(itm(0).stopname)
            Lblpickupdate.Text = CStr(itm(0).pickupdate)
            LblDepNo.Text = CStr(itm(0).depslipno)
            LblSealNo.Text = CStr(itm(0).sealno)
            LblActualNo.Text = CStr(itm(0).TotalAmtPC)
            LblSlipAmt.Text = CStr(itm(0).TotalAmtDS)
            If LblSlipAmt.Text <> "" Then
                Session("DespSlipAmt") = CLng(LblSlipAmt.Text)
            End If





        Catch ex As Exception
            Call TrapError(ex)
        Finally
            obj = Nothing
            itm = Nothing
        End Try
    End Sub

    Private Sub FillData()

        Dim obj As New BrinksArya.BusinessLogicLayer.StopEntry
        Dim itm As New BrinksArya.BusinessLogicLayer.Collections.CDPDiscrepStopColloection
        Dim ocomman As New BrinksArya.BusinessLogicLayer.Common
        Try



            obj.WhereClause = " where cdpid =" & CpdId & ""
            itm = obj.GetCDPDiscrepStop(False)


            Text2000M.Text = CStr(itm(0).M2000) 'added on 10/01/2017
            Text1000M.Text = CStr(itm(0).M1000)
            Text500M.Text = CStr(itm(0).M500)
            Text200M.Text = CStr(itm(0).M200)
            Text100M.Text = CStr(itm(0).M100)
            Text50M.Text = CStr(itm(0).M50)
            Text20M.Text = CStr(itm(0).M20)
            Text10M.Text = CStr(itm(0).M10)
            Text5M.Text = CStr(itm(0).M5)


            Dim TotalAmtM As Double
            TotalAmtM = Val(Text2000M.Text) * 2000 + Val(Text1000M.Text) * 1000 + Val(Text500M.Text) * 500 + Val(Text200M.Text) * 200 + Val(Text100M.Text) * 100 + Val(Text50M.Text) * 50 + Val(Text20M.Text) * 20 + Val(Text10M.Text) * 10 + Val(Text5M.Text) * 5
            TextBoxMAmt.Text = CStr(TotalAmtM)

            'TextBoxMAmt.Text = CStr(itm(0).MTotal)
            Dim TotalPicsesM As Double
            TotalPicsesM = Val(Text2000M.Text) + Val(Text1000M.Text) + Val(Text500M.Text) + Val(Text200M.Text) + Val(Text100M.Text) + Val(Text50M.Text) + Val(Text20M.Text) + Val(Text10M.Text) + Val(Text5M.Text)
            TextBoxMNotes.Text = CStr(TotalPicsesM)



            Text2000C.Text = CStr(itm(0).F2000) 'added on 10/01/2017
            Text1000C.Text = CStr(itm(0).F1000)
            Text500C.Text = CStr(itm(0).F500)
            Text200C.Text = CStr(itm(0).F200)
            Text100C.Text = CStr(itm(0).F100)
            Text50C.Text = CStr(itm(0).F50)
            Text20C.Text = CStr(itm(0).F20)
            Text10C.Text = CStr(itm(0).F10)
            Text5C.Text = CStr(itm(0).F5)


            Dim TotalAmtC As Double
            TotalAmtC = Val(Text2000C.Text) * 2000 + Val(Text1000C.Text) * 1000 + Val(Text500C.Text) * 500 + Val(Text200C.Text) * 200 + Val(Text100C.Text) * 100 + Val(Text50C.Text) * 50 + Val(Text20C.Text) * 20 + Val(Text10C.Text) * 10 + Val(Text5C.Text) * 5
            TextBoxAmtF.Text = CStr(TotalAmtC)


            'TextBoxAmtF.Text = CStr(itm(0).FTotal)

            Dim TotalPicsesC As Double
            TotalPicsesC = Val(Text2000C.Text) + Val(Text1000C.Text) + Val(Text500C.Text) + Val(Text200C.Text) + Val(Text100C.Text) + Val(Text50C.Text) + Val(Text20C.Text) + Val(Text10C.Text) + Val(Text5C.Text)
            TextBoxNotesF.Text = CStr(TotalPicsesC)


            Text2000s.Text = CStr(itm(0).s2000) 'added on 10/01/2017
            Text1000s.Text = CStr(itm(0).s1000)
            Text500s.Text = CStr(itm(0).s500)
            Text200s.Text = CStr(itm(0).s200)
            Text100s.Text = CStr(itm(0).s100)
            Text50s.Text = CStr(itm(0).s50)
            Text20s.Text = CStr(itm(0).s20)
            Text10s.Text = CStr(itm(0).s10)
            Text5s.Text = CStr(itm(0).s5)


            Text2000e.Text = CStr(itm(0).e2000) 'added on 10/01/2017
            Text1000e.Text = CStr(itm(0).e1000)
            Text500e.Text = CStr(itm(0).e500)
            Text200e.Text = CStr(itm(0).e200)
            Text100e.Text = CStr(itm(0).e100)
            Text50e.Text = CStr(itm(0).e50)
            Text20e.Text = CStr(itm(0).e20)
            Text10e.Text = CStr(itm(0).s10)
            Text5e.Text = CStr(itm(0).e5)



            Dim TotalAmts As Double
            TotalAmts = Val(Text2000s.Text) * 2000 + Val(Text1000s.Text) * 1000 + Val(Text500s.Text) * 500 + Val(Text200s.Text) * 200 + Val(Text100s.Text) * 100 + Val(Text50s.Text) * 50 + Val(Text20s.Text) * 20 + Val(Text10s.Text) * 10 + Val(Text5s.Text) * 5
            TextBoxAmts.Text = CStr(TotalAmts)



            Dim TotalPicsess As Double
            TotalPicsess = Val(Text2000s.Text) + Val(Text1000s.Text) + Val(Text500s.Text) + Val(Text200s.Text) + Val(Text100s.Text) + Val(Text50s.Text) + Val(Text20s.Text) + Val(Text10s.Text) + +Val(Text5s.Text)
            TextBoxNotes.Text = CStr(TotalPicsess)


            'excess

            Dim TotalAmte As Double
            TotalAmte = Val(Text2000e.Text) * 2000 + Val(Text1000e.Text) * 1000 + Val(Text500e.Text) * 500 + Val(Text200e.Text) * 200 + Val(Text100e.Text) * 100 + Val(Text50e.Text) * 50 + Val(Text20e.Text) * 20 + Val(Text10e.Text) * 10 + Val(Text5e.Text) * 5
            TextBoxAmtExcess.Text = CStr(TotalAmte)



            Dim TotalPicsese As Double
            TotalPicsese = Val(Text2000e.Text) + Val(Text1000e.Text) + Val(Text500e.Text) + Val(Text200e.Text) + Val(Text100e.Text) + Val(Text50e.Text) + Val(Text20e.Text) + Val(Text10e.Text) + +Val(Text5e.Text)
            TextBoxNotee.Text = CStr(TotalPicsese)



            'end excess



            Dim TotalNotes As Double
            TotalNotes = Val(TextBoxMNotes.Text) + Val(TextBoxNotesF.Text) + Val(TextBoxNotes.Text) + Val(TextBoxNotee.Text)
            txtdsnote.Text = CStr(TotalNotes)

            Dim TotalAmount As Double
            TotalAmount = Val(TextBoxMAmt.Text) + Val(TextBoxAmtF.Text) + Val(TextBoxAmts.Text) + Val(TextBoxAmtExcess.Text)
            txtdsnoteamt.Text = CStr(TotalAmount)



            TxtRemarks.Text = CStr(itm(0).remarksdiscrep)

            Dim IsDiscrep As Boolean
            IsDiscrep = CBool(itm(0).isDiscrepency)

            'Dim IsShortID As Boolean
            'IsShortID = CBool(itm(0).isShort)

            'If IsDiscrep = False Then
            '    RDNA.Checked = True
            'ElseIf IsDiscrep = True And IsShortID = True Then
            '    RDExcess.Checked = True
            'ElseIf IsDiscrep = True And IsShortID = False Then
            '    RDShort.Checked = True
            'End If



        Catch ex As Exception
            Call TrapError(ex)
        Finally
            obj = Nothing
            itm = Nothing
        End Try

    End Sub

    Private Overloads Sub TrapError(ByVal ex As System.Exception)
        Dim traperror As New BAIPL.BusinessLogic.ErrorHandler
        Session("Message") = traperror.TrapError(ex, Request.Path, PROEJCT_SOURCE)
        Response.Redirect(ERROR_PAGE)
        traperror.Dispose()
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load



        If Not IsPostBack = True Then
            Dim Result As Integer

            Dim o As New BrinksArya.BusinessLogicLayer.StopEntry
            o.cdpidfk = Replace(CpdId, "'", "")
            Result = o.CheckRecord(o.cdpidfk)





            If Result = 1 Then
                GetValues()
                FillData()
                ValidateTextBox()
             

                BtnUpdate.Visible = True
                BtnSubmit.Enabled = False
                BtnUpdate.Visible = True
                Text2000M.Focus()

            Else
                Text2000M.Text = "0" 'added on 10/01/2017
                Text1000M.Text = "0"
                Text500M.Text = "0"
                Text200M.Text = "0"
                Text100M.Text = "0"
                Text50M.Text = "0"
                Text20M.Text = "0"
                Text10M.Text = "0"
                Text5M.Text = "0"

                Text2000C.Text = "0" 'added on 10/01/2017
                Text1000C.Text = "0"
                Text500C.Text = "0"
                Text200C.Text = "0"
                Text100C.Text = "0"
                Text50C.Text = "0"
                Text20C.Text = "0"
                Text10C.Text = "0"
                Text5C.Text = "0"

                Text2000s.Text = "0" 'added on 10/01/2017
                Text1000s.Text = "0"
                Text500s.Text = "0"
                Text200s.Text = "0"
                Text100s.Text = "0"
                Text50s.Text = "0"
                Text20s.Text = "0"
                Text10s.Text = "0"
                Text5s.Text = "0"

                Text2000e.Text = "0" 'added on 10/01/2017
                Text1000e.Text = "0"
                Text500e.Text = "0"
                Text200e.Text = "0"
                Text100e.Text = "0"
                Text50e.Text = "0"
                Text20e.Text = "0"
                Text10e.Text = "0"
                Text5e.Text = "0"




                TextBoxMNotes.Text = "0" 
                TextBoxNotesF.Text = "0"
                TextBoxNotes.Text = "0"
                TextBoxNotee.Text = "0"


                TextBoxMAmt.Text = "0"
                TextBoxAmtF.Text = "0"
                TextBoxAmts.Text = "0"
                TextBoxAmtExcess.Text = "0"



                txtdsnote.Text = "0"
                txtdsnoteamt.Text = "0"

                GetValues()
                ValidateTextBox()
                BtnSubmit.Enabled = True
                BtnUpdate.Visible = False
                Text2000M.Focus()
                'RDNA.Checked = True

            End If

        End If









    End Sub

    Public Function CheckRecord(ByVal CDPID As String) As Integer
        Dim i As Integer
        Dim o As New BrinksArya.BusinessLogicLayer.StopEntry
        o.cdpidfk = Replace(CpdId, "'", "")
        i = o.CheckRecord(o.cdpidfk)
    End Function

    Protected Sub BtnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnSubmit.Click

        If Text2000M.Text = "" Then
            Text2000M.Text = "0"
        End If



        If Text1000M.Text = "" Then
            Text1000M.Text = "0"
        End If


        If Text500M.Text = "" Then
            Text500M.Text = "0"
        End If


        If Text200M.Text = "" Then
            Text200M.Text = "0"

        End If


        If Text100M.Text = "" Then
            Text100M.Text = "0"
        End If


        If Text50M.Text = "" Then
            Text50M.Text = "0"
        End If


        If Text20M.Text = "" Then
            Text20M.Text = "0"
        End If

        If Text10M.Text = "" Then
            Text10M.Text = "0"
        End If


        If Text5M.Text = "" Then
            Text5M.Text = "0"
        End If

        If Text2000C.Text = "" Then
            Text2000C.Text = "0"
        End If

        If Text1000C.Text = "" Then
            Text1000C.Text = "0"
        End If

        If Text500C.Text = "" Then
            Text500C.Text = "0"
        End If
        If Text200C.Text = "" Then
            Text200C.Text = "0"
        End If
        If Text100C.Text = "" Then
            Text100C.Text = "0"
        End If

        If Text50C.Text = "" Then
            Text50C.Text = "0"
        End If

        If Text20C.Text = "" Then
            Text20C.Text = "0"
        End If


        If Text20C.Text = "" Then
            Text20C.Text = "0"
        End If


        If Text10C.Text = "" Then
            Text10C.Text = "0"
        End If


        If Text5C.Text = "" Then
            Text5C.Text = "0"
        End If

        If Text2000s.Text = "" Then
            Text2000s.Text = "0"
        End If

        If Text1000s.Text = "" Then
            Text1000s.Text = "0"
        End If

        If Text500s.Text = "" Then
            Text500s.Text = "0"
        End If

        If Text200s.Text = "" Then
            Text200s.Text = "0"
        End If
        If Text100s.Text = "" Then
            Text100s.Text = "0"

        End If
        If Text50s.Text = "" Then
            Text50s.Text = "0"
        End If

        If Text20s.Text = "" Then
            Text20s.Text = "0"
        End If

        If Text10s.Text = "" Then
            Text10s.Text = "0"
        End If

        If Text5s.Text = "" Then
            Text5s.Text = "0"
        End If




        ' Excess
        If Text2000e.Text = "" Then
            Text2000e.Text = "0"
        End If

        If Text1000e.Text = "" Then
            Text1000e.Text = "0"
        End If

        If Text500e.Text = "" Then
            Text500e.Text = "0"
        End If

        If Text200e.Text = "" Then
            Text200e.Text = "0"
        End If

        If Text100e.Text = "" Then
            Text100e.Text = "0"

        End If
        If Text50e.Text = "" Then
            Text50e.Text = "0"
        End If

        If Text20e.Text = "" Then
            Text20e.Text = "0"
        End If

        If Text10e.Text = "" Then
            Text10e.Text = "0"
        End If

        If Text5e.Text = "" Then
            Text5e.Text = "0"
        End If

        'end Excess

        If TextBoxMNotes.Text = "" Then
            TextBoxMNotes.Text = "0"
        End If


        If TextBoxMAmt.Text = "" Then
            TextBoxMAmt.Text = "0"
        End If


        If TextBoxNotesF.Text = "" Then
            TextBoxNotesF.Text = "0"
        End If


        If TextBoxAmtF.Text = "" Then
            TextBoxAmtF.Text = "0"
        End If




        If TextBoxNotes.Text = "" Then
            TextBoxNotes.Text = "0"
        End If


        If TextBoxNotee.Text = "" Then
            TextBoxNotee.Text = "0"
        End If


        If TextBoxAmtExcess.Text = "" Then
            TextBoxAmtExcess.Text = "0"
        End If



        If txtdsnote.Text = "" Then
            txtdsnote.Text = "0"
        End If

        If txtdsnoteamt.Text = "" Then
            txtdsnoteamt.Text = "0"
        End If


        TextBoxMNotes.Text = CLng(Text2000M.Text) + CLng(Text1000M.Text) + CLng(Text500M.Text) + CLng(Text200M.Text) + CLng(Text100M.Text) + CLng(Text50M.Text) + CLng(Text20M.Text) + CLng(Text10M.Text) + CLng(Text5M.Text)
        TextBoxMAmt.Text = CLng(Text2000M.Text * 2000) + CLng(Text1000M.Text * 1000) + CLng(Text500M.Text * 500) + CLng(Text200M.Text * 200) + CLng(Text100M.Text * 100) + CLng(Text50M.Text * 50) + CLng(Text20M.Text * 20) + CLng(Text10M.Text * 10) + CLng(Text5M.Text * 5)

        TextBoxNotesF.Text = CLng(Text2000C.Text) + CLng(Text1000C.Text) + CLng(Text500C.Text) + CLng(Text200C.Text) + CLng(Text100C.Text) + CLng(Text50C.Text) + CLng(Text20C.Text) + CLng(Text10C.Text) + CLng(Text5C.Text)
        TextBoxAmtF.Text = CLng(Text2000C.Text * 2000) + CLng(Text1000C.Text * 1000) + CLng(Text500C.Text * 500) + CLng(Text200C.Text * 200) + CLng(Text100C.Text * 100) + CLng(Text50C.Text * 50) + CLng(Text20C.Text * 20) + CLng(Text10C.Text * 10) + CLng(Text5C.Text * 5)



        TextBoxNotes.Text = CLng(Text2000s.Text) + CLng(Text1000s.Text) + CLng(Text500s.Text) + CLng(Text200s.Text) + CLng(Text100s.Text) + CLng(Text50s.Text) + CLng(Text20s.Text) + CLng(Text10s.Text) + CLng(Text5s.Text)
        TextBoxAmts.Text = CLng(Text2000s.Text * 2000) + CLng(Text1000s.Text * 1000) + CLng(Text500s.Text * 500) + CLng(Text200s.Text * 200) + CLng(Text100s.Text * 100) + CLng(Text50s.Text * 50) + CLng(Text20s.Text * 20) + CLng(Text10s.Text * 10) + CLng(Text5s.Text * 5)



        TextBoxNotee.Text = CLng(Text2000e.Text) + CLng(Text1000e.Text) + CLng(Text500e.Text) + CLng(Text200e.Text) + CLng(Text100e.Text) + CLng(Text50e.Text) + CLng(Text20e.Text) + CLng(Text10e.Text) + CLng(Text5e.Text)
        TextBoxAmtExcess.Text = CLng(Text2000e.Text * 2000) + CLng(Text1000e.Text * 1000) + CLng(Text500e.Text * 500) + CLng(Text200e.Text * 200) + CLng(Text100e.Text * 100) + CLng(Text50e.Text * 50) + CLng(Text20e.Text * 20) + CLng(Text10e.Text * 10) + CLng(Text5e.Text * 5)


        txtdsnote.Text = CLng(TextBoxMNotes.Text) + CLng(TextBoxNotesF.Text) + CLng(TextBoxNotes.Text) + CLng(TextBoxNotee.Text)
        txtdsnoteamt.Text = CLng(TextBoxMAmt.Text) + CLng(TextBoxAmtF.Text) + CLng(TextBoxAmtExcess.Text) + CLng(TextBoxAmts.Text)
        Dim TotalAmt As Long
        TotalAmt = CLng(txtdsnoteamt.Text)

        Dim DespSlipAmt As Long
        DespSlipAmt = CLng(Session("DespSlipAmt"))

        'If Text1000M.Text = "0" And Text500M.Text = "0" And Text100M.Text = "0" And Text50M.Text = "0" And Text20M.Text = "0" And Text10M.Text = "0" And Text5M.Text = "0" And Text1000C.Text = "0" And Text500C.Text = "0" And Text100C.Text = "0" And Text50C.Text = "0" And Text20C.Text = "0" And Text10C.Text = "0" And Text5C.Text = "0" And RDShort.Checked = False And RDExcess.Checked = False And RDNA.Checked = True Or Text1000M.Text = "" Or Text500M.Text = "" Or Text100M.Text = "" Or Text50M.Text = "" Or Text20M.Text = "" Or Text10M.Text = "" Or Text5M.Text = "" Or Text1000C.Text = "" Or Text500C.Text = "" Or Text100C.Text = "" Or Text50C.Text = "" Or Text20C.Text = "" Or Text10C.Text = "" Or Text5C.Text = "" Then

        '    LblMsg.Text = "Please Input some Discrepancy Amount"
        '    LblMsg.ForeColor = Color.Red
        '    LblMsg.Visible = True


        ' ElseIf RDShort.Checked = True Or RDExcess.Checked = True Or RDNA.Checked = True Then
        '    If Text1000rd.Text = "0" And Text500rd.Text = "0" And Text100rd.Text = "0" And Text50rd.Text = "0" And Text20rd.Text = "0" And Text10rd.Text = "0" And Text5rd.Text = "0" And Text1000M.Text = "0" And Text500M.Text = "0" And Text100M.Text = "0" And Text50M.Text = "0" And Text20M.Text = "0" And Text10M.Text = "0" And Text5M.Text = "0" And Text1000C.Text = "0" And Text500C.Text = "0" And Text100C.Text = "0" And Text50C.Text = "0" And Text20C.Text = "0" And Text10C.Text = "0" And Text5C.Text = "0" Or Text1000M.Text = "" Or Text500M.Text = "" Or Text100M.Text = "" Or Text50M.Text = "" Or Text20M.Text = "" Or Text10M.Text = "" Or Text5M.Text = "" Or Text1000C.Text = "" Or Text500C.Text = "" Or Text100C.Text = "" Or Text50C.Text = "" Or Text20C.Text = "" Or Text10C.Text = "" Or Text5C.Text = "" Then
        '        LblMsg.Text = "Please Input some Discrepancy Amount"
        '        LblMsg.ForeColor = Color.Red
        '        LblMsg.Visible = True
        '    ElseIf RDShort.Checked = True And RDExcess.Checked = False And RDNA.Checked = False And Text1000rd.Text = "0" And Text500rd.Text = "0" And Text100rd.Text = "0" And Text50rd.Text = "0" And Text20rd.Text = "0" And Text10rd.Text = "0" And Text5rd.Text = "0" Or Text1000rd.Text = "" Or Text500rd.Text = "" Or Text100rd.Text = "" Or Text50rd.Text = "" Or Text20rd.Text = "" Or Text10rd.Text = "" Or Text5rd.Text = "" Then

        '        LblMsg.Text = "Please Input some Shortage Discrepancy Amount"
        '        LblMsg.ForeColor = Color.Red
        '        LblMsg.Visible = True

        '    ElseIf RDShort.Checked = False And RDExcess.Checked = True And RDNA.Checked = False And Text1000rd.Text = "0" And Text500rd.Text = "0" And Text100rd.Text = "0" And Text50rd.Text = "0" And Text20rd.Text = "0" And Text10rd.Text = "0" And Text5rd.Text = "0" Or Text1000rd.Text = "" Or Text500rd.Text = "" Or Text100rd.Text = "" Or Text50rd.Text = "" Or Text20rd.Text = "" Or Text10rd.Text = "" Or Text5rd.Text = "" Then

        '        LblMsg.Text = "Please Input some Excess Discrepancy Amount"
        '        LblMsg.ForeColor = Color.Red
        '        LblMsg.Visible = True

        '    ElseIf TotalAmt > DespSlipAmt Then
        '        LblMsg.Text = "Total Amount Exceeds the Deposit Slip Amount"
        '        LblMsg.ForeColor = Color.Red
        '        LblMsg.Visible = True

        '    Else
        '        SaveStop(True)
        '    End If
        'Else
        '    SaveStop(True)
        ' End If



        'If Text1000e.Text = "0" And Text500e.Text = "0" And Text100e.Text = "0" And Text50e.Text = "0" And Text20e.Text = "0" And Text10e.Text = "0" And Text5e.Text = "0" And Text1000s.Text = "0" And Text500s.Text = "0" And Text100s.Text = "0" And Text50s.Text = "0" And Text20s.Text = "0" And Text10s.Text = "0" And Text5s.Text = "0" And Text1000M.Text = "0" And Text500M.Text = "0" And Text100M.Text = "0" And Text50M.Text = "0" And Text20M.Text = "0" And Text10M.Text = "0" And Text5M.Text = "0" And Text1000C.Text = "0" And Text500C.Text = "0" And Text100C.Text = "0" And Text50C.Text = "0" And Text20C.Text = "0" And Text10C.Text = "0" And Text5C.Text = "0" Or Text1000e.Text = "" Or Text500e.Text = "" Or Text100e.Text = "" Or Text50e.Text = "" Or Text20e.Text = "" Or Text10e.Text = "" Or Text5e.Text = "" Or Text1000M.Text = "" Or Text500M.Text = "" Or Text100M.Text = "" Or Text50M.Text = "" Or Text20M.Text = "" Or Text10M.Text = "" Or Text5M.Text = "" Or Text1000C.Text = "" Or Text500C.Text = "" Or Text100C.Text = "" Or Text50C.Text = "" Or Text20C.Text = "" Or Text10C.Text = "" Or Text5C.Text = "" Then
        '    LblMsg.Text = "Please Input some Discrepancy Amount"
        '    LblMsg.ForeColor = Color.Red
        '    LblMsg.Visible = True
        'End If


        If TotalAmt <= 0 Then
            LblMsg.Text = "Please Input some Discrepancy Amount"
            LblMsg.ForeColor = Color.Red
            LblMsg.Visible = True

            'ElseIf TotalAmt > DespSlipAmt Then
            '    LblMsg.Text = "Total Amount Exceeds the Deposit Slip Amount"
            '    LblMsg.ForeColor = Color.Red
            '    LblMsg.Visible = True


        Else
            SaveStop(True)

        End If





    End Sub

    Sub SaveStop(ByVal CheckDuplicate As Boolean)
        Dim o As New BrinksArya.BusinessLogicLayer.StopEntry
        Dim oComman As New BrinksArya.BusinessLogicLayer.Common
        Dim ishort As Boolean
        Dim isDiscrepency As Boolean
        Dim isdeleted As Boolean
        Dim ival As Integer
        Dim pdate As String
        Dim result As Integer

        Try


            o.cdpidfk = Replace(CpdId, "'", "")

            If Text2000M.Text = "" Then 'Added on 10/01/2017
                o.M2000 = 0
            Else
                o.M2000 = Text2000M.Text
            End If


            If Text1000M.Text = "" Then
                o.M1000 = 0
            Else
                o.M1000 = Text1000M.Text
            End If


            If Text500M.Text = "" Then
                o.M500 = 0
            Else
                o.M500 = Text500M.Text
            End If
            If Text200M.Text = "" Then
                o.M200 = 0
            Else
                o.M200 = Text200M.Text
            End If

            If Text100M.Text = "" Then
                o.M100 = 0
            Else
                o.M100 = Text100M.Text
            End If


            If Text50M.Text = "" Then
                o.M50 = 0
            Else
                o.M50 = Text50M.Text
            End If


            If Text20M.Text = "" Then
                o.M20 = 0
            Else
                o.M20 = Text20M.Text
            End If

            If Text10M.Text = "" Then
                o.M10 = 0
            Else
                o.M10 = Text10M.Text
            End If


            If Text5M.Text = "" Then
                o.M5 = 0
            Else
                o.M5 = Text5M.Text
            End If


            If TextBoxMAmt.Text = "" Then
                o.MTotal = 0
            Else

                Dim MTotal As Long
                MTotal = o.M2000 * 2000 + o.M1000 * 1000 + o.M500 * 500 + o.M200 * 200 + o.M100 * 100 + o.M50 * 50 + o.M20 * 20 + o.M10 * 10 + o.M5 * 5
                o.MTotal = MTotal
            End If

            If Text2000C.Text = "" Then ' Added on 10/01/2017
                o.F2000 = 0
            Else
                o.F2000 = Text2000C.Text
            End If

            If Text1000C.Text = "" Then
                o.F1000 = 0
            Else
                o.F1000 = Text1000C.Text
            End If

            If Text500C.Text = "" Then
                o.F500 = 0
            Else
                o.F500 = Text500C.Text
            End If

            If Text200C.Text = "" Then
                o.F200 = 0
            Else
                o.F200 = Text200C.Text
            End If

            If Text100C.Text = "" Then
                o.F100 = 0
            Else
                o.F100 = Text100C.Text
            End If


            If Text50C.Text = "" Then
                o.F50 = 0
            Else
                o.F50 = Text50C.Text
            End If

            If Text20C.Text = "" Then
                o.F20 = 0
            Else
                o.F20 = Text20C.Text
            End If


            If Text10C.Text = "" Then
                o.F10 = 0
            Else
                o.F10 = Text10C.Text
            End If

            If Text5C.Text = "" Then
                o.F5 = 0
            Else
                o.F5 = Text5C.Text
            End If



            If TextBoxAmtF.Text = "" Then
                o.FTotal = 0
            Else
                Dim FTotal As Long
                FTotal = o.F2000 * 2000 + o.F1000 * 1000 + o.F500 * 500 + o.F200 * 200 + o.F100 * 100 + o.F50 * 50 + o.F20 * 20 + o.F10 * 10 + o.F5 * 5

                o.FTotal = FTotal
            End If

            If Text2000s.Text = "" Then 'Added on 10/01/2017
                o.s2000 = 0
            Else
                o.s2000 = Text2000s.Text
            End If

            If Text1000s.Text = "" Then
                o.s1000 = 0
            Else
                o.s1000 = Text1000s.Text
            End If

            If Text500s.Text = "" Then
                o.s500 = 0
            Else
                o.s500 = Text500s.Text
            End If

            If Text200s.Text = "" Then
                o.s200 = 0
            Else
                o.s200 = Text200s.Text
            End If

            If Text100s.Text = "" Then
                o.s100 = 0
            Else
                o.s100 = Text100s.Text
            End If
            If Text50s.Text = "" Then
                o.s50 = 0
            Else
                o.s50 = Text50s.Text
            End If

            If Text20s.Text = "" Then
                o.s20 = 0
            Else
                o.s20 = Text20s.Text
            End If

            If Text10s.Text = "" Then
                o.s10 = 0
            Else
                o.s10 = Text10s.Text
            End If

            If Text5s.Text = "" Then
                o.s5 = 0
            Else
                o.s5 = Text5s.Text
            End If

            If TextBoxAmts.Text = "" Then
                o.sTotal = 0
            Else
                Dim sTotal As Long
                sTotal = o.s2000 * 2000 + o.s1000 * 1000 + o.s500 * 500 + o.s200 * 200 + o.s100 * 100 + o.s50 * 50 + o.s20 * 20 + o.s10 * 10 + o.s5 * 5
                o.sTotal = sTotal
            End If

            'excess
            If Text2000e.Text = "" Then 'Added on 10/01/2017
                o.e2000 = 0
            Else
                o.e2000 = Text2000e.Text
            End If


            If Text1000e.Text = "" Then
                o.e1000 = 0
            Else
                o.e1000 = Text1000e.Text
            End If

            If Text500e.Text = "" Then
                o.e500 = 0
            Else
                o.e500 = Text500e.Text
            End If

            If Text200e.Text = "" Then
                o.e200 = 0
            Else
                o.e200 = Text200e.Text
            End If

            If Text100e.Text = "" Then
                o.e100 = 0
            Else
                o.e100 = Text100e.Text
            End If
            If Text50e.Text = "" Then
                o.e50 = 0
            Else
                o.e50 = Text50e.Text
            End If

            If Text20e.Text = "" Then
                o.e20 = 0
            Else
                o.e20 = Text20e.Text
            End If

            If Text10e.Text = "" Then
                o.e10 = 0
            Else
                o.e10 = Text10e.Text
            End If

            If Text5e.Text = "" Then
                o.e5 = 0
            Else
                o.e5 = Text5e.Text
            End If

            If TextBoxAmtExcess.Text = "" Then
                o.eTotal = 0
            Else
                Dim eTotal As Long
                eTotal = o.e2000 * 2000 + o.e1000 * 1000 + o.e500 * 500 + o.e200 * 200 + o.e100 * 100 + o.e50 * 50 + o.e20 * 20 + o.e10 * 10 + o.e5 * 5
                o.eTotal = eTotal
            End If


            ' end excess


            'If RDShort.Checked = True Then

            '    o.isShort = 0
            '    o.isDiscrepency = 1
            'ElseIf RDExcess.Checked = True Then
            '    o.isShort = 1
            '    o.isDiscrepency = 1

            'ElseIf RDNA.Checked = True Then
            '    o.isShort = 0
            '    o.isDiscrepency = 0

            'End If


            o.remarksdiscrep = TxtRemarks.Text
            o.addedbydiscrep = Session("userid")
            o.isdeleted = isdeleted
            result = o.SaveCDPDiscrepStopData()

            If result = 0 Then


                'Text1000M.Text = "0"
                'Text500M.Text = "0"
                'Text100M.Text = "0"
                'Text50M.Text = "0"
                'Text20M.Text = "0"
                'Text10M.Text = "0"

                'Text1000C.Text = "0"
                'Text500C.Text = "0"
                'Text100C.Text = "0"
                'Text50C.Text = "0"
                'Text20C.Text = "0"
                'Text10C.Text = "0"

                'Text1000rd.Text = "0"
                'Text500rd.Text = "0"
                'Text100rd.Text = "0"
                'Text50rd.Text = "0"
                'Text20rd.Text = "0"
                'Text10rd.Text = "0"



                'TextBoxMNotes.Text = "0"
                'TextBoxNotesF.Text = "0"
                'TextBoxNoteSE.Text = "0"

                'TextBoxMAmt.Text = "0"
                'TextBoxAmtF.Text = "0"
                'TextBoxAmtE.Text = "0"

                'txtdsnote.Text = "0"
                'txtdsnoteamt.Text = "0"
                'TxtRemarks.Text = ""

                LblMsg.Text = "Record Inserted Sucesfully"
                LblMsg.ForeColor = Color.Blue
                LblMsg.Visible = True
                BtnSubmit.Enabled = False
                BtnUpdate.Visible = True



            End If





        Catch ex As Exception

        Finally
            o.Dispose()
            ' oComman.UpdateAllXml()
            oComman.Dispose()

        End Try
    End Sub

    Sub ValidateTextBox()

        ' Mutilated
        Text2000M.Attributes.Add("OnKeypress", ONLY_NUMBER) 'Added on 10/01/2017
        Text1000M.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text500M.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text200M.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text100M.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text50M.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text20M.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text10M.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text5M.Attributes.Add("OnKeypress", ONLY_NUMBER)

        ' CounterFiet

        Text2000C.Attributes.Add("OnKeypress", ONLY_NUMBER) 'Added on 10/01/2017
        Text1000C.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text500C.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text200C.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text100C.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text50C.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text20C.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text10C.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text5C.Attributes.Add("OnKeypress", ONLY_NUMBER)

        ' S/E
        Text2000s.Attributes.Add("OnKeypress", ONLY_NUMBER) 'Added on 10/01/2017
        Text1000s.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text500s.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text200s.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text100s.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text50s.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text20s.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text10s.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text5s.Attributes.Add("OnKeypress", ONLY_NUMBER)

        Text2000e.Attributes.Add("OnKeypress", ONLY_NUMBER) 'Added on 10/01/2017
        Text1000e.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text500e.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text200e.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text100e.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text50e.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text20e.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text10e.Attributes.Add("OnKeypress", ONLY_NUMBER)
        Text5e.Attributes.Add("OnKeypress", ONLY_NUMBER)


        Text2000M.Attributes.Add("onchange", "return updateamt();") 'Added on 10/01/2017
        Text1000M.Attributes.Add("onchange", "return updateamt();")
        Text500M.Attributes.Add("onchange", "return updateamt();")
        Text200M.Attributes.Add("onchange", "return updateamt();")
        Text100M.Attributes.Add("onchange", "return updateamt();")
        Text50M.Attributes.Add("onchange", "return updateamt();")
        Text20M.Attributes.Add("onchange", "return updateamt();")
        Text10M.Attributes.Add("onchange", "return updateamt();")
        Text5M.Attributes.Add("onchange", "return updateamt();")


        Text2000C.Attributes.Add("onchange", "return updateamt();") 'Added on 10/01/2017
        Text1000C.Attributes.Add("onchange", "return updateamt();")
        Text500C.Attributes.Add("onchange", "return updateamt();")
        Text200C.Attributes.Add("onchange", "return updateamt();")
        Text100C.Attributes.Add("onchange", "return updateamt();")
        Text50C.Attributes.Add("onchange", "return updateamt();")
        Text20C.Attributes.Add("onchange", "return updateamt();")
        Text10C.Attributes.Add("onchange", "return updateamt();")
        Text5C.Attributes.Add("onchange", "return updateamt();")

        Text2000s.Attributes.Add("onchange", "return updateamt();") 'Added on 10/01/2017
        Text1000s.Attributes.Add("onchange", "return updateamt();")
        Text500s.Attributes.Add("onchange", "return updateamt();")
        Text200s.Attributes.Add("onchange", "return updateamt();")
        Text100s.Attributes.Add("onchange", "return updateamt();")
        Text50s.Attributes.Add("onchange", "return updateamt();")
        Text20s.Attributes.Add("onchange", "return updateamt();")
        Text10s.Attributes.Add("onchange", "return updateamt();")
        Text5s.Attributes.Add("onchange", "return updateamt();")

        Text2000e.Attributes.Add("onchange", "return updateamt();") 'Added on 10/01/2017
        Text1000e.Attributes.Add("onchange", "return updateamt();")
        Text500e.Attributes.Add("onchange", "return updateamt();")
        Text200e.Attributes.Add("onchange", "return updateamt();")
        Text100e.Attributes.Add("onchange", "return updateamt();")
        Text50e.Attributes.Add("onchange", "return updateamt();")
        Text20e.Attributes.Add("onchange", "return updateamt();")
        Text10e.Attributes.Add("onchange", "return updateamt();")
        Text5e.Attributes.Add("onchange", "return updateamt();")



        'RDShort.Attributes.Add("onclick", "return updateamt();")
        'RDExcess.Attributes.Add("onclick", "return updateamt();")
        'RDNA.Attributes.Add("onclick", "return updateamt();")




    End Sub

    'Protected Sub RDShort_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles RDShort.CheckedChanged



    '    Text1000rd.ReadOnly = False
    '    Text500rd.ReadOnly = False
    '    Text100rd.ReadOnly = False
    '    Text50rd.ReadOnly = False
    '    Text20rd.ReadOnly = False
    '    Text10rd.ReadOnly = False
    '    Text5rd.ReadOnly = False

    '    RDExcess.Checked = False
    '    RDNA.Checked = False

    '    If Text1000M.Text = "" Then
    '        Text1000M.Text = "0"
    '    End If



    '    If Text1000M.Text = "" Then
    '        Text1000M.Text = "0"

    '    End If

    '    If Text500M.Text = "" Then
    '        Text500M.Text = "0"
    '    End If


    '    If Text100M.Text = "" Then
    '        Text100M.Text = "0"
    '    End If


    '    If Text50M.Text = "" Then
    '        Text50M.Text = "0"
    '    End If


    '    If Text20M.Text = "" Then
    '        Text20M.Text = "0"
    '    End If

    '    If Text10M.Text = "" Then
    '        Text10M.Text = "0"
    '    End If



    '    If Text5M.Text = "" Then
    '        Text5M.Text = "0"
    '    End If

    '    If Text1000C.Text = "" Then
    '        Text1000C.Text = "0"
    '    End If

    '    If Text500C.Text = "" Then
    '        Text500C.Text = "0"
    '    End If

    '    If Text100C.Text = "" Then
    '        Text100C.Text = "0"
    '    End If


    '    If Text50C.Text = "" Then
    '        Text50C.Text = "0"
    '    End If

    '    If Text20C.Text = "" Then
    '        Text20C.Text = "0"
    '    End If


    '    If Text10C.Text = "" Then
    '        Text10C.Text = "0"
    '    End If

    '    If Text5C.Text = "" Then
    '        Text5C.Text = "0"
    '    End If

    '    If Text1000rd.Text = "" Then
    '        Text1000rd.Text = "0"
    '    End If

    '    If Text500rd.Text = "" Then
    '        Text500rd.Text = "0"
    '    End If

    '    If Text100rd.Text = "" Then
    '        Text100rd.Text = "0"

    '    End If
    '    If Text50rd.Text = "" Then
    '        Text50rd.Text = "0"
    '    End If

    '    If Text20rd.Text = "" Then
    '        Text20rd.Text = "0"
    '    End If

    '    If Text10rd.Text = "" Then
    '        Text10rd.Text = "0"
    '    End If


    '    If Text5rd.Text = "" Then
    '        Text5rd.Text = "0"
    '    End If


    '    If TextBoxMNotes.Text = "" Then
    '        TextBoxMNotes.Text = "0"
    '    End If


    '    If TextBoxMAmt.Text = "" Then
    '        TextBoxMAmt.Text = "0"
    '    End If


    '    If TextBoxNotesF.Text = "" Then
    '        TextBoxNotesF.Text = "0"
    '    End If


    '    If TextBoxAmtF.Text = "" Then
    '        TextBoxAmtF.Text = "0"
    '    End If




    '    If TextBoxNoteSE.Text = "" Then
    '        TextBoxNoteSE.Text = "0"
    '    End If


    '    If TextBoxAmtE.Text = "" Then
    '        TextBoxAmtE.Text = "0"
    '    End If



    '    If txtdsnote.Text = "" Then
    '        txtdsnote.Text = "0"
    '    End If

    '    If txtdsnoteamt.Text = "" Then
    '        txtdsnoteamt.Text = "0"
    '    End If

    '    TextBoxMNotes.Text = CLng(Text1000M.Text) + CLng(Text500M.Text) + CLng(Text100M.Text) + CLng(Text50M.Text) + CLng(Text20M.Text) + CLng(Text10M.Text) + CLng(Text5M.Text)
    '    TextBoxMAmt.Text = CLng(Text1000M.Text * 1000) + CLng(Text500M.Text * 500) + CLng(Text100M.Text * 100) + CLng(Text50M.Text * 50) + CLng(Text20M.Text * 20) + CLng(Text10M.Text * 10) + CLng(Text5M.Text * 5)

    '    TextBoxNotesF.Text = CLng(Text1000C.Text) + CLng(Text500C.Text) + CLng(Text100C.Text) + CLng(Text50C.Text) + CLng(Text20C.Text) + CLng(Text10C.Text) + CLng(Text5C.Text)
    '    TextBoxAmtF.Text = CLng(Text1000C.Text * 1000) + CLng(Text500C.Text * 500) + CLng(Text100C.Text * 100) + CLng(Text50C.Text * 50) + CLng(Text20C.Text * 20) + CLng(Text10C.Text * 10) + CLng(Text5C.Text * 5)



    '    TextBoxNoteSE.Text = CLng(Text1000rd.Text) + CLng(Text500rd.Text) + CLng(Text100rd.Text) + CLng(Text50rd.Text) + CLng(Text20rd.Text) + CLng(Text10rd.Text) + CLng(Text5rd.Text)
    '    TextBoxAmtE.Text = CLng(Text1000rd.Text * 1000) + CLng(Text500rd.Text * 500) + CLng(Text100rd.Text * 100) + CLng(Text50rd.Text * 50) + CLng(Text20rd.Text * 20) + CLng(Text10rd.Text * 10) + CLng(Text5rd.Text * 5)


    '    txtdsnote.Text = CLng(TextBoxMNotes.Text) + CLng(TextBoxNotesF.Text) + CLng(TextBoxNoteSE.Text)
    '    txtdsnoteamt.Text = CLng(TextBoxMAmt.Text) + CLng(TextBoxAmtF.Text) + CLng(TextBoxAmtE.Text)

    '    Text1000rd.Focus()

    'End Sub

    'Protected Sub RDExcess_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles RDExcess.CheckedChanged

    '    Text1000rd.ReadOnly = False
    '    Text500rd.ReadOnly = False
    '    Text100rd.ReadOnly = False
    '    Text50rd.ReadOnly = False
    '    Text20rd.ReadOnly = False
    '    Text10rd.ReadOnly = False
    '    Text5rd.ReadOnly = False
    '    RDShort.Checked = False
    '    RDNA.Checked = False


    '    If Text1000M.Text = "" Then
    '        Text1000M.Text = "0"
    '    End If



    '    If Text1000M.Text = "" Then
    '        Text1000M.Text = "0"

    '    End If

    '    If Text500M.Text = "" Then
    '        Text500M.Text = "0"
    '    End If


    '    If Text100M.Text = "" Then
    '        Text100M.Text = "0"
    '    End If


    '    If Text50M.Text = "" Then
    '        Text50M.Text = "0"
    '    End If


    '    If Text20M.Text = "" Then
    '        Text20M.Text = "0"
    '    End If

    '    If Text10M.Text = "" Then
    '        Text10M.Text = "0"
    '    End If



    '    If Text5M.Text = "" Then
    '        Text5M.Text = "0"
    '    End If

    '    If Text1000C.Text = "" Then
    '        Text1000C.Text = "0"
    '    End If

    '    If Text500C.Text = "" Then
    '        Text500C.Text = "0"
    '    End If

    '    If Text100C.Text = "" Then
    '        Text100C.Text = "0"
    '    End If


    '    If Text50C.Text = "" Then
    '        Text50C.Text = "0"
    '    End If

    '    If Text20C.Text = "" Then
    '        Text20C.Text = "0"
    '    End If


    '    If Text10C.Text = "" Then
    '        Text10C.Text = "0"
    '    End If

    '    If Text5C.Text = "" Then
    '        Text5C.Text = "0"
    '    End If

    '    If Text1000rd.Text = "" Then
    '        Text1000rd.Text = "0"
    '    End If

    '    If Text500rd.Text = "" Then
    '        Text500rd.Text = "0"
    '    End If

    '    If Text100rd.Text = "" Then
    '        Text100rd.Text = "0"

    '    End If
    '    If Text50rd.Text = "" Then
    '        Text50rd.Text = "0"
    '    End If

    '    If Text20rd.Text = "" Then
    '        Text20rd.Text = "0"
    '    End If

    '    If Text10rd.Text = "" Then
    '        Text10rd.Text = "0"
    '    End If


    '    If Text5rd.Text = "" Then
    '        Text5rd.Text = "0"
    '    End If


    '    If TextBoxMNotes.Text = "" Then
    '        TextBoxMNotes.Text = "0"
    '    End If


    '    If TextBoxMAmt.Text = "" Then
    '        TextBoxMAmt.Text = "0"
    '    End If


    '    If TextBoxNotesF.Text = "" Then
    '        TextBoxNotesF.Text = "0"
    '    End If


    '    If TextBoxAmtF.Text = "" Then
    '        TextBoxAmtF.Text = "0"
    '    End If




    '    If TextBoxNoteSE.Text = "" Then
    '        TextBoxNoteSE.Text = "0"
    '    End If


    '    If TextBoxAmtE.Text = "" Then
    '        TextBoxAmtE.Text = "0"
    '    End If



    '    If txtdsnote.Text = "" Then
    '        txtdsnote.Text = "0"
    '    End If

    '    If txtdsnoteamt.Text = "" Then
    '        txtdsnoteamt.Text = "0"
    '    End If

    '    TextBoxMNotes.Text = CLng(Text1000M.Text) + CLng(Text500M.Text) + CLng(Text100M.Text) + CLng(Text50M.Text) + CLng(Text20M.Text) + CLng(Text10M.Text) + CLng(Text5M.Text)
    '    TextBoxMAmt.Text = CLng(Text1000M.Text * 1000) + CLng(Text500M.Text * 500) + CLng(Text100M.Text * 100) + CLng(Text50M.Text * 50) + CLng(Text20M.Text * 20) + CLng(Text10M.Text * 10) + CLng(Text5M.Text * 5)

    '    TextBoxNotesF.Text = CLng(Text1000C.Text) + CLng(Text500C.Text) + CLng(Text100C.Text) + CLng(Text50C.Text) + CLng(Text20C.Text) + CLng(Text10C.Text) + CLng(Text5C.Text)
    '    TextBoxAmtF.Text = CLng(Text1000C.Text * 1000) + CLng(Text500C.Text * 500) + CLng(Text100C.Text * 100) + CLng(Text50C.Text * 50) + CLng(Text20C.Text * 20) + CLng(Text10C.Text * 10) + CLng(Text5C.Text * 5)



    '    TextBoxNoteSE.Text = CLng(Text1000rd.Text) + CLng(Text500rd.Text) + CLng(Text100rd.Text) + CLng(Text50rd.Text) + CLng(Text20rd.Text) + CLng(Text10rd.Text) + CLng(Text5rd.Text)
    '    TextBoxAmtE.Text = CLng(Text1000rd.Text * 1000) + CLng(Text500rd.Text * 500) + CLng(Text100rd.Text * 100) + CLng(Text50rd.Text * 50) + CLng(Text20rd.Text * 20) + CLng(Text10rd.Text * 10) + CLng(Text5rd.Text * 5)


    '    txtdsnote.Text = CLng(TextBoxMNotes.Text) + CLng(TextBoxNotesF.Text) + CLng(TextBoxNoteSE.Text)
    '    txtdsnoteamt.Text = CLng(TextBoxMAmt.Text) + CLng(TextBoxAmtF.Text) + CLng(TextBoxAmtE.Text)

    '    Text1000rd.Focus()



    'End Sub

    'Protected Sub RDNA_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles RDNA.CheckedChanged

    '    Text1000rd.Text = "0"
    '    Text500rd.Text = "0"
    '    Text100rd.Text = "0"
    '    Text50rd.Text = "0"
    '    Text20rd.Text = "0"
    '    Text10rd.Text = "0"
    '    Text5rd.Text = "0"
    '    TextBoxNoteSE.Text = "0"
    '    TextBoxAmtE.Text = "0"

    '    Text1000rd.ReadOnly = True
    '    Text500rd.ReadOnly = True
    '    Text100rd.ReadOnly = True
    '    Text50rd.ReadOnly = True
    '    Text20rd.ReadOnly = True
    '    Text10rd.ReadOnly = True
    '    Text5rd.ReadOnly = True
    '    RDShort.Checked = False
    '    RDExcess.Checked = False


    '    If Text1000M.Text = "" Then
    '        Text1000M.Text = "0"
    '    End If



    '    If Text1000M.Text = "" Then
    '        Text1000M.Text = "0"

    '    End If

    '    If Text500M.Text = "" Then
    '        Text500M.Text = "0"
    '    End If


    '    If Text100M.Text = "" Then
    '        Text100M.Text = "0"
    '    End If


    '    If Text50M.Text = "" Then
    '        Text50M.Text = "0"
    '    End If


    '    If Text20M.Text = "" Then
    '        Text20M.Text = "0"
    '    End If

    '    If Text10M.Text = "" Then
    '        Text10M.Text = "0"
    '    End If



    '    If Text5M.Text = "" Then
    '        Text5M.Text = "0"
    '    End If

    '    If Text1000C.Text = "" Then
    '        Text1000C.Text = "0"
    '    End If

    '    If Text500C.Text = "" Then
    '        Text500C.Text = "0"
    '    End If

    '    If Text100C.Text = "" Then
    '        Text100C.Text = "0"
    '    End If


    '    If Text50C.Text = "" Then
    '        Text50C.Text = "0"
    '    End If

    '    If Text20C.Text = "" Then
    '        Text20C.Text = "0"
    '    End If


    '    If Text10C.Text = "" Then
    '        Text10C.Text = "0"
    '    End If

    '    If Text5C.Text = "" Then
    '        Text5C.Text = "0"
    '    End If

    '    If Text1000rd.Text = "" Then
    '        Text1000rd.Text = "0"
    '    End If

    '    If Text500rd.Text = "" Then
    '        Text500rd.Text = "0"
    '    End If

    '    If Text100rd.Text = "" Then
    '        Text100rd.Text = "0"

    '    End If
    '    If Text50rd.Text = "" Then
    '        Text50rd.Text = "0"
    '    End If

    '    If Text20rd.Text = "" Then
    '        Text20rd.Text = "0"
    '    End If

    '    If Text10rd.Text = "" Then
    '        Text10rd.Text = "0"
    '    End If


    '    If Text5rd.Text = "" Then
    '        Text5rd.Text = "0"
    '    End If


    '    If TextBoxMNotes.Text = "" Then
    '        TextBoxMNotes.Text = "0"
    '    End If


    '    If TextBoxMAmt.Text = "" Then
    '        TextBoxMAmt.Text = "0"
    '    End If


    '    If TextBoxNotesF.Text = "" Then
    '        TextBoxNotesF.Text = "0"
    '    End If


    '    If TextBoxAmtF.Text = "" Then
    '        TextBoxAmtF.Text = "0"
    '    End If




    '    If TextBoxNoteSE.Text = "" Then
    '        TextBoxNoteSE.Text = "0"
    '    End If


    '    If TextBoxAmtE.Text = "" Then
    '        TextBoxAmtE.Text = "0"
    '    End If



    '    If txtdsnote.Text = "" Then
    '        txtdsnote.Text = "0"
    '    End If

    '    If txtdsnoteamt.Text = "" Then
    '        txtdsnoteamt.Text = "0"
    '    End If

    '    TextBoxMNotes.Text = CLng(Text1000M.Text) + CLng(Text500M.Text) + CLng(Text100M.Text) + CLng(Text50M.Text) + CLng(Text20M.Text) + CLng(Text10M.Text) + CLng(Text5M.Text)
    '    TextBoxMAmt.Text = CLng(Text1000M.Text * 1000) + CLng(Text500M.Text * 500) + CLng(Text100M.Text * 100) + CLng(Text50M.Text * 50) + CLng(Text20M.Text * 20) + CLng(Text10M.Text * 10) + CLng(Text5M.Text * 5)

    '    TextBoxNotesF.Text = CLng(Text1000C.Text) + CLng(Text500C.Text) + CLng(Text100C.Text) + CLng(Text50C.Text) + CLng(Text20C.Text) + CLng(Text10C.Text) + CLng(Text5C.Text)
    '    TextBoxAmtF.Text = CLng(Text1000C.Text * 1000) + CLng(Text500C.Text * 500) + CLng(Text100C.Text * 100) + CLng(Text50C.Text * 50) + CLng(Text20C.Text * 20) + CLng(Text10C.Text * 10) + CLng(Text5C.Text * 5)



    '    TextBoxNoteSE.Text = CLng(Text1000rd.Text) + CLng(Text500rd.Text) + CLng(Text100rd.Text) + CLng(Text50rd.Text) + CLng(Text20rd.Text) + CLng(Text10rd.Text) + CLng(Text5rd.Text)
    '    TextBoxAmtE.Text = CLng(Text1000rd.Text * 1000) + CLng(Text500rd.Text * 500) + CLng(Text100rd.Text * 100) + CLng(Text50rd.Text * 50) + CLng(Text20rd.Text * 20) + CLng(Text10rd.Text * 10) + CLng(Text5rd.Text * 5)


    '    txtdsnote.Text = CLng(TextBoxMNotes.Text) + CLng(TextBoxNotesF.Text) + CLng(TextBoxNoteSE.Text)
    '    txtdsnoteamt.Text = CLng(TextBoxMAmt.Text) + CLng(TextBoxAmtF.Text) + CLng(TextBoxAmtE.Text)



    '    TxtRemarks.Focus()

    'End Sub

    Protected Sub BtnUpdate_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnUpdate.ServerClick

        If Text2000M.Text = "" Then 'Added on 10/01/2017.
            Text2000M.Text = "0"
        End If


        If Text1000M.Text = "" Then
            Text1000M.Text = "0"
        End If


        If Text1000M.Text = "" Then
            Text1000M.Text = "0"

        End If

        If Text500M.Text = "" Then
            Text500M.Text = "0"
        End If
        If Text200M.Text = "" Then
            Text200M.Text = "0"
        End If

        If Text100M.Text = "" Then
            Text100M.Text = "0"
        End If


        If Text50M.Text = "" Then
            Text50M.Text = "0"
        End If


        If Text20M.Text = "" Then
            Text20M.Text = "0"
        End If

        If Text10M.Text = "" Then
            Text10M.Text = "0"
        End If


        If Text5M.Text = "" Then
            Text5M.Text = "0"
        End If

        If Text2000C.Text = "" Then 'Added on 10/01/2017.
            Text2000C.Text = "0"
        End If

        If Text1000C.Text = "" Then
            Text1000C.Text = "0"
        End If

        If Text500C.Text = "" Then
            Text500C.Text = "0"
        End If

        If Text200C.Text = "" Then
            Text200C.Text = "0"
        End If

        If Text100C.Text = "" Then
            Text100C.Text = "0"
        End If


        If Text50C.Text = "" Then
            Text50C.Text = "0"
        End If

        If Text20C.Text = "" Then
            Text20C.Text = "0"
        End If


        If Text10C.Text = "" Then
            Text10C.Text = "0"
        End If

        If Text5C.Text = "" Then
            Text5C.Text = "0"
        End If


        If Text2000s.Text = "" Then 'Added on 10/01/2017.
            Text2000s.Text = "0"
        End If

        If Text1000s.Text = "" Then
            Text1000s.Text = "0"
        End If

        If Text500s.Text = "" Then
            Text500s.Text = "0"
        End If

        If Text200s.Text = "" Then
            Text200s.Text = "0"
        End If

        If Text100s.Text = "" Then
            Text100s.Text = "0"

        End If
        If Text50s.Text = "" Then
            Text50s.Text = "0"
        End If

        If Text20s.Text = "" Then
            Text20s.Text = "0"
        End If

        If Text10s.Text = "" Then
            Text10s.Text = "0"
        End If

        If Text5s.Text = "" Then
            Text5s.Text = "0"
        End If




        ' Excess
        If Text2000e.Text = "" Then 'Added on 10/01/2017.
            Text2000e.Text = "0"
        End If

        If Text1000e.Text = "" Then
            Text1000e.Text = "0"
        End If

        If Text500e.Text = "" Then
            Text500e.Text = "0"
        End If

        If Text200e.Text = "" Then
            Text200e.Text = "0"
        End If

        If Text100e.Text = "" Then
            Text100e.Text = "0"

        End If
        If Text50e.Text = "" Then
            Text50e.Text = "0"
        End If

        If Text20e.Text = "" Then
            Text20e.Text = "0"
        End If

        If Text10e.Text = "" Then
            Text10e.Text = "0"
        End If

        If Text5e.Text = "" Then
            Text5e.Text = "0"
        End If

        'end Excess



        'TextBoxMNotes.Text = CLng(Text1000M.Text) + CLng(Text500M.Text) + CLng(Text100M.Text) + CLng(Text50M.Text) + CLng(Text20M.Text) + CLng(Text10M.Text) + CLng(Text5M.Text)
        'TextBoxMAmt.Text = CLng(Text1000M.Text * 1000) + CLng(Text500M.Text * 500) + CLng(Text100M.Text * 100) + CLng(Text50M.Text * 50) + CLng(Text20M.Text * 20) + CLng(Text10M.Text * 10) + CLng(Text5M.Text * 5)

        'TextBoxNotesF.Text = CLng(Text1000C.Text) + CLng(Text500C.Text) + CLng(Text100C.Text) + CLng(Text50C.Text) + CLng(Text20C.Text) + CLng(Text10C.Text) + CLng(Text5C.Text)
        'TextBoxAmtF.Text = CLng(Text1000C.Text * 1000) + CLng(Text500C.Text * 500) + CLng(Text100C.Text * 100) + CLng(Text50C.Text * 50) + CLng(Text20C.Text * 20) + CLng(Text10C.Text * 10) + CLng(Text5C.Text * 5)



        'TextBoxNoteSE.Text = CLng(Text1000rd.Text) + CLng(Text500rd.Text) + CLng(Text100rd.Text) + CLng(Text50rd.Text) + CLng(Text20rd.Text) + CLng(Text10rd.Text) + CLng(Text5rd.Text)
        'TextBoxAmtE.Text = CLng(Text1000rd.Text * 1000) + CLng(Text500rd.Text * 500) + CLng(Text100rd.Text * 100) + CLng(Text50rd.Text * 50) + CLng(Text20rd.Text * 20) + CLng(Text10rd.Text * 10) + CLng(Text5rd.Text * 5)


        'txtdsnote.Text = CLng(TextBoxMNotes.Text) + CLng(TextBoxNotesF.Text) + CLng(TextBoxNoteSE.Text)
        'txtdsnoteamt.Text = CLng(TextBoxMAmt.Text) + CLng(TextBoxAmtF.Text) + CLng(TextBoxAmtE.Text)
        'Dim TotalAmt As Long
        'TotalAmt = CLng(txtdsnoteamt.Text)

        'Dim DespSlipAmt As Long
        'DespSlipAmt = CLng(Session("DespSlipAmt"))


        TextBoxMNotes.Text = CLng(Text2000M.Text) + CLng(Text1000M.Text) + CLng(Text500M.Text) + CLng(Text200M.Text) + CLng(Text100M.Text) + CLng(Text50M.Text) + CLng(Text20M.Text) + CLng(Text10M.Text) + CLng(Text5M.Text)
        TextBoxMAmt.Text = CLng(Text2000M.Text * 2000) + CLng(Text1000M.Text * 1000) + CLng(Text500M.Text * 500) + CLng(Text200M.Text * 200) + CLng(Text100M.Text * 100) + CLng(Text50M.Text * 50) + CLng(Text20M.Text * 20) + CLng(Text10M.Text * 10) + CLng(Text5M.Text * 5)

        TextBoxNotesF.Text = CLng(Text2000C.Text) + CLng(Text1000C.Text) + CLng(Text500C.Text) + CLng(Text200C.Text) + CLng(Text100C.Text) + CLng(Text50C.Text) + CLng(Text20C.Text) + CLng(Text10C.Text) + CLng(Text5C.Text)
        TextBoxAmtF.Text = CLng(Text2000C.Text * 2000) + CLng(Text1000C.Text * 1000) + CLng(Text500C.Text * 500) + CLng(Text200C.Text * 200) + CLng(Text100C.Text * 100) + CLng(Text50C.Text * 50) + CLng(Text20C.Text * 20) + CLng(Text10C.Text * 10) + CLng(Text5C.Text * 5)



        TextBoxNotes.Text = CLng(Text2000s.Text) + CLng(Text1000s.Text) + CLng(Text500s.Text) + CLng(Text200s.Text) + CLng(Text100s.Text) + CLng(Text50s.Text) + CLng(Text20s.Text) + CLng(Text10s.Text) + CLng(Text5s.Text)
        TextBoxAmts.Text = CLng(Text2000s.Text * 2000) + CLng(Text1000s.Text * 1000) + CLng(Text500s.Text * 500) + CLng(Text200s.Text * 200) + CLng(Text100s.Text * 100) + CLng(Text50s.Text * 50) + CLng(Text20s.Text * 20) + CLng(Text10s.Text * 10) + CLng(Text5s.Text * 5)


        TextBoxNotee.Text = CLng(Text2000e.Text) + CLng(Text1000e.Text) + CLng(Text500e.Text) + CLng(Text200e.Text) + CLng(Text100e.Text) + CLng(Text50e.Text) + CLng(Text20e.Text) + CLng(Text10e.Text) + CLng(Text5e.Text)
        TextBoxAmtExcess.Text = CLng(Text2000e.Text * 2000) + CLng(Text1000e.Text * 1000) + CLng(Text500e.Text * 500) + CLng(Text200e.Text * 200) + CLng(Text100e.Text * 100) + CLng(Text50e.Text * 50) + CLng(Text20e.Text * 20) + CLng(Text10e.Text * 10) + CLng(Text5e.Text * 5)


        txtdsnote.Text = CLng(TextBoxMNotes.Text) + CLng(TextBoxNotesF.Text) + CLng(TextBoxNotes.Text) + CLng(TextBoxNotee.Text)
        txtdsnoteamt.Text = CLng(TextBoxMAmt.Text) + CLng(TextBoxAmtF.Text) + CLng(TextBoxAmtExcess.Text) + CLng(TextBoxAmts.Text)
        Dim TotalAmt As Long
        TotalAmt = CLng(txtdsnoteamt.Text)

        Dim DespSlipAmt As Long
        DespSlipAmt = CLng(Session("DespSlipAmt"))


        'If Text1000M.Text = "0" And Text500M.Text = "0" And Text100M.Text = "0" And Text50M.Text = "0" And Text20M.Text = "0" And Text10M.Text = "0" And Text5M.Text = "0" And Text1000C.Text = "0" And Text500C.Text = "0" And Text100C.Text = "0" And Text50C.Text = "0" And Text20C.Text = "0" And Text10C.Text = "0" And Text5C.Text = "0" And RDShort.Checked = False And RDExcess.Checked = False And RDNA.Checked = True Or Text1000M.Text = "" Or Text500M.Text = "" Or Text100M.Text = "" Or Text50M.Text = "" Or Text20M.Text = "" Or Text10M.Text = "" Or Text5M.Text = "" Or Text1000C.Text = "" Or Text500C.Text = "" Or Text100C.Text = "" Or Text50C.Text = "" Or Text20C.Text = "" Or Text10C.Text = "" Or Text5C.Text = "" Then

        '    LblMsg.Text = "Please Input some Discrepancy Amount"
        '    LblMsg.ForeColor = Color.Red
        '    LblMsg.Visible = True


        'ElseIf RDShort.Checked = True Or RDExcess.Checked = True Or RDNA.Checked = True Then
        '    If Text1000rd.Text = "0" And Text500rd.Text = "0" And Text100rd.Text = "0" And Text50rd.Text = "0" And Text20rd.Text = "0" And Text10rd.Text = "0" And Text5rd.Text = "0" And Text1000M.Text = "0" And Text500M.Text = "0" And Text100M.Text = "0" And Text50M.Text = "0" And Text20M.Text = "0" And Text10M.Text = "0" And Text5M.Text = "0" And Text1000C.Text = "0" And Text500C.Text = "0" And Text100C.Text = "0" And Text50C.Text = "0" And Text20C.Text = "0" And Text10C.Text = "0" And Text5C.Text = "0" Or Text1000M.Text = "" Or Text500M.Text = "" Or Text100M.Text = "" Or Text50M.Text = "" Or Text20M.Text = "" Or Text10M.Text = "" Or Text5M.Text = "" Or Text1000C.Text = "" Or Text500C.Text = "" Or Text100C.Text = "" Or Text50C.Text = "" Or Text20C.Text = "" Or Text10C.Text = "" Or Text5C.Text = "" Then
        '        LblMsg.Text = "Please Input some Discrepancy Amount"
        '        LblMsg.ForeColor = Color.Red
        '        LblMsg.Visible = True
        '    ElseIf RDShort.Checked = True And RDExcess.Checked = False And RDNA.Checked = False And Text1000rd.Text = "0" And Text500rd.Text = "0" And Text100rd.Text = "0" And Text50rd.Text = "0" And Text20rd.Text = "0" And Text10rd.Text = "0" And Text5rd.Text = "0" Or Text1000rd.Text = "" Or Text500rd.Text = "" Or Text100rd.Text = "" Or Text50rd.Text = "" Or Text20rd.Text = "" Or Text10rd.Text = "" Or Text5rd.Text = "" Then

        '        LblMsg.Text = "Please Input some Shortage Discrepancy Amount"
        '        LblMsg.ForeColor = Color.Red
        '        LblMsg.Visible = True

        '    ElseIf RDShort.Checked = False And RDExcess.Checked = True And RDNA.Checked = False And Text1000rd.Text = "0" And Text500rd.Text = "0" And Text100rd.Text = "0" And Text50rd.Text = "0" And Text20rd.Text = "0" And Text10rd.Text = "0" And Text5rd.Text = "0" Or Text1000rd.Text = "" Or Text500rd.Text = "" Or Text100rd.Text = "" Or Text50rd.Text = "" Or Text20rd.Text = "" Or Text10rd.Text = "" Or Text5rd.Text = "" Then

        '        LblMsg.Text = "Please Input some Excess Discrepancy Amount"
        '        LblMsg.ForeColor = Color.Red
        '        LblMsg.Visible = True

        '    ElseIf TotalAmt > DespSlipAmt Then
        '        LblMsg.Text = "Total Amount Exceeds the Deposit Slip Amount"
        '        LblMsg.ForeColor = Color.Red
        '        LblMsg.Visible = True


        '    Else
        '        UpdateStop()
        '    End If
        'Else
        '    UpdateStop()
        'End If

        'If TotalAmt <= 0 Then
        '    LblMsg.Text = "Please Input some Discrepancy Amount"
        '    LblMsg.ForeColor = Color.Red
        '    LblMsg.Visible = True

        If TotalAmt > DespSlipAmt Then
            LblMsg.Text = "Total Amount Exceeds the Deposit Slip Amount"
            LblMsg.ForeColor = Color.Red
            LblMsg.Visible = True


        Else
            UpdateStop()
        End If


    End Sub

    Sub UpdateStop()
        Dim o As New BrinksArya.BusinessLogicLayer.StopEntry
        Dim oComman As New BrinksArya.BusinessLogicLayer.Common
        Dim ishort As Boolean
        Dim isDiscrepency As Boolean
        Dim isdeleted As Boolean
        Dim ival As Integer
        Dim pdate As String
        Dim result As Integer

        Try

            Dim STR As String
            STR = Text1000M.Text
            o.cdpidfk = Replace(CpdId, "'", "")
            If Text2000M.Text = "" Then
                o.M2000 = 0
            Else
                o.M2000 = Text2000M.Text
            End If


            If Text1000M.Text = "" Then
                o.M1000 = 0
            Else
                o.M1000 = Text1000M.Text
            End If


            If Text500M.Text = "" Then
                o.M500 = 0
            Else
                o.M500 = Text500M.Text
            End If

            If Text200M.Text = "" Then
                o.M200 = 0
            Else
                o.M200 = Text200M.Text
            End If

            If Text100M.Text = "" Then
                o.M100 = 0
            Else
                o.M100 = Text100M.Text
            End If


            If Text50M.Text = "" Then
                o.M50 = 0
            Else
                o.M50 = Text50M.Text
            End If


            If Text20M.Text = "" Then
                o.M20 = 0
            Else
                o.M20 = Text20M.Text
            End If

            If Text10M.Text = "" Then
                o.M10 = 0
            Else
                o.M10 = Text10M.Text
            End If


            If Text5M.Text = "" Then
                o.M5 = 0
            Else
                o.M5 = Text5M.Text
            End If


            If TextBoxMAmt.Text = "" Then
                o.MTotal = 0
            Else

                Dim MTotal As Long
                MTotal = o.M2000 * 2000 + o.M1000 * 1000 + o.M500 * 500 + o.M200 * 200 + o.M100 * 100 + o.M50 * 50 + o.M20 * 20 + o.M10 * 10 + o.M5 * 5
                o.MTotal = MTotal
            End If

            If Text2000C.Text = "" Then
                o.F2000 = 0
            Else
                o.F2000 = Text2000C.Text
            End If

            If Text1000C.Text = "" Then
                o.F1000 = 0
            Else
                o.F1000 = Text1000C.Text
            End If

            If Text500C.Text = "" Then
                o.F500 = 0
            Else
                o.F500 = Text500C.Text
            End If

            If Text200C.Text = "" Then
                o.F200 = 0
            Else
                o.F200 = Text200C.Text
            End If

            If Text100C.Text = "" Then
                o.F100 = 0
            Else
                o.F100 = Text100C.Text
            End If


            If Text50C.Text = "" Then
                o.F50 = 0
            Else
                o.F50 = Text50C.Text
            End If

            If Text20C.Text = "" Then
                o.F20 = 0
            Else
                o.F20 = Text20C.Text
            End If


            If Text10C.Text = "" Then
                o.F10 = 0
            Else
                o.F10 = Text10C.Text
            End If

            If Text5C.Text = "" Then
                o.F5 = 0
            Else
                o.F5 = Text5C.Text
            End If



            If TextBoxAmtF.Text = "" Then
                o.FTotal = 0
            Else
                Dim FTotal As Long
                FTotal = o.F2000 * 2000 + o.F1000 * 1000 + o.F500 * 500 + o.F200 * 200 + o.F100 * 100 + o.F50 * 50 + o.F20 * 20 + o.F10 * 10 + o.F5 * 5

                o.FTotal = FTotal
            End If

            If Text2000s.Text = "" Then
                o.s2000 = 0
            Else
                o.s2000 = Text2000s.Text
            End If

            If Text1000s.Text = "" Then
                o.s1000 = 0
            Else
                o.s1000 = Text1000s.Text
            End If

            If Text500s.Text = "" Then
                o.s500 = 0
            Else
                o.s500 = Text500s.Text
            End If

            If Text200s.Text = "" Then
                o.s200 = 0
            Else
                o.s200 = Text200s.Text
            End If

            If Text100s.Text = "" Then
                o.s100 = 0
            Else
                o.s100 = Text100s.Text
            End If
            If Text50s.Text = "" Then
                o.s50 = 0
            Else
                o.s50 = Text50s.Text
            End If

            If Text20s.Text = "" Then
                o.s20 = 0
            Else
                o.s20 = Text20s.Text
            End If

            If Text10s.Text = "" Then
                o.s10 = 0
            Else
                o.s10 = Text10s.Text
            End If

            If Text5s.Text = "" Then
                o.s5 = 0
            Else
                o.s5 = Text5s.Text
            End If

            If TextBoxAmts.Text = "" Then
                o.sTotal = 0
            Else
                Dim sTotal As Long
                sTotal = o.s2000 * 2000 + o.s1000 * 1000 + o.s500 * 500 + o.s200 * 200 + o.s100 * 100 + o.s50 * 50 + o.s20 * 20 + o.s10 * 10 + o.s5 * 5
                o.sTotal = sTotal
            End If

            'excess
            If Text2000e.Text = "" Then 'Added on 10/01/2017.                
                o.e2000 = 0
            Else
                o.e2000 = Text2000e.Text
            End If


            If Text1000e.Text = "" Then
                o.e1000 = 0
            Else
                o.e1000 = Text1000e.Text
            End If

            If Text500e.Text = "" Then
                o.e500 = 0
            Else
                o.e500 = Text500e.Text
            End If

            If Text200e.Text = "" Then
                o.e200 = 0
            Else
                o.e200 = Text200e.Text
            End If

            If Text100e.Text = "" Then
                o.e100 = 0
            Else
                o.e100 = Text100e.Text
            End If
            If Text50e.Text = "" Then
                o.e50 = 0
            Else
                o.e50 = Text50e.Text
            End If

            If Text20e.Text = "" Then
                o.e20 = 0
            Else
                o.e20 = Text20e.Text
            End If

            If Text10e.Text = "" Then
                o.e10 = 0
            Else
                o.e10 = Text10e.Text
            End If

            If Text5e.Text = "" Then
                o.e5 = 0
            Else
                o.e5 = Text5e.Text
            End If


            If TextBoxAmtExcess.Text = "" Then
                o.eTotal = 0
            Else
                Dim eTotal As Long
                eTotal = o.e2000 * 2000 + o.e1000 * 1000 + o.e500 * 500 + o.e200 * 200 + o.e100 * 100 + o.e50 * 50 + o.e20 * 20 + o.e10 * 10 + o.e5 * 5
                o.eTotal = eTotal
            End If


            ' end excess


            'If RDShort.Checked = True Then

            '    o.isShort = 0
            '    o.isDiscrepency = 1
            'ElseIf RDExcess.Checked = True Then
            '    o.isShort = 1
            '    o.isDiscrepency = 1

            'ElseIf RDNA.Checked = True Then
            '    o.isShort = 0
            '    o.isDiscrepency = 0

            'End If

            If TextBoxMNotes.Text = "" Then
                TextBoxMNotes.Text = "0"
            End If


            If TextBoxMAmt.Text = "" Then
                TextBoxMAmt.Text = "0"
            End If


            If TextBoxNotesF.Text = "" Then
                TextBoxNotesF.Text = "0"
            End If


            If TextBoxAmtF.Text = "" Then
                TextBoxAmtF.Text = "0"
            End If




            If TextBoxNotes.Text = "" Then
                TextBoxNotes.Text = "0"
            End If


            If TextBoxAmtExcess.Text = "" Then
                TextBoxAmtExcess.Text = "0"
            End If



            If txtdsnote.Text = "" Then
                txtdsnote.Text = "0"
            End If

            If txtdsnoteamt.Text = "" Then
                txtdsnoteamt.Text = "0"
            End If

            o.remarksdiscrep = TxtRemarks.Text
            o.addedbydiscrep = Session("userid")
            o.isdeleted = isdeleted
            result = o.UpdateCDPDiscrepStopData()

            If result = 0 Then


                'Text1000M.Text = "0"
                'Text500M.Text = "0"
                'Text100M.Text = "0"
                'Text50M.Text = "0"
                'Text20M.Text = "0"
                'Text10M.Text = "0"

                'Text1000C.Text = "0"
                'Text500C.Text = "0"
                'Text100C.Text = "0"
                'Text50C.Text = "0"
                'Text20C.Text = "0"
                'Text10C.Text = "0"

                'Text1000rd.Text = "0"
                'Text500rd.Text = "0"
                'Text100rd.Text = "0"
                'Text50rd.Text = "0"
                'Text20rd.Text = "0"
                'Text10rd.Text = "0"



                'TextBoxMNotes.Text = "0"
                'TextBoxNotesF.Text = "0"
                'TextBoxNoteSE.Text = "0"

                'TextBoxMAmt.Text = "0"
                'TextBoxAmtF.Text = "0"
                'TextBoxAmtE.Text = "0"

                'txtdsnote.Text = "0"
                'txtdsnoteamt.Text = "0"
                'TxtRemarks.Text = ""

                LblMsg.Text = "Record Updated Sucesfully"
                LblMsg.ForeColor = Color.Blue
                LblMsg.Visible = True

                'BtnUpdate.Visible = False



            End If





        Catch ex As Exception

        Finally
            o.Dispose()
            ' oComman.UpdateAllXml()
            oComman.Dispose()

        End Try
    End Sub


  
End Class
