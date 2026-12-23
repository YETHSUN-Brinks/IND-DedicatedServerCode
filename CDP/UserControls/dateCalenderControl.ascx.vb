Namespace BASS

    Public Class dateCalenderControl
        Inherits System.Web.UI.UserControl
        Private _datevalue As String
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

            'If Not Page.IsPostBack Then
            'If (_datevalue Is Nothing Or Trim(_datevalue) = "") Then _datevalue = Request.Form("datevalue")
            If Not (Request.Form("datevalue") Is Nothing Or Trim(Request.Form("datevalue")) = "") Then _datevalue = Request.Form("datevalue")

            ' End If
        End Sub

        Public Property DateValue() As String
            Get
                ' _datevalue = Request.Form("datevalue")
                If (_datevalue Is Nothing Or Trim(_datevalue) = "") Then Return String.Empty Else Return _datevalue
            End Get
            Set(ByVal Value As String)
                _datevalue = Value
                '= _datevalue
            End Set

        End Property
    End Class

End Namespace
