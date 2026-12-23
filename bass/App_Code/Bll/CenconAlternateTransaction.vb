Imports System.IO
Public Class CenconAlternateTransaction
    Dim _transCode As Short             ' Transaction code                                     2 byte long
    Dim _rc As Short                    ' Transaction return code                              2 byte long
    Dim _posted As Integer              ' Time Posted  '                                       4 byte 
    Dim _lMode As Short                 ' Mode of Lock Being Used                              2 byte long
    Dim _nas1 As Short                 ' Mode of Lock Being Used                              2 byte long
    Dim _nas2 As Short                 ' Mode of Lock Being Used                              2 byte long
    Dim _reserved1 As Short
    Dim _lockName(10) As Char           ' Lock ID                                    - 11 byte long last char must be null
    Dim _nal(16) As Char              ' Flm Id                                     - 21 byte long last char must be null
    Dim _id(20) As Char                 ' Dispatcher Id                                   - 21 byte long last char must be null
    Dim _na2(58) As Char              ' Flm Id                                     - 21 byte long last char must be null
    Dim _description(39) As Char              ' Flm Id                                     - 21 byte long last char must be null
    Dim _na3(46) As Char              ' Flm Id                                     - 21 byte long last char must be null
    Private Property transCode() As Short
        Get
            Return _transCode
        End Get
        Set(ByVal Value As Short)
            _transCode = Value
        End Set
    End Property
    Private Property rc() As Short
        Get
            Return _rc
        End Get
        Set(ByVal Value As Short)
            _rc = Value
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
    Private Property lMode() As Short
        Get
            Return _lMode
        End Get
        Set(ByVal Value As Short)
            _lMode = Value
        End Set
    End Property
    Private Property nas1() As Short
        Get
            Return _nas1
        End Get
        Set(ByVal Value As Short)
            _nas1 = Value
        End Set
    End Property
    Private Property nas2() As Short
        Get
            Return _nas2
        End Get
        Set(ByVal Value As Short)
            _nas2 = Value
        End Set
    End Property
    Private Property reserved1() As Short
        Get
            Return _reserved1
        End Get
        Set(ByVal Value As Short)
            _reserved1 = Value
        End Set
    End Property
    Private Property lockName() As Char()
        Get
            Return _lockName
        End Get
        Set(ByVal Value As Char())
            _lockName = Value
            ' _spare(1) = vbNullChar
        End Set
    End Property
    Private Property nal() As Char()
        Get
            Return _nal
        End Get
        Set(ByVal Value As Char())
            _nal = Value
            '  _disp_id(20) = vbNullChar
        End Set
    End Property
    Private Property id() As Char()
        Get
            Return _id
        End Get
        Set(ByVal Value As Char())
            _id = Value
            ' _lock_id(20) = vbNullChar
        End Set
    End Property
    Private Property na2() As Char()
        Get
            Return _na2
        End Get
        Set(ByVal Value As Char())
            _na2 = Value
            ' _atm_id(20) = vbNullChar
        End Set
    End Property
    Private Property description() As Char()
        Get
            Return _description
        End Get
        Set(ByVal Value As Char())
            _description = Value
            ' _user_id(20) = vbNullChar
        End Set
    End Property
    Private Property na3() As Char()
        Get
            Return _na3
        End Get
        Set(ByVal Value As Char())
            _na3 = Value
            ' _route_id(20) = vbNullChar
        End Set
    End Property
    Private Sub InsureSize()
        lockName = AppendSpace(lockName, 11)
        nal = AppendSpace(nal, 17)
        id = AppendSpace(id, 21)
        na2 = AppendSpace(na2, 59)
        description = AppendSpace(description, 40)
        na3 = AppendSpace(na3, 47)
    End Sub
    Public Sub SetValue(ByVal rTransCode As Short, ByVal rRc As Short, ByVal rOperDate As String, ByVal rLMode As Short, ByVal rNas1 As Short, ByVal rNas2 As Short, ByVal rReserved1 As Short, ByVal rLockname() As Char, ByVal rNal() As Char, ByVal rId() As Char, ByVal rNa2() As Char, ByVal rDescription() As Char, ByVal rNa3() As Char)
        transCode = rTransCode
        rc = rRc
        posted = GetTimePosted(CDate(rOperDate))
        lMode = rLMode
        nas1 = rNas1
        nas2 = rNas2
        reserved1 = rReserved1
        lockName = rLockname
        nal = rNal
        id = rId
        na2 = rNa2
        description = rDescription
        na3 = rNa3

        InsureSize()  ' to assure size if filed is char/string type

    End Sub
    Public Function ReturnRow() As DataRow
        Dim rrow As DataRow
        rrow("transCode") = CShort(transCode)
        rrow("rc") = CShort(rc)
        rrow("posted") = CInt(posted)
        rrow("lmode") = CShort(lMode)
        rrow("nas1") = CShort(nas1)
        rrow("nas2") = CShort(nas2)
        rrow("reserved1") = CShort(reserved1)
        rrow("lockName") = CStr(lockName)
        rrow("nal") = CStr(nal)
        rrow("id") = CStr(id)
        rrow("na2") = CStr(na2)
        rrow("description") = CStr(description)
        rrow("na3") = CStr(na3)
        Return rrow
    End Function
    Public Sub WriteToFile(ByVal workingfile As BinaryWriter)
        workingfile.Write(transCode)
        workingfile.Write(rc)
        workingfile.Write(posted)
        workingfile.Write(lMode)
        workingfile.Write(nas1)
        workingfile.Write(nas2)
        workingfile.Write(reserved1)
        workingfile.Write(lockName)
        workingfile.Write(nal)
        workingfile.Write(id)
        workingfile.Write(na2)
        workingfile.Write(description)
        workingfile.Write(na3)
        workingfile.Flush()
    End Sub

End Class
