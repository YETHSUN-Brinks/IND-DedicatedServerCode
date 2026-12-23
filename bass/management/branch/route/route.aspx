<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.route"  MasterPageFile ="~/MPBASSMain.master" CodeFile="route.aspx.vb" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>

<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Branch<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Route<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Route Nos.</font> 						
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
											<td class="smlheading" valign="top" width="20%">routeno</td>										
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>											
											<td valign="top">
												<asp:TextBox ID="txtRoute" Runat="server"  CssClass="fr2"></asp:TextBox>
											</td>								
											
											<td>
												<asp:ImageButton Runat=server ID="ibsearch" ImageUrl="../../../images/search1.gif" AlternateText="Search" AccessKey="s"></asp:ImageButton>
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
									<asp:DataGrid ID="dgRoute"  DataKeyField="routeid" Runat="server" Width="100%"  HeaderStyle-BackColor="#eeeeee" EnableViewState="True"   ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="7%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column" width="7%" ></itemstyle>
												<HeaderTemplate>												
												 <asp:HyperLink ID="hladd"  AccessKey="A" Runat=server NavigateUrl='editRoute.aspx?flg=1' ImageUrl="../../../images/new.gif" Visible=<%#Session("IsAddAllowed")%>></asp:HyperLink>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="hdnlbllocid" Runat=server Visible=False text='<%#DataBinder.Eval(Container, "DataItem.routeid")%>'></asp:Label>
													<asp:HyperLink ID="hledit" AccessKey="E" Runat=server Visible=<%#Session("IsEditAllowed")%> imageurl="../../../images/icon-pencil.gif" ></asp:HyperLink>
													<img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
													<asp:imagebutton Runat="server" EnableViewState=False ImageUrl="../../../images/icon-delete.gif" Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete"  CommandName="Delete" CausesValidation="False" ID="cmddel"></asp:imagebutton>
												</itemtemplate>
											</asp:templatecolumn>																					
																				
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="15%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="15%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton  ID="lbRoute" Runat=server text='Routeno' CommandArgument="ibRoute" CommandName="routeno"  OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibRoute" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibRoute" CausesValidation=False CommandName="routeno" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label3" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.routeno")%>' Visible=True />
												</itemtemplate>
											</asp:templatecolumn>
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="78%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="78%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbremarks" Runat=server text='Remarks' CommandArgument="ibremarks" CommandName="remarks"  OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibremarks" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibremarks" CausesValidation=False CommandName="remarks" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="lblremarks" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.remarks")%>' Visible=True />
												</itemtemplate>
											</asp:templatecolumn>
									</Columns>
									</asp:DataGrid>
									
								</td>
							</tr>
							
							<tr><td valign=top colspan=2 width="100%"><BA:PagePosition id="PagePosition" visible=True runat=server /></td></tr>
							<tr>
								<td colspan="2"><asp:ValidationSummary ID="vsmessage" Runat="server" CssClass ="normalTextSmaller" DisplayMode="List" EnableClientScript="True" HeaderText="We have found following Errors." ShowSummary="True"></asp:ValidationSummary></td>
							</tr>
							<tr>
								<td align="center" colspan="2" width="100%"><!--#Include virtual="../../../includes/hotkeylist.inc"--></td>
							</tr>							
						</table>
</asp:Content>					
