<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>

<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.bempcell"  MasterPageFile ="~/MPBASSMain.master" CodeFile="bempcell.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Communication<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Cellular<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Mobile User Allocation</font>								
							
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
											<td class="smlheading" valign="top" width="10%">First Name</td>
											<td class="smlheading" valign="top" width="10%">Middle Name</td>
											<td class="smlheading" valign="top" width="10%">Last Name</td>
											<td class="smlheading" valign="top" width="10%">Cell No</td>
											<td class="smlheading" valign="top" width="10%">Branch</td>
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
											<td valign="top">
											<asp:TextBox ID="txtempname" Runat="server"  CssClass="fr2"  Width="120px" MaxLength ="50"></asp:TextBox></td> 										
											<td valign="top">
											<asp:TextBox ID="txtmname" Runat="server"  CssClass="fr2" Width="120px" MaxLength ="50"></asp:TextBox></td> 										
											<td valign="top">
											<asp:TextBox ID="txtlname" Runat="server"  CssClass="fr2" Width="120px" MaxLength ="50"></asp:TextBox></td> 										
											
											<td valign="top">
											<asp:TextBox ID="txtcellno" Runat="server"  CssClass="fr2" Width="120px" MaxLength="50"></asp:TextBox>
											</td>
											<td valign="top">
											<asp:dropdownlist ID="ddlbranch" Runat="server"  CssClass="fr2" DataTextField="branchname"  DataValueField="branchid"></asp:dropdownlist>
											</td>
										
											<td>
												<asp:ImageButton Runat=server ID="ibsearch" ImageUrl="../../../images/search1.gif" AlternateText="Search" AccessKey ="s"></asp:ImageButton>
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
									<asp:DataGrid ID="dgbranchempcell" DataKeyField="empcellid" Runat="server" Width="100%"  HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True"  Width="80px" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>
											
										
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center"  cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column"  ></itemstyle>
												<HeaderTemplate>												
													<asp:HyperLink ID="hladd"  Runat=server NavigateUrl='editbempcell.aspx?flg=1' Visible=<%#Session("IsAddAllowed")%> ImageUrl="../../../images/new.gif"  AccessKey ="a"></asp:HyperLink>
												</HeaderTemplate>
												
												<itemtemplate>
													<asp:Label ID="hdnlbllocid" Runat=server Visible=False text='<%#DataBinder.Eval(Container, "DataItem.empcellid")%>'></asp:Label>
													<asp:HyperLink ID="hledit"  Runat=server Visible=<%#Session("IsEditAllowed")%>  imageurl="../../../images/icon-pencil.gif" AccessKey ="e"></asp:HyperLink>
													<img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
													<asp:imagebutton Runat="server"  EnableViewState=False ImageUrl="../../../images/icon-delete.gif"  Visible='<%#Session("IsDeleteAllowed")%>'   AlternateText="Delete" Commandname=delete CausesValidation="False"   id="cmddel" ></asp:imagebutton>
												</itemtemplate>
											</asp:templatecolumn>	
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center"   cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left"   VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="Lbbranchname" Runat=server text='Branch Name' CommandArgument="ibbranchname"  CommandName="branchname" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="Ibbranchname" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibbranchname"  CommandName="branchname" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="Lblbranchname"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "branchname")%>' Runat="server" />
													<asp:Label ID="hdnbranchname" runat=server text='<%# DataBinder.Eval(Container, "DataItem.branchname") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center"    cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left"   VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="Lbfname" Runat=server text='Employee Name' CommandArgument="ibfname"  CommandName="fname" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="Ibfname" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibfname"  CommandName="fname" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="Lblfname"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "fullname")%>' Runat="server" />
													<asp:Label ID="hdnfname" runat=server text='<%# DataBinder.Eval(Container, "DataItem.fname") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
									
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center"   cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left"   VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="Lbcellnumber" Runat=server text='Cell No' CommandArgument="ibcellnumber"  CommandName="cellnumber" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="Ibcellnumber" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibcellnumber"  CommandName="cellnumber" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="Lblcellnumber"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "cellnumber")%>' Runat="server" />
													<asp:Label ID="hdncellnumber" runat=server text='<%# DataBinder.Eval(Container, "DataItem.cellnumber") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center"   cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left"    VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="lballotedon" Runat=server text='Alloted On' CommandArgument="iballotedon"  CommandName="allotedon" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="iballotedon" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="iballotedon"  CommandName="allotedon" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="Label1"  CssClass="normalTextSmaller" Text='<%# getdate(DataBinder.Eval(Container.DataItem, "allotedon"))%>' Runat="server" />
													<asp:Label ID="Label2" runat=server text='<%# DataBinder.Eval(Container, "DataItem.allotedon") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn Visible =false >
												<headerstyle horizontalalign="Center"    cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left"    VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="lbrevokedon" Runat=server text='Revoked On' CommandArgument="ibrevokedon"  CommandName="revokedon" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibrevokedon" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibrevokedon"  CommandName="revokedon" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="Label3"  CssClass="normalTextSmaller" Text='<%# getdate(DataBinder.Eval(Container.DataItem, "revokedon"))%>' Runat="server" />
													<asp:Label ID="Label4" runat=server text='<%# DataBinder.Eval(Container, "DataItem.allotedon") %>' Visible=False />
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
