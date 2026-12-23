Imports BASS
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports Microsoft.VisualBasic


Public Class SharedResources
    Public branchid As Integer
    Public branchname As String
    Public branchShared As String

    Public stateid As Integer
    Public statename As String

    Public sharedbranchid As Integer
    Public sharedbranchstateid As Integer

    Public isatmosharing As Boolean
    Public isgunmansharing As Boolean
    Public isdriversharing As Boolean
    Public isloadersharing As Boolean
    Public ishirvehiclesharing As Boolean
    Public issecvehiclesharing As Boolean
    Public ispubvehiclesharing As Boolean

End Class
