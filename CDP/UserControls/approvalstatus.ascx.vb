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
        End Sub

#End Region

        Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            'Put user code to initialize the page here
            DisableStatus()
           
            GetCXml()
            GetInCXml()
            'onclick="javascript:viewComplete(1)" 
            'onclick="javascript:viewPending(1)"             
        End Sub
        Sub GetCXml()
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BaXml/CDPStatusComplete.xml"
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

                        'lbComplete.Visible = True

                        i += dr(0)
                        Ttip += Convert.ToString(dr(1)).ToString & "-" & dr(0) & "'"
                    Next
                    lbComplete.Attributes.Add("Onclick", "return viewLinkComplete(1);")
                    lbComplete.Text = "Completed Stop-" & i
                    lbComplete.ToolTip = Ttip.Trim
                   
                    dt3.Dispose()
                End If
                ds.Dispose()
            End If
        End Sub
        Sub GetInCXml()
            Dim path As String = System.AppDomain.CurrentDomain.BaseDirectory & "BaXml/CDPStatusInComplete.xml"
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
                        'lbIncomplete.Visible = True

                        i += dr(0)
                        Ttip += Convert.ToString(dr(1)).ToString & "-" & dr(0) & "'"
                    Next
                    lbIncomplete.Attributes.Add("Onclick", "return viewLinkInComplete(1);")
                    lbIncomplete.Text = "Pending Stop-" & i
                    lbIncomplete.ToolTip = Ttip.Trim
                   
                    dt3.Dispose()
                End If
                ds.Dispose()
            End If
        End Sub
        Sub DisableStatus()
            lbComplete.Visible = False
            lbIncomplete.Visible = False
        End Sub

      
    End Class

End Namespace
