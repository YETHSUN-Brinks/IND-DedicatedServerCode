
<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false" CodeFile="spokelocation.aspx.vb" Inherits="BASS.spokelocation" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Branch<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Spoke Location<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp; Branch Spoke Location Allocation</font> 		
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" Runat="Server">
	<table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
							<tr>
								<td height="1" bgcolor="#ffffff" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
							</tr>
							<tr>
								<td valign="top">
									<table cellspacing="2" cellpadding="0" border="0" width="100%">
										<tr>
											<td class="smlheading" valign="top" width="20%">Branch</td>
											<td class="smlheading" valign="top" width="18%">Spoke Location</td>
											<td><asp:Label ID="lblsearch" Runat="server"   Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
										<td valign="top">
											<asp:dropdownlist ID="ddlbranch" Runat="server"  CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
												
												</asp:dropdownlist>
											</td>
											
											<td valign="top">
											<asp:TextBox ID="txtspokeloc" Runat="server" MaxLength="100" CssClass="fr2"></asp:TextBox>
											</td>
											<td>
												<asp:ImageButton Runat=server ID="ibsearch" AccessKey="S" ImageUrl="../../../images/search1.gif" AlternateText="Search"></asp:ImageButton>
											</td>
										</tr>
									</table>
								</td>
							</tr>
							<tr>
								<td height="1" valign="top" bgcolor="#ffffff"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
							</tr>
							<tr>
								<td height="1" bgcolor="#000000" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
							</tr>
							<tr>
								<td align=left  height="300" valign="top" bgcolor="#ffffff" width="100%">
									<asp:DataGrid ID="dgSpLoc"  DataKeyField="spokelocationid" Runat="server" Width="100%"  HeaderStyle-BackColor="#eeeeee" EnableViewState="True"   ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>
											<asp:templatecolumn>
												<headerstyle horizontalalign="Left" width="7%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column" width="7%" ></itemstyle>
												<HeaderTemplate>												
												 <asp:HyperLink ID="hladd"  AccessKey="A" Runat=server NavigateUrl='editspokelocation.aspx?flg=1' ImageUrl="../../../images/new.gif" Visible=<%#Session("IsAddAllowed")%>></asp:HyperLink>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="hdnlbllocid" Runat=server Visible=False text='<%#DataBinder.Eval(Container, "DataItem.spokelocationid")%>'></asp:Label>
													<asp:HyperLink ID="hledit" AccessKey="E" Runat=server Visible=<%#Session("IsEditAllowed")%> imageurl="../../../images/icon-pencil.gif" ></asp:HyperLink>
													<img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
													<asp:imagebutton Runat="server" EnableViewState=False ImageUrl="../../../images/icon-delete.gif" Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete"  CommandName="Delete" CausesValidation="False" ID="cmddel"></asp:imagebutton>
												</itemtemplate>
											</asp:templatecolumn>																					
																				
											<asp:templatecolumn>
												<headerstyle horizontalalign="Left" width="15%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="15%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton  ID="lbRoute" Runat=server text='Branch' CommandArgument="ibbranch" CommandName="branchname"  OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibbranch" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibbranch" CausesValidation=False CommandName="branchname" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label3"  CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.branchname")%>' Visible=True />
												</itemtemplate>
											</asp:templatecolumn>
											<asp:templatecolumn>
												<headerstyle horizontalalign="Left" width="78%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="78%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbsploc" Runat=server text='Spoke Location' CommandArgument="ibsploc" CommandName="spokelocation"  OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibsploc" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibsploc" CausesValidation=False CommandName="spokelocation" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="lblSpokLoc" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.spokelocation")%>' Visible=True />
												</itemtemplate>
											</asp:templatecolumn>
									</Columns>
									</asp:DataGrid>
									
								</td>
								
							</tr>
							<tr>
								<td>
									<table cellspacing="0" cellpadding="0" border="0" width="100%">
										<tr>
											<td width="10%" colspan="5">&nbsp;</td>
											<td width="60%">
												<tr><td valign=top colspan=2 width="100%"><BA:PagePosition id="PagePosition" visible=True runat=server /></td></tr>
											</td>
											<td width="40%" align="right">
												
											</td>
										</tr>
										
									</table>
								</td>
							</tr>
							<tr>
								<td  vAlign="top" align="center">
								<!--#Include virtual="../../../includes/hotkeylist.inc"-->
								</td>
							</tr>			
						</table>
</asp:Content>

