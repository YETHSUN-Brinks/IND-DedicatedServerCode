<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.city" MasterPageFile="~/MPBASSMain.master" CodeFile="city.aspx.vb" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Branch<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Location<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;City</font> 
						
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
											<td class="smlheading" valign="top" width="20%">City Name </td>
											<td class="smlheading" valign="top" width="20%">State Name</td>
                                            <td class="smlheading" valign="top" width="20%">GST State Name</td>
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
											
											<td valign="top">
												<asp:TextBox ID="txtcity" Runat="server" CssClass="fr2">
												
												</asp:TextBox >
											</td>
											<td valign="top">
											<asp:dropdownlist ID="ddlstate" Runat="server"  CssClass="fr2" DataTextField="statename" DataValueField="stateid">
												
												</asp:dropdownlist>
											</td>
                                            <td valign="top">
											<asp:dropdownlist ID="ddlGSTState" Runat="server"  CssClass="fr2" DataTextField="statename" DataValueField="stateid">
												
												</asp:dropdownlist>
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
									<asp:DataGrid ID="dgcity" Runat="server" Width="100%"  HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"  DataKeyField="cityid" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										
										<columns>
											
											
											
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="7%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column" width="7%" ></itemstyle>
												<HeaderTemplate>												
													
													<asp:HyperLink ID="hladd" Runat=server Visible=<%#Session("IsAddAllowed")%>  NavigateUrl='editcity.aspx?flg=1' ImageUrl="../../../images/new.gif" AccessKey="a"></asp:HyperLink>
												</HeaderTemplate>
												<itemtemplate>
											       		
													<asp:Label ID="hdnlbllocid" Runat=server Visible=False text='<%#DataBinder.Eval(Container, "DataItem.cityid")%>'></asp:Label>
													<asp:HyperLink ID="hledit"  Runat=server Visible=<%#Session("IsEditAllowed")%>  imageurl="../../../images/icon-pencil.gif" AccessKey="e"></asp:HyperLink>
													<img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
													<asp:imagebutton Runat="server"  EnableViewState=False ImageUrl="../../../images/icon-delete.gif"  Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete"   Commandname=delete CausesValidation="False"   id="cmddel" ></asp:imagebutton>
												
												</itemtemplate>
											</asp:templatecolumn>	
											
											
											
											
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="25%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="25%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												
												<HeaderTemplate>
													<asp:LinkButton ID="lbcity" Runat=server text='City Name' CommandArgument="ibcity"  CommandName="Cityname" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibcity" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibcity"  CommandName="Cityname" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												
												<itemtemplate>
													<asp:label ID="lblcity"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "cityname")%>' Runat="server" />
													<asp:Label ID="hdncity" runat=server text='<%# DataBinder.Eval(Container, "DataItem.cityname") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
									
									
									
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="25%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="25%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbcitycode" Runat=server text='CityCode' CommandArgument="ibcitycode" CommandName="citycode" OnClick="SortMe"></asp:LinkButton>
													<asp:ImageButton ID="ibcitycode" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibcitycode" CausesValidation=False CommandName="citycode" OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblcitycode"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "citycode")%>' Runat="server" />
													<asp:Label ID="hdncitycode" runat=server text='<%# DataBinder.Eval(Container, "DataItem.citycode") %>' Visible=False />
													
												</itemtemplate>
											</asp:templatecolumn>
									
									
									
									
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="25%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="25%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbstate" Runat=server text='State Name' CommandArgument="ibstate" CommandName="statename" OnClick="SortMe"></asp:LinkButton>
													<asp:ImageButton ID="ibstate" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibstate" CausesValidation=False CommandName="statename" OnClick="Sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblstate"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "statename")%>' Runat="server" />
													<asp:Label ID="hdnstate" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.statename")%>' Visible=False  />
												</itemtemplate>
											</asp:templatecolumn>
									
									
									<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="25%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="25%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbgststate" Runat=server text='GST State Name' CommandArgument="ibgststate" CommandName="GSTStateName" OnClick="SortMe"></asp:LinkButton>
													<asp:ImageButton ID="ibGststate" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibGststate" CausesValidation=False CommandName="GSTStateName" OnClick="Sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblgststate"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "GSTStateName")%>' Runat="server" />
													<asp:Label ID="hdngststate" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.GSTStateName")%>' Visible="false"  />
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