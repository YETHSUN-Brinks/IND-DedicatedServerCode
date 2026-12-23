<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<%@ Register TagPrefix="BA" TagName="approveatm" src="~/UserControls/approvalstatus.ascx" %>

<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.emprejected" MasterPageFile ="~/MPBASSMain.master" CodeFile="emprejected.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1"> 
<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Employee Master<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Rejected Employee</font></asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">
<script language="javascript" type="text/javascript">
function getconfirmDelete()
	{
		if (confirm("Do you want to cancel the reject request?")==true)
			return true;
		else 
			return false;
	}

</script>
<table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
							<tr>
								<td height="1" bgcolor="#ffffff" colspan="2" valign="top"><img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0"></td>
							</tr>
													
							<tr>
								<td valign="top">
									<table cellspacing="2" cellpadding="0" border="0" width="100%">
										<tr>
											<td class="smlheading" valign="top" width="20%">Employee Code</td>
											<td class="smlheading" valign="top" width="18%">Employee Name</td>
											<td class="smlheading" valign="top" width="18%">Branch</td>
											<td><asp:Label ID="lblsearch" Runat="server" Visible="False"></asp:Label>&nbsp;</td>
										</tr>
										<tr>
											<td valign="top">
											<asp:TextBox ID="txtempcode" Runat="server"  CssClass="fr2" MaxLength ="10">	</asp:TextBox>	</td> 										
											
											<td valign="top">
											<asp:TextBox ID="txtfname" Runat="server"  CssClass="fr2" MaxLength ="50">	</asp:TextBox>
											</td>
											<td valign="top">
											<asp:dropdownlist ID="ddlbranch" Runat="server"  CssClass="fr2" DataTextField="branchname" DataValueField="branchid"></asp:dropdownlist>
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
									<asp:DataGrid ID="dgbranchemployees" DataKeyField="employeeid" Runat="server" Width="100%"  HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
										<headerstyle font-bold="True"  Width="80px" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>
											
										
											<asp:templatecolumn>
												<headerstyle horizontalalign="Center" width="40px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-edit-column" width="40px" ></itemstyle>
												<HeaderTemplate>												
													<asp:HyperLink ID="hladd"  Runat=server NavigateUrl='editbranchemployees.aspx?flg=1' ImageUrl="../../../images/new.gif"  AccessKey ="a" Visible=false></asp:HyperLink>
												</HeaderTemplate>
												<itemtemplate>
													<asp:Label ID="hdnlbllocid" Runat=server Visible=False text='<%#DataBinder.Eval(Container, "DataItem.employeeid")%>'></asp:Label>
													<asp:HyperLink ID="hledit"  Runat=server Visible=<%# Session("IsEditAllowed")%> imageurl="../../../images/icon-pencil.gif" AccessKey ="e"></asp:HyperLink>
													<asp:imagebutton Runat="server"  EnableViewState=False ImageUrl="../../../images/icon-delete.gif"  Visible='<%#Session("IsDeleteAllowed")%>' AlternateText="Delete" Commandname=delete CausesValidation="False"   id="cmddel" ></asp:imagebutton>
													
												</itemtemplate>
											</asp:templatecolumn>	
											
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="left"  Width="50px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="50px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="lbemployeecode" Runat=server text='Code' CommandArgument="ibemployeecode"  CommandName="employeecode" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibemployeecode" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibemployeecode"  CommandName="employeecode" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblemployeecode"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "employeecode")%>' Runat="server" />
													<asp:Label ID="hdnemployeecode" runat=server text='<%# DataBinder.Eval(Container, "DataItem.employeecode") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
																	
									
											<asp:templatecolumn>
												<headerstyle horizontalalign="left"   Width="100px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="100px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="Lbfname" Runat=server text='First Name' CommandArgument="ibfname"  CommandName="fname" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="Ibfname" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="ibfname"  CommandName="fname" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="Lblfname"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "fname")%>' Runat="server" />
													<asp:Label ID="hdnfname" runat=server text='<%# DataBinder.Eval(Container, "DataItem.fname") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
									
											<asp:templatecolumn>
												<headerstyle horizontalalign="left"  Width="100px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left" Width="100px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="Lblname" Runat=server text='Last Name' CommandArgument="iblname"  CommandName="lname" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="Iblname" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="iblname"  CommandName="lname" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="Lbllname"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "lname")%>' Runat="server" />
													<asp:Label ID="hdnlname" runat=server text='<%# DataBinder.Eval(Container, "DataItem.lname") %>' Visible=False />
												</itemtemplate>
											</asp:templatecolumn>
										
											<asp:templatecolumn>
												<headerstyle horizontalalign="left"  Width="100px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left"  Width="100px" VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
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
												<headerstyle horizontalalign="left"   Width="140px" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left"  Width="140px"  VerticalAlign="Top" cssclass="grid-first-item"></itemstyle>
												<HeaderTemplate>
														<asp:LinkButton ID="lbemployeetype" Runat=server text='RejectedReason' CommandArgument="ibemployeetype"  CommandName="rejectedreason" OnClick="SortMe" ></asp:LinkButton>
													<asp:ImageButton ID="ibemployeetype" Runat=server AlternateText="Sort" ImageUrl="../../../images/up.gif" Visible=false CommandArgument="lbemployeetype"  CommandName="rejectedreason" CausesValidation=False OnClick="SortMe"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="Label1"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "rejectedreason")%>' Runat="server" />
													<asp:Label ID="Label2" runat=server text='<%# DataBinder.Eval(Container, "DataItem.rejectedreason") %>' Visible=False />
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
								<td  vAlign="top" colSpan="2" align="left"><asp:Label ID="lblhotkey" Runat="server"></asp:Label></td>
							</tr>
						</table>
</asp:Content> 
					
