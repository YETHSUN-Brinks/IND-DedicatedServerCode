<%@ Page Language="VB" AutoEventWireup="false" CodeFile="CompleteStop.aspx.vb" Inherits="BASS.PendingStop" MasterPageFile ="~/MPBASSMain.master"%>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;E-Masters
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Stops&nbsp;
     <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;CDP Stop Entry</font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">
<table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
							<tr>
								<td height="1" bgcolor="#ffffff" colspan="2" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
							</tr>
													
							<tr>
								<td valign="top">
									<table cellspacing="2" cellpadding="0" border="0" width="100%">
										<tr>
											<td class="smlheading" valign="top" width="20%">Branch Name</td>
											<td class="smlheading" valign="top" width="18%">Customer Name</td>
											<td class="smlheading" valign="top" width="18%">Stop Id</td>
											<td class="smlheading" valign="top" width="18%">Cust Stop ID</td>
											<td class="smlheading" valign="top" width="18%">From Date</td>
											<td class="smlheading" valign="top" width="18%">To  Date</td>
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
											<td valign="top">
											<asp:dropdownlist ID="ddlbranch" Runat="server"  CssClass="fr2" DataTextField="branchname" DataValueField="branchid" AutoPostBack =true ></asp:dropdownlist>
											</td> 
											<td valign="top">
											<asp:dropdownlist ID="ddlcustname" Runat="server"  CssClass="fr2" DataTextField="customername" DataValueField="customerid"></asp:dropdownlist>
											</td>
											<td valign="top">
											<asp:TextBox ID="txtstopid" Runat="server"  CssClass="fr2" MaxLength ="10">	</asp:TextBox>											
											</td>
											<td valign="top">
											<asp:TextBox ID="txtcuststopid" Runat="server"  Width =75% CssClass="fr2" MaxLength ="10">	</asp:TextBox>											
											</td>
											<td valign="top">
											<asp:TextBox ID="txtfromdate" Runat="server" CssClass="fr2" MaxLength ="10">	</asp:TextBox> 	 										
									<asp:RequiredFieldValidator ID="Requiredfieldvalidator1" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter date" ControlToValidate="txtfromdate"></asp:RequiredFieldValidator>
									<asp:RegularExpressionValidator ID="revedt" runat="server" CssClass="normalTextSmaller"  ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="None"> </asp:RegularExpressionValidator>
											</td>
											<td valign="top">
											<asp:TextBox ID="txttodate" Runat="server"   CssClass="fr2" MaxLength ="10">	</asp:TextBox>	
											<asp:RequiredFieldValidator  ID="Requiredfieldvalidator26" runat="server" CssClass="normalTextSmaller" Display="Dynamic"  ErrorMessage="Please enter date" ControlToValidate="txttodate"></asp:RequiredFieldValidator>
											<asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="txttodate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="None">
                            </asp:RegularExpressionValidator>
											</td> 
											<td>
												<asp:ImageButton Runat=server ID="ibsearch" ImageUrl="../images/search1.gif" AlternateText="Search" AccessKey ="s"></asp:ImageButton>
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
									<asp:DataGrid ID="dgcdp" DataKeyField="stopid" Runat="server" Width="100%"  HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True"  Width="80px" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>
														
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="left"  Width="10%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="10%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="lbranch" Runat=server text='Branch' CommandArgument="ibbranch"  CommandName="branchname" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibbranch" Runat=server AlternateText="Sort" ImageUrl="../images/up.gif" Visible=false CommandArgument="ibbranch"  CommandName="branchname" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblbranch"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "branchname")%>' Runat="server" />
													</itemtemplate>
											</asp:templatecolumn>
											<asp:templatecolumn>
												<headerstyle horizontalalign="left"  Width="10%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="10%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="lcustname" Runat=server text='Customer Name' CommandArgument="ibcustname"  CommandName="customername" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibcustname" Runat=server AlternateText="Sort" ImageUrl="../images/up.gif" Visible=false CommandArgument="ibcustname"  CommandName="customername" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblcustname"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "customername")%>' Runat="server" />
													</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="left"  Width="10%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="10%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="lstopid" Runat=server text='Stop Name' CommandArgument="ibstopid"  CommandName="stopid" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibstopid" Runat=server AlternateText="Sort" ImageUrl="../images/up.gif" Visible=false CommandArgument="ibstopid"  CommandName="stopid" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblstopid"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "stopname")%>' Runat="server" />
													</itemtemplate>
											</asp:templatecolumn>
										<asp:templatecolumn>
												<headerstyle horizontalalign="left"  Width="10%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="10%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="custunid" Runat=server text='Customer Stop Id' CommandArgument="ibcustunid"  CommandName="customerunid" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibcustunid" Runat=server AlternateText="Sort" ImageUrl="../images/up.gif" Visible=false CommandArgument="ibcustunid"  CommandName="customerunid" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblcustunid"  CssClass="normalTextSmaller" Text='<%#DataBinder.Eval(Container,"DataItem.customerunid")%>' Runat="server" />
													</itemtemplate>
											</asp:templatecolumn>
									<asp:templatecolumn>
												<headerstyle horizontalalign="left"  Width="10%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="10%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="lpickupdate" Runat=server text='Pick-up Date' CommandArgument="ibpickupdate"  CommandName="pickupdate" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibpickupdate" Runat=server AlternateText="Sort" ImageUrl="../images/up.gif" Visible=false CommandArgument="ibpickupdate"  CommandName="pickupdate" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblpickupdate"  CssClass="normalTextSmaller" Text='<%#GetDate(DataBinder.Eval(Container,"DataItem.pickupdate"))%>' Runat="server" />
													</itemtemplate>
											</asp:templatecolumn>
									<asp:templatecolumn>
												<headerstyle horizontalalign="left"  Width="10%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="right" Width="10%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="ldslip" Runat=server text='Deposit Slip Amt' CommandArgument="ibdslip"  CommandName="TotalAmtDS" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibdslip" Runat=server AlternateText="Sort" ImageUrl="../images/up.gif" Visible=false CommandArgument="ibdslip"  CommandName="TotalAmtDS" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lbldslip"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "TotalAmtDS")%>' Runat="server" />
													</itemtemplate>
											</asp:templatecolumn>
											<asp:templatecolumn>
												<headerstyle horizontalalign="left"  Width="10%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="right" Width="10%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="lphy" Runat=server text='Physical Amt' CommandArgument="ibphy"  CommandName="TotalAmtPC" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibphy" Runat=server AlternateText="Sort" ImageUrl="../images/up.gif" Visible=false CommandArgument="ibphy"  CommandName="TotalAmtPC" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblphy"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "TotalAmtPC")%>' Runat="server" />
													</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="left"  Width="10%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="right"  Width="10%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
											
												    <font size ="2"><asp:Label ID ="lbldiff" CssClass="normalTextBigBold" Text ="Difference" runat =server ></asp:Label></font>					
												</HeaderTemplate>
												<itemtemplate>
									                <asp:Label ID ="txtdiff" CssClass="normalTextsmallerBold" runat =server  ForeColor =red></asp:Label>					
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
								<td  vAlign="top" colSpan="2" align="left"><asp:Label ID="lblhotkey" Runat="server"></asp:Label></td>
							</tr>
						</table>

</asp:content>

