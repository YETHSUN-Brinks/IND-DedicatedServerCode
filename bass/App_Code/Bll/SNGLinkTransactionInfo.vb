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
' This Class is reponsible for Represeting SNG Transaction Record Structure  
'
Imports System.io
Imports System.text
Public Class SNGLinkTransactionInfo
    Dim _transCode As Short             ' Transaction code                                     2 byte long
    Dim _retCode As Short               ' Transaction return code                              2 byte long
    Dim _posted As Integer               ' Time Posted  '                                        4 byte 
    Dim _reqCount As Short              ' Number of Sequential Records to process              2 byte long
    Dim _dispId(20) As Char              ' Dispatcher ID or Site Name                size 21 - 21 byte long last char must be null
    Dim _lockId(20) As Char             ' Lock ID                                   size 21 - 21 byte long last char must be null
    Dim _atmId(20) As Char              ' ATM ID                                    size 21 - 21 byte long last char must be null
    Dim _userId(20) As Char             ' User Employee ID                          size 21 - 21 byte long last char must be null
    Dim _routeId(20) As Char            ' Route ID                                  size 21 - 21 byte long last char must be null
    Dim _tkId(20) As Char               ' Touch Key ID                              size 21 - 21 byte long last char must be null 
    Dim _operDate(8) As Char            ' Operation start date DDMMYYYY             size  9 -  9 byte  long last char must be null
    Dim _operHour(2) As Char            ' operation start hourHH format             size  3 -  3 byte  long last char must be null   
    Dim _operHourLimit(2) As Char      ' Operation hour time block limit HH format size  3 -  3 byte  long last char must be null   
    Dim _lockStat(2) As Char            ' Lock status                               size  3 -  3 byte  long last char must be null   
    Dim _statRet(2) As Char             ' Status returned                           size  3 -  3 byte  long last char must be null   
    Dim _operCode(8) As Char            ' Operation code                            size  9 -  9 byte  long last char must be null   
    Dim _operRet(8) As Char             ' Operation code returned                   size  9 -  9 byte  long last char must be null   
    Dim _operResult(2) As Char          ' Operation result                          size  3 -  3 byte  long last char must be null   
    Dim _spare(1) As Char
    Public Sub New()

    End Sub
    Public Sub finalizer()

    End Sub

    Public Property transCode() As Short
        Get
            Return _transCode
        End Get
        Set(ByVal Value As Short)
            _transCode = Value
        End Set
    End Property

    Private Property retCode() As Short
        Get
            Return _retCode
        End Get
        Set(ByVal Value As Short)
            _retCode = Value
        End Set
    End Property

    Public Property posted() As Integer
        Get
            Return _posted
        End Get
        Set(ByVal Value As Integer)
            _posted = Value
        End Set
    End Property

    Public Property reqCount() As Short
        Get
            Return _reqCount
        End Get
        Set(ByVal Value As Short)
            _reqCount = Value
        End Set
    End Property

    Private Property dispId() As Char()
        Get
            Return _dispId
        End Get
        Set(ByVal Value As Char())
            _dispId = Value
        End Set
    End Property
    Private Property lockId() As Char()
        Get
            Return _lockId
        End Get
        Set(ByVal Value As Char())
            _lockId = Value
        End Set
    End Property
    Private Property atmId() As Char()
        Get
            Return _atmId
        End Get
        Set(ByVal Value As Char())
            _atmId = Value
        End Set
    End Property
    Private Property userId() As Char()
        Get
            Return _userId
        End Get
        Set(ByVal Value As Char())
            _userId = Value
        End Set
    End Property
    Private Property routeId() As Char()
        Get
            Return _routeId
        End Get
        Set(ByVal Value As Char())
            _routeId = Value
        End Set
    End Property
    Private Property tkId() As Char()
        Get
            Return _tkId
        End Get
        Set(ByVal Value As Char())
            _tkId = Value
        End Set
    End Property
    Private Property operDate() As Char()
        Get
            Return _operDate
        End Get
        Set(ByVal Value As Char())
            _operDate = Value
        End Set
    End Property

    Private Property operHour() As Char()
        Get
            Return _operHour
        End Get
        Set(ByVal Value As Char())
            _operHour = Value
        End Set
    End Property

    Private Property operHourLimit() As Char()
        Get
            Return _operHourLimit
        End Get
        Set(ByVal Value As Char())
            _operHourLimit = Value
        End Set
    End Property
    Private Property lockStat() As Char()
        Get
            Return _lockStat
        End Get
        Set(ByVal Value As Char())
            _lockStat = Value
        End Set
    End Property
    Private Property statRet() As Char()
        Get
            Return _statRet
        End Get
        Set(ByVal Value As Char())
            _statRet = Value
        End Set
    End Property
    Private Property operCode() As Char()
        Get
            Return _operCode
        End Get
        Set(ByVal Value As Char())
            _operCode = Value
        End Set
    End Property
    Private Property operRet() As Char()
        Get
            Return _operRet
        End Get
        Set(ByVal Value As Char())
            _operRet = Value
        End Set
    End Property
    Private Property operResult() As Char()
        Get
            Return _operResult
        End Get
        Set(ByVal Value As Char())
            _operResult = Value
        End Set
    End Property
    Private Property spare() As Char()
        Get
            Return _spare
        End Get
        Set(ByVal Value As Char())
            _spare = Value

        End Set
    End Property
    '
    'To Insure Size Of Character data Type for Making Record structure Correct Size 180 bytes if 
    '
    Private Sub InsureSize()
        dispId = AppendSpace(dispId, 21)
        lockId = AppendSpace(lockId, 21)
        atmId = AppendSpace(atmId, 21)
        userId = AppendSpace(userId, 21)
        routeId = AppendSpace(routeId, 21)
        tkId = AppendSpace(tkId, 21)
        operDate = AppendSpace(operDate, 9)
        operHour = AppendSpace(operHour, 3)
        operHourLimit = AppendSpace(operHourLimit, 3)
        lockStat = AppendSpace(lockStat, 3)
        statRet = AppendSpace(statRet, 3)
        operCode = AppendSpace(operCode, 9)
        operRet = AppendSpace(operRet, 9)
        operResult = AppendSpace(operResult, 3)
        spare = AppendSpace(spare, 2)
    End Sub
    '
    'To Set Transaction record Value for Input File
    '

    Public Sub SetValue(ByVal rTransCode As Short, ByVal rRetCode As Short, ByVal rPosted As String, ByVal rReqCount As Short, ByVal rDispId() As Char, ByVal rLockId() As Char, ByVal rAtmId() As Char, ByVal rUserId() As Char, ByVal rRouteId() As Char, ByVal rTkId() As Char, ByVal rOperDate As String, ByVal rOperHour As String, ByVal rOperHourLimit As String, ByVal rLockStat() As Char, ByVal rStatRet() As Char, ByVal rOperCode() As Char, ByVal rOperRet() As Char, ByVal rOperResult() As Char, ByVal rSpare() As Char)
        transCode = rTransCode
        retCode = rRetCode
        posted = GetTimePosted(CDate(rOperDate))  ' To calculate Time Span
        reqCount = rReqCount
        dispId = rDispId
        lockId = rLockId
        atmId = rAtmId
        userId = rUserId
        routeId = rRouteId
        tkId = rTkId
        operDate = GetDate(CDate(rOperDate))   ' To Represent Date in Digit Format
        operHour = GetTime(CDate(rOperHour)) ' To Represent Date in Digit Format
        operHourLimit = rOperHourLimit
        lockStat = rLockStat
        statRet = rStatRet
        operCode = rOperCode
        operRet = rOperRet
        operResult = rOperResult
        spare = rSpare

        InsureSize()  ' to assure size if filed is char/string type

    End Sub
    '
    ' To Get Data From OutPut File
    '
    Public Sub SetSNGValue(ByVal rTransCode As Short, ByVal rRetCode As Short, ByVal rPosted As String, ByVal rReqCount As Short, ByVal rDispId() As Char, ByVal rLockId() As Char, ByVal rAtmId() As Char, ByVal rUserId() As Char, ByVal rRouteId() As Char, ByVal rTkId() As Char, ByVal rOperDate As String, ByVal rOperHour As String, ByVal rOperHourLimit As String, ByVal rLockStat() As Char, ByVal rStatRet() As Char, ByVal rOperCode() As Char, ByVal rOperRet() As Char, ByVal rOperResult() As Char, ByVal rSpare() As Char)
        transCode = rTransCode
        retCode = rRetCode
        posted = rPosted
        reqCount = rReqCount
        dispId = rDispId
        lockId = rLockId
        atmId = rAtmId
        userId = rUserId
        routeId = rRouteId
        tkId = rTkId
        operDate = rOperDate
        operHour = rOperHour
        operHourLimit = rOperHourLimit
        lockStat = rLockStat
        statRet = rStatRet
        operCode = rOperCode
        operRet = rOperRet
        operResult = rOperResult
        spare = rSpare


    End Sub
    '
    'To return a row of trnasaction Record
    '
    Public Sub ReturnRow(ByVal rrow As DataRow)
        rrow("transCode") = CShort(transCode)
        rrow("retCode") = CShort(retCode)
        rrow("posted") = CInt(_posted)
        rrow("reqCount") = CStr(reqCount)
        rrow("dispId") = CStr(dispId)
        rrow("lockId") = CStr(lockId)
        rrow("atmId") = CStr(atmId)
        rrow("userId") = CStr(userId)
        rrow("routeId") = CStr(routeId)
        rrow("tkId") = CStr(tkId)
        rrow("operDate") = CStr(operDate)
        rrow("operHour") = CStr(operHour)
        rrow("operHourLimit") = CStr(operHourLimit)
        rrow("lockStat") = CStr(lockStat)
        rrow("statRet") = CStr(statRet)
        rrow("operCode") = CStr(operCode)
        rrow("operRet") = CStr(operRet)
        rrow("operResult") = CStr(operResult)
        rrow("spare") = CStr(spare)
        'Return rrow
    End Sub
    '
    ' Write Transaction Information Into Binary Input file  
    '
    Public Sub WriteToFile(ByVal workingfile As BinaryWriter)
        workingfile.Write(transCode)
        workingfile.Write(retCode)
        workingfile.Write(posted)
        workingfile.Write(reqCount)
        workingfile.Write(dispId)
        workingfile.Write(lockId)
        workingfile.Write(atmId)
        workingfile.Write(userId)
        workingfile.Write(routeId)
        workingfile.Write(tkId)
        workingfile.Write(operDate)
        workingfile.Write(operHour)
        workingfile.Write(operHourLimit)
        workingfile.Write(lockStat)
        workingfile.Write(statRet)
        workingfile.Write(operCode)
        workingfile.Write(operRet)
        workingfile.Write(operResult)
        workingfile.Write(spare)
        workingfile.Flush()
    End Sub

End Class
