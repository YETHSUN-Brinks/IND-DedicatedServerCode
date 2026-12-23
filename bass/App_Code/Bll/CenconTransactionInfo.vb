'*******************************************************************
'Created By     : Shyam Saraf
'Created On     : 02/01/2006
'Modified By    : 
'Modified On    : 
'Path           :
'Version        : 1.0
'Description    : This is a source code file 
'Copyright      : Binks Arya India Pvt. Ltd..
'*******************************************************************
'' //* THIS CLASS IS UES TO READ AND WRITE REQUEST FOR SNG SERVER
Imports System.io
Imports System.text
Public Class CenconTransactionInfo
    Dim _transCode As Short             ' Transaction code                                     2 byte long
    Dim _rc As Short                    ' Transaction return code                              2 byte long
    Dim _posted As Integer              ' Time Posted  '                                       4 byte 
    Dim _lMode As Short                 ' Mode of Lock Being Used                              2 byte long
    Dim _seq As Short                   ' Se                                                   2 byte long
    Dim _callType As Short              ' Number of Sequential Records to process              2 byte long
    Dim _audit As Short                 ' Lock audit Count                                      2 byte long
    Dim _lockName(10) As Char           ' Lock ID                                    - 11 byte long last char must be null
    Dim _route(8) As Char               ' Route ID                                   - 9 byte long last char must be null
    Dim _coverCe(1) As Char             ' Cover Convert entry flage                                   - 1 byte long last char must be null
    Dim _lockSer(6) As Char             ' lock serial                                   - 7 byte long last char must be null
    Dim _id(20) As Char                 ' Dispatcher Id                                   - 21 byte long last char must be null
    Dim _flmId(20) As Char              ' Flm Id                                     - 21 byte long last char must be null
    Dim _flm2Id(20) As Char             ' S FLMID                                     - 21 byte long last char must be null
    Dim _combo(6) As Char               ' Lock Combination for FLM2                  - 7 byte long last char must be null
    Dim _combo2(6) As Char              ' Lock Combination for FLM2                   - 7 byte long last char must be null
    Dim _seal(2) As Char                ' Lock Close Seal Numbe                       - 3 byte long last char must be null
    Dim _newFlmId(20) As Char           ' FLM ID                                      - 21 byte long last char must be null
    Dim _newFlm2Id(20) As Char          ' second Flm Id                               - 21 byte long last char must be null
    Dim _nickName(10) As Char           ' Nick name                                   - 11 byte long last char must be null
    Dim _subAuth(4) As Char             'SubLock Authentication                       - 5 byte long last char must be null
    Dim _subOpen(4) As Char             '                                      - 21 byte long last char must be null
    Dim _subClosed(4) As Char           '                                      - 21 byte long last char must be null
    Dim _numSub(1) As Char              ' Number of Sublocks controlled by Cencon lock Specified    - 21 byte long last char must be null
    Dim _sealExpansion(2) As Char       'Expansion of close seal                                       - 21 byte long last char must be null
    Dim _expand(14) As Char             '                                      - 21 byte long last char must be null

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

    Private Property rc() As Short
        Get
            Return _rc
        End Get
        Set(ByVal Value As Short)
            _rc = Value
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

    Private Property lMode() As Short
        Get
            Return _lMode
        End Get
        Set(ByVal Value As Short)
            _lMode = Value
        End Set
    End Property
    Private Property seq() As Short
        Get
            Return _seq
        End Get
        Set(ByVal Value As Short)
            _seq = Value
        End Set
    End Property

    Private Property callType() As Short
        Get
            Return _callType
        End Get
        Set(ByVal Value As Short)
            _callType = Value
        End Set
    End Property
    Private Property audit() As Short
        Get
            Return _audit
        End Get
        Set(ByVal Value As Short)
            _audit = Value
        End Set
    End Property

    Private Property lockName() As Char()
        Get
            Return _lockName
        End Get
        Set(ByVal Value As Char())
            _lockName = Value
        End Set
    End Property
    Private Property route() As Char()
        Get
            Return _route
        End Get
        Set(ByVal Value As Char())
            _route = Value
        End Set
    End Property
    Private Property coverCe() As Char()
        Get
            Return _coverCe
        End Get
        Set(ByVal Value As Char())
            _coverCe = Value
        End Set
    End Property
    Private Property lockSer() As Char()
        Get
            Return _lockSer
        End Get
        Set(ByVal Value As Char())
            _lockSer = Value
        End Set
    End Property
    Private Property id() As Char()
        Get
            Return _id
        End Get
        Set(ByVal Value As Char())
            _id = Value
        End Set
    End Property
    Private Property flmId() As Char()
        Get
            Return _flmId
        End Get
        Set(ByVal Value As Char())
            _flmId = Value
        End Set
    End Property

    Private Property flm2Id() As Char()
        Get
            Return _flm2Id
        End Get
        Set(ByVal Value As Char())
            _flm2Id = Value
        End Set
    End Property
    'prem
    Private Property combo() As Char()
        Get
            Return _combo
        End Get
        Set(ByVal Value As Char())
            _combo = Value
        End Set
    End Property
    Private Property combo2() As Char()
        Get
            Return _combo2
        End Get
        Set(ByVal Value As Char())
            _combo2 = Value
        End Set
    End Property
    Private Property seal() As Char()
        Get
            Return _seal
        End Get
        Set(ByVal Value As Char())
            _seal = Value
        End Set
    End Property
    Private Property newFlmId() As Char()
        Get
            Return _newFlmId
        End Get
        Set(ByVal Value As Char())
            _newFlmId = Value
        End Set
    End Property
    Private Property newFlm2Id() As Char()
        Get
            Return _newFlm2Id
        End Get
        Set(ByVal Value As Char())
            _newFlm2Id = Value
        End Set
    End Property

    Private Property nickName() As Char()
        Get
            Return _nickName
        End Get
        Set(ByVal Value As Char())
            _nickName = Value
        End Set
    End Property
    Private Property subAuth() As Char()
        Get
            Return _subAuth
        End Get
        Set(ByVal Value As Char())
            _subAuth = Value
        End Set
    End Property
    Private Property subOpen() As Char()
        Get
            Return _subOpen
        End Get
        Set(ByVal Value As Char())
            _subOpen = Value
        End Set
    End Property
    Private Property subClosed() As Char()
        Get
            Return _subClosed
        End Get
        Set(ByVal Value As Char())
            _subClosed = Value
        End Set
    End Property
    Private Property numSub() As Char()
        Get
            Return _numSub
        End Get
        Set(ByVal Value As Char())
            _numSub = Value
        End Set
    End Property
    Private Property sealExpansion() As Char()
        Get
            Return _sealExpansion
        End Get
        Set(ByVal Value As Char())
            _sealExpansion = Value
        End Set
    End Property

    Private Property expand() As Char()
        Get
            Return _expand
        End Get
        Set(ByVal Value As Char())
            _expand = Value
        End Set
    End Property
    Private Sub InsureSize()
        ' posted = AppendSpace(posted, 10)
        lockName = AppendSpace(lockName, 11)
        route = AppendSpace(route, 9)
        coverCe = AppendSpace(coverCe, 1)
        lockSer = AppendSpace(lockSer, 7)
        id = AppendSpace(id, 21)
        flmId = AppendSpace(flmId, 21)
        flm2Id = AppendSpace(flm2Id, 21)
        combo = AppendSpace(combo, 7)
        combo2 = AppendSpace(combo2, 7)
        seal = AppendSpace(seal, 3)
        newFlmId = AppendSpace(newFlmId, 21)
        newFlm2Id = AppendSpace(newFlm2Id, 21)
        nickName = AppendSpace(nickName, 11)
        subAuth = AppendSpace(subAuth, 5)
        subOpen = AppendSpace(subOpen, 5)
        subClosed = AppendSpace(subClosed, 5)
        numSub = AppendSpace(numSub, 1)
        sealExpansion = AppendSpace(sealExpansion, 3)
        expand = AppendSpace(expand, 15)
    End Sub
    Public Sub SetValue(ByVal rTransCode As Short, ByVal rRc As Short, ByVal rOperDate As String, ByVal rLMode As Short, ByVal rSeq As Short, ByVal rCallType As Short, ByVal raudit As Short, ByVal rLockname() As Char, ByVal rRoute() As Char, ByVal rCoverCe() As Char, ByVal rLockSer() As Char, ByVal rId() As Char, ByVal rFlmid() As Char, ByVal rFlm2Id() As Char, ByVal rCombo() As Char, ByVal rCombo2() As Char, ByVal rSeal() As Char, ByVal rNewFlmId() As Char, ByVal rNewFlm2Id() As Char, ByVal rNickName() As Char, ByVal rSubAuth() As Char, ByVal rsubOpen() As Char, ByVal rSubClosed() As Char, ByVal rNumSub() As Char, ByVal rSealExpansion() As Char, ByVal rExpand() As Char)
        transCode = rTransCode
        rc = rRc
        posted = "0" ' GetTimePosted(CDate(Now))
        lMode = rLMode
        seq = rSeq
        callType = rCallType
        audit = raudit
        lockName = rLockname
        route = rRoute
        coverCe = rCoverCe
        lockSer = rLockSer
        id = rId
        flmId = rFlmid
        flm2Id = rFlm2Id
        combo = rCombo
        combo2 = rCombo2
        seal = rSeal
        newFlmId = rNewFlmId
        newFlm2Id = (rNewFlm2Id)
        nickName = (rNickName)
        subAuth = (rSubAuth)
        subOpen = (rsubOpen)
        subClosed = (rSubClosed)
        numSub = (rNumSub)
        sealExpansion = (rSealExpansion)
        expand = (rExpand)

        InsureSize()  ' to assure size if filed is char/string type
    End Sub

    Public Sub SetCenconValue(ByVal rTransCode As Short, ByVal rRc As Short, ByVal rPosted As String, ByVal rLMode As Short, ByVal rSeq As Short, ByVal rCallType As Short, ByVal raudit As Short, ByVal rLockname() As Char, ByVal rRoute() As Char, ByVal rCoverCe() As Char, ByVal rLockSer() As Char, ByVal rId() As Char, ByVal rFlmid() As Char, ByVal rFlm2Id() As Char, ByVal rCombo() As Char, ByVal rCombo2() As Char, ByVal rSeal() As Char, ByVal rNewFlmId() As Char, ByVal rNewFlm2Id() As Char, ByVal rNickName() As Char, ByVal rSubAuth() As Char, ByVal rsubOpen() As Char, ByVal rSubClosed() As Char, ByVal rNumSub() As Char, ByVal rSealExpansion() As Char, ByVal rExpand() As Char)
        transCode = rTransCode
        rc = rRc
        posted = rPosted
        lMode = rLMode
        seq = rSeq
        callType = rCallType
        audit = raudit
        lockName = rLockname
        route = rRoute
        coverCe = rCoverCe
        lockSer = rLockSer
        id = rId
        flmId = rFlmid
        flm2Id = rFlm2Id
        combo = rCombo
        combo2 = rCombo2
        seal = rSeal
        newFlmId = rNewFlmId
        newFlm2Id = rNewFlm2Id
        nickName = rNickName
        subAuth = rSubAuth
        subOpen = rsubOpen
        subClosed = rSubClosed
        numSub = rNumSub
        sealExpansion = rSealExpansion
        expand = rExpand

        ' InsureSize()  ' to assure size if filed is char/string type
    End Sub
    Public Sub ReturnRow(ByVal rrow As DataRow) ' As DataRow
        'Dim rrow As DataRow
        rrow("transCode") = CShort(transCode)
        rrow("rc") = CShort(rc)
        rrow("posted") = CInt(posted)
        rrow("lMode") = CShort(lMode)
        rrow("seq") = CShort(seq)
        rrow("callType") = CShort(callType)
        rrow("audit") = CShort(audit)
        rrow("lockname") = CStr(lockName)
        rrow("route") = CStr(route)
        rrow("coverCe") = CStr(coverCe)
        rrow("lockSer") = CStr(lockSer)
        rrow("id") = CStr(id)
        rrow("flmid") = CStr(flmId)
        rrow("flm2id") = CStr(flm2Id)
        rrow("combo") = CStr(combo)
        rrow("combo2") = CStr(combo2)
        rrow("seal") = CStr(seal)
        rrow("newFlmId") = CStr(newFlmId)
        rrow("newFlm2Id") = CStr(newFlm2Id)
        rrow("nickName") = CStr(nickName)
        rrow("subAuth") = CStr(subAuth)
        rrow("subOpen") = CStr(subOpen)
        rrow("subClosed") = CStr(subClosed)
        rrow("numSub") = CStr(numSub)
        rrow("sealExpansion") = CStr(sealExpansion)
        rrow("expand") = CStr(expand)
        'Return rrow
    End Sub
    Public Sub WriteToFile(ByVal workingfile As BinaryWriter)
        workingfile.Write(transCode)
        workingfile.Write(rc)
        workingfile.Write(posted)
        workingfile.Write(lMode)
        workingfile.Write(seq)
        workingfile.Write(callType)
        workingfile.Write(audit)
        workingfile.Write(lockName)
        workingfile.Write(route)
        workingfile.Write(coverCe)
        workingfile.Write(lockSer)
        workingfile.Write(id)
        workingfile.Write(flmId)
        workingfile.Write(flm2Id)
        workingfile.Write(combo)
        workingfile.Write(combo2)
        workingfile.Write(seal)
        workingfile.Write(newFlmId)
        workingfile.Write(newFlm2Id)
        workingfile.Write(nickName)
        workingfile.Write(subAuth)
        workingfile.Write(subOpen)
        workingfile.Write(subClosed)
        workingfile.Write(numSub)
        workingfile.Write(sealExpansion)
        workingfile.Write(expand)
        workingfile.Flush()
    End Sub
End Class
