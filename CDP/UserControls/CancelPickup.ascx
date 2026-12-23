<%@ Control Language="C#" AutoEventWireup="true" CodeFile="CancelPickup.ascx.cs" Inherits="UserControls_CancelPickup" %>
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
      function Confirm() {
          
              var confirm_value = document.createElement("INPUT");
              confirm_value.type = "hidden";
              confirm_value.name = "confirm_value";
              if (confirm("All other Clientcode under this stop will be Cancelled.So Do you want to cancel pickup ?")) {
                  confirm_value.value = "Yes";
              } else {
                  confirm_value.value = "No";
              }
              document.forms[0].appendChild(confirm_value);
              
      }
  </script>
<style type="text/css">
    .style1
    {
        height: 25px;
    }
</style>
<table width = "100%" border="0"   >
<tr  style="background:#E3F9F9"> 
  <td  style ="background-color:#6B8FDA  ">
      <asp:Label ID="Label1" runat="server" ForeColor="White" Font-Bold="true"  Text="You are canceling the stop :"></asp:Label>
  </td>
</tr>
<tr  style="background:#E3F9F9" ><td>Branch :&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;   <asp:Label ID="lblBranchCancelPickup" runat="server" Text=""></asp:Label></td></tr>
<tr  style="background:#E3F9F9"><td>Date :&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;  <asp:Label ID="lblDateCancelPickup" runat="server" Text=""></asp:Label></td></tr>
<tr  style="background:#E3F9F9"><td>Run No :&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;  <asp:Label ID="lblRunno" runat="server" Text=""></asp:Label></td></tr>
<tr  style="background:#E3F9F9"><td class="style1"> Stop Id :&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:Label ID="lblStopIdCancelPickup" runat="server" Text=""></asp:Label></td></tr>
<tr  style="background:#E3F9F9"><td> Reason For Cancel :&nbsp;&nbsp; 
    <asp:DropDownList ID="ddlCancelReason" Height ="22px" runat="server" 
        Width="158px">
    </asp:DropDownList>
</td></tr>
<tr  style="background:#E3F9F9"><td>Remarks :&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
    <asp:TextBox ID="lblRemarksCancelPickup" TextMode ="MultiLine"  runat="server"></asp:TextBox>
    </td></tr>
<tr  style="background:#E3F9F9"><td>
    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Button 
        ID="BtnCancelpickup" runat="server" Text="Save" OnClientClick=" return Confirm()" 
        onclick="BtnCancelpickup_Click" /></td></tr>


</table>
