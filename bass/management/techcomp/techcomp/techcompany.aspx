<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.techCompany"  MasterPageFile ="~/MPBASSMain.master" CodeFile="techcompany.aspx.vb" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Machine Stop<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Tech Co.<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Tech Comp Details</font></asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">

	<table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
							<tr>
								<td height="1" bgcolor="#ffffff" colspan="2" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
							</tr>
							<tr>
								<td valign="top">
									<table cellspacing="2" cellpadding="0" border="0" width="100%">
										<tr>
										    <td class="smlheading" valign="top" width="10%">Code </td>										     
											<td class="smlheading" valign="top" width="15%">Name </td>										     
											<td class="smlheading" valign="top" width="15%">City</td>
											<td class="smlheading" valign="top" width="15%">State </td>
											<td class="smlheading" valign="top" width="10%">Zone </td>
											<td class="smlheading" valign="top" width="15%">Country </td>
											
											
											
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
											<td valign="top">
												<asp:TextBox ID="TxttechCompanycode"   Runat="server"  CssClass="fr2" MaxLength =10> 	</asp:TextBox>
											</td>																										
											<td valign="top">
												<asp:TextBox ID="txttechCompany"   Runat="server"  CssClass="fr2" MaxLength =50> 	</asp:TextBox>
											</td>	
											<td valign="top">
												<asp:dropdownlist id="ddlcityname" DataTextField="cityname" DataValueField="cityid" Runat="server"	CssClass="fr2"></asp:dropdownlist>&nbsp;											
											</td>
											<td valign="top">
												<asp:dropdownlist id="ddlstatename"  AutoPostBack=True DataTextField="statename" DataValueField="stateid" Runat="server"	CssClass="fr2"></asp:dropdownlist>&nbsp;											
											</td>											
												
											<td valign="top">
												<asp:dropdownlist id="ddlzonename" AutoPostBack=True DataTextField="zonename" DataValueField="zoneid" Runat="server"	CssClass="fr2" ></asp:dropdownlist>&nbsp;											
											</td>									
											<td valign="top">
												<asp:dropdownlist id="ddlcountryname" AutoPostBack=True  DataTextField="countryname" DataValueField="countryid" Runat="server"	CssClass="fr2"></asp:dropdownlist>&nbsp;											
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
									<asp:DataGrid ID="dgtechCompany" Runat="server" Width="100%" BorderWidth="0 px" DataKeyField="techCompanyid" HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="70px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column" width="70px" ></itemstyle>
												<HeaderTemplate>												
												 <asp:HyperLink ID="hladd" Runat=server NavigateUrl='edittechCompany.aspx?flg=1' ImageUrl="../../../images/new.gif" Visible=<%#Session("IsAddAllowed")%> AccessKey ="A"></asp:HyperLink>
												</HeaderTemplate>
												<itemtemplate>
														<asp:Label ID="hdnlbllocid" Runat=server Visible=False text='<%#DataBinder.Eval(Container, "DataItem.techCompanyid")%>'></asp:Label>
													<asp:HyperLink ID="hledit" Runat=server Visible=<%#Session("IsEditAllowed")%> imageurl="../../../images/icon-pencil.gif" AccessKey ="E"></asp:HyperLink>
													<img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
													<asp:imagebutton Runat="server" EnableViewState=False ImageUrl="../../../images/icon-delete.gif" Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete" CausesValidation="False" ID="cmddel" ></asp:imagebutton>
												</itemtemplate>
											</asp:templatecolumn>	
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="70px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="70px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbtechCompanycode" Runat=server text='Code' CommandArgument="ibtechCompanycode" CommandName="techCompanycode"  OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibtechCompanycode" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibtechCompanycode" CausesValidation=False CommandName="techCompanycode" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label7" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.techCompanycode")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="120px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="120px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbtechCompanyname" Runat=server text='TechCompany' CommandArgument="ibtechCompanyname" CommandName="techCompanyname"  OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibtechCompanyname" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibtechCompanyname" CausesValidation=False CommandName="techCompanyname" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="lbllbtechCompanyname" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.techCompanyname")%>' Visible= True />
												</itemtemplate>											
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="130px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="130px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbtelephone" Runat=server text='Telephone' CommandArgument="ibtelephone" CommandName="telephone"   OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibtelephone" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibtelephone" CausesValidation=False CommandName="telephone" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>													
													<asp:Label ID="Label4" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.telephone")%>' Visible=True  />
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
												<headerstyle horizontalalign="Center" width="100px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="100px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbstatename" Runat=server text='State' CommandArgument="ibstatename" CommandName="statename"  OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibstatename" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibstatename" CausesValidation=False CommandName="statename" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label6" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.statename")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>									
																						
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="80px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="80px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbzonename" Runat=server text='Zone ' CommandArgument="ibzonename" CommandName="zonename"  OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibzonename" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibzonename" CausesValidation=False CommandName="zonename" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label3" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.zonename")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>
																						
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="70px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="70px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbcountryname" Runat=server text='Country' CommandArgument="ibcountryname" CommandName="countryname"  OnClick="sortme" ></asp:LinkButton>
													<asp:ImageButton ID="ibcountryname" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibcountryname" CausesValidation=False CommandName="countryname" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label1" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.countryname")%>' Visible= True />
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
