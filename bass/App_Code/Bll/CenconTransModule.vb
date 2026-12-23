Module CENCON_TRANS_TransactionCodes
    Friend Const OPEN_LOCK As Short = 1
    Friend Const CLOSE_LOCK As Short = 2
    Friend Const LAST_COMBO As Short = 3
    Friend Const DISPATCH_ROUTE As Short = 4
    Friend Const CLOSE_ROUTE As Short = 5
    Friend Const GET_ROUTE_OPEN_LOCKS As Short = 6
    Friend Const GET_ROUTE_LOCKS As Short = 7
    Friend Const LOCK_iN_ROUTE As Short = 8
    Friend Const REASSIGN_LOCK As Short = 9
    Friend Const REASSIGN_ROUTE As Short = 10
    Friend Const DISPATCH_ROUTE_CONDITIONAL As Short = 11
    '  Friend Const CLOSE_ROUTE_WITH_KEYS As Short = 12
    Friend Const GET_NIKE_NAME As Short = 13
    Friend Const CHANGE_NICKNAME As Short = 14
    Friend Const GET_LOCK_DESCRIPTION As Short = 15
    Friend Const CHANGE_LOCK_DESCRIPTION As Short = 16
    Friend Const DISPATCH_ROUTE_SUBLOCKS As Short = 17
    Friend Const DISPATCH_ROUTE_CONDITIONAL_SUBLOCKS As Short = 18
    Friend Const GET_NUMBER_SUBLOCKS As Short = 19
    Friend Const GET_LOCK_NAME As Short = 20
End Module
Module CENCON_TRANS_RET_CODE    'Transaction Return Code

End Module

Module CENCON_LOCK_RET_CODE    'Status Return Code

End Module

Module SNG_Trans_Common_Methods
    Friend Function GetDate() As String
        Dim TransactionDate As DateTime = Now()
        Return GetTwoDigitNumber(TransactionDate.Day) & GetTwoDigitNumber(TransactionDate.Month) & TransactionDate.Year
    End Function
    Friend Function GetDate(ByVal TransactionDate As DateTime) As String
        Return GetTwoDigitNumber(TransactionDate.Day) & GetTwoDigitNumber(TransactionDate.Month) & TransactionDate.Year
    End Function
    Friend Function GetTwoDigitNumber(ByVal Num As Integer) As String
        If Num < 10 Then Return "0" + CStr(Num) Else Return CStr(Num)
    End Function

    Friend Function GetTimePosted(ByVal time As DateTime) As Integer
        Dim OldDate As Date = #1/1/1970#
        Dim NewDate As Date = time
        Return CInt(DateDiff(DateInterval.Second, OldDate, NewDate))
    End Function
    Friend Function GetTime() As String
        Dim TransactionTime As DateTime = Now()
        Return GetTwoDigitNumber(TransactionTime.Hour)
    End Function
    Friend Function GetTime(ByVal TransactionTime As DateTime) As String
        Return GetTwoDigitNumber(TransactionTime.Hour)
    End Function
    Friend Function AppendSpace(ByVal value As String, ByVal size As Short) As String
        Return value.PadRight(size, Nothing)
    End Function
End Module
