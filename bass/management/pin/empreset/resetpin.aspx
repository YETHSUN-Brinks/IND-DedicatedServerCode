<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.resetpin"  MasterPageFile ="~/MPBASSMain.master" CodeFile="resetpin.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="/../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Security<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Pin Access<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Emp Pin Reset</font>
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
										<td class="smlheading" valign="top" width="15%">Employee Name</td>									
										<td class="smlheading" valign="top" width="20%">Branch</td>																				
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
										<td valign="top">
											<asp:TextBox ID="Txtfname" Runat="server"  CssClass="fr2">	</asp:TextBox>
										</td>
										<td valign="top">
											<asp:DropDownList ID="ddlbranch" DataTextField ="Branchname" DataValueField ="branchid" Runat =server > </asp:DropDownList> 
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
									<asp:DataGrid ID="Dgemployeepin" DataKeyField="resetemployeepinid" runat="server" Width="100%"  HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>
																	
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="5%" cssclass="grid-header" verticalalign="Middle">
												</headerstyle>
												<itemstyle cssclass="grid-edit-column" width="5%"></itemstyle>
												<HeaderTemplate>	
												    <asp:HyperLink ID="hladd" Runat=server NavigateUrl='EditEmpResetPin.aspx?flg=1' ImageUrl="../../../images/new.gif" Visible=<%#Session("IsAddAllowed")%> AccessKey="A"></asp:HyperLink>
													
												</HeaderTemplate>
												
												
												<itemtemplate>
													<asp:Label ID="hdnlbllocid" Runat=server Visible=False text='<%#DataBinder.Eval(Container, "DataItem.resetemployeepinid")%>'></asp:Label>
													<asp:HyperLink ID="hledit" Runat=server imageurl="../../../images/icon-pencil.gif" Visible=false AccessKey="E"></asp:HyperLink>
													<img src="/images/0x0.gif" width="3" border="0">
													
												</itemtemplate>
											</asp:templatecolumn>	
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="12%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="12%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbbranch" Runat=server text='Branch' CommandArgument="ibbranch" CommandName="Branchname" OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="ibbranch" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibbranch" CausesValidation=False CommandName="branchname" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label3" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "branchname")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>								
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="9%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="9%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbemployeeFName" Runat=server text='Employee' CommandArgument="ibemployeeFName" CommandName="fname" OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="ibemployeeFName" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibemployeeFName" CausesValidation=False CommandName="fname" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label1" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "fname")%>' Visible= True />
													
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="10%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="10%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lblocktypename" Runat=server text='Lock' CommandArgument="iblocktypename" CommandName="fname" OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="iblocktypename" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="iblocktypename" CausesValidation=False CommandName="fname" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label2" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "locktypename")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="8%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="8%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lboldpin1" Runat=server text='Old-Pin1' CommandArgument="iboldpin1" CommandName="oldpin1" OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="iboldpin1" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="iboldpin1" CausesValidation=False CommandName="oldpin1" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="lblmhpin" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "oldpin1")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="8%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="8%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lboldpin2" Runat=server text='Old-pin2' CommandArgument="iboldpin2" CommandName="oldpin2" OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="iboldpin2" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="iboldpin2" CausesValidation=False CommandName="oldpin2" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label5" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "oldpin2")%>' Visible= True />
													
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="8%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="8%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lboldpin3" Runat=server text=' Old-Pin3' CommandArgument="iboldpin3" CommandName="oldpin3" OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="iboldpin3" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="iboldpin3" CausesValidation=False CommandName="oldpin3" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label7" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "oldpin3")%>' Visible= True />
													
												</itemtemplate>
											</asp:templatecolumn>
								
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="8%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="8%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lboldpin4" Runat=server text=' Old-Pin4' CommandArgument="iboldpin4" CommandName="oldpin4" OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="iboldpin4" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="iboldpin4" CausesValidation=False CommandName="oldpin4" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label9" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "oldpin4")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="10%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="10%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="Lbremarks" Runat=server text='Remarks' CommandArgument="Ibremarks" CommandName=remarks OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="Ibremarks" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="Ibremarks" CausesValidation=False CommandName=remarks OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Lblremarks" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "remarks")%>' Visible= True />
													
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