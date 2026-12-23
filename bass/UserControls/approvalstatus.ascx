<%@ Control Language="vb" AutoEventWireup="false" Inherits="BASS.approvalstatus" CodeFile="approvalstatus.ascx.vb" %>
<table cellSpacing="0" cellPadding="0" width="100%" border="0">
	<tr>
	    <td class="alert" ><asp:Label ID="lblheader" runat="server" Text="" Visible="false" ></asp:Label></td>
		<td class="alert" ><asp:hyperlink id="hlopenlock" Font-Bold="True" ForeColor=#99ffff  NavigateUrl="../lock/OpenRouteLock.aspx"
				Runat="server" style="white-space:pre-wrap;"></asp:hyperlink></td>
		<td class="alert" ><asp:hyperlink id="hlcloselock" Font-Bold="True" ForeColor=#99ffff  NavigateUrl="../lock/CloseRouteLock.aspx"
				Runat="server"></asp:hyperlink></td>
		<td class="alert" ><asp:hyperlink id="hlreasign" Font-Bold="True" ForeColor=#99ffff  NavigateUrl="../lock/ReassignRouteLock.aspx"
				Runat="server"></asp:hyperlink></td>
		<td class="alert" ><asp:hyperlink id="hlnotcloselock" Font-Bold="True" ForeColor=#ff0033  NavigateUrl="../lock/AtmLockError.aspx"
				Runat="server"></asp:hyperlink></td>
				
		<td class="alert" ><asp:hyperlink id="hlato" Font-Bold="True" ForeColor="#ffff33"  NavigateUrl="../management/atm/ato/atmtakenover.aspx"
				Runat="server"></asp:hyperlink></td>
		<td class="alert" ><asp:hyperlink id="hlaho" Font-Bold="True" ForeColor="#ffff33"  NavigateUrl="../management/atm/aho/atmHandedOver.aspx"
				Runat="server"></asp:hyperlink></td>
		<td class="alert" ><asp:hyperlink id="hlahold" Font-Bold="True" ForeColor="#ffff33"  NavigateUrl="../management/atm/ahold/AtmOnHold.aspx"
				Runat="server"></asp:hyperlink></td>
		<td class="alert" ><asp:hyperlink id="hlaresume" Font-Bold="True" ForeColor="#ffff33"  NavigateUrl="../management/atm/aresume/AtmOnResume.aspx"
				Runat="server"></asp:hyperlink></td>
		<td class="alert" ><asp:hyperlink id="hlatr" Font-Bold="True" ForeColor="#ffff33"  NavigateUrl="../management/atm/atr/atmtransfer.aspx"
				Runat="server"></asp:hyperlink></td>
		<td class="alert" ><asp:hyperlink id="hlatmrej" Font-Bold="True" ForeColor="#ffff33"  NavigateUrl="../management/atm/atmrej/atmrej.aspx"
				Runat="server"></asp:hyperlink></td>
		<td class="alert" ><asp:hyperlink id="hlreplace" Font-Bold="True" ForeColor="#ffff33"  NavigateUrl="../management/atm/atmrej/atmreject.aspx"
				Runat="server"></asp:hyperlink></td>
		<td class="alert" ><asp:hyperlink id="hlemprej" Font-Bold="True" ForeColor="#ffff33"  NavigateUrl="../management/branch/bemp/emprejected.aspx"
				Runat="server"></asp:hyperlink></td>
		<td class="alert" ><asp:hyperlink id="hlempapp" Font-Bold="True" ForeColor="#ffff33"  NavigateUrl="../management/branch/bemp/empApprove.aspx?flg=5"
				Runat="server"></asp:hyperlink></td>
				<td class="alert" ><asp:hyperlink id="hlempterminateapp" Font-Bold="True" ForeColor="#ffff33"  NavigateUrl="../management/branch/bemp/branchemployees.aspx?flg=6"
				Runat="server"></asp:hyperlink></td>
		<td class="alert" ><asp:hyperlink id="hlempterminaterej" Font-Bold="True" ForeColor="#ffff33"  NavigateUrl="../management/branch/bemp/terminateemprejected.aspx?flg=6"
				Runat="server"></asp:hyperlink></td>
                 <td class="alert" ><asp:hyperlink id="hltakeoverstops" Font-Bold="True" ForeColor=#99ffff  NavigateUrl="../management/cit/stops/StopApproverMulti.aspx"
				Runat="server"></asp:hyperlink></td>
				
	</tr>
</table>
