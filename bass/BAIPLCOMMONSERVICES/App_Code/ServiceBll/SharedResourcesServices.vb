Imports System.ServiceModel
Imports System.ServiceModel.Activation
Imports LINQ
Imports System.Collections.Generic


<ServiceContract(Namespace:="")> _
<AspNetCompatibilityRequirements(RequirementsMode:=AspNetCompatibilityRequirementsMode.Allowed)> _
Public Class SharedResourcesServices
    Inherits System.Web.UI.Page


    <OperationContract()> _
   Public Function SeesionExpires() As String
        If Session("BRANCH_IDS") Is Nothing Then
            Return "Session Expires"
        Else
            Return "Session Not Expires"
        End If
    End Function

    <OperationContract()> _
    Public Function SeesionExpiresAdd() As String
        If Session("BRANCH_IDS") Is Nothing Then
            Return "Session Expires"
        Else
            Return "Session Not Expires"
        End If

    End Function

    <OperationContract()> _
    Public Function SeesionExpiresEdit() As String
        If Session("BRANCH_IDS") Is Nothing Then
            Return "Session Expires"
        Else
            Return "Session Not Expires"
        End If
    End Function
    <OperationContract()> _
    Public Sub DoWork()
        ' Add your operation implementation here
    End Sub

    ' Add more operations here and mark them with <OperationContract()>
    Public shredreasources As List(Of SharedResources)


    <OperationContract()> _
   Public Function SharedReasourcesInformationSharedbranchid(ByVal pbranchid As Integer, ByVal psharedbranchid As Integer) As List(Of SharedResources)

        Dim db As New SharedReasources_TDataContext
        Dim rslist = (From list In db.V_SharedResources Select list.branchid, list.BranchShared, list.sharedbranchid, list.branchname, list.isatmosharing, list.isdriversharing, list.isgunmansharing, list.ishirvehiclesharing, list.isloadersharing, list.ispubvehiclesharing, list.issecvehiclesharing Distinct Order By branchname Where branchid = pbranchid And sharedbranchid = psharedbranchid)
        Dim Classlist As New List(Of SharedResources)

        Dim c As Object
        For Each c In rslist
            Classlist.Add( _
               New SharedResources With {.branchname = c.branchname, .branchShared = c.BranchShared, .branchid = c.branchid, .sharedbranchid = c.sharedbranchid, .isatmosharing = c.isatmosharing, .isdriversharing = c.isdriversharing, .isgunmansharing = c.isgunmansharing, .ishirvehiclesharing = c.ishirvehiclesharing, .isloadersharing = c.isloadersharing, .ispubvehiclesharing = c.ispubvehiclesharing, .issecvehiclesharing = c.issecvehiclesharing})
        Next

        Return Classlist

    End Function

    <OperationContract()> _
    Public Function SharedReasourcesInformation(ByVal pbranchid As Integer) As List(Of SharedResources)

        Dim db As New SharedReasources_TDataContext
        Dim rslist = (From list In db.V_SharedResources Select list.branchid, list.BranchShared, list.sharedbranchid, list.branchname, list.isatmosharing, list.isdriversharing, list.isgunmansharing, list.ishirvehiclesharing, list.isloadersharing, list.ispubvehiclesharing, list.issecvehiclesharing Distinct Order By branchname Where branchid = pbranchid)
        Dim Classlist As New List(Of SharedResources)

        Dim c As Object
        For Each c In rslist
            Classlist.Add( _
               New SharedResources With {.branchname = c.branchname, .branchShared = c.BranchShared, .branchid = c.branchid, .sharedbranchid = c.sharedbranchid, .isatmosharing = c.isatmosharing, .isdriversharing = c.isdriversharing, .isgunmansharing = c.isgunmansharing, .ishirvehiclesharing = c.ishirvehiclesharing, .isloadersharing = c.isloadersharing, .ispubvehiclesharing = c.ispubvehiclesharing, .issecvehiclesharing = c.issecvehiclesharing})
        Next

        Return Classlist

    End Function

    <OperationContract()> _
    Public Function GetSharedReasourcesInformationDistinct(ByVal pbranchid As Integer, ByVal pstateid As Integer) As List(Of SharedResources)
        Dim db As New SharedReasourcesStoreProcedureDataContext
        Dim lst As List(Of SharedResources)
        'lst = db1.SP_GetSharedResources(pbranchid, pstateid).ToList
        lst = db.SP_GetSharedResources(pbranchid, pstateid).ToList
        Dim Classlist As New List(Of SharedResources)
        Dim c As New SharedResources
        For Each c In lst
            Classlist.Add(New SharedResources With {.branchid = c.branchid, .branchname = c.branchname, .stateid = c.stateid, .statename = c.statename})
        Next
        Return Classlist
    End Function

    <OperationContract()> _
       Public Function GetSharedReasourcesInformation(ByVal pbranchid As Integer, ByVal pstateid As Integer) As List(Of SharedResources)
        Dim db As New SharedReasourcesStoreProcedureDataContext
        Dim lst As List(Of SharedResources)
        'lst = db1.SP_GetSharedResources(pbranchid, pstateid).ToList
        lst = db.SP_GetSharedResources(pbranchid, pstateid).ToList
        Dim Classlist As New List(Of SharedResources)
        Dim c As New SharedResources
        For Each c In lst
            Classlist.Add(New SharedResources With {.branchid = c.branchid, .branchname = c.branchname, .isatmosharing = c.isatmosharing, .isdriversharing = c.isdriversharing, .isgunmansharing = c.isgunmansharing, .ishirvehiclesharing = c.ishirvehiclesharing, .isloadersharing = c.isloadersharing, .ispubvehiclesharing = c.ispubvehiclesharing, .issecvehiclesharing = c.issecvehiclesharing, .sharedbranchid = c.sharedbranchid, .stateid = c.stateid, .statename = c.statename})
        Next
        Return Classlist
    End Function


    <OperationContract()> _
   Public Function GetSharedReasourcesInformationAdd(ByVal pbranchid As Integer, ByVal pstateid As Integer) As List(Of SharedResources)
        Dim db As New SharedReasourcesStoreProcedureDataContext
        Dim lst As List(Of SharedResources)
        'lst = db1.SP_GetSharedResources(pbranchid, pstateid).ToList
        lst = db.SP_GetSharedResourcesAdd(pbranchid, pstateid).ToList
        Dim Classlist As New List(Of SharedResources)
        Dim c As New SharedResources
        For Each c In lst
            Classlist.Add(New SharedResources With {.branchid = c.branchid, .branchname = c.branchname, .isatmosharing = c.isatmosharing, .isdriversharing = c.isdriversharing, .isgunmansharing = c.isgunmansharing, .ishirvehiclesharing = c.ishirvehiclesharing, .isloadersharing = c.isloadersharing, .ispubvehiclesharing = c.ispubvehiclesharing, .issecvehiclesharing = c.issecvehiclesharing, .sharedbranchid = c.sharedbranchid, .stateid = c.stateid, .statename = c.statename})
        Next
        Return Classlist
    End Function

    <OperationContract()> _
  Public Function GetSharedReasourcesInformationAddSelection(ByVal pbranchid As Integer, ByVal pstateid As Integer) As List(Of SharedResources)
        Dim db As New SharedReasourcesStoreProcedureDataContext
        Dim lst As List(Of SharedResources)
        'lst = db1.SP_GetSharedResources(pbranchid, pstateid).ToList
        lst = db.SP_GetSharedResourcesAdd(pbranchid, pstateid).ToList
        Dim Classlist As New List(Of SharedResources)
        Dim c As New SharedResources
        For Each c In lst
            Classlist.Add(New SharedResources With {.branchid = c.branchid, .branchname = c.branchname, .isatmosharing = c.isatmosharing, .isdriversharing = c.isdriversharing, .isgunmansharing = c.isgunmansharing, .ishirvehiclesharing = c.ishirvehiclesharing, .isloadersharing = c.isloadersharing, .ispubvehiclesharing = c.ispubvehiclesharing, .issecvehiclesharing = c.issecvehiclesharing, .sharedbranchid = c.sharedbranchid, .stateid = c.stateid, .statename = c.statename})
        Next
        Return Classlist
    End Function



    <OperationContract()> _
    Public Function InsertSharedReasources(ByVal branchid As Integer, ByVal sharedbranchid As Integer, ByVal sharedbranchstateid As Integer, ByVal isatmosharing As Boolean, ByVal isgunmansharing As Boolean, ByVal isdriversharing As Boolean, ByVal isloadersharing As Boolean, ByVal issecvehiclesharing As Boolean, ByVal ishirvehiclesharing As Boolean, ByVal ispubvehiclesharing As Boolean) As Integer
        Dim ret As Integer
        Dim db As New SharedReasourcesStoreProcedureDataContext
        ret = db.SP_InsertSharedResources(branchid, sharedbranchid, sharedbranchstateid, isatmosharing, isgunmansharing, isdriversharing, isloadersharing, issecvehiclesharing, ishirvehiclesharing, ispubvehiclesharing)
        Return ret
    End Function


    <OperationContract()> _
    Public Function UpdateSharedReasources(ByVal branchid As Integer, ByVal sharedbranchid As Integer, ByVal sharedbranchstateid As Integer, ByVal isatmosharing As Boolean, ByVal isgunmansharing As Boolean, ByVal isdriversharing As Boolean, ByVal isloadersharing As Boolean, ByVal issecvehiclesharing As Boolean, ByVal ishirvehiclesharing As Boolean, ByVal ispubvehiclesharing As Boolean) As Integer
        Dim ret As Integer
        Dim db As New SharedReasourcesStoreProcedureDataContext
        ret = db.SP_InsertSharedResources(branchid, sharedbranchid, sharedbranchstateid, isatmosharing, isgunmansharing, isdriversharing, isloadersharing, issecvehiclesharing, ishirvehiclesharing, ispubvehiclesharing)
        Return ret
    End Function

    <OperationContract()> _
Public Function DeleteSharedReasources(ByVal branchid As Integer, ByVal sharedbranchid As Integer) As Integer
        Dim ret As Integer
        Dim db As New SharedReasourcesStoreProcedureDataContext
        ret = db.SP_DeleteSharedResources(branchid, sharedbranchid)
        Return ret
    End Function



    <OperationContract()> _
  Public Function SharedReasourcesInformationList(ByVal whereClause As String) As List(Of SharedResources)

        Dim db As New SharedReasourcesStoreProcedureDataContext
        Dim lst As List(Of SharedResources)
        'lst = db1.SP_GetSharedResources(pbranchid, pstateid).ToList
        lst = db.SP_GetV_SharedResources(whereClause).ToList
        Dim Classlist As New List(Of SharedResources)
        Dim c As New SharedResources
        For Each c In lst
            'Classlist.Add(New SharedResources With {.branchid = c.branchid, .branchname = c.branchname, .isatmosharing = c.isatmosharing, .isdriversharing = c.isdriversharing, .isgunmansharing = c.isgunmansharing, .ishirvehiclesharing = c.ishirvehiclesharing, .isloadersharing = c.isloadersharing, .ispubvehiclesharing = c.ispubvehiclesharing, .issecvehiclesharing = c.issecvehiclesharing, .sharedbranchid = c.sharedbranchid, .stateid = c.stateid, .statename = c.statename})
            Classlist.Add(New SharedResources With {.branchid = c.branchid, .branchname = c.branchname, .branchShared = c.branchShared, .isatmosharing = c.isatmosharing, .isdriversharing = c.isdriversharing, .isgunmansharing = c.isgunmansharing, .ishirvehiclesharing = c.ishirvehiclesharing, .isloadersharing = c.isloadersharing, .ispubvehiclesharing = c.ispubvehiclesharing, .issecvehiclesharing = c.issecvehiclesharing, .sharedbranchid = c.sharedbranchid, .stateid = c.stateid, .statename = c.statename})
        Next
        Return Classlist

    End Function

    <OperationContract()> _
     Public Function GetSharedResourcesAdd_Branchname(ByVal pbranchid As Integer, ByVal pstatename As String) As List(Of SharedResources)
        Dim db As New SharedReasourcesStoreProcedureDataContext
        Dim lst As List(Of SharedResources)
        'lst = db1.SP_GetSharedResources(pbranchid, pstateid).ToList
        lst = db.SP_GetSharedResourcesAdd_Branchname(pbranchid, pstatename).ToList

        Dim Classlist As New List(Of SharedResources)
        Dim c As New SharedResources
        For Each c In lst
            Classlist.Add(New SharedResources With {.branchid = c.branchid, .branchname = c.branchname, .isatmosharing = c.isatmosharing, .isdriversharing = c.isdriversharing, .isgunmansharing = c.isgunmansharing, .ishirvehiclesharing = c.ishirvehiclesharing, .isloadersharing = c.isloadersharing, .ispubvehiclesharing = c.ispubvehiclesharing, .issecvehiclesharing = c.issecvehiclesharing, .sharedbranchid = c.sharedbranchid, .stateid = c.stateid, .statename = c.statename})
        Next
        Return Classlist
    End Function
End Class
