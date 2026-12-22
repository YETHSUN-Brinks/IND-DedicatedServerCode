<%@ Page Language="VB" AutoEventWireup="false" CodeFile="grouppagenew.aspx.vb" Inherits="Admin.grouppagenew" MasterPageFile ="~/MPAdminMain.master" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<A title="Home" href="/../../default.aspx">Home</A></font>&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Management&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;User 
											&nbsp;<IMG alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;
												Page Master </font></font></font></asp:Content>
												
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">
		<script language="javascript">
			function getListSelectedValues()
			{
				var Source = document.getElementById("ddlgroupname")
				var Target = document.getElementById("hdnGroup")
				var val = Source.value
				Target.value = val;
				
				/*if (val != null && val != '' && val!='null')
					{return true;}
				else {return false;	}*/
			}
		</script>
		
	<table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
							<tr>
								<td height="1" bgcolor="#ffffff" colspan="2" valign="top"><img src="../../../images/0x0.gif" border="0" height="0"></td>
							</tr>
							<tr>
								<td valign="top">
									<table cellspacing="2" cellpadding="0" border="0" width="100%">
										<tr>
											<td valign="top">
											    <table cellspacing="1" cellpadding="1" width="100%" border="0">
											        <tr>
											            <td width="20%">
											                <span class="normalTextSmallerBold">Interface Name<font color="red"><b>*</b></font></span>
											            </td>
											            <td width="40%">
											                <span class="normalTextSmallerBold">Group Name<font color="red"><b>*</b></font></span>
											            </td>
											            <td width="25%">
											                <span class="normalTextSmallerBold">Page Name</span>
											            </td>
											            <td width="15%"></td>
											        </tr>
											    </table>
											    
                                                
											</td>											
											<td valign="top"></td>
											<td>&nbsp;</td>
										</tr>
										<tr>
											<td>
											<table cellspacing="1" cellpadding="1" width="100%" border="0">
											    <tr>
											        <td width="20%">
											            <asp:DropDownList ID="ddlinterface1" runat="server" DataTextField="interfacename"  AutoPostBack="true" DataValueField="interfaceid" CssClass="fr2"></asp:DropDownList>
											        </td>
											        <td width="40%">
											            <asp:DropDownList ID="ddlgroupname" Runat="server" DataValueField="groupid" DataTextField="groupname" AutoPostBack=True></asp:DropDownList>
											        </td>
											        <td width="25%">
											            <asp:DropDownList ID="ddlpage" Runat=server DataTextField="PageDesc" DataValueField="PageId" CssClass="fr2"></asp:DropDownList> 
											        </td>
												    <td width="15%">
												        <asp:RequiredFieldValidator ID="rfvgroup" Runat="server" CssClass="normalTextSmallerBold" ControlToValidate="ddlgroupname" ErrorMessage="Please Select Group Name" Display="Dynamic"></asp:RequiredFieldValidator>
												    </td>
								                </tr>
											</table>	
											</td>
											<td></td>
											<td><asp:ImageButton Runat="server" ID="ibsearch" ImageUrl="../../../images/search1.gif" AlternateText="Search"></asp:ImageButton><asp:Label ID="lblsearch" Runat=server Visible=False></asp:Label></td>
										</tr>
									</table>
								</td>
							</tr>
							<tr>
								<td height="1" colspan="2" valign="top" bgcolor="#ffffff"><img src="../../../images/0x0.gif" border="0" height="1"></td>
							</tr>
							<tr>
								<td height="1" colspan="2" bgcolor="#000000" valign="top"><img src="../../../images/0x0.gif" border="0" height="1"></td>
							</tr>
							<tr>
								<td colspan="2">
								<asp:Label ID="lblmsg" ForeColor=#ff0066 Runat=server></asp:Label>
								</td>
							</tr>
							<tr>
								<td vAlign="top" bgColor="#ffffff" colSpan="2">
									<asp:datagrid id="dgGroup" Runat="server" Width="100%" AllowPaging="True" BorderColor="#ffffff" BorderWidth="0 px" AllowSorting="True" Font-Names="verdana" CellSpacing="0" CellPadding="2" BorderStyle="None" DataKeyField="groupid" AutoGenerateColumns="False" ShowFooter="true" EnableViewState="True" HeaderStyle-BackColor="#eeeeee">
										<headerstyle font-bold="True" CssClass="grid-header"></headerstyle>
										<PagerStyle CssClass="smlheading"></PagerStyle>
										<AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
										<columns>
											<asp:templatecolumn>
												<headerstyle horizontalalign="center"  Width="8%" cssclass="grid-header" verticalalign="Middle" ></headerstyle>
												<itemstyle cssclass="grid-edit-column" Width="8%" ></itemstyle>
												<HeaderTemplate>
													<asp:HyperLink ID="hladd" Runat=server NavigateUrl='editGroupPageNew.aspx?flg=1' ImageUrl="../../../images/new.gif" Visible=<%#Session("IsAddAllowed")%>></asp:HyperLink>													
												</HeaderTemplate>
												<itemtemplate>
													<asp:HyperLink ID="hledit" runat="server" ToolTip="Edit" ImageUrl="~/Images/icon-pencil.gif" ></asp:HyperLink>												
													<asp:ImageButton ID="ibdelete" CommandName="Delete" runat="server" ToolTip="Delete" ImageUrl="~/Images/icon-delete.gif" />
													<asp:HyperLink ID="hlview" Visible="false" runat="server" ToolTip="View" ImageUrl="~/Images/icon_detail.gif" ></asp:HyperLink>												
													<asp:label ID="hdnpageid" CssClass="normalTextSmaller"  Visible="false" Text='&nbsp;<%#DataBinder.Eval(Container, "DataItem.pageid")%>' Runat="server" />
													<asp:label ID="hdninterfaceid" CssClass="normalTextSmaller"  Visible="false" Text='&nbsp;<%#DataBinder.Eval(Container, "DataItem.interfaceid")%>' Runat="server" />
													<asp:label ID="hdngrouppageid" CssClass="normalTextSmaller"  Visible="false" Text='&nbsp;<%#DataBinder.Eval(Container, "DataItem.grouppageid")%>' Runat="server" />
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="left"  Width="30%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle horizontalalign="left"  Width="30%" cssclass="grid-first-item" VerticalAlign=Top></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbgroupname" Runat="server" CommandArgument="ibgroupname" text='Group Name' OnClick="SortMe" CommandName="groupname" ></asp:LinkButton>
													<asp:ImageButton ID="ibgroupname" Runat="server" Visible="False" CommandArgument="ibgroupname" AlternateText="Sort" ImageUrl="../../../images/up.gif" CausesValidation="False" CommandName="groupname" ></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblgroupname" CssClass="normalTextSmaller"  Text='&nbsp;<%#DataBinder.Eval(Container, "DataItem.groupname")%>' Runat="server" />
													
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="left" Width="30%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-item" Width="30%"></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbinterfacename" Runat="server" CommandArgument="ibinterfacename" text='Interface Name' OnClick="SortMe" CommandName="interfacename" ></asp:LinkButton>
													<asp:ImageButton ID="ibinterfacename" Runat="server" Visible="False" CommandArgument="ibinterfacename" AlternateText="Sort" ImageUrl="../../../images/up.gif" CausesValidation="False" CommandName="interfacename" ></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblinterfacename" CssClass="normalTextSmaller"  Text='&nbsp;<%#DataBinder.Eval(Container, "DataItem.interfacename")%>' Runat="server" />
												</itemtemplate>
											</asp:templatecolumn>
											
											<asp:templatecolumn>
												<headerstyle horizontalalign="left" Width="32%" cssclass="grid-header" verticalalign="Middle"></headerstyle>
												<itemstyle cssclass="grid-item" Width="32%" VerticalAlign=Top></itemstyle>
												<HeaderTemplate>
													<asp:LinkButton ID="lbpagename" Runat="server" text='Page' CommandArgument="ibpagename" OnClick="SortMe" CommandName="pagedesc"></asp:LinkButton>
													<asp:ImageButton ID="ibpagename" Runat="server" Visible="False" AlternateText="Sort" ImageUrl="../../../images/up.gif" CausesValidation="False"></asp:ImageButton>
												</HeaderTemplate>
												<itemtemplate>
													<asp:label ID="lblpagepage" CssClass="normalTextSmaller"  Text='&nbsp;<%#DataBinder.Eval(Container, "DataItem.pagedesc")%>' Runat="server" />
													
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
