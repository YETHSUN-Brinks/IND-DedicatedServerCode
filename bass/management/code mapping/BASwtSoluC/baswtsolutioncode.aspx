<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.BASwtSolutionCode"  MasterPageFile ="~/MPBASSMain.master" CodeFile="BASwtSolutionCode.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Services<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Solutn Code<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;BAIPL Switch Soln Integratn.</font>								
													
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
											<td class="smlheading" valign="top" width="20%">Switch Solution</td>
											<td class="smlheading" valign="top" width="20%">BA Solution</td>
											<td class="smlheading" valign="top" width="20%">Switch</td>
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
											<td valign="top">
											<asp:TextBox ID="Txtnwksol" Runat="server"  CssClass="fr2"></asp:TextBox>
											</td>
											<td valign="top">
											<asp:TextBox ID="Txtnwksolname" Runat="server"  CssClass="fr2"></asp:TextBox>
											</td>
											<td valign="top">
											<asp:DropDownList ID="ddlcust" Runat=server  DataTextField="networkname" DataValueField="networkid" CssClass="fr2"></asp:DropDownList>
											</td>
											<td>
												<asp:ImageButton Runat=server ID="ibsearch" ImageUrl="../../../images/search1.gif" AlternateText="Search" AccessKey="S"></asp:ImageButton>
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
									<asp:DataGrid ID="dgbaswtsolcode" DataKeyField="banetworksolutionid" Runat="server" Width="100%"  HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="7%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column" width="7%" ></itemstyle>
												<HeaderTemplate>												
												  <asp:HyperLink ID="hladd" Runat=server NavigateUrl='editbaswtSoluC.aspx?flg=1' ImageUrl="../../../images/new.gif" Visible=<%#Session("IsAddAllowed")%> AccessKey="A"></asp:HyperLink>
												</HeaderTemplate>
												<itemtemplate>
												<asp:Label ID="hdnlbllocid" Runat=server Visible=False text='<%#DataBinder.Eval(Container, "DataItem.banetworksolutionid")%>'></asp:Label>
													<asp:HyperLink ID="hledit" Runat=server Visible=<%#Session("IsEditAllowed")%> imageurl="../../../images/icon-pencil.gif" AccessKey="E"></asp:HyperLink>
													<img src="/images/0x0.gif" width="3" border="0">
													<asp:imagebutton Runat="server" EnableViewState=False ImageUrl="../../../images/icon-delete.gif" Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete" CausesValidation="False" ID="cmddel"></asp:imagebutton>
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="18.5%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="18.5%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbcust" Runat=server text='Customer' CommandArgument="Ibcust" CommandName=networkname OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="ibcust" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibcust" CausesValidation=False CommandName=networkname OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label1" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "networkname")%>' Visible= True />
													<asp:Label ID="Label2" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.networkname")%>' Visible=False />
												</itemtemplate>
										   </asp:templatecolumn>
										   
										    <asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="18.5%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="18.5%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbcustsol" Runat=server text='Switch Solution Code' CommandArgument="Ibcustsol" CommandName=networksolutioncode OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="ibcustsol" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="Ibcustsol" CausesValidation=False CommandName=networksolutioncode OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="lblcustsol" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "networksolutioncode")%>' Visible= True />
													<asp:Label ID="hdncustsol" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.networksolutioncode")%>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
											
										   <asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="18.5%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="18.5%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="Lbcustsolcode" Runat=server text='Switch Solution' CommandArgument="Ibcustsolcode" CommandName=networksolution OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="Ibcustsolcode" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="Ibcustsolcode" CausesValidation=False CommandName=networksolution OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="lblcustsolcode" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "networksolution")%>' Visible= True />
													<asp:Label ID="hdncustsolcode" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.networksolution")%>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="18.5%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="18.5%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbsolcode" Runat=server text='BA Solution Code' CommandArgument="ibsolcode" CommandName="basolutioncode" OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="ibsolcode" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibsolcode" CausesValidation=False CommandName="basolutioncode" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="lblsolcode" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "basolutioncode")%>' Visible= True />
													<asp:Label ID="hdnsolcode" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.basolutioncode")%>' Visible=False  />
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="18.5%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="18.5%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbsolution" Runat=server text='BA Solution' CommandArgument="ibsolution" CommandName="basolution" OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="ibsolution" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibsolution" CausesValidation=False CommandName="basolution" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="lblsolution" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "basolution")%>' Visible= True />
													<asp:Label ID="hdnsolution" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.basolution")%>' Visible=False  />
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