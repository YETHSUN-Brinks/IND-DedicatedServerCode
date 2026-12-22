<%@ Page Language="vb" AutoEventWireup="false" Inherits="Admin.PageInfo"  MasterPageFile ="~/MPAdminMain.master" CodeFile="PageInfo.aspx.vb" %>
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
											<td class="smlheading" valign="top" width="18%">Interface Name</td>
											<td class="smlheading" valign="top" width="18%">Page Name</td>
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
										    <td valign="top">
												<asp:DropDownList ID="ddlinterface" runat="server" DataTextField="interfacename" DataValueField="interfaceid"></asp:DropDownList>
											</td>											
											
											<td valign="top">
												<asp:TextBox ID="txtpage" CssClass="fr2" MaxLength="50" Width="160" Runat="server"></asp:TextBox>
											</td>											
											<td>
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
								
									<asp:DataGrid ID="dgpage" Runat="server" Width="100%" DataKeyField="pagename" HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2"
										CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>																															
											<asp:templatecolumn>											
												<headerstyle horizontalalign="left" width="5%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column"  VerticalAlign=Top  width="5%"></itemstyle>
												<HeaderTemplate>
													<asp:HyperLink ID="hladd" Runat="server" NavigateUrl='editpage.aspx?flg=1' ImageUrl="../../../images/new.gif" Visible=<%#Session("IsAddAllowed")%>></asp:HyperLink>
												</HeaderTemplate>
												<itemtemplate>
												<asp:Label ID="hdnlbllocid" Runat=server Visible=False text='<%#DataBinder.Eval(Container, "DataItem.pageid")%>'></asp:Label> 
													<asp:HyperLink ID="hledit" Runat="server" Visible=<%#Session("IsEditAllowed")%> imageurl="../../../images/icon-pencil.gif"></asp:HyperLink>
													<asp:imagebutton Runat="server" EnableViewState="False" ImageUrl="../../../images/icon-delete.gif" Visible="false" AlternateText="Delete"
														CommandName="Delete" CausesValidation="False" ID="cmddel"></asp:imagebutton>
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="left" width="15%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="15%"  VerticalAlign=top cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbpage" Runat="server" text='Page Name' CommandArgument="ibpage"
														CommandName="pagename" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibpage" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
														Visible="false" CommandArgument="ibpage" CausesValidation="False" CommandName="pagename" OnClick="SortMe"></asp:ImageButton> 
													
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblpage" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "pagename")%>' Runat="server" />
													<asp:Label ID="hdnpage" runat=server  text='<%# DataBinder.Eval(Container, "DataItem.pagename") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="40%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="40%" VerticalAlign=top cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lburl" Runat="server" text='Page URL ' CommandArgument="iburl"
														CommandName="pageurl" OnClick="SortMe"></asp:LinkButton>
													<asp:ImageButton ID="iburl" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
														Visible="false" CommandArgument="iburl" CausesValidation="False" CommandName="pageurl" OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblurl" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "pageurl")%>' Runat="server" />
													<asp:Label ID="hdnurl" runat=server text='<%# DataBinder.Eval(Container, "DataItem.pageurl") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
											<asp:templatecolumn>
												<headerstyle horizontalalign="left" width="25%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" VerticalAlign=top Width="25%" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbdesc" Runat="server" text='Description' CommandArgument="ibdesc" CommandName="pagedesc" OnClick="SortMe"></asp:LinkButton>
													<asp:ImageButton ID="ibdesc" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
														Visible="false" CommandArgument="ibdesc" CausesValidation="False" CommandName="pagedesc" OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lbldesc" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "pagedesc")%>' Runat="server" />
													<asp:Label ID="hdndesc" runat=server text='<%# DataBinder.Eval(Container, "DataItem.pagedesc") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
											<asp:templatecolumn>
												<headerstyle horizontalalign="left" width="15%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="15%" VerticalAlign=top cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbinterfacename" Runat="server" text='Interface Name' CommandArgument="ibinterfacename" CommandName="interfacename" OnClick="SortMe"></asp:LinkButton>
													<asp:ImageButton ID="ibinterfacename" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
														Visible="false" CommandArgument="ibinterfacename" CausesValidation="False" CommandName="interfacename" OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblinterfacename" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "interfacename")%>' Runat="server" />
													<asp:Label ID="hdninterfaceid" runat=server text='<%# DataBinder.Eval(Container, "DataItem.interfaceid") %>' Visible=False />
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

