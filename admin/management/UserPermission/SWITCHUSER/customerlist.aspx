<%@ Reference Page="~/ErrMessage.aspx" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="Admin.CustomerList" MasterPageFile ="~/MPAdminMain.master" CodeFile="CustomerList.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<A title="Home" href="/../../default.aspx">Home</A></font>&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Security&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Customer List 
															</font></font></asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">
						<table cellpadding="1" cellspacing="1" class="tan-border" width="100%" border="0" height="500">
							<tr>
								<td valign="top">
									<table cellSpacing="0" cellPadding="0" width="100%" border="0">
										<tr>
											<td valign="top">
												<table cellpadding="3" cellspacing="1" width="100%" border="0">
													<tr>
													    <td class="smlheading" valign="top" width="15%">Switch Name</td>
														<td class="smlheading" valign="top" width="15%">Switch User</td>
														<td class="smlheading" valign="top" width="15%">Employee</td>
														<td class="smlheading" valign="top" width="15%">Group Name</td>
														
														<td><asp:Label ID="lblsearch" Runat="server" Visible="false"></asp:Label>&nbsp;</td>
													</tr>
													
													<tr>
													    <td valign="top"><asp:DropDownList ID="ddlswitchname" AutoPostBack="true" Runat="server"  CssClass="fr2" DataTextField="networkname" DataValueField="networkid"></asp:DropDownList></td>
														<td valign="top"><asp:DropDownList ID="ddlswitch" Runat="server"  CssClass="fr2" DataTextField="unamentcode" DataValueField="userid"></asp:DropDownList></td>
														<td valign =top ><asp:DropDownList ID="ddlemp" Runat="server" CssClass="fr2" DataTextField="networkempname" DataValueField="networkempid"></asp:DropDownList></td>
														<td valign =top ><asp:DropDownList ID="ddlgroup" Runat="server" CssClass="fr2" DataTextField="groupname" DataValueField="groupid"></asp:DropDownList></td>
														<td>
															<asp:ImageButton AccessKey="S" Runat="server" ID="ibsearch" ImageUrl="../../../images/search1.gif" AlternateText="Search"></asp:ImageButton>
														</td>
													</tr>
													
												</table>
											</td>
										</tr>
										<tr height="5">
											<td></td>
										</tr>
										<tr>
											<td vAlign="top" bgColor="#000000" colSpan="10" height="1"><IMG height="1" src="<%=Application("APPLICATION_PATH")%>/Images/0x0.gif" border="0"></td>
										</tr>
										<tr>
											<td>
												<asp:DataList ID="dlswitch" CellPadding="2" CellSpacing="0" Runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
													DataKeyField="userid">
													<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
													<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
													<HeaderTemplate>
														<table cellpadding="1" cellspacing="1" border="0" width="100%">
															<tr>
																<td valign="top" width="5%"><asp:HyperLink ID="hladd"  Visible=<%# Session("IsAddAllowed")%> ImageUrl="../../../Images/new.gif" Runat="server" NavigateUrl="editusertypeinfo.aspx?flg=1"></asp:HyperLink></td>
																
																<td class="normalTextSmaller" align="left" width="10%"><asp:LinkButton ID="lbswitchcode" Runat="server" text='Switch Code' CommandArgument="ibswitchcode"
																		CommandName="networkcode" OnClick="SortMe"></asp:LinkButton><asp:ImageButton ID="ibswitchcode" Runat="server" AlternateText="Sort" ImageUrl="../../../Images/up.gif"
																		Visible="false" CausesValidation="False" CommandArgument="ibswitchcode" CommandName="networkcode" OnClick="SortMe"></asp:ImageButton></td>
																<td class="normalTextSmaller" align="left" width="10%"><asp:LinkButton ID="lbswitch" Runat="server" text='Switch Name' CommandArgument="ibswitch" CommandName="networkname"
																		OnClick="SortMe"></asp:LinkButton><asp:ImageButton ID="ibswitch" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible="false"
																		CausesValidation="False" CommandArgument="ibswitch" CommandName="networkname" OnClick="SortMe"></asp:ImageButton></td>
																<td class="normalTextSmaller" align="left" width="10%"><asp:LinkButton ID="lbuser" Runat="server" text='User Name' CommandArgument="ibuser" CommandName="username"
																		OnClick="SortMe"></asp:LinkButton><asp:ImageButton ID="ibuser" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible="false"
																		CausesValidation="False" CommandArgument="ibuser" CommandName="username" OnClick="SortMe"></asp:ImageButton></td>
																		
																		<td class="normalTextSmaller" align="left" width="10%"><asp:LinkButton ID="lbgroup" Runat="server" text='Group Name' CommandArgument="ibgroup" CommandName="groupname"
																		OnClick="SortMe"></asp:LinkButton><asp:ImageButton ID="ibgroup" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible="false"
																		CausesValidation="False" CommandArgument="ibgroup" CommandName="groupname" OnClick="SortMe"></asp:ImageButton></td>
																		
																		<td class="normalTextSmaller" align="left" width="10%"><asp:LinkButton ID="lbname" Runat="server" text='Employee' CommandArgument="ibname" CommandName="networkempname"
																		OnClick="SortMe"></asp:LinkButton><asp:ImageButton ID="ibname" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible="false"
																		CausesValidation="False" CommandArgument="ibname" CommandName="networkempname" OnClick="SortMe"></asp:ImageButton></td>
															</tr>
															
															<tr>
																<td></td>
																<td></td>
															</tr>
														</table>
													</HeaderTemplate>
													<ItemTemplate>
														<table id="parent" cellpadding="1" cellspacing="1" runat="server" width="100%">
															<tr>
																<td>
																	<table cellpadding="1" cellspacing="1" runat="server" border="0" width="100%">
																		<tr>
																			<td width="5%"><asp:HyperLink ID="hledit" Runat=server ImageUrl="../../../Images/icon-pencil.gif" Visible=<%# Session("IsEditAllowed")%>></asp:HyperLink><asp:Label ID="hdnnetworkid" Visible=False Runat=server text='<%# DataBinder.Eval(Container,"DataItem.userid")%>'></asp:Label></td>
																			<td class="normalTextSmaller" align="left" width="10%"><%# DataBinder.Eval(Container.DataItem,"networkcode")%></td>
																			<td class="normalTextSmaller" align="left" width="10%"><%# DataBinder.Eval(Container.DataItem,"networkname")%></td>
																			<td class="normalTextSmaller" align="left" width="10%"><%# DataBinder.Eval(Container.DataItem,"username")%></td>
																			<td class="normalTextSmaller" align="left" width="10%"><%# DataBinder.Eval(Container.DataItem,"groupname")%></td>
																			<td class="normalTextSmaller" align="left" width="10%"><%# DataBinder.Eval(Container.DataItem,"networkempname")%>&nbsp;
																			
																			
																			<asp:Label ID="hdnlbllocid" Runat=server Visible=false  text='<%#DataBinder.Eval(Container, "DataItem.userid")%>'></asp:Label> </td>
																		</tr>
																		<tr>
																			<td width="5%"></td>
																			<td valign="top" colspan="10" bgcolor="#ffffff" width="90%">
																				<TABLE WIDTH="100%" BORDER="0" CELLSPACING="0" CELLPADDING="1">
																					<TR>
																						<TD bgcolor="#000000"><TABLE WIDTH="100%" BGCOLOR="#ffffff" BORDER="0" bordercolor="#000000" CELLSPACING="0"
																								CELLPADDING="0">
																								<TR>
																									<TD>
																										<asp:DataList ID="dlcustomer" Width="100%"  CellSpacing="0" CellPadding="0" Runat="server"   RepeatColumns=3 DataSource=<%# BindSwitchCustoer(DataBinder.Eval(Container.DataItem,"userid"))%>>
																											<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
																											<AlternatingItemStyle></AlternatingItemStyle>
																											<HeaderTemplate>
																												<table cellpadding="1" cellspacing="2" border="0" width="100%">
																													<tr>
																														<td class="normalTextSmaller" align="left" width="30%" bgcolor="#eeeeee"><b>Customer Name</b></td>
																													</tr>
																												</table>
																											</HeaderTemplate>
																											<ItemTemplate>
																												<table cellpadding="1" cellspacing="2" runat="server" border="0" width="100%" ID="Table1">
																													<tr>
																														
																														<td class="normalTextSmaller" align="left" width="30%">
																														
																														<%# DataBinder.Eval(Container.DataItem,"customername")%></td>
																														
																													</tr>
																												</table>
																											</ItemTemplate>
																										</asp:DataList>
																									</TD>
																								</TR>
																							</TABLE>
																						</TD>
																					</TR>
																				</TABLE>
																			</td>
																		</tr>
																	</table>
																</td>
															</tr>
														</table>
													</ItemTemplate>
												</asp:DataList>
											</td>
										</tr>
									</table>
								</td>
							</tr>
							<tr>
            <td colspan="2">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td width="10%" colspan="5">
                            &nbsp;</td>
                        <td width="60%">
                            <asp:Label ID="lblpagecount" runat="server" CssClass="normalTextSmaller"></asp:Label>
                        </td>
                        <td width="40%" align="right">
                            <asp:DropDownList ID="ddlpages" runat="server" AutoPostBack="True">
                            </asp:DropDownList>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
						</table>
					</asp:Content>