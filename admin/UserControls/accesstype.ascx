<%@ Control Language="vb" AutoEventWireup="false" Inherits="Admin.AccessTypeControl" CodeFile="AccessType.ascx.vb" %>

<table cellpadding="1" cellspacing="0" border="0">
	<tr>
		<td>
			<asp:CheckBoxList ID="cblright"  Runat="server" RepeatDirection="Horizontal" CssClass="normalTextSmaller" RepeatColumns="5"></asp:CheckBoxList>
			 <asp:HiddenField ID="hdnaccessid" runat="server" Value="0" />
		</td>
	</tr>
</table>
