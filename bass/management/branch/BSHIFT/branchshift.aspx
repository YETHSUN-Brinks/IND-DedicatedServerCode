<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.branchshift"  MasterPageFile ="~/MPBASSMain.master" CodeFile="branchshift.aspx.vb" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %><%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %><%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %><%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %><%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Branch<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Shift<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Branch Shift Allocatn</font> 
						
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
											<td class="smlheading" valign="top" width="20%">Branch</td>
											<td class="smlheading" valign="top" width="18%">Shift</td>
											<td><asp:Label ID="lblsearch" Runat="server"   Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
										<td valign="top">
											<asp:dropdownlist ID="ddlbranch" Runat="server"  CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
												
												</asp:dropdownlist>
											</td>
											
											<td valign="top">
											<asp:TextBox ID="txtfname" Runat="server"  CssClass="fr2">
												
												</asp:TextBox>
											</td>
											<td>
												<asp:ImageButton Runat=server ID="ibsearch" AccessKey="S" ImageUrl="../../../images/search1.gif" AlternateText="Search"></asp:ImageButton>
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
								<asp:DataList ID="dlbc" DataKeyField="branchid"  OnItemCreated="dlbc_ItemCreated" Runat="server" Width="100%" headerstyle-ForeColor="#ffffff" headerstyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true"  BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderColor="#ffffff">
							   	    <headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
									<AlternatingItemStyle BackColor=#eeeeee CssClass="grid-alternate-item" ></AlternatingItemStyle>
 						   	        <HeaderTemplate>
							   	   		<table cellspacing="2" cellpadding="1" border="0" width="100%">
									 		<tr>
									 			<td width="10%" align="left">
									 				<asp:HyperLink ID="hladd" AccessKey="A" Runat=server NavigateUrl='editbranchshift.aspx?flg=1' ImageUrl="../../../images/new.gif" text=Add Visible=<%# Session("IsAddAllowed")%>></asp:HyperLink>
									 			</td>
												<td width="90%"  valign="top">
													<asp:LinkButton ID="lbGAN" Runat=server text='Branch' CommandArgument="ibGAN" CommandName="BranchName" OnClick="SortMe"></asp:LinkButton>
													<asp:ImageButton ID="ibGAN" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibGAN" CausesValidation=False CommandName="BranchName" OnClick="SortMe"></asp:ImageButton>
												</td>												
												
											</tr>
										</table>
									</HeaderTemplate>
									<ItemTemplate>
										<table cellspacing="2" cellpadding="1" border="0" width="100%">
											<tr>
												<td valign="top" width="10%" align=left>
											
												</td>
												<!--<td valign="top" width="30%">-->
												<td valign="top" width="45%" align=left >
													<asp:Label ID="lblgan" Runat=server Visible=False text='<%# DataBinder.Eval(Container,"DataItem.branchid")%>'>
													</asp:Label>
													<asp:LinkButton ID="lbgan" CssClass="normalTextSmaller" Runat=server text='<%#DataBinder.Eval(Container,"DataItem.branchname")%>' CommandName='select'>
													</asp:LinkButton>
												</td>												
												<td valign="top" width="45%" align="left"><asp:Label ID="lblremarks1" Runat=server CssClass="normalTextSmaller" ></asp:Label></td>
											</tr>
										</table>
									</ItemTemplate>
									<SelectedItemTemplate>
										<table cellspacing="2" cellpadding="1" border="0" width="100%">
											<tr>
												<td width="10%" valign=top align=left >
													<asp:Label ID="lblgandtlid" Runat=server Visible=False text='<%# DataBinder.Eval(Container, "DataItem.branchid")%>'></asp:Label>
													
													
												</td>
												<td valign="top" width="45%"><span class="normalTextSmaller"><%#DataBinder.Eval(Container.DataItem,"branchname")%></span></td>
												<td valign="top" width="45%"><span class="normalTextSmaller"><%#DataBinder.Eval(Container.dataItem,"remarks")%></span></td>
											</tr>
											<tr>
												<td valign="top" colspan="6"> 
													<table cellspacing="2" cellpadding="1" border="0" width="100%" bgcolor="#ffffff">
														<tr>
															<td width="10%">&nbsp;</td>
															<td valign="top" width="90%" >
																<asp:DataList ID="dlbc1" Runat="server"   OnItemCreated="dlbc1_ItemCreated"  GridLines="Both"  OnItemDataBound="dlbc1_ItemDataBound" DataSource='<%# BindBranchCustomer(DataBinder.Eval(Container.DataItem,"branchid"))%>' Enableviewstate=True Width="100%" HeaderStyle-ForeColor="#ffffff" HeaderStyle-BackColor="#eeeeee"  BorderStyle="none" ShowFooter=True CellPadding=2 CellSpacing=0 Font-Names=Verdana  BorderColor="#ffffff" >
																     <headerstyle font-bold="True"  CssClass="grid-header"></headerstyle>
									                                 <AlternatingItemStyle BackColor=#eeeeee CssClass="grid-alternate-item" ></AlternatingItemStyle>
																    <HeaderTemplate>
																		<table cellspacing="2" cellpadding="1" border="0" width="100%">
																			<tr>																				
																				<td valign="top" width="10%" class="normalTextSmaller"></td>	
																				<td valign="top" width="20%" class="normalTextSmaller">Shift No</td>
																				<td valign="top" width="20%" class="normalTextSmaller">Shift Name</td>
																				<td valign="top" width="25%" class="normalTextSmaller">Start Time</td>
																				<td valign="top" width="25%" class="normalTextSmaller">End Time</td>
																			</tr>
																		</table>
																	</HeaderTemplate>																	
															        <ItemTemplate>
																		<table cellspacing="2" cellpadding="1" border="0"  width="100%">
																			<tr>
																				<td align="center" width="10%">
																					<asp:Label ID="lblganid1" CssClass="normalTextSmaller"  Runat=server Visible=False text='<%# DataBinder.Eval(Container,"DataItem.branchshiftid")%>'/>																				    
																					<asp:imagebutton ImageUrl="../../../images/icon-delete.gif"  Runat=server AlternateText="Delete" CommandName='<%# DataBinder.Eval(Container.DataItem,"branchshiftid")%>'   OnClick="DeleteBranchShift" CausesValidation="False" ID="ibdelete1"  Visible=<%# Session("IsDeleteAllowed")%>></asp:imagebutton>
																					<img src="/images/0x0.gif" width="3" border="0">
																				</td>
																				<td valign="top" width="20%" align="Left">
																					<asp:Label ID="lblran" CssClass="normalTextSmaller" Runat=server text='<%#DataBinder.Eval(Container.DataItem,"shiftno")%>' />
																				</td>																				
																				
																				<td valign="top" width="20%" align="Left">
																					<asp:Label ID="lblremarks" CssClass="normalTextSmaller" Runat=server text='<%# DataBinder.Eval(Container.DataItem,"shiftname")%>'/>																
																				</td>
																					<td valign="top" width="25%" align="Left">
																					<asp:Label ID="Label1" CssClass="normalTextSmaller" Runat=server text='<%# DataBinder.Eval(Container.DataItem,"starttime")%>'/>																
																				</td>
																					<td valign="top" width="25%" align="Left">
																					<asp:Label ID="Label2" CssClass="normalTextSmaller" Runat=server text='<%# DataBinder.Eval(Container.DataItem,"endtime")%>'/>																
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
												<asp:DropDownList Runat=server ID="ddlpages" AutoPostBack=True></asp:DropDownList>
											</td>
										</tr>
										
									</table>
								</td>
							</tr>
							<tr>
								<td  vAlign="top" colSpan="2" align="center"><!--#Include virtual="../../../includes/hotkeylist.inc"--></td>
							</tr>			
						</table>
					</asp:content>
