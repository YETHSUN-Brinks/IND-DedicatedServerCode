<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.servicelock"  MasterPageFile ="~/MPBASSMain.master" CodeFile="servicelock.aspx.vb" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Service&nbsp;</font><IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Service 
										Lock</font>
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
											<td class="smlheading" valign="top" width="20%">Interface</td>
											<td class="smlheading" valign="top" width="18%">Service Type
											</td>
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
											<td valign="top">
												<asp:dropdownlist ID="ddlinterface" Runat="server" CssClass="fr2" DataTextField="interfacename" DataValueField="interfaceid">
													
												</asp:dropdownlist>
											</td>
											<td valign="top">
													<asp:dropdownlist ID="ddlservice" Runat="server" CssClass="fr2" DataTextField="servicetype" DataValueField="servicetypeid">
													
												</asp:dropdownlist>
											</td>
											<td>
												<asp:ImageButton Runat="server" ID="ibsearch" AccessKey="S" ImageUrl="../../../images/search1.gif"
													AlternateText="Search"></asp:ImageButton>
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
								<td height="300" valign="top" colspan="2" bgcolor="#ffffff">
									<asp:DataList ID="dlbc" DataKeyField="interfaceid" OnItemCreated="dlbc_ItemCreated" Runat="server"
										Width="100%" headerstyle-ForeColor="#ffffff" headerstyle-BackColor="#eeeeee"   EnableViewState="True"
										ShowFooter="true" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderColor="#ffffff">
										<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
										<AlternatingItemStyle BackColor="#eeeeee" CssClass="grid-alternate-item"></AlternatingItemStyle>
										<HeaderTemplate>
											<table cellspacing="2" cellpadding="1" border="0" width="100%">
												<tr>
													<td width="10%" align="left">
														<asp:HyperLink ID="hladd" AccessKey="A" Runat="server" NavigateUrl='editservicelock.aspx?flg=1'
															ImageUrl="../../../images/new.gif" text="Add"></asp:HyperLink>
													</td>
													<td width="90%" valign="top">
														<asp:LinkButton ID="lbGAN" Runat="server" text='Interface' CommandArgument="ibGAN" CommandName="Interface"
															></asp:LinkButton>
														<asp:ImageButton ID="ibGAN" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
															Visible="false" CommandArgument="ibGAN" CausesValidation="False" CommandName="Interface" ></asp:ImageButton>
													</td>
												</tr>
											</table>
										</HeaderTemplate>
										<ItemTemplate>
											<table cellspacing="2" cellpadding="1" border="0" width="100%">
												<tr>
													<td valign="top" width="10%" align="left">
													</td>
													<!--<td valign="top" width="30%">-->
													<td valign="top" width="45%" align="left">
														<asp:Label ID="lblgan" Runat=server Visible=False text='<%# DataBinder.Eval(Container,"DataItem.Interfaceid")%>'>
														</asp:Label>
														<asp:LinkButton ID="lbgan" CssClass="normalTextSmaller" Runat=server text='<%#DataBinder.Eval(Container,"DataItem.interfacename")%>' CommandName='select'>
														</asp:LinkButton>
													</td>
													<td valign="top" width="45%" align="left"><asp:Label ID="lblremarks1" Runat="server" CssClass="normalTextSmaller"></asp:Label></td>
												</tr>
											</table>
										</ItemTemplate>
										<SelectedItemTemplate>
											<table cellspacing="2" cellpadding="1" border="0" width="100%">
												<tr>
													<td width="10%" valign="top" align="left">
														<asp:Label ID="lblgandtlid" Runat=server Visible=False text='<%# DataBinder.Eval(Container, "DataItem.Interfaceid")%>'>
														</asp:Label>
													</td>
													<td valign="top" width="45%"><span class="normalTextSmaller"><%#DataBinder.Eval(Container.DataItem,"interfacename")%></span></td>
													<td valign="top" width="45%"><span class="normalTextSmaller"><%#DataBinder.Eval(Container.dataItem,"remarks")%></span></td>
												</tr>
												<tr>
													<td valign="top" colspan="6">
														<table cellspacing="2" cellpadding="1" border="0" width="100%" bgcolor="#ffffff">
															<tr>
																<td width="10%">&nbsp;</td>
																<td valign="top" width="90%">
																	<asp:DataList ID="dlbc1" Runat="server"   RepeatColumns=3 RepeatDirection= Horizontal  OnItemCreated="dlbc1_ItemCreated"  GridLines="Both"  OnItemDataBound="dlbc1_ItemDataBound" DataSource='<%# BindServiceInterFace(DataBinder.Eval(Container.DataItem,"Interfaceid"))%>' Enableviewstate=True Width="100%" HeaderStyle-ForeColor="#ffffff" HeaderStyle-BackColor="#eeeeee"  BorderStyle="none" ShowFooter=True CellPadding=2 CellSpacing=0 Font-Names=Verdana  BorderColor="#ffffff" >
																		<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
																		
																		<HeaderTemplate>
																			<table cellspacing="1" cellpadding="1" border="0" width="100%">
																				<tr align=center>
																					
																					<td valign="top"  class="normalTextSmallerBold">Service Type</td>
																			
																				</tr>
																			</table>
																		</HeaderTemplate>
																		<ItemTemplate>
																			<table cellspacing="1" cellpadding="1" border="0" width="100%">
																				<tr>
																					<td align= "left" width="5%">
																						<asp:Label ID="lblganid1" CssClass="normalTextSmaller"  Runat=server Visible=False text='<%# DataBinder.Eval(Container,"DataItem.servicelockid")%>'/>
																						<asp:imagebutton ImageUrl="../../../images/icon-delete.gif"  Runat=server AlternateText="Delete" CommandName='<%# DataBinder.Eval(Container.DataItem,"servicelockid")%>'   OnClick="DeleteBranchHoliday" CausesValidation="False" ID="ibdelete1"  Visible=True>
																						</asp:imagebutton>
																						<img src="/images/0x0.gif" width="3" border="0">
																					</td>
																					<td valign="top" width="28%" align="Left">
																						<asp:Label ID="lblran" CssClass="normalTextSmaller" Runat=server text='<%#DataBinder.Eval(Container.DataItem,"servicetype")%>' />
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
											</table>
										</SelectedItemTemplate>
									</asp:DataList>
								</td>
							</tr>
							<tr>
								<td colspan="2">
									<table cellspacing="0" cellpadding="0" border="0" width="100%">
										<tr>
											<td width="10%" colspan="5">&nbsp;</td>
											<td width="60%">
												<asp:Label ID="lblpagecount" Runat="server" CSSClass="normalTextSmaller"></asp:Label>
											</td>
											<td width="40%" align="right">
												<asp:HyperLink id="lbprev" runat="server" CssClass="normalTextSmaller" text='&lt'></asp:HyperLink>
												<asp:HyperLink id="lbnext" runat="server" CssClass="normalTextSmaller" text='&gt'></asp:HyperLink>
											</td>
										</tr>
									</table>
								</td>
							</tr>
							<tr>
								<td vAlign="top" colSpan="2" align="center"><!--#Include virtual="../../../includes/hotkeylist.inc"--></td>
							</tr>
						</table>
					</asp:Content>