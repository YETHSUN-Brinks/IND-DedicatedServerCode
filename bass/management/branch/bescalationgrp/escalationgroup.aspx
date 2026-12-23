<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>

<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.branchescalation" MasterPageFile ="~/MPBASSMain.master"  CodeFile="escalationgroup.aspx.vb" %>

<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1"> 
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Escalation Master<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Escalation Group</font>				
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">

						<table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
							<tr>
								<td height="1" bgcolor="#ffffff" colspan="2" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
							</tr>						
							
							<tr>
								<td valign="top">
									<table cellspacing="2" cellpadding="0" border="0" width="100%">
										<tr>
											<td class="smlheading" valign="top" width="20%">Level No.</td>
											<td class="smlheading" valign="top" width="18%">Branch Name</td>
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
											<td valign="top">
											<asp:TextBox ID="Txtescalationno" Runat="server"  CssClass="fr2" MaxLength="1">
												
												</asp:TextBox>
											</td>
											<td valign="top">
											<asp:dropdownlist ID="ddlbranch" Datavaluefield="branchid" Datatextfield="branchname" Runat="server"  CssClass="fr2"></asp:DropDownList>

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
									<asp:DataGrid ID="dgescalationgroup"  DataKeyField="escalationgroupid" Runat="server" Width="100%"  HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>
						                       
						                       <asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="50px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column" width="50px" ></itemstyle>
												<HeaderTemplate>												
													
													<asp:HyperLink ID="hladd"  Runat=server NavigateUrl='editescalationgroup.aspx?flg=1' ImageUrl="../../../images/new.gif" AccessKey="A" Visible=<%#Session("IsAddAllowed")%>></asp:HyperLink>
												</HeaderTemplate>
												<itemtemplate>
					                                <asp:Label ID="hdnlbllocid" Runat=server Visible=False text='<%#DataBinder.Eval(Container, "DataItem.escalationgroupid")%>'></asp:Label>
												    <asp:HyperLink ID="hledit"  Runat=server Visible=<%#Session("IsEditAllowed")%>  imageurl="../../../images/icon-pencil.gif" AccessKey="E"></asp:HyperLink>
													<img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
													<asp:imagebutton Runat="server"  EnableViewState=False ImageUrl="../../../images/icon-delete.gif"  Visible='<%#Session("IsDeleteAllowed")%>'   AlternateText="Delete" Commandname=delete CausesValidation="False" id="cmddel" ></asp:imagebutton>
													
												</itemtemplate>
											</asp:templatecolumn>	
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center"  cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="50px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="lbescalationno" Runat=server text='Level No.' CommandArgument="ibescalationno"  CommandName="escalationno" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibescalationno" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibescalationno"  CommandName="escalationno" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblescalationno" Width="40px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "escalationno")%>' Runat="server" />
													<asp:Label ID="hdnescalationno" runat=server text='<%# DataBinder.Eval(Container, "DataItem.escalationno") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center"  cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="100px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="lbbranchname" Runat=server text='Branch Name' CommandArgument="ibbranchname"  CommandName="branchname" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibbranchname" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibbranchname"  CommandName="branchname" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblbranchname" Width="100px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "branchname")%>' Runat="server" />
													<asp:Label ID="hdnbranchname" runat=server text='<%# DataBinder.Eval(Container, "DataItem.branchname") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
																		
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center"  cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="50px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="lbemp1" Runat=server text='Employee1' CommandArgument="ibemp1"  CommandName="emp1" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibemp1" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibemp1"  CommandName="emp1" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblemp1" Width="40px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "emp1")%>' Runat="server" />
													<asp:Label ID="hdnemp1" runat=server text='<%# DataBinder.Eval(Container, "DataItem.emp1") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
									
									<asp:templatecolumn>
												<headerstyle horizontalalign="Center"  cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="50px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="lbemp2" Runat=server text='Employee2' CommandArgument="ibemp2"  CommandName="emp2" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibemp2" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibemp2"  CommandName="emp2" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblemp2" Width="40px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "emp2")%>' Runat="server" />
													<asp:Label ID="hdnemp2" runat=server text='<%# DataBinder.Eval(Container, "DataItem.emp2") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
									
									
									<asp:templatecolumn>
												<headerstyle horizontalalign="Center"  cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="50px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="lbemp3" Runat=server text='Employee3' CommandArgument="ibemp3"  CommandName="emp3" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibemp3" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibemp3"  CommandName="emp3" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblemp3" Width="40px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "emp3")%>' Runat="server" />
													<asp:Label ID="hdnemp3" runat=server text='<%# DataBinder.Eval(Container, "DataItem.emp3") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
									
									<asp:templatecolumn>
												<headerstyle horizontalalign="Center"  cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="50px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="lbemp4" Runat=server text='Employee4' CommandArgument="ibemp4"  CommandName="emp4" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibemp4" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibemp4"  CommandName="emp4" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblemp4" Width="40px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "emp4")%>' Runat="server" />
													<asp:Label ID="hdnemp4" runat=server text='<%# DataBinder.Eval(Container, "DataItem.emp4") %>' Visible=False />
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