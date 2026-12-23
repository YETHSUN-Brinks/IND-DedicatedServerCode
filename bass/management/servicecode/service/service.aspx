<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.service"  MasterPageFile ="~/MPBASSMain.master" CodeFile="service.aspx.vb" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Services<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Service Types<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Service Offered</font></asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">

		<table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
							<tr>
								<td height="1" bgcolor="#ffffff" colspan="2" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
							</tr>						
							
							<tr>
								<td valign="top">
									<table cellspacing="2" cellpadding="0" border="0" width="100%">
										<tr>
											<td class="smlheading" valign="top" width="20%">Service </td>
											<td class="smlheading" valign="top" width="20%">Service Sub Group</td>
											<td class="smlheading" valign="top" width="20%">Service Group</td>
											
											
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
											<td valign="top">
											<asp:TextBox ID="Txtservicetype" Runat="server"  CssClass="fr2"></asp:TextBox>
											</td>
											<td valign="top">
											<asp:DropDownList ID="ddlssg" Runat=server  DataTextField="servicesubgroup"  DataValueField="servicesubgroupid"  CssClass="fr2" ></asp:DropDownList>
											</td>
											<td valign="top">
											<asp:DropDownList ID="ddlsg" Runat=server  DataTextField="servicegroup"  DataValueField="servicegroupid" CssClass="fr2" ></asp:DropDownList>
											</td>
											
											<td>
												<asp:ImageButton Runat=server ID="ibsearch" ImageUrl="../../../images/search1.gif" AlternateText="Search" AccessKey = "S" ></asp:ImageButton>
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
									<asp:DataGrid ID="dgservicetype" DataKeyField="servicetypeid" Runat="server" Width="100%"  HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>
																	
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Left" width="10%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column" width="10%" ></itemstyle>
												<HeaderTemplate>												
												 <asp:HyperLink ID="hladd" Runat=server NavigateUrl='editservice.aspx?flg=1' ImageUrl="../../../images/new.gif" Visible=<%#Session("IsAddAllowed")%> AccessKey ="A"></asp:HyperLink>
												</HeaderTemplate>
												<itemtemplate>
														<asp:Label ID="hdnlbllocid" Runat=server Visible=False text='<%#DataBinder.Eval(Container, "DataItem.servicetypeid")%>'></asp:Label>
													<asp:HyperLink ID="hledit" Runat=server Visible=<%#Session("IsEditAllowed")%> imageurl="../../../images/icon-pencil.gif" AccessKey ="E"></asp:HyperLink>
													
													<img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
													<asp:imagebutton Runat="server" EnableViewState=False ImageUrl="../../../images/icon-delete.gif" Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete" CausesValidation="False" ID="cmddel"></asp:imagebutton>
												</itemtemplate>
											</asp:templatecolumn>	
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Left" Width="18.5%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="18.5%" VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbservicetype" Runat=server text='Service' CommandArgument="ibservicetype" CommandName="servicetype" OnClick="sortme"></asp:LinkButton >
													<asp:ImageButton ID="ibservicetype" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibservicetype" CausesValidation=False CommandName="servicetype" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
												    <asp:label ID="lblservicetype"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "servicetype")%>' Runat="server" />
												    <asp:Label ID="hdnservicetype"  CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.servicetype")%>' Visible=False />
											   </itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Left" Width="23.5%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="23.5%" VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbservicesubgroup" Runat=server text='Service Sub Group' CommandArgument="ibservicesubgroup" CommandName="servicesubgroup" OnClick="sortme"></asp:LinkButton >
													<asp:ImageButton ID="ibservicesubgroup" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibservicesubgroup" CausesValidation=False CommandName="servicesubgroup" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
												    <asp:label ID="Label1"  CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "servicesubgroup")%>'  Runat="server" />
												    
											   </itemtemplate>
											</asp:templatecolumn>
											<asp:templatecolumn>
												<headerstyle horizontalalign="Left" Width="23.5%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="23.5%" VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbservicegroup" Runat=server text='Service Group' CommandArgument="ibservicegroup" CommandName="servicegroup" OnClick="sortme"></asp:LinkButton >
													<asp:ImageButton ID="ibservicegroup" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false 
													CommandArgument="ibservicegroup" CausesValidation=False CommandName="servicegroup" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
												    <asp:label ID="Label3"  CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "servicegroup")%>' Runat="server" />
												    
											   </itemtemplate>
											</asp:templatecolumn>
												<asp:templatecolumn>
												<headerstyle horizontalalign="Left" Width="20%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="20%" VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbActivity" Runat=server text='Activity' CommandArgument="activityname" CommandName="activityname" OnClick="sortme"></asp:LinkButton >
													<asp:ImageButton ID="activityname" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false
													 CommandArgument="activityname" CausesValidation=False CommandName="activityname" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
												    <asp:label ID="Lblactivityname"  CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "activityname")%>'  Runat="server" />												    
											   </itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Right" Wrap=false Width="23.5%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="Right"   Width="23.5%" VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
												<asp:LinkButton ID="lbservicetime" Wrap=false Runat=server text='Service Time' CommandArgument="ibservicetime" CommandName="servicetime" OnClick="sortme"></asp:LinkButton >
													<asp:ImageButton ID="ibservicetime" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibservicetime" CausesValidation=False CommandName="ibservicetime" OnClick="sortme"></asp:ImageButton>
													<%--<asp:LinkButton ID="lbservicetime" Runat=server text='Service Time' CommandArgument="ibservicetime" CommandName="servicetime" OnClick="sortme"></asp:LinkButton >
													<asp:ImageButton ID="ibservicetime" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibservicetime" CausesValidation=False CommandName="servicetime" OnClick="sortme"></asp:ImageButton>--%>
												</HeaderTemplate>
												<itemtemplate>
												    <asp:label ID="lblservicetime"  CssClass="normalTextSmaller"  Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "servicetime")%>' Runat="server" />
												  <%--  <asp:Label ID="hdnservicetime"  CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.servicetime")%>' Visible=False />--%>
											   </itemtemplate>
											</asp:templatecolumn>
											
										<asp:TemplateColumn>
										<headerstyle horizontalalign="Center" Width="27%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign=Center Width="27%" VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
											<HeaderTemplate>
												<asp:LinkButton Runat=server text='Operator' ID="lbOperator" CommandArgument="iboperator" CommandName="operator" OnClick="SortMe"></asp:LinkButton>
												<asp:Imagebutton Runat=server ID="ibOperator"  CommandName = "operator" CommandArgument="ibOperator" ImageUrl = "../../../images/up.gif" Visible=False onclick = "sortme"></asp:Imagebutton>
											</HeaderTemplate>
											<ItemTemplate>
											        <asp:Label Runat=server ID="lbloperator" CssClass="normaltextsmallerbold"></asp:Label>
											        <asp:Label Runat=server ID="lboperator" Visible=False text='<%#DataBinder.Eval(container,"DataItem.operator")%>'></asp:Label>
											</ItemTemplate>
										</asp:TemplateColumn>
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