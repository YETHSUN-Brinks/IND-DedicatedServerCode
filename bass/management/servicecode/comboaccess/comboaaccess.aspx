<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.comboaaccess"  MasterPageFile ="~/MPBASSMain.master"CodeFile="comboaaccess.aspx.vb" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>

<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Management&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Service Code&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Combo Access</font></font></font> 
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
											
											<td class="smlheading" valign="top" width="18%">Combo Access</td>
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
											<td valign="top">
											
												<asp:TextBox ID="txtcombo" Runat="server" CssClass="fr2">
												
												</asp:TextBox >
											
											</td>
											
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
									<asp:DataGrid ID="dgcombo"  DataKeyField="comboid" Runat="server" Width="100%"  HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>
											
											
											
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="50px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column" width="50px" ></itemstyle>
												<HeaderTemplate>												
													<asp:HyperLink ID="hladd" Runat=server NavigateUrl='editcomboaccess.aspx?flg=1' ImageUrl="../../../images/new.gif" AccessKey="A"></asp:HyperLink>
												</HeaderTemplate>
												<itemtemplate>
														<asp:Label ID="hdnlbllocid" Runat=server Visible=False text='<%#DataBinder.Eval(Container, "DataItem.comboid")%>' ></asp:Label>
													<asp:HyperLink ID="hledit"  Runat=server Visible=<%#Session("IsEditAllowed")%>  imageurl="../../../images/icon-pencil.gif" AccessKey="E"></asp:HyperLink>
													<img src="/images/0x0.gif" width="3" border="0">
													<asp:imagebutton Runat="server"  EnableViewState=False ImageUrl="../../../images/icon-delete.gif"  Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete"  Commandname=delete CausesValidation="False"   id="cmddel" ></asp:imagebutton>
												</itemtemplate>
											</asp:templatecolumn>	
											
											
											
											
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="140px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="140px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbcombo" Runat=server text='Combo Access' CommandArgument="ibcombo" CommandName="combo" OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="ibcombo" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibcombo" CausesValidation=False CommandName="combo" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblcombo" Width="80px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "combo")%>' Runat="server" />
													<asp:Label ID="hdnbcombo" runat=server text='<%# DataBinder.Eval(Container, "DataItem.combo") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
									
									
									
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="125px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="125px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="Lbremarks" Runat=server text='Remarks' CommandArgument="Ibremarks" CommandName="remarks" OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="Ibremarks" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="Ibremarks" CausesValidation=False CommandName="remarks" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="Lblremarks" Width="100px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "remarks")%>' Runat="server" />
													<asp:Label ID="hdnremarks" runat=server text='<%# DataBinder.Eval(Container, "DataItem.remarks") %>' Visible=False />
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
									<td  vAlign="top" colSpan="2" align="center"><!--#Include virtual="../../../includes/hotkeylist.inc"--></td>
							</tr>

						</table>
			</asp:Content>
	