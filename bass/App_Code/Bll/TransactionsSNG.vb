
'*******************************************************************
'Created By     : Shyam Saraf
'Created On     : 07/12/2005
'Modified By    : 
'Modified On    : 
'Path           :
'Version        : 1.0
'Description    : This is a source code file 
'Copyright      : Binks Arya India Pvt. Ltd..
'*******************************************************************
'
'This Class Provide Operation on SNG  
' 
Imports System.Data
Namespace BAIPL.SNG
    Public Class Transactions
        Inherits System.ComponentModel.Component
        Private transReq As Short
        Dim SNGTransCode As SNGTransactionCode
        Public _istimeout As Boolean
        Public Overloads Property istimeout() As Boolean
            Get
                Return _istimeout
            End Get
            Set(ByVal Value As Boolean)
                _istimeout = Value
            End Set
        End Property

        'Remove Below Written Code
        Private _flag As String

        Public Property Flag() As String
            Get
                Return _flag
            End Get
            Set(ByVal value As String)
                _flag = value
            End Set
        End Property
        ''''''''''''''''''''''''''''
#Region " Component Designer generated code "

        Public Sub New(ByVal Container As System.ComponentModel.IContainer)
            MyClass.New()

            'Required for Windows.Forms Class Composition Designer support
            Container.Add(Me)
        End Sub

        Public Sub New()
            MyBase.New()

            'This call is required by the Component Designer.
            InitializeComponent()

            'Add any initialization after the InitializeComponent() call
            SNGTransCode = New SNGTransactionCode
        End Sub

        'Component overrides dispose to clean up the component list.
        Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Not (components Is Nothing) Then
                    components.Dispose()
                End If
            End If
            MyBase.Dispose(disposing)

        End Sub

        'Required by the Component Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Component Designer
        'It can be modified using the Component Designer.
        'Do not modify it using the code editor.
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            components = New System.ComponentModel.Container
        End Sub

#End Region

#Region "Transaction Methods"
        Public Overloads Function OpenLock(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.OPEN_LOCK)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function

        Public Overloads Function ResetTamper(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.RESET_TAMPER)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function

        Public Overloads Function ResetUserKey(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.RESET_USER_KEY)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function OpenRoute(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.OPEN_ROUTE)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function GetLastCode(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.GET_LAST_CODE)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function CloseCode(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.CLOSE_CODE)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function CloseRoute(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.CLOSE_ROUTE)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function GetLockStatus(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.GET_LOCK_STATUS)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function GetAtmStatus(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.GET_ATM_STATUS)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function GetAtmDesription(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.GET_ATM_DESCRIPTION)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function ChangeAtmDescription(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.CHANGE_ATM_DESCRIPTION)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function

        Public Overloads Function GetRouteDescription(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.GET_ROUTE_DESCRIPTIION)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function GetUserStatus(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.GET_USER_STATUS)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function ReassignCode(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.REASSIGN_CODE)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function OpenLockNoTouchKey(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.OPEN_LOCK_NO_TOUCH_KEY)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function OpenRouteNoTouchKey(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.OPEN_ROUTE_NO_TOUCH_KEY)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function CloseCodeNoTouchKey(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.CLOSE_CODE_NO_TOUCH_KEY)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function ReassignCodeNoTouchKey(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.REASSIGN_CODE_NO_TOUCH_KEY)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function OpenLockNow2(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.OPEN_LOCK_NOW_2)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function GetUserInformation(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.GET_USER_INFORMATION)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function GetAtmInformation(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.GET_ATM_INFORMATION)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function GetLastCodeNoTouchKey(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.GET_LAST_CODE_NO_TOUCH_KEY)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function OpenLockNow(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.OPEN_LOCK_NOW)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function ReturnLastCodeForAtm(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.RETURN_LAST_CODE_FOR_ATM)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function ReturnOpenCodesForAtm(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.RETURN_OPEN_CODES_FOR_ATM)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function OpenLockB(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.OPEN_LOCK_B)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function ResetTamperB(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.RESET_TAMPER_B)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function ResetUserTouchKeyB(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.RESET_USER_TOUCH_KEY_B)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function GetLastCodeB(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.GET_LAST_CODE_B)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function CloseCodeB(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.CLOSE_CODE_B)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function OpenLockNoTouchKeyB(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.OPEN_LOCK_NO_TOUCH_KEY_B)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function GetLastCodeNoTouchKeyB(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.GET_LAST_CODE_NO_TOUCH_KEY_B)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function OpenLockNowB(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet

            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.OPEN_LOCK_NOW_B)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function OpenLocKNow2B(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.OPEN_LOCK_NOW_2_B)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
        Public Overloads Function ReturnLastCodeForLock(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.RETURN_LAST_CODE_FOR_LOCK)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function

        Public Overloads Function ReturnOpenCodesForLock(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.RETURN_OPEN_CODES_FOR_LOCK)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function

        Public Overloads Function CloseCodeNoTouchKeyB(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Call SetTransCode(dsSNGLinkDataSet, SNGTransCode.CLOSE_CODE_NO_TOUCH_KEY_B)
            Return ReadWriteSNGData(dsSNGLinkDataSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, TimeOutSeconds)
        End Function
#End Region
        Private Sub SetTransCode(ByRef ds As DataSet, ByVal TransCode As Short)
            Dim rrow As DataRow
            transReq = TransCode
            For Each rrow In ds.Tables(0).Rows
                rrow(0) = TransCode
            Next
        End Sub
        Private Function ReadWriteSNGData(ByVal dsSNGLinkDataTableSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TimeOutSeconds As Double) As DataSet
            Dim rw As New ReadWriteSNGFiles

            ''Dummy
            'rw.Flag = Flag
            ''''''

            rw.WriteToFile(dsSNGLinkDataTableSet, TempDirectoryPath, SNGServerDirectoryPath, SNGInputFileExtention, SNGOutputFileExtention, transReq)
            istimeout = rw.Commit(TimeOutSeconds)

            If rw.Commited Then
                Return rw.GetDataFromFile()
            Else
                Return SNGTransLinkTables.SNGLinkTransactionTable
            End If
            
            rw.Dispose()
            dsSNGLinkDataTableSet.Dispose()
            SNGTransCode = Nothing


        End Function
    End Class
End Namespace

