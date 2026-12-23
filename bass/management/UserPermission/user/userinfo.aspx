<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.UserInfo" MasterPageFile ="~/MPBASSMain.master" CodeFile="UserInfo.aspx.vb" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<A title="Home" href="/../../default.aspx">Home</A></font>&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Management&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;User 
							</font></font></asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">


	<table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
							<tr>
								<td height="1" bgcolor="#ffffff" colspan="2" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
							</tr>
							<tr>
								<td valign="top">
									<table cellspacing="2" cellpadding="0" border="0" width="100%">
										<tr>
											<td class="smlheading" valign="top" width="18%">User Name</td>
											<td class="smlheading" valign="top" width="18%">Branch</td>
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
											<td valign="top">
												<asp:TextBox ID="txtuser" CssClass="fr2" MaxLength="20" Width="100" Runat="server"></asp:TextBox>
											</td>
											<td valign="top">
												<asp:DropDownList ID="ddlbranch" Runat="server" CssClass="fr2" DataTextField="branchname" DataValueField="branchid"></asp:DropDownList>
											</td>
											<td>
												<asp:ImageButton Runat="server" ID="ibsearch" ImageUrl="../../../images/search1.gif" AlternateText="Search"></asp:ImageButton>
											</td>
										</tr>
									</table>
								</td>
							</tr>
							
							<tr>
								<td height="1" colspan="2" valign="top" bgcolor="#ffffff"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
							</tr>
							<tr>
								<td height="1" colspan="2" bgcolor="#000000" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
							</tr>
							
							<tr>
								<td height="300" valign="top" colspan="2" bgcolor="#ffffff" width="100%">
								
									<asp:DataGrid ID="dguser" Runat="server" Width="100%" DataKeyField="userid" HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2"
										CellSpacing="0" Font-Names="verdana"  BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>																															
											<asp:templatecolumn>											
												<headerstyle horizontalalign="Center" width="7%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column"  VerticalAlign=Top  width="7%"></itemstyle>
												<HeaderTemplate>
													<asp:HyperLink ID="hladd" Runat="server" NavigateUrl='editusermas.aspx?flg=1' ImageUrl="../../../images/new.gif" Visible=<%#Session("IsAddAllowed")%>></asp:HyperLink>
												</HeaderTemplate>
												<itemtemplate>
												<asp:Label ID="hdnlbllocid" Runat=server Visible=False text='<%#DataBinder.Eval(Container, "DataItem.userid")%>'></asp:Label> 
													<asp:HyperLink ID="hledit" Runat="server" Visible=<%#Session("IsEditAllowed")%> imageurl="../../../images/icon-pencil.gif"></asp:HyperLink>
													
													<img src="/images/0x0.gif" width="3" border="0">
													<asp:imagebutton Runat="server" EnableViewState="False" ImageUrl="../../../images/icon-delete.gif" Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete"
														CommandName="Delete" CausesValidation="False" ID="cmddel"></asp:imagebutton>
												</itemtemplate>
											</asp:templatecolumn>
											
											
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center"   cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left"   VerticalAlign=top cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="Linkbutton1" Runat="server" text='Employee Name' CommandArgument="Linkbutton1"
														CommandName="empname" OnClick="SortMe"></asp:LinkButton>
													<asp:ImageButton ID="Imagebutton1" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
														Visible="false" CommandArgument="Imagebutton1" CausesValidation="False" CommandName="empname" OnClick="SortMe" ></asp:ImageButton> 
													
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="Label1"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "empname")%>' Runat="server" />
													<asp:Label ID="Label2" runat=server  text='<%# DataBinder.Eval(Container, "DataItem.empname") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center"   cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left"   VerticalAlign=top cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbuser" Runat="server" text='Login Name' CommandArgument="ibuser"
														CommandName="username" OnClick="SortMe"></asp:LinkButton>
													<asp:ImageButton ID="ibuser" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
														Visible="false" CommandArgument="ibuser" CausesValidation="False" CommandName="username" OnClick="SortMe" ></asp:ImageButton> 
													
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lbluser"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "username")%>' Runat="server" />
													<asp:Label ID="hdnuser" runat=server  text='<%# DataBinder.Eval(Container, "DataItem.username") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
											
											
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center"   cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left"  VerticalAlign=top cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbbranch" Runat="server" text='Branch ' CommandArgument="ibbranch"
														CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
													<asp:ImageButton ID="ibbranch" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
														Visible="false" CommandArgument="ibbranch" CausesValidation="False" CommandName="branchname" OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblbranch"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "branchname")%>' Runat="server" />
													<asp:Label ID="hdnbranch" runat=server text='<%# DataBinder.Eval(Container, "DataItem.branchname") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center"   cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left"  VerticalAlign=top cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbgroup" Runat="server" text='Group Name' CommandArgument="ibgroup" CommandName="groupname" OnClick="SortMe"></asp:LinkButton>
													<asp:ImageButton ID="ibgroup" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
														Visible="false" CommandArgument="ibgroup" CausesValidation="False" CommandName="groupname" OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblgroup" Width="120px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "groupname")%>' Runat="server" />
													<asp:Label ID="hdngroup" runat=server text='<%# DataBinder.Eval(Container, "DataItem.groupname") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>											
										</columns>
									</asp:DataGrid>
								</td>
							</tr>
							<tr>
								<td valign="top" colspan="2" width="100%"><BA:PagePosition id="PagePosition" visible="True" runat="server" /></td>
							</tr>
							<tr>
								<td colspan="2"><asp:ValidationSummary ID="vsmessage" Runat="server" DisplayMode="List" EnableClientScript="True" HeaderText="We have found following Errors."
										ShowSummary="True"></asp:ValidationSummary></td>
							</tr>
						</table>
	</asp:Content>				