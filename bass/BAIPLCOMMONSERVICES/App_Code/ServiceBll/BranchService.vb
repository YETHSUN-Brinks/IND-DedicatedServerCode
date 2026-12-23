Imports System.ServiceModel
Imports System.ServiceModel.Activation
Imports System.Collections.Generic
Imports LINQ

<ServiceContract(Namespace:="", SessionMode:=SessionMode.Allowed)> _
<AspNetCompatibilityRequirements(RequirementsMode:=AspNetCompatibilityRequirementsMode.Allowed)> _
Public Class BranchService
    Inherits System.Web.UI.Page

    <OperationContract()> _
    Public Sub DoWork()

    End Sub

    <OperationContract()> _
Public Function GetBranchListLinq(ByVal isPopulated As Boolean) As List(Of V_Branch)
        Dim db As New BranchDataContext

        Dim rslist = (From list In db.V_Branches Select list.branchid, list.branchname Distinct Order By branchname)
        Dim Classlist As New List(Of V_Branch)

        If isPopulated = True Then
            Classlist.Add(New V_Branch With {.branchname = "--Select--", .branchid = 0})
        End If

        Dim c As Object

        For Each c In rslist
            Classlist.Add( _
               New V_Branch With {.branchname = c.branchname, .branchid = c.branchid})
        Next

        Return Classlist

    End Function


    <OperationContract()> _
  Public Function GetBranchList(ByVal isPopulated As Boolean) As List(Of V_Branch)

        Dim db As New SharedReasourcesStoreProcedureDataContext
        Dim lst As List(Of V_Branch)
        'Dim str As String = System.Web.HttpContext.Current.Session("BRANCH_IDS")
        'Dim str1 As String = OperationContext.Current.SessionId
        'Session("BRANCH_IDS") = "where branchid in (42,1,7)"
        'Dim whereClause As String = Session("BRANCH_IDS")
        Dim whereClause As String = Session("BRANCH_IDS")
        'Dim whereClause As String = " where branchid in (42,1,7)"
        'lst = db1.SP_GetSharedResources(pbranchid, pstateid).ToList
        lst = db.SP_GetUserRightsBranches(whereClause).ToList

        Dim Classlist As New List(Of V_Branch)
        Dim c As New V_Branch

        If isPopulated = True Then
            Classlist.Add(New V_Branch With {.branchname = "--Select--", .branchid = 0})
        End If
        For Each c In lst
            Classlist.Add(New V_Branch With {.branchid = c.branchid, .branchname = c.branchname})
        Next
        Return Classlist
    End Function

    <OperationContract()> _
   Public Function GetStateList(ByVal isPopulated As Boolean) As List(Of V_state)
        Dim Classlist As New List(Of V_state)

        

        Dim db As New StateDataContext
        Dim rslist = (From list In db.V_states Select list.stateid, list.statename Distinct Order By statename)

        If isPopulated = True Then
            Classlist.Add(New V_state With {.statename = "--Select--", .stateid = 0})
        End If


        Dim c As Object

        For Each c In rslist
            Classlist.Add( _
               New V_state With {.statename = c.statename, .stateid = c.stateid})
        Next

        Return Classlist


    End Function


End Class
