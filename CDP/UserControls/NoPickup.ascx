<%@ Control Language="C#" AutoEventWireup="true" CodeFile="NoPickup.ascx.cs" Inherits="UserControls_NoPickup" %>
  <script type = "text/javascript">
      function CheckGridBurial()
      { }
      function CheckGridSelected()
      { }
      function CheckGridBurialSelected()
      { }
      function headerPageLoad()
      { }
      function updateamt()
      { }
      function pageLoad() { }
      </script>
<table width = "100%" style ="background:#a2c1c1" >
<tr style="background:#E3F9F9">
<td   valign="middle" width ="8%">Reason :</td>
<td   valign="middle" width ="15%">
    <asp:DropDownList ID="ddlReasonType" runat="server" Height="22px" Width="131px">
    </asp:DropDownList>
</td>
<td valign="middle" width ="9%">ServiceType :</td>
<td valign="middle" width ="25%"> 
    <asp:DropDownList ID="ddlServiceType_NoPickup"  runat="server" Height="22px" 
        Width="95%">
    </asp:DropDownList></td>
<td   valign="middle" width ="8%">Remarks :</td>
<td    valign="middle" width ="25%" >
    <asp:TextBox ID="txtRemarks_NoPickup"  width ="95%" TextMode ="MultiLine"  runat="server"></asp:TextBox></td>
<td  width ="10%" align ="center" > 
    <asp:Button ID="btnNO_Pickup" runat="server" Text="Save" Width="62px" 
        onclick="btnNO_Pickup_Click" /></td>
</tr>
</table>