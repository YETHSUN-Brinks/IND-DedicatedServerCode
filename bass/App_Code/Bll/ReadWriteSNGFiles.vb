'*******************************************************************
'Created By     : Shyam Saraf
'Created On     : 07/12/2005
'Modified By    : 10/01/2006
'Modified On    : 
'Path           :
'Version        : 1.0
'Description    : This is a source code file 
'Copyright      : Binks Arya India Pvt. Ltd..
'*******************************************************************

'
' This Code is Reponsible for Reading And Writing Transaction Information into File and Getting The data
'
Imports System.IO
Imports System.Text
Friend Class ReadWriteSNGFiles
    Inherits System.ComponentModel.Component

    Dim SNGInputFileName As String              ' input file name with extention
    Dim SNGOutputFileName As String             ' output file name with extention
    Dim SNGTempDirectory As String              ' temp working directory path
    Dim SNGServerDirectory As String            ' SNG server directory path

    Dim objSNGLinkTransRecord As SNGLinkTransactionInfo
    Dim SNGTransCode As SNGTransactionCode

    Dim dsSNGDataTables As DataSet               'dataTable to store records
    Dim _commited As Boolean                     'To Trap Whether file reading writeing  is succesful or not
    Dim reqTimeOut As Double  'To Store req TimeOut In Seconds
    Dim TransCodeReq As Short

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


    'This Module Include Dispose Which Calls Delete File from Temporary Directory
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
        _commited = False

        objSNGLinkTransRecord = New SNGLinkTransactionInfo
        SNGTransCode = New SNGTransactionCode

        'Add any initialization after the InitializeComponent() call

    End Sub
    'Protected Overloads Overrides Sub Finalize()
    '    DeleteFiles()
    'End Sub
    'Component overrides dispose to clean up the component list.
    Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If Not (components Is Nothing) Then
                DeleteFiles()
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
    'Property to return Commited Flag Value
    Friend ReadOnly Property Commited()
        Get
            Return _commited
        End Get
    End Property

    

    '
    ' This Module is Used to make Unique File Name based on Current Date,Time including Millisecond
    ' This Module also appends Input,Output File extentions to FileName
    '
    Private Function SetFileName(ByVal inputFileExtention As String, ByVal outputFileExtention As String)
        Dim todaydate As DateTime = Now()
        Dim SNGFileName As New StringBuilder
        Dim fDate As String
        Dim fTime As String
        fDate = GetTwoDigitNumber(todaydate.Day) & GetTwoDigitNumber(todaydate.Month) & todaydate.Year
        fTime = GetTwoDigitNumber(todaydate.Hour) & GetTwoDigitNumber(todaydate.Minute) & todaydate.Second & todaydate.Millisecond
        SNGFileName.Append(fDate)
        SNGFileName.Append(fTime)
        AppendFileExtention(SNGFileName.ToString, inputFileExtention, outputFileExtention)
        SNGFileName = Nothing
    End Function
#Region "Original CODE AppendFileExtention()"
    '
    ' This Module also appends Input,Output File extentions to FileName which are set from SetFileName Function
    '
    Private Function AppendFileExtention(ByVal filename As String, ByVal InputfileExtention As String, ByVal OutputfileExtention As String)
        If filename.ToString = "" Or filename.Length < 1 Then
            SNGInputFileName = CStr(Rnd())
            SNGOutputFileName = SNGInputFileName
        End If
        'must be modified to Get file extention from XML congigration file. 
        SNGInputFileName = filename.Trim & Trim(InputfileExtention)
        SNGOutputFileName = filename.Trim & Trim(OutputfileExtention)
        '''''''''''''''''''''''''''''''''''''''''''''''
        SNGInputFileName.ToUpper()
        SNGOutputFileName.ToUpper()
    End Function
#End Region

#Region "Testing Code AppendFileExtention()"
    ''
    '' This Module also appends Input,Output File extentions to FileName which are set from SetFileName Function
    ''
    'Private Function AppendFileExtention(ByVal filename As String, ByVal InputfileExtention As String, ByVal OutputfileExtention As String)
    '    If filename.ToString = "" Or filename.Length < 1 Then
    '        SNGInputFileName = CStr(Rnd())
    '        SNGOutputFileName = SNGInputFileName
    '    End If
    '    'must be modified to Get file extention from XML congigration file. 
    '    SNGInputFileName = filename.Trim & Trim(InputfileExtention)
    '    If Flag = "CLOSE" Then SNGOutputFileName = "3101200900528890.REC"
    '    If Flag = "OPEN" Then SNGOutputFileName = "31012009005845703.REC"
    '    '''''''''''''''''''''''''''''''''''''''''''''''
    '    SNGInputFileName.ToUpper()
    '    SNGOutputFileName.ToUpper()
    'End Function
#End Region




    ' This Module is responsible for handling writting  of Transations to Input binary file 
    ' It reads data from Data Set and put it into Input file on Temporary Directory.
    '
    Private Sub WriteToFile(ByVal Ifilename As String, ByVal dsSNGLINKTable As DataSet)
        Dim fw As FileStream = New FileStream(Ifilename, FileMode.Create) 'to Create New File
        Dim w As BinaryWriter = New BinaryWriter(fw) 'To Create Binary file
        Dim transReq As Short 'Transation code for Handling Description 
        transReq = 0
        'to Get Data From Data Set And Put it into  File
        Try
            dsSNGDataTables = New DataSet                'To ItrateData From dataSet 
            dsSNGDataTables = dsSNGLINKTable
            Dim rRow As DataRow
            For Each rRow In dsSNGLINKTable.Tables("dtTransReqInfo").Rows

                objSNGLinkTransRecord.SetValue(rRow("transCode"), rRow("retCode"), rRow("posted"), rRow("reqcount"), rRow("dispid"), rRow("lockid"), rRow("atmid"), rRow("userid"), rRow("routeid"), rRow("tkid"), rRow("operdate"), rRow("operhour"), rRow("operhourlimit"), rRow("lockstat"), rRow("statret"), rRow("opercode"), rRow("operret"), rRow("operresult"), rRow("spare"))

                WriteSingleTransRecord(w) 'Write Single record to File

                If transReq = 0 Then transReq = rRow("transcode")
                'if Transaction Req Require Description Information 
                If transReq = SNGTransCode.CHANGE_ATM_DESCRIPTION Then
                    Dim rRowDesc As DataRow
                    Dim objSNGLinkDescRecord As New SNGLinkTransactionDescription
                    For Each rRowDesc In dsSNGLINKTable.Tables("dtTransReqDesc").Rows
                        'Copy Description Infomation Into Descrition Object to handle properlly from DataSet Description table
                        'objSNGLinkDescRecord.SetValue(rRow("spare1"), rRow("transCode"), rRow("retCode"), objSNGLinkTransRecord.posted, rRow("req_count"), rRow("disp_id"), rRow("lockId"), rRow("atmId"), rRow("userId"), rRow("routeId"), rRow("tkId"), rRow("desc"), rRow("spare2"))
                        objSNGLinkDescRecord.SetValue(rRow("transCode"), rRow("retCode"), objSNGLinkTransRecord.posted, rRow("req_count"), rRow("disp_id"), rRow("lockId"), rRow("atmId"), rRow("userId"), rRow("routeId"), rRow("tkId"), rRow("desc"), rRow("spare2"))

                        WriteSingleDescRecord(objSNGLinkDescRecord, w) 'Write Description Information to File
                    Next
                    objSNGLinkDescRecord = Nothing
                End If

            Next
        Catch ex As System.IO.IOException
            If File.Exists(Ifilename) Then
                ' File.Delete(Ifilename)
            End If
        Finally
            w.Close()
            fw.Close()
        End Try
    End Sub
    Private Sub WriteSingleTransRecord(ByRef workingfile As BinaryWriter)
        objSNGLinkTransRecord.WriteToFile(workingfile) ' Write Transaction Data into File 
    End Sub
    Private Sub WriteSingleDescRecord(ByVal obj As SNGLinkTransactionDescription, ByRef workingfile As BinaryWriter)
        obj.WriteToFile(workingfile) ' Write description Data into File 
    End Sub
    '
    ' To read Data From SNG File which is Placed in temporary Directory
    '
    Private Function ReadSNGFile() As DataSet
        Dim fr As FileStream   'Create File
        Dim r As BinaryReader   'Create Binary File
        System.Threading.Thread.Sleep(100)
        Try
            If File.Exists(Trim(SNGTempDirectory & "\" & SNGOutputFileName)) Then
                'If File.Exists(Trim(SNGTempDirectory & "\" & "31012009005845703.REC")) Then
                fr = New FileStream(Trim(SNGTempDirectory & "\" & SNGOutputFileName), FileMode.Open)
                'fr = New FileStream(Trim(SNGTempDirectory & "\" & "31012009005845703.REC"), FileMode.Open)
                r = New BinaryReader(fr)
                Dim reqCount As Short
                Dim rrow As DataRow


                reqCount = 0
                ' Read Data From Output file Based On Input Row Count
                For Each rrow In dsSNGDataTables.Tables("dtTransReqInfo").Rows
                    'Read File Into Transaction Object 
                    If TransCodeReq <> SNGTransCode.GET_ATM_INFORMATION Then
                        objSNGLinkTransRecord.SetSNGValue(CShort(r.ReadInt16), CShort(r.ReadInt16), CInt(r.ReadInt32), CShort(r.ReadInt16), r.ReadChars(21), r.ReadChars(21), r.ReadChars(21), r.ReadChars(21), r.ReadChars(21), r.ReadChars(21), r.ReadChars(9), r.ReadChars(3), r.ReadChars(3), r.ReadChars(3), r.ReadChars(3), r.ReadChars(9), r.ReadChars(9), r.ReadChars(3), r.ReadChars(2))
                        'Write Transaction Information into DataSet Transaction Table
                        objSNGLinkTransRecord.ReturnRow(rrow)

                        'to Trap How musch Transaction Req SNG Processd
                        If reqCount = 0 Then
                            reqCount = CShort(objSNGLinkTransRecord.reqCount)
                            If reqCount > 1 Then reqCount = reqCount - 1
                        End If
                    Else
                        reqCount = 1
                    End If

                    'Read Description Information From OutPut file into DataSet Description table

                    If TransCodeReq = SNGTransCode.GET_ATM_DESCRIPTION Or TransCodeReq = SNGTransCode.GET_ROUTE_DESCRIPTIION Or TransCodeReq = SNGTransCode.GET_ATM_INFORMATION Or TransCodeReq = SNGTransCode.GET_USER_INFORMATION Then
                        Dim dtDescTable As New DataTable
                        dtDescTable = dsSNGDataTables.Tables("dtTransReqDesc")
                        Dim rrowDesc As DataRow
                        Dim objSNGLinkDescRecord As New SNGLinkTransactionDescription
                        Dim i As Integer
                        'For i = 1 To reqCount
                        i = 1

                        While (1)
                            rrowDesc = dtDescTable.NewRow()
                            'Copy File Description row Into Descrition Object
                            objSNGLinkDescRecord.SetValue(CShort(r.ReadInt16), CShort(r.ReadInt16), CInt(r.ReadInt32), CShort(r.ReadInt16), r.ReadChars(21), r.ReadChars(21), r.ReadChars(21), r.ReadChars(21), r.ReadChars(21), r.ReadChars(21), r.ReadChars(41), r.ReadChars(3))
                            'Add Descrition info into Description Table
                            rrowDesc = objSNGLinkDescRecord.ReturnRow(rrowDesc)
                            dtDescTable.Rows.Add(rrowDesc)
                            reqCount = objSNGLinkDescRecord.reqCount
                            i = i + 1
                            If i > reqCount Then
                                Exit While
                            End If

                        End While
                        'Next i
                        objSNGLinkDescRecord = Nothing
                    End If
                Next
                Return dsSNGDataTables
            End If
        Catch ex As System.IO.IOException
            File.SetAttributes(Trim(SNGTempDirectory & "\" & SNGOutputFileName), FileAttributes.ReadOnly)
            System.Threading.Thread.Sleep(100)
        Catch ex As Exception
            Dim ds1 As DataSet
            Return ds1
        Finally
            If Not IsNothing(fr) Then
                r.Close()
                fr.Close()
                fr.Dispose()
            End If
        End Try
    End Function
    Private Function GetFileFormSNGServer() As Boolean
        Dim foundfile As Boolean

        Try
            Dim curTimeOut As DateTime
            curTimeOut = Now.AddSeconds(reqTimeOut)  ' How Much Second To Listen To SNG Server

            'Dim TimeOut As Double
            'TimeOut = 4
            While (True)
                If File.Exists(Trim(SNGServerDirectory & "\" & SNGOutputFileName)) Then
                    Call Delay(Trim(ConfigurationSettings.AppSettings("DELAY")))
                    'File.Copy(Trim(SNGServerDirectory & "\" & SNGOutputFileName), Trim(SNGTempDirectory & "\" & SNGOutputFileName))
                    'File.SetAttributes(Trim(SNGTempDirectory & "\" & SNGOutputFileName), FileAttributes.Temporary)
                    'File.Delete(Trim(SNGServerDirectory & "\" & SNGOutputFileName))
                    foundfile = True
                    Exit While
                End If

                ' To Implement Timer 
                ' To listen for out in SNG server for perticular Amount oF Time 
                If Now > curTimeOut Then
                    foundfile = False
                    Exit While
                End If


            End While
            Return foundfile
        Catch ex As Exception
            Dim er As String
            er = ex.Message
        Catch ex As System.Security.SecurityException
            Return foundfile
        Finally
            If File.Exists(Trim(SNGServerDirectory & "\" & SNGInputFileName)) Then

                '  File.Delete(Trim(SNGServerDirectory & "\" & SNGInputFileName))
            End If
        End Try
    End Function

    '
    'To Delete Files
    '

    Private Sub DeleteFiles()
        'Try
        '    SNGTransCode = Nothing
        '    objSNGLinkTransRecord = Nothing
        '    If File.Exists(Trim(SNGTempDirectory & "\" & SNGInputFileName)) Then
        '        File.Delete(Trim(SNGTempDirectory & "\" & SNGInputFileName))
        '    End If
        '    If File.Exists(Trim(SNGTempDirectory & "\" & SNGOutputFileName)) Then
        '        File.SetAttributes(Trim(SNGTempDirectory & "\" & SNGOutputFileName), FileAttributes.Temporary)
        '        File.Delete(Trim(SNGTempDirectory & "\" & SNGOutputFileName))
        '    End If
        'Catch ex As System.Security.SecurityException
        'Catch ex As Exception
        '    Dim str As String
        '    str = ex.Message
        '    str = "0"
        'End Try
    End Sub
    '
    'This Module Coopy Input file from Temporary Directory from SNG Directory
    '
    Friend Function Commit(ByVal TimeOut As Double) As Boolean
        Try
            reqTimeOut = 2  ' Set Reqesttime Out minimum at 2 Second
            If TimeOut > 2 Then
                reqTimeOut = TimeOut  ' Set Specified Time Out
            End If
            Commit = False
            _commited = False

            'Copy File to SNG Server Path 
            'Listen for perticular amount of Time before TimeOut
            'If Not Directory.Exists(SNGServerDirectory) Then
            ' File.Copy(Trim(SNGTempDirectory & "\" & SNGInputFileName), Trim(SNGServerDirectory & "\" & SNGInputFileName))
            ' Get File From SNG Server By continue Looking it for perticular amount of Time


            '_commited = GetFileFormSNGServer()
            _commited = True

            'End If

            Return Commited
        Catch ex As Exception

        End Try
    End Function
    '
    ' To read Data From OutPut File In dataSet Tables
    '
    Friend Function GetDataFromFile() As DataSet
        Dim _boolflg As Boolean = False
        Dim ds As New DataSet
        If Commited Then
            Do Until _boolflg = True
                ds = ReadSNGFile()  'Call Read SNG File Function 
                If Not ds Is Nothing Then
                    _boolflg = True
                End If
            Loop
            Return ds
        End If
    End Function
    '   
    'TO Copy Transaction req into Binary File any Keep it Into Temporary Directory Untile Not Commited
    '
    Friend Sub WriteTofile(ByVal dsSNGLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal SNGServerDirectoryPath As String, ByVal SNGInputFileExtention As String, ByVal SNGOutputFileExtention As String, ByVal TransCode As Short)
        TransCodeReq = TransCode
        SetFileName(SNGInputFileExtention, SNGOutputFileExtention)  ' TO SET FILE NAME BASED ON DATE TIME INCLUDEING MILLISECONDS        
        SNGTempDirectory = Trim(TempDirectoryPath)
        SNGServerDirectory = Trim(SNGServerDirectoryPath)
        If Not Directory.Exists(SNGTempDirectory) Then
            Directory.CreateDirectory(SNGTempDirectory)
        End If
        If Directory.Exists(SNGTempDirectory) Then
            Dim Ifilename As String
            Ifilename = Trim(SNGTempDirectory & "\" & SNGInputFileName)
            Ifilename = Ifilename.ToUpper()
            WriteToFile(Ifilename, dsSNGLinkDataSet)
        End If
    End Sub
    Sub Delay(ByVal DelaySeconds As Integer)
        Dim SecCount, Sec2, Sec1 As Integer
        SecCount = 0
        Sec2 = 0
        While SecCount < DelaySeconds + 1
            Sec1 = Now.Second
            If Sec1 <> Sec2 Then
                Sec2 = Now.Second
                SecCount = SecCount + 1
            End If
        End While
    End Sub

End Class
