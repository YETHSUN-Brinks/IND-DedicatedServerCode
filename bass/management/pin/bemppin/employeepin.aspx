<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.employeepin" MasterPageFile ="~/MPBASSMain.master" CodeFile="EmployeePin.aspx.vb" %>

<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="/../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Security<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Pin Access<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Emp Pin Allocation</font> </asp:Content>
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
									<asp:DataGrid ID="Dgemployeepin" DataKeyField="pinid" runat="server" Width="100%"  HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>
																	
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="left" width="7%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column" width="7%" ></itemstyle>
												<HeaderTemplate>	
												    <asp:HyperLink ID="hladd" Runat=server NavigateUrl='editemployeepin.aspx?flg=1' ImageUrl="../../../images/new.gif" Visible=<%#Session("IsAddAllowed")%> AccessKey="A"></asp:HyperLink>													
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="hdnlbllocid" Runat=server Visible=False text='<%#DataBinder.Eval(Container, "DataItem.pinid")%>'></asp:Label>
													<asp:HyperLink ID="hledit" Runat=server Visible=<%#Session("IsEditAllowed")%> imageurl="../../../images/icon-pencil.gif" AccessKey="E"></asp:HyperLink>
													<img src="/images/0x0.gif" width="3" border="0">
													<asp:imagebutton Runat="server" EnableViewState=False ImageUrl="../../../images/icon-delete.gif" Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" CommandName="Delete" CausesValidation="False" ID="cmddel" ></asp:imagebutton>
												</itemtemplate>
											</asp:templatecolumn>	
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="left" width="15%"  cssclass="grid-header" verticalalign=Middle></headerstyle>
												<itemstyle horizontalalign="left" Width="15%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate >
													<asp:LinkButton ID="lbbranch"    Runat=server text='Branch' CommandArgument="ibbranch" CommandName="Branchname" OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="ibbranch" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibbranch" CausesValidation=False CommandName="branchname" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label3"  CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "branchname")%>' Visible= True />
													<asp:Label ID="Label4" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.branchname")%>' Visible=False  />
												</itemtemplate>
											</asp:templatecolumn>								
	
											
									
											<asp:templatecolumn>
												<headerstyle horizontalalign="left" width="20%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="20%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbemployeeFName" Runat=server text='Employee' CommandArgument="ibemployeeFName" CommandName="fname" OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="ibemployeeFName" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibemployeeFName" CausesValidation=False CommandName="fname" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label1" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "fname")%>' Visible= True />
													<asp:Label ID="Label2" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.fname")%>' Visible=False  />
												</itemtemplate>
											</asp:templatecolumn>
											
											  <asp:templatecolumn>
												<headerstyle horizontalalign="left" width="15%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="15%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lblocktypename" Runat=server text='Lock Type' CommandArgument="iblocktypename" CommandName="locktypename" OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="iblocktypename" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="iblocktypename" CausesValidation=False CommandName="locktypename" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label7" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "locktypename")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn Visible=false >
												<headerstyle horizontalalign="left" width="7%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="7%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbpin1" Runat=server text='Pin1' CommandArgument="ibpin1" CommandName="pin1" OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="ibpin1" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibpin1" CausesValidation=False CommandName="pin1" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="lblpin1" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "pin1")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn Visible=false >
												<headerstyle horizontalalign="left" width="7%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="7%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbpin2" Runat=server text='Pin2' CommandArgument="ibpin2" CommandName="pin2" OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="ibpin2" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibpin2" CausesValidation=False CommandName="pin2" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label5" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "pin2")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>
											
											
											
											
											<asp:templatecolumn Visible=false >
												<headerstyle horizontalalign="left" width="7%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="7%"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbpin3" Runat=server text='Pin3' CommandArgument="ibpin3" CommandName="pin3" OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="ibpin3" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibpin3" CausesValidation=False CommandName="pin3" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label6" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "pin3")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn Visible=false >
												<headerstyle horizontalalign="left" width="7%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="7%" VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbpin4" Runat=server text='Pin4' CommandArgument="ibpin4" CommandName="pin4" OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="ibpin4" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibpin4" CausesValidation=False CommandName="pin4" OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="Label8" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "pin4")%>' Visible= True />
												</itemtemplate>
											</asp:templatecolumn>
									
                                                                                               									
      											<asp:templatecolumn>
												<headerstyle horizontalalign="left" width="8%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="8%" VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="Lbkeypad" Runat=server text='KeyPad' CommandArgument="Ibkeypad" CommandName=keypad OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="Ibkeypad" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="Ibkeypad" CausesValidation=False CommandName=keypad OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="lblkeypad" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "keypad")%>' Visible= True />
													<asp:Label ID="hdnkeypad" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.keypad")%>' Visible=False />
												</itemtemplate>
												
											</asp:templatecolumn>
											                                                     									
      											<asp:templatecolumn>
												<headerstyle horizontalalign="left" width="8%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" width="8%" VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="LbRemarks" Runat=server text='Remarks' CommandArgument="IbRemarks" CommandName=Remarks OnClick="sortme"></asp:LinkButton>
													<asp:ImageButton ID="IbRemarks" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="IbRemarks" CausesValidation=False CommandName=Remarks OnClick="sortme"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="lblRemarks" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container.DataItem, "Remarks")%>' Visible= True />
													<asp:Label ID="hdnRemarks" CssClass="normalTextSmaller" runat=server text='<%# DataBinder.Eval(Container, "DataItem.Remarks")%>' Visible=False />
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