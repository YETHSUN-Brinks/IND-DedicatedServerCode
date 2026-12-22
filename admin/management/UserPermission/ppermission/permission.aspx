<%@ Page Language="vb" AutoEventWireup="false" Inherits="Admin.Permission"  MasterPageFile ="~/MPAdminMain.master" CodeFile="permission.aspx.vb" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<A title="Home" href="/../../default.aspx">Home</A></font>&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Management&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;User 
</font></font></asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">

	<table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
							<tr>
								<td height="1" bgcolor="#ffffff" colspan="2" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
							</tr>
							<tr>
								<td valign="top">
									<table cellspacing="2" cellpadding="0" border="0" width="100%">
										<tr>
											<td class="smlheading" valign="top" width="18%">Interface</td>
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
										    <td valign="top" align="left">
												<asp:DropDownList ID="ddlinterface" runat="server" DataTextField="interfacename" DataValueField="interfaceid"></asp:DropDownList>
											</td>											
											<td align="center">
												<asp:ImageButton Runat="server" ID="ibsearch" ImageUrl="../../../images/search1.gif" AlternateText="Search"></asp:ImageButton>
											</td>
										</tr>
									</table>
								</td>
							</tr>
							
							<tr>
								<td height="1" colspan="2" valign="top" bgcolor="#ffffff"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
							</tr>
							<tr>
								<td height="1" colspan="2" bgcolor="#000000" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
							</tr>
							
							<tr>
								<td height="300" valign="top" colspan="2" bgcolor="#ffffff" width="100%">
								
									<asp:DataGrid ID="dgpermission" Runat="server" Width="100%" DataKeyField="pagepermissionid" HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2"
										CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>																															
											<asp:templatecolumn>											
												<headerstyle horizontalalign="left" width="5%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column"  VerticalAlign=Top  width="5%"></itemstyle>
												<HeaderTemplate>
													<asp:HyperLink ID="hladd" Runat="server" NavigateUrl='editpermission.aspx?flg=1' ImageUrl="../../../images/new.gif" Visible=<%#Session("IsAddAllowed")%>></asp:HyperLink>
												</HeaderTemplate>
												<itemtemplate>
												
													<asp:HyperLink ID="hledit" Runat="server" Visible=<%#Session("IsEditAllowed")%> imageurl="../../../images/icon-pencil.gif"></asp:HyperLink>
													<img src="/images/0x0.gif" width="3" border="0">
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="left" width="25%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="25%"  VerticalAlign=top cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbinterfacename" Runat="server" text='Interface Name' CommandArgument="ibinterfacename"
														CommandName="interfacename" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibinterfacename" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
														Visible="false" CommandArgument="ibinterfacename" CausesValidation="False" CommandName="interfacename" OnClick="SortMe"></asp:ImageButton> 
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblinterfacename" Width="100px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "interfacename")%>' Runat="server" />
												</itemtemplate>
											</asp:templatecolumn>
											<asp:templatecolumn>
												<headerstyle horizontalalign="left" width="50%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="50%" VerticalAlign=top cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbaccessname" Runat="server" text='Permission Name ' CommandArgument="ibaccessname"
														CommandName="accessname" OnClick="SortMe"></asp:LinkButton>
													<asp:ImageButton ID="ibaccessname" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
														Visible="false" CommandArgument="ibaccessname" CausesValidation="False" CommandName="accessname" OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblaccessname"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "accessname")%>' Runat="server" />
												</itemtemplate>
											</asp:templatecolumn>
											<asp:templatecolumn>
												<headerstyle horizontalalign="left" width="20%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="20%" VerticalAlign=top cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbaccessid" Runat="server" text='AccessID ' CommandArgument="ibaccessid"
														CommandName="accessid" OnClick="SortMe"></asp:LinkButton>
													<asp:ImageButton ID="ibaccessid" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
														Visible="false" CommandArgument="ibaccessid" CausesValidation="False" CommandName="accessid" OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblaccessid"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "accessid")%>' Runat="server" />
												</itemtemplate>
											</asp:templatecolumn>
										</columns>
									</asp:DataGrid>
								</td>
							</tr>
							<tr>
								<td valign="top" colspan="2" width="100%"><BA:PagePosition id="PagePosition" visible="True" runat="server" /></td>
							</tr>
							<tr>
								<td colspan="2"><asp:ValidationSummary ID="vsmessage" Runat="server" DisplayMode="List" EnableClientScript="True" HeaderText="We have found following Errors."
										ShowSummary="True"></asp:ValidationSummary></td>
							</tr>
						</table>
					
</asp:Content>

