Imports System.IO
Imports System.Text
Namespace Cencon
    Friend Class ReadWriteCenconFiles
        Inherits System.ComponentModel.Component

        Dim CenconInputFileName As String              ' input file name with extention
        Dim CenconOutputFileName As String             ' output file name with extention
        Dim CenconTempDirectory As String              ' temp working directory path
        Dim CenconServerDirectory As String            'Cencon server directory path

        Dim objCenconLinkTransRecord As CenconTransactionInfo
        ' Dim objCenconLinkDescRecord AsCenconLinkTransactionDescription
        Dim dsCenconDataTables As DataSet               'dataTable to store records
        Dim _commited As Boolean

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

            objCenconLinkTransRecord = New CenconTransactionInfo

            'Add any initialization after the InitializeComponent() call

        End Sub
        Protected Overloads Overrides Sub Finalize()
            DeleteFiles()
        End Sub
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
        Friend ReadOnly Property Commited()
            Get
                Return _commited
            End Get
        End Property
        Private Function SetFileName(ByVal inputFileExtention As String, ByVal outputFileExtention As String)
            Dim todaydate As DateTime = Now()
            Dim CenconFileName As New StringBuilder
            Dim fDate As String
            Dim fTime As String
            fDate = GetTwoDigitNumber(todaydate.Day) & GetTwoDigitNumber(todaydate.Month) & todaydate.Year
            fTime = GetTwoDigitNumber(todaydate.Hour) & GetTwoDigitNumber(todaydate.Minute) & todaydate.Second & todaydate.Millisecond
            CenconFileName.Append(fDate)
            CenconFileName.Append(fTime)
            AppendFileExtention(CenconFileName.ToString, inputFileExtention, outputFileExtention)
            CenconFileName = Nothing
        End Function
        Private Function AppendFileExtention(ByVal filename As String, ByVal InputfileExtention As String, ByVal OutputfileExtention As String)
            If filename.ToString = "" Or filename.Length < 1 Then
                CenconInputFileName = CStr(Rnd())
                CenconOutputFileName = CenconInputFileName
            End If
            'must be modified to Get file extention from XML congigration file. 
            CenconInputFileName = filename.Trim & Trim(InputfileExtention)
            CenconOutputFileName = filename.Trim & Trim(OutputfileExtention)
            '''''''''''''''''''''''''''''''''''''''''''''''
            CenconInputFileName.ToUpper()
            CenconOutputFileName.ToUpper()
        End Function
        Private Sub WriteToFile(ByVal Ifilename As String, ByVal dsCenconLINKTable As DataSet)
            Dim fw As FileStream = New FileStream(Ifilename, FileMode.Create)
            Dim w As BinaryWriter = New BinaryWriter(fw)

            Dim transReq As Short
            transReq = 0
            'Try
            dsCenconDataTables = dsCenconLINKTable
            Dim rRow As DataRow
            For Each rRow In dsCenconLINKTable.Tables("dtCenconTransTransReqInfo").Rows
                'objCenconLinkTransRecord.SetValue(0, 0, "01/03/2006", 1, 1, 1, 1, "123", "123", "123", "123", "123", "123", "123", "123", "123", "123", "123", "123", "123", "123", "123", "123", "123", "123", "123")
                objCenconLinkTransRecord.SetValue(rRow("transCode"), rRow("rc"), rRow("posted"), rRow("lmode"), rRow("seq"), rRow("calltype"), rRow("audit"), rRow("lockname"), rRow("route"), rRow("coverCe"), rRow("lockser"), rRow("id"), rRow("flmid"), rRow("flm2id"), rRow("combo"), rRow("combo2"), rRow("seal"), rRow("newflmid"), (rRow("newflm2id")), (rRow("nickname")), (rRow("subauth")), (rRow("subopen")), (rRow("subClosed")), (rRow("numsub")), (rRow("sealExpansion")), (rRow("expand")))
                WriteSingleTransRecord(w)
                If transReq = 0 Then transReq = rRow("transcode")
                'If transReq = Cencon_TRANS_TransactionCodes.CHANGE_ATM_DESCRIPTION Then
                '    Dim rRowDesc As DataRow
                '    Dim objCenconLinkDescRecord As NewCenconLinkTransactionDescription
                '    For Each rRowDesc In dsCenconLINKTable.Tables("dtTransReqDesc").Rows
                '        objCenconLinkDescRecord.SetValue(rRow("spare1"), rRow("transCode"), rRow("retCode"), objCenconLinkTransRecord.posted, rRow("req_count"), rRow("disp_id"), rRow("lockId"), rRow("atmId"), rRow("userId"), rRow("routeId"), rRow("tkId"), rRow("desc"), rRow("spare2"))
                '        WriteSingleDescRecord(objCenconLinkDescRecord, w)
                '    Next
                '    objCenconLinkDescRecord = Nothing
                'End If
            Next
            'Catch ex As System.IO.IOException
            '    If File.Exists(Ifilename) Then
            '        File.Delete(Ifilename)
            '    End If
            'Catch ex As Exception
            'Finally
            w.Close()
            fw.Close()
            'End Try
        End Sub
        Private Sub WriteSingleTransRecord(ByRef workingfile As BinaryWriter)
            objCenconLinkTransRecord.WriteToFile(workingfile)
        End Sub
        Private Sub WriteSingleDescRecord(ByVal obj As CenconAlternateTransaction, ByRef workingfile As BinaryWriter)
            obj.WriteToFile(workingfile)
        End Sub
#Region "ReadCenconFile Old Code 05-DEC-2008"
        'Private Function ReadCenconFile() As DataSet
        '    Dim fr As FileStream
        '    Dim r As BinaryReader
        '    Try
        '        Do
        '            System.Threading.Thread.Sleep(500)

        '            If File.Exists(Trim(CenconTempDirectory & "\" & CenconOutputFileName)) Then
        '                fr = New FileStream(Trim(CenconTempDirectory & "\" & CenconOutputFileName), FileMode.Open)
        '                r = New BinaryReader(fr)
        '                Dim transReq As Short
        '                Dim rrow As DataRow
        '                transReq = 0
        '                For Each rrow In dsCenconDataTables.Tables("dtCenconTransTransReqInfo").Rows
        '                    objCenconLinkTransRecord.SetCenconValue(CShort(r.ReadInt16), CShort(r.ReadInt16), CInt(r.ReadInt32), CShort(r.ReadInt16), CShort(r.ReadInt16), CShort(r.ReadInt16), CShort(r.ReadInt16), r.ReadChars(11), r.ReadChars(9), r.ReadChars(1), r.ReadChars(7), r.ReadChars(21), r.ReadChars(21), r.ReadChars(21), r.ReadChars(7), r.ReadChars(7), r.ReadChars(3), r.ReadChars(21), r.ReadChars(21), r.ReadChars(11), r.ReadChars(5), r.ReadChars(5), r.ReadChars(5), r.ReadChars(1), r.ReadChars(3), r.ReadChars(15))
        '                    objCenconLinkTransRecord.ReturnRow(rrow)
        '                    If transReq = 0 Then transReq = CShort(objCenconLinkTransRecord.transCode)
        '                Next
        '                Return dsCenconDataTables

        '            End If
        '        Loop While IsFileInUse(Trim(CenconTempDirectory & "\" & CenconOutputFileName)) = False
        '    Catch ex As System.IO.IOException
        '        File.SetAttributes(Trim(CenconTempDirectory & "\" & CenconOutputFileName), FileAttributes.Normal)
        '        r.Close()
        '        fr.Close()
        '        fr.Dispose()
        '        Dim ds1 As DataSet
        '        Return Nothing
        '    Catch ex As Exception
        '        Dim ds1 As DataSet
        '        Return ds1
        '    Finally
        '        r.Close()
        '        fr.Close()
        '        fr.Dispose()
        '    End Try
        'End Function
#End Region

#Region "ReadCenconFile New Code 05-DEC-2008"
        Private Function ReadCenconFile() As DataSet
            Dim fr As FileStream
            Dim r As BinaryReader

            Try
           
                If File.Exists(Trim(CenconTempDirectory & "\" & CenconOutputFileName)) Then
                    fr = New FileStream(Trim(CenconTempDirectory & "\" & CenconOutputFileName), FileMode.Open)
                    r = New BinaryReader(fr)
                    Dim transReq As Short
                    Dim rrow As DataRow
                    transReq = 0
                    For Each rrow In dsCenconDataTables.Tables("dtCenconTransTransReqInfo").Rows
                        objCenconLinkTransRecord.SetCenconValue(CShort(r.ReadInt16), CShort(r.ReadInt16), CInt(r.ReadInt32), CShort(r.ReadInt16), CShort(r.ReadInt16), CShort(r.ReadInt16), CShort(r.ReadInt16), r.ReadChars(11), r.ReadChars(9), r.ReadChars(1), r.ReadChars(7), r.ReadChars(21), r.ReadChars(21), r.ReadChars(21), r.ReadChars(7), r.ReadChars(7), r.ReadChars(3), r.ReadChars(21), r.ReadChars(21), r.ReadChars(11), r.ReadChars(5), r.ReadChars(5), r.ReadChars(5), r.ReadChars(1), r.ReadChars(3), r.ReadChars(15))
                        objCenconLinkTransRecord.ReturnRow(rrow)
                        If transReq = 0 Then transReq = CShort(objCenconLinkTransRecord.transCode)
                    Next
                    Return dsCenconDataTables

                End If

            Catch ex As System.IO.IOException
                File.SetAttributes(Trim(CenconTempDirectory & "\" & CenconOutputFileName), FileAttributes.Normal)
                System.Threading.Thread.Sleep(100)
            Catch ex As Exception
                Dim ds1 As DataSet
                Return ds1
            Finally
                If Not IsNothing(fr) Then
                    r.Close()
                    r = Nothing
                    fr.Dispose()
                    fr = Nothing
                End If
            End Try
        End Function
#End Region

        Private Function IsFileInUse(ByVal Filename As String) As Boolean
            Dim sf As System.IO.FileStream
            Try
                sf = New System.IO.FileStream(Filename, FileMode.Open, FileAccess.ReadWrite, FileShare.None)
                Return False
            Catch ex As System.IO.IOException
                Return False
                ex = Nothing
            Finally
                If Not IsNothing(sf) Then
                    sf.Close()
                    sf = Nothing
                End If
            End Try
        End Function
        Private Function GetFileFormCenconServer() As Boolean
            Dim foundfile As Boolean
            foundfile = False
            Try
                While Not foundfile
                    If File.Exists(Trim(CenconServerDirectory & "\" & CenconOutputFileName)) Then
                        Dim fi As New FileInfo(Trim(CenconServerDirectory & "\" & CenconOutputFileName))

                        If fi.Length = 211 Then
                            'File.Copy(Trim(CenconServerDirectory & "\" & CenconOutputFileName), Trim(CenconTempDirectory & "\" & CenconOutputFileName))
                            'File.SetAttributes(Trim(CenconTempDirectory & "\" & CenconOutputFileName), FileAttributes.Temporary)
                            'File.Delete(Trim(CenconServerDirectory & "\" & CenconOutputFileName))
                            foundfile = True
                        End If
                    End If
                End While
                Return foundfile
            Catch ex As Exception
                Dim ERR As String
                ERR = ex.Message

            Catch ex As System.Security.SecurityException
                Return foundfile
            Finally
                If File.Exists(Trim(CenconServerDirectory & "\" & CenconInputFileName)) Then
                    'PREM File.Delete(Trim(CenconServerDirectory & "\" & CenconInputFileName))
                End If
            End Try
        End Function
        Private Sub DeleteFiles()
            Try
                If File.Exists(Trim(CenconTempDirectory & "\" & CenconInputFileName)) Then
                    File.Delete(Trim(CenconTempDirectory & "\" & CenconInputFileName))
                End If
                If File.Exists(Trim(CenconTempDirectory & "\" & CenconOutputFileName)) Then
                    File.SetAttributes(Trim(CenconTempDirectory & "\" & CenconOutputFileName), FileAttributes.Temporary)
                    File.Delete(Trim(CenconTempDirectory & "\" & CenconOutputFileName))
                End If
            Catch ex As System.Security.SecurityException
            Catch ex As Exception
                Dim str As String
                str = ex.Message
                str = "0"
            End Try
        End Sub
        Friend Function commit() As Boolean
            Try
                If Not Directory.Exists(CenconServerDirectory) Then
                    Directory.CreateDirectory(CenconServerDirectory)
                End If
                'File.Copy(Trim(CenconTempDirectory & "\" & CenconInputFileName), Trim(CenconServerDirectory & "\" & CenconInputFileName)) 'prem
                'File.Copy(Trim(CenconServerDirectory & "\" & CenconInputFileName), Trim(CenconServerDirectory & "\" & CenconOutputFileName)) 'prem
                _commited = GetFileFormCenconServer()
                Return Commited
            Catch ex As System.Security.SecurityException
                _commited = False
                Return Commited
            Catch ex As Exception
                _commited = False
                Return Commited
            Finally
            End Try
        End Function
        Friend Function GetDataFromFile() As DataSet
            Dim _boolflg As Boolean = False
            Dim ds As New DataSet
            If Commited Then
                Do Until _boolflg = True
                    ds = ReadCenconFile()
                    If Not ds Is Nothing Then
                        _boolflg = True
                    End If
                Loop
                Return ds
            End If
        End Function
        'Public Overloads Sub GetLastCode(ByVal dispatcherID() As Char, ByVal request_count As Short, ByVal atm_id() As Char, ByVal user_id() As Char)
        'End Sub
        'TO MAKE FILE IN SPACIFIED LOCATION
        Friend Sub WriteTofile(ByVal dsCenconLinkDataSet As DataSet, ByVal TempDirectoryPath As String, ByVal CenconServerDirectoryPath As String, ByVal CenconInputFileExtention As String, ByVal CenconOutputFileExtention As String)
            SetFileName(CenconInputFileExtention, CenconOutputFileExtention) ' TO SET FILE NAME BASED ON DATE TIME INCLUDEING MILLISECONDS        
            CenconTempDirectory = Trim(TempDirectoryPath)
            CenconServerDirectory = Trim(CenconServerDirectoryPath)
            If Not Directory.Exists(CenconTempDirectory) Then
                Directory.CreateDirectory(CenconTempDirectory)
            End If
            If Directory.Exists(CenconTempDirectory) Then
                Dim Ifilename As String
                Ifilename = Trim(CenconTempDirectory & "\" & CenconInputFileName)
                Ifilename = Ifilename.ToUpper()
                WriteToFile(Ifilename, dsCenconLinkDataSet)
            End If
        End Sub



    End Class
End Namespace
