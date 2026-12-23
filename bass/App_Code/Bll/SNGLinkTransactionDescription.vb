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
' This Class is reponsible for Represeting SNG Description Record Structure  
'

Imports System.IO
Public Class SNGLinkTransactionDescription
    Dim _spare1(1) As Char                ' Spare use                                 size  2 -  2 byte  long last char must be null   
    Dim _transCode As Short             ' Transaction code                                     2 byte long
    Dim _retCode As Short               ' Transaction return code                              2 byte long
    Dim _posted As Integer               ' Time Posted  '                                        4 byte 
    Dim _reqCount As Short              ' Number of Sequential Records to process              2 byte long
    Dim _dispId(20) As Char             ' Dispatcher ID or Site Name                size 21 - 21 byte long last char must be null
    Dim _lockId(20) As Char             ' Lock ID                                   size 21 - 21 byte long last char must be null
    Dim _atmId(20) As Char              ' ATM ID                                    size 21 - 21 byte long last char must be null
    Dim _userId(20) As Char             ' User Employee ID                          size 21 - 21 byte long last char must be null
    Dim _routeId(20) As Char            ' Route ID                                  size 21 - 21 byte long last char must be null
    Dim _tkId(20) As Char               ' Touch Key ID                              size 21 - 21 byte long last char must be null 
    Dim _desc(40) As Char                ' Operation Description     
    Dim _spare2(2) As Char
    Public Sub New()
        InsureSize()
    End Sub
    Private Property spare1() As Char()
        Get
            Return _spare1
        End Get
        Set(ByVal Value As Char())
            _spare1 = Value
            ' _spare(1) = vbNullChar
        End Set
    End Property

    Private Property transCode() As Short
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
    Private Property posted() As Integer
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
    Private Property desc() As Char()
        Get
            Return _desc
        End Get
        Set(ByVal Value As Char())
            _desc = Value

        End Set
    End Property
    Private Property spare2() As Char()
        Get
            Return _spare2
        End Get
        Set(ByVal Value As Char())
            _spare2 = Value

        End Set
    End Property
    '
    'To Insure Size Of Character data Type for Making Record structure Correct Size 180 bytes if 
    '
    Private Sub InsureSize()
        spare1 = AppendSpace(spare1, 2)
        dispId = AppendSpace(dispId, 21)
        lockId = AppendSpace(lockId, 21)
        atmId = AppendSpace(atmId, 21)
        userId = AppendSpace(userId, 21)
        routeId = AppendSpace(routeId, 21)
        tkId = AppendSpace(tkId, 21)
        desc = AppendSpace(desc, 41)
        spare2 = AppendSpace(spare2, 3)
    End Sub
    '
    'To Set Description record Value
    '
    Public Sub SetValue(ByVal rTransCode As Short, ByVal rRetCode As Short, ByVal rPosted As String, ByVal rReqCount As Short, ByVal rDispId() As Char, ByVal rLockId() As Char, ByVal rAtmId() As Char, ByVal rUserId() As Char, ByVal rRouteId() As Char, ByVal rTkId() As Char, ByVal rDesc() As Char, ByVal rSpare2() As Char)
        spare1 = ""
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
        desc = rDesc
        spare2 = rSpare2
        InsureSize()  ' to Insure size if filed is char/string type
    End Sub
    '
    'To return a row of Decription Record
    '
    Public Function ReturnRow(ByVal rrow As DataRow) As DataRow
        rrow("spare1") = CStr(spare1)
        rrow("transCode") = CShort(transCode)
        rrow("retCode") = CShort(retCode)
        rrow("posted") = CInt(posted)
        rrow("reqCount") = CStr(reqCount)
        rrow("dispId") = CStr(dispId)
        rrow("lockId") = CStr(lockId)
        rrow("atmId") = CStr(atmId)
        rrow("userId") = CStr(userId)
        rrow("routeId") = CStr(routeId)
        rrow("tkId") = CStr(tkId)
        rrow("desc") = CStr(desc)
        rrow("spare2") = CStr(spare2)
        Return rrow
    End Function
    '
    ' Write Decription Information Into Binary Input file  
    '
    Public Sub WriteToFile(ByVal workingfile As BinaryWriter)
        'workingfile.Write(spare1)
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
        workingfile.Write(desc)
        workingfile.Write(spare2)
        workingfile.Flush()
    End Sub
End Class
