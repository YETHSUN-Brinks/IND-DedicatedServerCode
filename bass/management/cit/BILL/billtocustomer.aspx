<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.billtocustomer"  MasterPageFile ="~/MPBASSMain.master" CodeFile="billtocustomer.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;customer<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Billing Customer<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Billing Customer Details</font> 
                													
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
										    								     
											<td class="smlheading" valign="top" width="15%">Customer Name </td>										     
											<td class="smlheading" valign="top" width="15%">City</td>
											<td class="smlheading" valign="top" width="15%">State </td>
											<td class="smlheading" valign="top" width="10%">Zone </td>
											<td class="smlheading" valign="top" width="15%">Country </td>
											
											
											
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
																																					
											<td valign="top">
												<asp:TextBox ID="txtnetwork"   Runat="server"  CssClass="fr2" MaxLength =50> 	</asp:TextBox>
											</td>	
											<td valign="top">
												<asp:dropdownlist id="ddlcityname" DataTextField="cityname" DataValueField="cityid" Runat="server"	CssClass="fr2"></asp:dropdownlist>&nbsp;											
											</td>
											<td valign="top">
												<asp:dropdownlist id="ddlstatename" DataTextField="statename" DataValueField="stateid" Runat="server"	CssClass="fr2"></asp:dropdownlist>&nbsp;											
											</td>											
												
											<td valign="top">
												<asp:dropdownlist id="ddlzonename" DataTextField="zonename" DataValueField="zoneid" Runat="server"	CssClass="fr2" ></asp:dropdownlist>&nbsp;											
											</td>									
											<td valign="top">
												<asp:dropdownlist id="ddlcountryname" DataTextField="countryname" DataValueField="countryid" Runat="server"	CssClass="fr2"></asp:dropdownlist>&nbsp;											
											</td>	
											
											<td>
												<asp:ImageButton Runat=server ID="ibsearch" ImageUrl="../../../images/search1.gif" AlternateText="Search" AccessKey ="S"></asp:ImageButton>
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
									<asp:DataGrid ID="dgcit" Runat="server" Width="100%"  DataKeyField="billtocustomerid" HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="100px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column" width="100px" ></itemstyle>
												<HeaderTemplate>												
												 <asp:HyperLink ID="hladd" Runat=server NavigateUrl='editbilltocustomer.aspx?flg=1' ImageUrl="../../../images/new.gif" Visible=<%#Session("IsAddAllowed")%> AccessKey ="A"></asp:HyperLink>
												</HeaderTemplate>
												<itemtemplate>
														<asp:Label ID="hdnlbllocid" Runat=server Visible=False text='<%#DataBinder.Eval(Container, "DataItem.billtocustomerid")%>'></asp:Label>
													<asp:HyperLink ID="hledit" Runat=server Visible=<%#Session("IsEditAllowed")%> imageurl="../../../images/icon-pencil.gif" AccessKey ="E"></asp:HyperLink>
													<img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
													<asp:imagebutton Runat="server" EnableViewState=False ImageUrl="../../../images/icon-delete.gif" Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete" CausesValidation="False" ID="cmddel" ></asp:imagebutton>
												</itemtemplate>
											</asp:templatecolumn>	
											
									
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="180px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="180px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbcustname" Runat=server text='Customer' CommandArgument="ibcustname" CommandName="billtocustomer"  OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibcustname" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibcustname" CausesValidation=False CommandName="billtocustomer" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="lblcustname" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.billtocustomer")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>															
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="125px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="125px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbcountryname" Runat=server text='Country' CommandArgument="ibcountryname" CommandName="countryname"  OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibcountryname" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibcountryname" CausesValidation=False CommandName="countryname" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label1" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.countryname")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>																	
											
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="125px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="125px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbcityname" Runat=server text='City' CommandArgument="ibcityname" CommandName="cityname"  OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibcityname" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibcityname" CausesValidation=False CommandName="cityname" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label5" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.cityname")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="125px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="125px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbstatename" Runat=server text='State' CommandArgument="ibstatename" CommandName="statename"  OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibstatename" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibstatename" CausesValidation=False CommandName="statename" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label6" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.statename")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>	
											
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="100px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="25px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbtelephone" Runat=server text='Telephone' CommandArgument="ibtelephone" CommandName="phone"   OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibtelephone" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibtelephone" CausesValidation=False CommandName="phone" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>													
													<asp:Label ID="Label4" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.phone")%>' Visible=True  />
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