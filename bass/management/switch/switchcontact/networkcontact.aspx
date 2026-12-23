<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.NetworkContact" MasterPageFile ="~/MPBASSMain.master"  CodeFile="NetworkContact.aspx.vb" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Machine Stop<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Switch<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Switch Contact Details</font></asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">



  <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
							<tr>
								<td height="1" bgcolor="#ffffff" colspan="2" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
							</tr>
							
							
							
							<tr>
								<td valign="top">
									<table cellspacing="2" cellpadding="0" border="0" width="100%">
										<tr>
										<td class="smlheading" valign="top" width="20%">Contact Person</td>
											<td class="smlheading" valign="top" width="20%">Switch Name</td>
											
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
										<td valign="top">
											<asp:TextBox ID="txtnetworkcontact" Runat="server"  CssClass="fr2">
												
												</asp:TextBox>
											</td>
											<td valign="top">
											<asp:dropdownlist ID="ddlnetwork" Runat="server"  CssClass="fr2" DataTextField="networkname" DataValueField="networkid">
												
												</asp:dropdownlist>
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
									<asp:DataGrid ID="Dgnetworkcontact" DataKeyField="networkcontactid" runat="server" Width="100%"  HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>
										
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="7%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column" width="7%" ></itemstyle>
												<HeaderTemplate>	
												    <asp:HyperLink ID="hladd" Runat=server NavigateUrl='editnetworkcontact.aspx?flg=1' ImageUrl="../../../images/new.gif" Visible=<%#Session("IsAddAllowed")%> AccessKey="A"></asp:HyperLink>
													
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="hdnlbllocid" Runat=server Visible=False text='<%#DataBinder.Eval(Container, "DataItem.networkcontactid")%>'></asp:Label>
													<asp:HyperLink ID="hledit" Runat=server Visible=<%#Session("IsEditAllowed")%> imageurl="../../../images/icon-pencil.gif" AccessKey="E"></asp:HyperLink>
													<img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
													<asp:imagebutton Runat="server" EnableViewState=False ImageUrl="../../../images/icon-delete.gif" Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete" CausesValidation="False" ID="cmddel" ></asp:imagebutton>
												</itemtemplate>
											</asp:templatecolumn>	
										
									
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="18.6%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="18.6%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="Lbcontactperson" Runat=server text='Contact Person' CommandArgument="Ibcontactperson" CommandName=contactperson OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="Ibcontactperson" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="Ibcontactperson" CausesValidation=False CommandName=contactperson OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="lblcontactperson" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "contactperson")%>' Visible= True />
													<asp:Label ID="hdncontactperson" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.contactperson")%>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
									
									
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" Width="18.6%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="18.6%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="Lbmobile" Runat=server text='Mobile' CommandArgument="Ibmobile" CommandName=mobile OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="Ibmobile" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="Ibmobile" CausesValidation=False CommandName=mobile OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="lblmobile" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "mobile")%>' Visible= True />
													<asp:Label ID="hdnmobile" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.mobile")%>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
									
									
									
									
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" Width="18.6%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="18.6%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbtelephone" Runat=server text='Telephone' CommandArgument="ibtelephone" CommandName="telephone" OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="ibtelephone" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibtelephone" CausesValidation=False CommandName="telephone" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="lbltelephone" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "telephone")%>' Visible= True />
													<asp:Label ID="hdntelephone" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.telephone")%>' Visible=False  />
												</itemtemplate>
											</asp:templatecolumn>
									
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" Width="18.6%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="18.6%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="Lbcityname" Runat=server text='City' CommandArgument="Ibcityname" CommandName=cityname OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="Ibcityname" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="Ibcityname" CausesValidation=False CommandName=cityname OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="lblcityname" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "cityname")%>' Visible= True />
													<asp:Label ID="hdncityname" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.cityname")%>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
									
									
									
									
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" Width="18.6%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="18.6%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbnetworkname" Runat=server text='Billing Customer/Switch' CommandArgument="ibnetworkname" CommandName="networkname" OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="ibnetworkname" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibnetworkname" CausesValidation=False CommandName="networkname" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="lblnetworkname" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "networkname")%>' Visible= True />
													<asp:Label ID="hdnnetworkname" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.networkname")%>' Visible=False  />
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