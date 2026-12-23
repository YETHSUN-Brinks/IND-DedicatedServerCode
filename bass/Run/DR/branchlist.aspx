<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.branchlist" CodeFile="branchlist.aspx.vb" MasterPageFile="~/MPBASSMain.master" %>
<asp:content id="Content1" contentplaceholderid="CPH1" runat="Server">
</asp:content>
<asp:content id="Content2" contentplaceholderid="CPH2" runat="Server">
			<TABLE cellSpacing="0" cellPadding="0" width="100%" bgColor="#ffffff" border="0">
				<tr>
					<TD vAlign="top" >
						<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							<tr>
								<td class="tableHeaderText" align="center" bgColor="#117fc0" colSpan="1"><asp:label id="lbltitle"  Text="Branc list - Master run not created for today" Runat="server"></asp:label></td>
							</tr>
							<tr>
								<td height="300" valign="top" colspan="2" bgcolor="#ffffff">
								<asp:DataList ID="dlbc"     RepeatColumns=1  Runat="server" Width="100%" headerstyle-ForeColor="#ffffff" headerstyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true"  BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderColor="#ffffff">
							   	    <headerstyle font-bold="True" CssClass="grid-header"></headerstyle>							   	       	   
									<AlternatingItemStyle BackColor=#eeeeee CssClass="grid-alternate-item" ></AlternatingItemStyle>
 						   	        <HeaderTemplate>
							   	   		<table cellspacing="2" cellpadding="1" border="0" width="100%">
									 		<tr>
									 			<td width="40%" align=left>
									 					<asp:LinkButton ID="LinkButton1" Runat=server text='Branch' ></asp:LinkButton>
									 			</td>
									 			<td width="60%" align=left>
									 					<asp:LinkButton ID="LinkButton2"  Runat=server text='Create MasterRun' ></asp:LinkButton>
									 			</td>											
												
											</tr>
										</table>
									</HeaderTemplate>
									<ItemTemplate>
										<table cellspacing="2" cellpadding="1" border="0" width="100%">
											<tr>
												<td valign="top" width="40%" align=left>
												    <asp:Label ID="Label1"  CssClass="normalTextSmallerBold"  Runat=server   Visible=true text='<%# DataBinder.Eval(Container,"DataItem.branchname")%>'>
													</asp:Label>											
												</td>
												<td valign="top" width="60%" align=left>
										    		<asp:HyperLink  runat=server  ID="hpl"   ImageUrl="~/Images/new.gif" Text="Create Master Run" NavigateUrl="~/Run/MR/editmr.aspx?flg=1"></asp:HyperLink>	
												</td>
											</tr>
										</table>
									</ItemTemplate>									
									</asp:DataList>
								</td>
							</tr>						
							
							<tr>
								<td class="normalTextSmaller" align="center" colSpan="1">
								<INPUT type="button" value="Close Window" onClick="window.close()">
								</td>
							</tr>
						</table>
					</TD>
				</tr>
				<tr>
					<td align="center" width="100%" colSpan="1"><!--#include File="../../includes/footer.inc"--></td>
				</tr>
			</TABLE>
</asp:content>
