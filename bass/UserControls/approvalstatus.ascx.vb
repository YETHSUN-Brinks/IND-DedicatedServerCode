Imports System
Imports System.Web
Imports System.Text


Namespace BASS

    Public Class approvalstatus
        Inherits System.Web.UI.UserControl

#Region " Web Form Designer Generated Code "

        'This call is required by the Web Form Designer.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()

        End Sub

        Private Sub Page_Init(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Init
            'CODEGEN: This method call is required by the Web Form Designer
            'Do not modify it using the code editor.
            InitializeComponent()
            ' GetAtmOpenLockXml()
        End Sub

#End Region
       
        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            DisableStatus()

            If ConfigurationManager.AppSettings("servername1") <> "Live" Then
                Stopcount()
                GetXml()
                GetAtmOpenLockXml() ' Commented while updateing on 10.195.20.9
                GetAtmCloseLockXml() ' Commented while updateing on 10.195.20.9
                GetAtmNotCloseLockXml() ' Commented while updateing on 10.195.20.9
                GetAtmReasignLockXml() ' Commented while updateing on 10.195.20.9
                GetEmpRejectedXml()
                GetEmpApproveXml()
                GetEmpTerminateApproveXml()
                GetUpdateCounter("BaXml/TerminateEmpReject.xml", "Term Emp Reject-", "hlempterminaterej")
            Else
                Me.lblheader.Visible = True
                Me.lblheader.Text = "&nbsp;"
                'Me.lblheader.Text = ">>Home"
            End If


        End Sub
        Public Overrides Sub DataBind()
            MyBase.DataBind()
            GetAtmOpenLockXml()
        End Sub

        Sub GetXml()
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BaXml/AtmStatus.xml"
            If Not Session("BRANCH_IDS_ATM") Is Nothing Then
                Dim ds As New DataSet
                Dim dt3 As New DataTable
                Dim dt4 As New DataTable
                Dim dt5 As New DataTable
                Dim dt6 As New DataTable
                Dim dt7 As New DataTable
                Dim dt8 As New DataTable
                Dim dt9 As New DataTable
                Dim Ttip As String
                Dim i As Integer


                Dim dr As DataRow
                Dim str As String = ""
                Dim ar As New ArrayList
                ds.ReadXml(path)

                If ds.Tables.Count > 0 Then

                    'For Atm TakenOver

                    dt3 = ds.Tables(0)
                    i = 0
                    Ttip = ""
                    For Each dr In dt3.Select(Session("BRANCH_IDS_ATM") & " and statusid=3")
                        hlato.Visible = True
                        i += dr(0)
                        Ttip += Convert.ToString(dr(2)).ToString & "-" & dr(0) & Environment.NewLine
                    Next
                    hlato.Text = "TO-" & i
                    hlato.ToolTip = Ttip.Trim
                    dt3.Dispose()

                    'For Atm HandOver 

                    dt4 = ds.Tables(0)
                    i = 0
                    Ttip = ""
                    For Each dr In dt4.Select(Session("BRANCH_IDS_ATM") & " and statusid=4")
                        hlaho.Visible = True
                        i += dr(0)
                        Ttip += Convert.ToString(dr(2)).ToString & "-" & dr(0) & "'"
                    Next
                    hlaho.Text = "HO-" & i
                    hlaho.ToolTip = Ttip
                    dt4.Dispose()

                    ' For Atm Transfer
                    dt5 = ds.Tables(0)
                    i = 0
                    Ttip = ""
                    For Each dr In dt5.Select(Session("BRANCH_IDS_ATM") & " and statusid=5")
                        hlatr.Visible = True
                        i += dr(0)
                        Ttip += Convert.ToString(dr(2)).ToString & "-" & dr(0) & "'"
                    Next
                    hlatr.Text = "TrTo-" & i
                    hlatr.ToolTip = Ttip
                    dt5.Dispose()

                    ' For Atm Hold
                    dt6 = ds.Tables(0)
                    i = 0
                    Ttip = ""
                    For Each dr In dt6.Select(Session("BRANCH_IDS_ATM") & " and statusid=6")
                        hlahold.Visible = True
                        i += dr(0)
                        Ttip += Convert.ToString(dr(2)).ToString & "-" & dr(0) & "'"
                    Next
                    hlahold.Text = "Hold-" & i
                    hlahold.ToolTip = Ttip
                    dt6.Dispose()

                    ' For Atm Resume
                    dt7 = ds.Tables(0)
                    i = 0
                    Ttip = ""
                    For Each dr In dt7.Select(Session("BRANCH_IDS_ATM") & " and statusid=7")
                        hlaresume.Visible = True
                        i += dr(0)
                        Ttip += Convert.ToString(dr(2)).ToString & "-" & dr(0) & "'"
                    Next
                    hlaresume.Text = "Resume-" & i
                    hlaresume.ToolTip = Ttip
                    dt7.Dispose()

                    ' For Atm Rejected
                    dt9 = ds.Tables(0)
                    i = 0
                    Ttip = ""
                    For Each dr In dt9.Select(Session("BRANCH_IDS_ATM") & " and statusid=9")
                        hlatmrej.Visible = True
                        i += dr(0)
                        Ttip += Convert.ToString(dr(2)).ToString & "-" & dr(0) & "'"
                    Next
                    hlatmrej.Text = "Rej-" & i
                    hlatmrej.ToolTip = Ttip
                    dt9.Dispose()

                    ' For Atm Replace
                    dt8 = ds.Tables(0)
                    i = 0
                    Ttip = ""
                    For Each dr In dt8.Select(Session("BRANCH_IDS_ATM") & " and statusid=8")
                        hlreplace.Visible = True
                        i += dr(0)
                        Ttip += Convert.ToString(dr(2)).ToString & "-" & dr(0) & "'"
                    Next
                    hlreplace.Text = "Rep-" & i
                    hlreplace.ToolTip = Ttip
                    dt8.Dispose()
                End If
                ds.Dispose()
            End If

        End Sub
        Sub GetAtmOpenLockXml()
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BaXml/AtmLockOpen.xml"
            If Not Session("BRANCH_IDS_ATM") Is Nothing Then
                Dim ds As New DataSet
                Dim dt3 As New DataTable

                Dim Ttip As String
                Dim i As Integer

                Dim dr As DataRow
                Dim str As String = ""
                Dim ar As New ArrayList
                ds.ReadXml(path)

                If ds.Tables.Count > 0 Then

                    'For Atm Open Lock
                    dt3 = ds.Tables(0)
                    Dim mhcount As Integer = 0
                    Dim sngcount As Integer = 0
                    For Each dr In dt3.Select("upperlocktypeid=2")
                        mhcount += dr("qty")
                    Next
                    For Each dr In dt3.Select("upperlocktypeid=3")
                        sngcount += dr("qty")
                    Next
                    i = 0
                    Ttip = ""
                    Ttip += " MH = (" & mhcount & ")  SNG = (" & sngcount & ")" & Environment.NewLine
                    For Each dr In dt3.Select(Session("BRANCH_IDS_ATM"))
                        hlopenlock.Visible = True
                        i += dr(0)
                        Ttip += Convert.ToString(dr(1)).ToString & "-" & dr(0) & "'"
                    Next
                    hlopenlock.Text = "ToOpen-" & i
                    hlopenlock.ToolTip = Ttip.Trim
                   
                    dt3.Dispose()
                End If
                ds.Dispose()
            End If
        End Sub
        Sub GetAtmCloseLockXml()
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BaXml/AtmLockClose.xml"
            If Not Session("BRANCH_IDS_ATM") Is Nothing Then
                Dim ds As New DataSet
                Dim dt3 As New DataTable

                Dim Ttip As String
                Dim i As Integer

                Dim dr As DataRow
                Dim str As String = ""
                Dim ar As New ArrayList
                ds.ReadXml(path)

                If ds.Tables.Count > 0 Then

                    'For Atm Open Lock
                    dt3 = ds.Tables(0)
                    i = 0
                    Ttip = ""

                    For Each dr In dt3.Select(Session("BRANCH_IDS_ATM"))
                        hlcloselock.Visible = True
                        i += dr(0)
                        Ttip += Convert.ToString(dr(1)).ToString & "-" & dr(0) & "'"
                    Next
                    hlcloselock.Text = "ToClose-" & i
                    hlcloselock.ToolTip = Ttip.Trim
                    dt3.Dispose()
                End If
                ds.Dispose()
            End If
        End Sub

        Sub GetAtmNotCloseLockXml()
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BaXml/AtmLockNotClose.xml"
            If Not Session("BRANCH_IDS_ATM") Is Nothing Then
                Dim ds As New DataSet
                Dim dt3 As New DataTable

                Dim Ttip As String
                Dim i As Integer

                Dim dr As DataRow
                Dim str As String = ""
                Dim ar As New ArrayList
                ds.ReadXml(path)

                If ds.Tables.Count > 0 Then

                    'For Atm Open Lock
                    dt3 = ds.Tables(0)
                    i = 0
                    Ttip = ""
                    For Each dr In dt3.Select(Session("BRANCH_IDS_ATM"))
                        hlnotcloselock.Visible = True
                        i += dr(0)
                        Ttip += Convert.ToString(dr(1)).ToString & "-" & dr(0) & "'"
                    Next
                    hlnotcloselock.Text = "Error Lock-" & i
                    hlnotcloselock.ToolTip = Ttip.Trim
                    dt3.Dispose()
                End If
                ds.Dispose()
            End If
        End Sub
        Sub GetAtmReasignLockXml()
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BaXml/AtmLockReasign.xml"
            If Not Session("BRANCH_IDS_ATM") Is Nothing Then
                Dim ds As New DataSet
                Dim dt3 As New DataTable

                Dim Ttip As String
                Dim i As Integer

                Dim dr As DataRow
                Dim str As String = ""
                Dim ar As New ArrayList
                ds.ReadXml(path)

                If ds.Tables.Count > 0 Then

                    'For Atm Open Lock
                    dt3 = ds.Tables(0)
                    i = 0
                    Ttip = ""
                    For Each dr In dt3.Select(Session("BRANCH_IDS_ATM"))
                        hlreasign.Visible = True
                        i += dr(0)
                        Ttip += Convert.ToString(dr(1)).ToString & "-" & dr(0) & "'"
                    Next
                    hlreasign.Text = "ReassignL-" & i
                    hlreasign.ToolTip = Ttip.Trim
                    dt3.Dispose()
                End If
                ds.Dispose()
            End If
        End Sub
        Sub GetEmpRejectedXml()
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BaXml/EmpStatus.xml"
            If Not Session("BRANCH_IDS_ATM") Is Nothing Then
                Dim ds As New DataSet
                Dim dt3 As New DataTable

                Dim Ttip As String
                Dim i As Integer

                Dim dr As DataRow
                Dim str As String = ""
                Dim ar As New ArrayList
                ds.ReadXml(path)

                If ds.Tables.Count > 0 Then

                    'For Atm Open Lock
                    dt3 = ds.Tables(0)
                    i = 0
                    Ttip = ""
                    For Each dr In dt3.Select(Session("BRANCH_IDS_ATM"))
                        hlemprej.Visible = True
                        i += dr(0)
                        Ttip += Convert.ToString(dr(2)).ToString & "-" & dr(0) & "'"
                    Next
                    hlemprej.Text = "Rej Emp-" & i
                    hlemprej.ToolTip = Ttip.Trim
                    dt3.Dispose()
                End If
                ds.Dispose()
            End If
        End Sub
        Sub GetEmpApproveXml()
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BaXml/EmpApprove.xml"
            If Not Session("BRANCH_IDS_ATM") Is Nothing Then
                Dim ds As New DataSet
                Dim dt3 As New DataTable

                Dim Ttip As String
                Dim i As Integer

                Dim dr As DataRow
                Dim str As String = ""
                Dim ar As New ArrayList
                ds.ReadXml(path)

                If ds.Tables.Count > 0 Then

                    'For Atm Open Lock
                    dt3 = ds.Tables(0)
                    i = 0
                    Ttip = ""
                    For Each dr In dt3.Select(Session("BRANCH_IDS_ATM"))
                        hlempapp.Visible = True
                        i += dr(0)
                        Ttip += Convert.ToString(dr(2)).ToString & "-" & dr(0) & "'"
                    Next
                    hlempapp.Text = "Emp Approve-" & i
                    hlempapp.ToolTip = Ttip.Trim
                    dt3.Dispose()
                End If
                ds.Dispose()
            End If
        End Sub

        Sub DisableStatus()
            hlreplace.Visible = False
            hlatmrej.Visible = False
            hlaresume.Visible = False
            hlahold.Visible = False
            hlatr.Visible = False
            hlato.Visible = False
            hlaho.Visible = False
            hlcloselock.Visible = False
            hlopenlock.Visible = False
            hlnotcloselock.Visible = False
            hlreasign.Visible = False
            hlemprej.Visible = False
            hlempapp.Visible = False

            'Added By Chetan 
            'Me.hlempterminateapp.Visible = False
            Me.hlempterminaterej.Visible = False
        End Sub

        'Added by chetan on 30-May-2007
        Public Sub GetEmpTerminateApproveXml()
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BaXml/TerminateEmpApprove.xml"
            If Not Session("BRANCH_IDS_ATM") Is Nothing Then
                Dim ds As New DataSet
                Dim dt3 As New DataTable

                Dim Ttip As String
                Dim i As Integer

                Dim dr As DataRow
                Dim str As String = ""
                Dim ar As New ArrayList
                ds.ReadXml(path)

                If ds.Tables.Count > 0 Then

                    'For Atm Open Lock
                    dt3 = ds.Tables(0)
                    i = 0
                    Ttip = ""
                    For Each dr In dt3.Select(Session("BRANCH_IDS_ATM"))
                        hlempapp.Visible = True
                        i += dr(0)
                        Ttip += Convert.ToString(dr(2)).ToString & "-" & dr(0) & "'"
                    Next
                    hlempterminateapp.Text = "Ter.Emp Appr-" & i
                    hlempterminateapp.ToolTip = Ttip.Trim
                    dt3.Dispose()
                End If
                ds.Dispose()
            End If
        End Sub
        Public Sub GetUpdateCounter(ByVal XmlFileName As String, ByVal Message As String, ByVal HL As String)
            Dim HLName As HyperLink = CType(Me.FindControl(HL), HyperLink)
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & XmlFileName
            If Not Session("BRANCH_IDS_ATM") Is Nothing Then
                Dim ds As New DataSet
                Dim dt3 As New DataTable

                Dim Ttip As String
                Dim i As Integer

                Dim dr As DataRow
                Dim str As String = ""
                Dim ar As New ArrayList
                ds.ReadXml(path)

                If ds.Tables.Count > 0 Then

                    'For Atm Open Lock
                    dt3 = ds.Tables(0)
                    i = 0
                    Ttip = ""
                    For Each dr In dt3.Select(Session("BRANCH_IDS_ATM"))
                        HLName.Visible = True
                        i += dr(0)
                        Ttip += Convert.ToString(dr(2)).ToString & "-" & dr(0) & "'"
                    Next
                    HLName.Text = Message & i
                    HLName.ToolTip = Ttip.Trim
                    dt3.Dispose()
                End If
                ds.Dispose()
            End If
        End Sub

        Public Sub DisabledStatus1(ByVal HlString As String)
            Dim HL As HyperLink = CType(Me.FindControl(HlString), HyperLink)
            HL.Visible = False
        End Sub

        Public Sub Stopcount()
            Dim takeoverstopscount As DataSet = GetStops()
            If takeoverstopscount.Tables(0).Rows.Count > 0 Then
                hltakeoverstops.Text = "Stop To-" & takeoverstopscount.Tables(0).Rows.Count
            Else
                hltakeoverstops.Text = "Stop To-" & takeoverstopscount.Tables(0).Rows.Count

            End If
        End Sub
        Public Function GetStops() As DataSet

            'and branchid=" & Session("branchid")
            Dim SqlQuery As String = "Select * from T_Stop where statusid=100 "
            Return BAIPL.DataAccessLayer.SqlHelper.ExecuteDataset(ConfigurationManager.AppSettings("connectionString"), CommandType.Text, SqlQuery)

        End Function

    End Class


End Namespace
