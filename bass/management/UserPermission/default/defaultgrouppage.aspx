<%@ Reference Control="~/usercontrols/accesstype.ascx" %>
<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.defaultgrouppage" MasterPageFile ="~/MPBASSMain.master"  CodeFile="defaultgrouppage.aspx.vb" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<A title="Home" href="/../../default.aspx">Home</A></font>&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Management&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;User 
											</font></font></asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">


	<table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
							<tr>
								<td height="1" bgcolor="#ffffff" colspan="2" valign="top"><img src="../../../images/0x0.gif" border="0" height="0"></td>
							</tr>
							<tr>
								<td height="1" colspan="2" valign="top" bgcolor="#ffffff"><img src="../../../images/0x0.gif" border="0" height="1"></td>
							</tr>
							<tr>
								<td height="1" colspan="2" bgcolor="#000000" valign="top"><img src="../../../images/0x0.gif" border="0" height="1"></td>
							</tr>
							<tr>
								<td vAlign="top" bgColor="#ffffff" colSpan="2" height="300">
									<asp:datagrid id="dgGroup" Runat="server" Width="100%" AllowPaging="True" BorderColor="#ffffff" BorderWidth="0 px" AllowSorting="True" Font-Names="verdana" CellSpacing="0" CellPadding="2" BorderStyle="None" DataKeyField="pagegroupid" AutoGenerateColumns="False" ShowFooter="true" EnableViewState="True" HeaderStyle-BackColor="#eeeeee">
										<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="40px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column" width="50px" ></itemstyle>
												<HeaderTemplate>
													<asp:HyperLink ID="hladd" Runat=server NavigateUrl='~/../editdefaultgrouppage.aspx?flg=1' ImageUrl="../../../images/new.gif" Visible=<%#Session("IsAddAllowed")%>></asp:HyperLink>													
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="hdngpid" Runat=server Visible=False text='<%#DataBinder.Eval(Container, "DataItem.pagegroupid")%>'></asp:Label>													
													<asp:Label ID="hdngroupid" Runat="server" Visible="False" text='<%#DataBinder.Eval(Container, "DataItem.groupid")%>'></asp:Label> 
													
													<asp:HyperLink ID="cmddel" Runat=server ImageUrl="../../../images/icon-delete.gif" Visible=<%#Session("IsDeleteAllowed")%>></asp:HyperLink>													
													<img src="/images/0x0.gif" width="3" border="0">													
												</itemtemplate>
											</asp:templatecolumn>
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="80px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="60px" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbPageId" Runat="server" CommandArgument="ibPageId" text='Page Id' CommandName="pageid" OnClick="SortMe"></asp:LinkButton>
													<asp:ImageButton ID="ibPageId" Runat="server" Visible="False" CommandArgument="ibPageId" AlternateText="Sort" ImageUrl="../../../images/up.gif" CausesValidation="False" CommandName="pageid" OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblpageid" CssClass="normalTextSmaller" Text='&nbsp;<%#DataBinder.Eval(Container, "DataItem.pageid")%>' Runat="server" />
												</itemtemplate>
											</asp:templatecolumn>
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="150px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="250px" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbPage" Runat="server" CommandArgument="ibpage" text='Page Description' CommandName="pagename" OnClick="SortMe"></asp:LinkButton>
													<asp:ImageButton ID="ibpage" Runat="server" Visible="False" CommandArgument="ibpage" AlternateText="Sort" ImageUrl="../../../images/up.gif" CausesValidation="False" CommandName="pagename" OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblname" CssClass="normalTextSmaller" Text='&nbsp;<%#DataBinder.Eval(Container, "DataItem.pagedesc")%>' Runat="server" />
												</itemtemplate>
											</asp:templatecolumn>
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="100px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle width="100px" cssclass="grid-item"></itemstyle>
												<HeaderTemplate>
													<asp:Label ID="lblaccess" Runat="server" CssClass="normalTextSmaller"><font color="#000000"><b>Access</b></font></asp:Label>
												</HeaderTemplate>
												<itemtemplate>
													<BA:AccessType id="ucAccessType" runat=server CheckAccess='<%#DataBinder.Eval(Container, "DataItem.AccessId")%>'/>
												</itemtemplate>
											</asp:templatecolumn>
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="115px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle width="173px" cssclass="grid-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbUpdate" Runat="server" text='Update'></asp:LinkButton>
													<asp:ImageButton ID="ibUpdate" Runat="server" Visible="False" AlternateText="Sort" ImageUrl="../../../images/up.gif" CausesValidation="False"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Button ID="btnUpdate" Visible=<%#Session("IsEditAllowed")%> CssClass="normalTextSmaller" Text='&nbsp;Update' Runat="server" CommandName="Update"></asp:Button>
													<!--<asp:Button ID="btnAdd" CssClass="normalTextSmaller" Text='&nbsp;Add' Runat="server" CommandName="Edit"></asp:Button>-->
												</itemtemplate>
											</asp:templatecolumn>
										</columns>
									</asp:datagrid>
								</td>
							</tr>
							<tr>
								<td valign="top" colspan="2" width="100%"><BA:PagePosition id="PagePosition" visible="True" runat="server" /></td>
							</tr>							
						</table>
		</asp:Content>			