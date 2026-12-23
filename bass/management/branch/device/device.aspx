<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>

<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.device" MasterPageFile ="~/MPBASSMain.master" CodeFile="device.aspx.vb" %>

<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Management&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Branch&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Device</font>
						
</asp:Content> 
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">



<table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
							<tr>
								<td height="1" bgcolor="#ffffff" colspan="2" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
							</tr>
							
							
							
							<tr>
								<td valign="top">
									<table cellspacing="2" cellpadding="0" border="0" width="100%">
										<tr>
											
											<td class="smlheading" valign="top" width="18%">Device Name</td>
											<td class="smlheading" valign="top" width="18%">Switch Address</td>
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
											
											<td valign="top"><asp:TextBox ID="Txtdevice" Runat="server"  CssClass="fr2" MaxLength ="50"></asp:TextBox></td>
											<td valign="top"><asp:TextBox ID="Txtnetworkadd" Runat="server"  CssClass="fr2" MaxLength ="50"></asp:TextBox></td>
											<td>
												<asp:ImageButton Runat=server ID="ibsearch" ImageUrl="../../../images/search1.gif" AlternateText="Search" AccessKey="S"></asp:ImageButton>
											</td>
										</tr>
									</table>
								</td>
							
							<tr>
								<td height="1" colspan="2" valign="top" bgcolor="#ffffff"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
							</tr>
							<tr>
								<td height="1" colspan="2" bgcolor="#000000" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
							</tr>
							<tr>
								<td align=left  height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
									<asp:DataGrid ID="dgdevice" DataKeyField="deviceid" Runat="server" Width="100%"  HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>
											
											
											
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="7%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column" width="7%" ></itemstyle>
												<HeaderTemplate>												
													<asp:HyperLink ID="hladd" Runat=server NavigateUrl='editdevice.aspx?flg=1' ImageUrl="../../../images/new.gif" Visible=<%#Session("IsAddAllowed")%> AccessKey="A"></asp:HyperLink>
												</HeaderTemplate>
												<itemtemplate>
												<asp:Label ID="hdnlbllocid" Runat=server Visible=False text='<%#DataBinder.Eval(Container, "DataItem.deviceid")%>'></asp:Label>
													<asp:HyperLink ID="hledit" Runat=server Visible=<%#Session("IsEditAllowed")%> imageurl="../../../images/icon-pencil.gif" AccessKey="E"></asp:HyperLink>
													<img src="/images/0x0.gif" width="3" border="0">
													<asp:imagebutton Runat="server" EnableViewState=False ImageUrl="../../../images/icon-delete.gif" Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete" CausesValidation="False" ID="cmddel"></asp:imagebutton>
												</itemtemplate>
											</asp:templatecolumn>	
											
											
											
											
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center"  cssclass="grid-header" verticalalign="Middle" Width="31%"></headerstyle>
												<itemstyle horizontalalign="left"   VerticalAlign="Top" cssclass="grid-first-item" Width="31%"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="Lbdevice" Runat=server text='Device Name' CommandArgument="Ibdevice" CommandName=device OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="Ibdevice" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="Ibdevice" CausesValidation=False CommandName=device OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Lbldevice" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "device")%>' Visible= True />
													<asp:Label ID="hdndevice" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.device")%>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
									
									
									
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center"  cssclass="grid-header" verticalalign="Middle" Width="31%"></headerstyle>
												<itemstyle horizontalalign="left"  VerticalAlign="Top" cssclass="grid-first-item" Width="31%"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="Lbnetworkaddress" Runat=server text='Network Address' CommandArgument="Ibnetworkaddress" CommandName=networkaddress OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="Ibnetworkaddress" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="Ibnetworkaddress" CausesValidation=False CommandName=networkaddress OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Lblnetworkaddress" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "networkaddress")%>' Visible= True />
													<asp:Label ID="hdnnetworkaddress" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.networkaddress")%>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
									
									<asp:templatecolumn>
												<headerstyle horizontalalign="Center"  cssclass="grid-header" verticalalign="Middle" Width="31%"></headerstyle>
												<itemstyle horizontalalign="left"   VerticalAlign="Top" cssclass="grid-first-item" Width="31%"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="Lbremarks" Runat=server text='Remarks' CommandArgument="Ibremarks" CommandName=remarks OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="Ibremarks" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="Ibremarks" CausesValidation=False CommandName=remarks OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Lblremarks" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "remarks")%>' Visible= True />
													<asp:Label ID="hdnremarks" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.remarks")%>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
									
									
									
									
									
									
									</Columns>
									</asp:DataGrid>
									
								</td>
							</tr>
							
							<tr><td valign=top colspan=2 width="100%"><BA:PagePosition id="PagePosition" visible=True runat=server /></td></tr>
							<tr>
								<td colspan="2"><asp:ValidationSummary ID="vsmessage" Runat="server" DisplayMode="List" EnableClientScript="True" HeaderText="We have found following Errors." ShowSummary="True"></asp:ValidationSummary></td>
							</tr>
							<tr>
								<td align="center" width="100%" colSpan="2"><!--#Include virtual="../../../includes/hotkeylist.inc"--></td>
								</tr>
						</table>
					
</asp:Content> 
