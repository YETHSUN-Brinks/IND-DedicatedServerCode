<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.billcustdt" MasterPageFile ="~/MPBASSMain.master" CodeFile="billcustdt.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Customer<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Billing Cust<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Serv Cust Allocatn</font> 
                								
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
											<td class="smlheading" valign="top" width="25%">Billing Customer Name</td>											
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>													
											<td valign="top">
												<asp:dropdownlist id="ddlbillcust" DataTextField="billtocustomer" DataValueField="billtocustomerid" Runat="server"	CssClass="fr2">													
												</asp:dropdownlist>&nbsp;											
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
								<asp:datalist id="dlbc" Width="100%" DataKeyField="billtocustomerid" BorderColor="#ffffff" Font-Names="verdana" CellSpacing="0"
												CellPadding="2" BorderStyle="None" ShowFooter="true" EnableViewState="True" headerstyle-BackColor="#eeeeee"
												headerstyle-ForeColor="#ffffff" Runat="server" >
												<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
												<AlternatingItemStyle BackColor="#eeeeee" CssClass="grid-alternate-item"></AlternatingItemStyle>
												<HeaderTemplate>
													<TABLE WIDTH="100%" BORDER="0" CELLSPACING="0" CELLPADDING="0">
														<TR>
															<TD width="10%" >
															<asp:HyperLink id="hladd" accessKey="A" Visible=<%#Session("IsAddAllowed")%> Runat="server" ImageUrl="../../../images/new.gif" text="Add"
															NavigateUrl="editbillcustdt.aspx?flg=1"></asp:HyperLink>
																
															</TD> 
															<TD width="80%">
																<asp:LinkButton ID="lbbillcust" Runat="server" text='Billing Customer' CommandArgument="ibbillcust" CommandName="BillToCustomer" OnClick="SortMe"></asp:LinkButton>
																<asp:ImageButton ID="ibbillcust" Runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
																	Visible="false" CommandArgument="ibbillcust" CausesValidation="False" CommandName="BillToCustomer" OnClick="SortMe"></asp:ImageButton>
															</TD>																													
														</TR>
													</TABLE>
												</HeaderTemplate>
												<ItemTemplate>
													<TABLE   id="Parent"  runat=server WIDTH="100%" BORDER="0" CELLSPACING="0" CELLPADDING="0">
													<tr><td>
													<TABLE   WIDTH="100%" BORDER="0" CELLSPACING="0" CELLPADDING="0">
														<TR>
															<td valign="top" width="10%" align="left">																															
																<asp:imagebutton Runat="server" Visible=<%#Session("IsDeleteAllowed")%> EnableViewState="False" ImageUrl="../../../images/icon-delete.gif" AlternateText="Delete"
																	CommandName="Delete"   CausesValidation="False" ID="cmddel"></asp:imagebutton>																
															</td>															
															<td valign="top" width="75%" align="left">
																<asp:Label Runat=server ID="lblbillcust" Visible=True CssClass="normalTextSmallerBold"  text='<%#DataBinder.Eval(Container,"DataItem.BillToCustomer")%>'></asp:Label>
															</td>
														</TR>
													</TABLE>
													
													</td></tr>
																										
													<tr><td>
													<TABLE cellSpacing="2" cellPadding="1" width="65%" align=center bgColor="#ffffff" border="0">
																	<TR>
																		
																		<TD vAlign="top">
																			<asp:DataList ID="dlbc1" Runat="server" BorderColor="#ffffff"  CellSpacing="0"  OnItemDataBound="dlbc1_ItemDataBound"  
																			DataSource=<%# bindBillToCustDt(DataBinder.Eval(Container.DataItem, "billtocustomerid")) %> CellPadding="2" BorderStyle="Ridge" ShowFooter="True" Width="100%" HeaderStyle-BackColor="#eeeeee" HeaderStyle-ForeColor="#ffffff" Enableviewstate="True"   GridLines="Both" >
																				<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
																				<AlternatingItemStyle BackColor="#eeeeee" CssClass="grid-alternate-item"></AlternatingItemStyle>
																				<HeaderTemplate>
																					<table cellspacing="2"  cellpadding="1" border="0" width="100%">
																						<tr class="normalTextSmallerBold">
																							<td valign="top" align="center" width="10%">
																							&nbsp;																																											
																							</td>
																								
																							<td valign="top" width="65%">Service Customer </td>
																							
																						</tr>
																					</table>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<TABLE cellspacing="2"  id="child" runat=server cellpadding="1" border="0" width="100%">
																						<tr>
																							<td align="center" width="10%">
																								<asp:Label ID="lblganid1"  Runat=server Visible=False text='' />
																								<asp:imagebutton Runat="server" ImageUrl="../../../images/icon-delete.gif" AlternateText="Delete" CausesValidation="False" ID="cmddel2"  CommandName='<%# DataBinder.Eval(Container.DataItem,"btcdtlid")%>'   OnClick="BillSrDelete" Visible=True ></asp:imagebutton>
																								<img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" width="3" border="0">
																							</td>
																							<td valign="top" width="65%" align="Left">
																								<asp:Label ID="lblsrcust" CssClass="normalTextSmaller" Runat="server" text='<%# DataBinder.Eval(Container,"Dataitem.ServiceCustomer")%>' />
																							</td>																							
																						</tr>
																					</TABLE>
																				</ItemTemplate>
																			</asp:DataList>
																			</TD>
															</TR>
														</TABLE>
													
													</td></tr>
													</TABLE>
														
													
												</ItemTemplate>
												
											</asp:datalist>
								</td>
							</tr>
							
										<tr height=50>
										<td><p>&nbsp;</p></td>
									</tr>
									<tr>
										<td colSpan="2">
											<table cellSpacing="0" cellPadding="0" width="100%" border="0">
												<tr>
													<td width="10%" colSpan="5">&nbsp;</td>
													<td width="60%"><asp:label id="lblpagecount" runat="server" CssClass="normalTextSmaller"></asp:label></td>
													<td align="right" width="40%">
													 <asp:DropDownList Runat=server ID="ddlpages" AutoPostBack=True></asp:DropDownList>
													</td>
												</tr>
											</table>
										</td>
									</tr>
									<tr>
										<td vAlign="top" align="center" colSpan="2"><!--#Include virtual="../../../includes/hotkeylist.inc"--></td>
									</tr>
							
							</table>
						</asp:Content>
